# 🚢 Plano de Implantação Kubernetes - IPAM NextGen

Este plano detalha a transição do ambiente de desenvolvimento (Docker Compose) para o ambiente de orquestração (Kubernetes).

## 🛠️ Dockerfiles (Otimização para Produção)

Os Dockerfiles atuais precisam ser atualizados para refletir as versões corretas das stacks, conforme detalhado em [`plans/dockerfile_updates.md`](plans/dockerfile_updates.md).

## 🏗️ Estrutura de Manifestos Kubernetes (`/Kubernetes`)

Para uma implantação organizada, vamos dividir os manifestos:

### 1. Configuração e Segurança

#### `Kubernetes/secrets.yaml` (Exemplo - usar `kubectl create secret generic` em produção)
```yaml
apiVersion: v1
kind: Secret
metadata:
  name: ipam-secrets
type: Opaque
data:
  db-connection: <BASE64_ENCODED_POSTGRES_CONNECTION_STRING>
  rabbitmq-username: <BASE64_ENCODED_RABBITMQ_USERNAME>
  rabbitmq-password: <BASE64_ENCODED_RABBITMQ_PASSWORD>
```

#### `Kubernetes/configmap.yaml`
```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: ipam-config
data:
  API_URL: "http://ipam-api-service"
  RABBITMQ_HOST: "rabbitmq-service"
```

### 2. Persistência

#### `Kubernetes/postgres-statefulset.yaml`
```yaml
apiVersion: apps/v1
kind: StatefulSet
metadata:
  name: postgres
spec:
  serviceName: "postgres-service"
  replicas: 1
  selector:
    matchLabels:
      app: postgres
  template:
    metadata:
      labels:
        app: postgres
    spec:
      containers:
        - name: postgres
          image: postgres:16-alpine
          env:
            - name: POSTGRES_DB
              value: "ipam_db"
            - name: POSTGRES_USER
              value: "ipam_user"
            - name: POSTGRES_PASSWORD
              valueFrom:
                secretKeyRef:
                  name: ipam-secrets
                  key: db-password
          ports:
            - containerPort: 5432
          volumeMounts:
            - name: postgres-data
              mountPath: /var/lib/postgresql/data
  volumeClaimTemplates:
    - metadata:
        name: postgres-data
      spec:
        accessModes: ["ReadWriteOnce"]
        resources:
          requests:
            storage: 5Gi
---
apiVersion: v1
kind: Service
metadata:
  name: postgres-service
spec:
  selector:
    app: postgres
  ports:
    - protocol: TCP
      port: 5432
      targetPort: 5432
```

### 3. Mensageria

#### `Kubernetes/rabbitmq-deployment.yaml`
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: rabbitmq
spec:
  replicas: 1
  selector:
    matchLabels:
      app: rabbitmq
  template:
    metadata:
      labels:
        app: rabbitmq
    spec:
      containers:
        - name: rabbitmq
          image: rabbitmq:3-management-alpine
          env:
            - name: RABBITMQ_DEFAULT_USER
              valueFrom:
                secretKeyRef:
                  name: ipam-secrets
                  key: rabbitmq-username
            - name: RABBITMQ_DEFAULT_PASS
              valueFrom:
                secretKeyRef:
                  name: ipam-secrets
                  key: rabbitmq-password
          ports:
            - containerPort: 5672
            - containerPort: 15672
---
apiVersion: v1
kind: Service
metadata:
  name: rabbitmq-service
spec:
  selector:
    app: rabbitmq
  ports:
    - protocol: TCP
      port: 5672
      targetPort: 5672
    - protocol: TCP
      name: http-mgmt
      port: 15672
      targetPort: 15672
```

### 4. Aplicação

#### `Kubernetes/api-deployment.yaml` (Atualizado)
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ipam-api
  labels:
    app: ipam-api
spec:
  replicas: 3
  selector:
    matchLabels:
      app: ipam-api
  template:
    metadata:
      labels:
        app: ipam-api
    spec:
      containers:
      - name: api
        image: myregistry/ipam-api:v1
        ports:
        - containerPort: 8080
        env:
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: ipam-secrets
              key: db-connection
        - name: RabbitMQ__Host
          valueFrom:
            configMapKeyRef:
              name: ipam-config
              key: RABBITMQ_HOST
        resources:
          requests:
            memory: "128Mi"
            cpu: "250m"
          limits:
            memory: "512Mi"
            cpu: "500m"
        livenessProbe:
          httpGet:
            path: /health
            port: 8080
--- # Service para a API
apiVersion: v1
kind: Service
metadata:
  name: ipam-api-service
spec:
  selector:
    app: ipam-api
  ports:
    - protocol: TCP
      port: 8080
      targetPort: 8080
```

#### `Kubernetes/worker-deployment.yaml` (Atualizado)
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ipam-scanner-worker
  labels:
    app: ipam-scanner
spec:
  replicas: 2
  selector:
    matchLabels:
      app: ipam-scanner
  template:
    metadata:
      labels:
        app: ipam-scanner
    spec:
      containers:
      - name: scanner
        image: myregistry/ipam-scanner:v1
        securityContext:
          capabilities:
            add: ["NET_RAW", "NET_ADMIN"]
        env:
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: ipam-secrets
              key: db-connection
        - name: RabbitMQ__Host
          valueFrom:
            configMapKeyRef:
              name: ipam-config
              key: RABBITMQ_HOST
        resources:
          requests:
            memory: "256Mi"
            cpu: "500m"
```

#### `Kubernetes/frontend-deployment.yaml` (Novo Arquivo)
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ipam-frontend
  labels:
    app: ipam-frontend
spec:
  replicas: 2
  selector:
    matchLabels:
      app: ipam-frontend
  template:
    metadata:
      labels:
        app: ipam-frontend
    spec:
      containers:
      - name: frontend
        image: myregistry/ipam-frontend:v1
        ports:
        - containerPort: 80
        env:
        - name: API_URL
          valueFrom:
            configMapKeyRef:
              name: ipam-config
              key: API_URL
        resources:
          requests:
            memory: "64Mi"
            cpu: "100m"
          limits:
            memory: "256Mi"
            cpu: "200m"
---
apiVersion: v1
kind: Service
metadata:
  name: ipam-frontend-service
spec:
  selector:
    app: ipam-frontend
  ports:
    - protocol: TCP
      port: 80
      targetPort: 80
```

### 5. Networking

### 5. Networking (Utilizando Gateway Envoyproxy)

#### `Kubernetes/gateway-envoyproxy.yaml` (Exemplo)
```yaml
apiVersion: gateway.networking.k8s.io/v1beta1
kind: Gateway
metadata:
  name: ipam-gateway
spec:
  gatewayClassName: envoyproxy
  listeners:
  - name: http
    port: 80
    protocol: HTTP
    hostname: "ipam.local"
---
apiVersion: gateway.networking.k8s.io/v1beta1
kind: HTTPRoute
metadata:
  name: ipam-frontend-route
spec:
  parentRefs:
    - name: ipam-gateway
  hostnames:
    - "ipam.local"
  rules:
    - matches:
        - path:
            type: PathPrefix
            value: "/"
      backendRefs:
        - name: ipam-frontend-service
          port: 80
    - matches:
        - path:
            type: PathPrefix
            value: "/api"
      backendRefs:
        - name: ipam-api-service
          port: 8080
```

## 🚀 Próximos Passos (Modo Code)

- [ ] Atualizar `Dockerfile.api` e `Dockerfile.worker` para `.NET 9.0`.
- [ ] Criar `Dockerfile.frontend` para build do Angular 19.
- [ ] Criar `Kubernetes/secrets.yaml` (com valores base64 codificados).
- [ ] Criar `Kubernetes/configmap.yaml`.
- [ ] Criar `Kubernetes/postgres-statefulset.yaml`.
- [ ] Criar `Kubernetes/rabbitmq-deployment.yaml`.
- [ ] Criar `Kubernetes/api-deployment.yaml`.
- [ ] Criar `Kubernetes/worker-deployment.yaml`.
- [ ] Criar `Kubernetes/frontend-deployment.yaml`.
- [ ] Criar `Kubernetes/gateway-envoyproxy.yaml`.
- [ ] Criar `nginx.conf` para o frontend.

---
*Plano gerado por Roo (Architect Mode) em 09/02/2026*
