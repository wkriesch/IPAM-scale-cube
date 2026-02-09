# 📋 Plano de Execução e Status

Este checklist rastreia o progresso do desenvolvimento com base no plano de arquitetura.

## Backend (.NET)
- [x] **Estrutura de Banco de Dados (PostgreSQL)**
  - [x] Definir o esquema SQL inicial com tipos nativos (`CIDR`, `INET`).
  - [x] Sincronizar o esquema com as entidades C#.
- [x] **Camada de Domínio e Aplicação (`Core`, `Application`)**
  - [x] Definir as entidades C# (`Section`, `Vlan`, `Subnet`, `IpAddress`).
  - [x] Definir as mensagens para comunicação (`ScanSubnetRequest`).
- [x] **Camada de Infraestrutura (`Infrastructure`)**
  - [x] Configurar o `AppDbContext` do Entity Framework.
  - [x] Adicionar o provider `Npgsql.EntityFrameworkCore.PostgreSQL`.
  - [x] Implementar o mapeamento de nomes para `snake_case`.
- [x] **API Layer (`WebAPI` - Eixo X)**
  - [x] Configurar a injeção de dependência para `AppDbContext` e `MassTransit`.
  - [x] Criar `VlansController`.
  - [x] Criar `SectionsController`.
  - [x] Criar `SubnetsController`.
  - [x] Criar `IpAddressesController`.
- [x] **Comunicação e Worker (`Scanner.Worker` - Eixo Y)**
  - [x] Implementar comunicação com Mensageria (MassTransit + RabbitMQ).
  - [x] Implementar o consumidor `ScanSubnetConsumer`.
  - [x] Conectar o consumidor ao banco de dados para persistir os resultados do scan.
  - [x] Criar endpoint na API (`POST /api/subnets/{id}/scan`) para disparar o processo.
- [ ] **Finalização do Backend**
  - [ ] Gerar a migração inicial do EF Core (`dotnet ef migrations add InitialCreate`).
  - [ ] Aplicar a migração em um banco de dados real (`dotnet ef database update`).

## Frontend (Angular)
- [ ] Inicializar o projeto Angular na pasta `src/frontend`.
- [ ] Estruturar os módulos principais (ex: `Dashboard`, `Sections`, `Subnets`).
- [ ] Implementar os componentes de UI (tabelas, formulários) usando Angular Material ou similar.
- [ ] Criar os serviços (`HttpClient`) para consumir a `IPAM.WebAPI`.

## Infraestrutura (DevOps)
- [ ] Revisar e finalizar os `Dockerfile`s para a API e para o Worker.
- [ ] Criar um `docker-compose.yml` para orquestrar o ambiente de desenvolvimento local (API, Worker, PostgreSQL, RabbitMQ).
- [ ] Revisar e testar os manifestos do Kubernetes.

---
# IPAM Cloud Native - Plano de Arquitetura

Este documento detalha a arquitetura do IP Address Manager (IPAM) baseado nos princípios do **Scale Cube**.

## 1. Estrutura de Banco de Dados (PostgreSQL)

O PostgreSQL é a escolha ideal devido aos tipos `INET`, `CIDR` e `MACADDR`.

### Schema Sugerido

```sql
-- Extensões para buscas geográficas ou de rede otimizadas
CREATE EXTENSION IF NOT EXISTS "btree_gist";

-- Seções (Agrupamento lógico)
CREATE TABLE sections (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL,
    description TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- VLANs
CREATE TABLE vlans (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    number INTEGER NOT NULL,
    name VARCHAR(100),
    description TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- Subredes (Core)
CREATE TABLE subnets (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    section_id UUID REFERENCES sections(id),
    vlan_id UUID REFERENCES vlans(id),
    network CIDR NOT NULL, -- Ex: 10.0.0.0/24
    is_pool BOOLEAN DEFAULT FALSE,
    master_subnet_id UUID REFERENCES subnets(id), -- Para subredes aninhadas
    description TEXT,
    last_scan TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- Índice GiST para operadores de rede (contém, contido, etc)
CREATE INDEX idx_subnets_network_gist ON subnets USING gist (network inet_ops);

-- Endereços IP
CREATE TABLE ip_addresses (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    subnet_id UUID REFERENCES subnets(id) ON DELETE CASCADE,
    ip_address INET NOT NULL,
    mac_address MACADDR,
    hostname VARCHAR(255),
    state VARCHAR(20) DEFAULT 'Active', -- Active, Reserved, DHCP, Offline
    description TEXT,
    last_seen TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    CONSTRAINT unique_ip_subnet UNIQUE (subnet_id, ip_address)
);

-- Índice para busca rápida de IP
CREATE INDEX idx_ip_addresses_ip ON ip_addresses (ip_address);
```

---

## 2. Estrutura da Solução .NET 8 (Clean Architecture)

A solução será dividida em projetos para garantir separação de preocupações.

- `IPAM.Solution`
    - `src/IPAM.Core`: Entidades, interfaces, especificações, Domain Services.
    - `src/IPAM.Application`: DTOs, Mappers, CQRS (MediatR), Interfaces de Application Services.
    - `src/IPAM.Infrastructure`: Implementação de Repositórios (EF Core), Migrations, Contexto do DB, Integração com Message Broker.
    - `src/IPAM.WebAPI`: Controllers, Middlewares de erro, Injeção de dependência (Stateless).
    - `src/IPAM.Scanner.Worker`: Background Service (Worker SDK) que consome filas para realizar Scan ICMP/SNMP.

---

## 3. Estratégia de Comunicação (Eixo Y)

Para o **Eixo Y (Separação por função)**, a melhor estratégia é **Mensageria Assíncrona** (ex: RabbitMQ ou Redis Streams).

- **API -> Worker**: Quando uma subnet precisa de scan, a API publica um evento `ScanSubnetRequested`.
- **Worker -> API**: O Worker processa o scan e publica `SubnetScanCompleted` ou envia via gRPC para a API atualizar o status. 
- **Vantagem**: O Worker pode escalar independentemente no K8s dependendo do volume de subnets a serem escaneadas.

---

## 4. Manifestos Kubernetes (Exemplo Detalhado)

### Backend (WebAPI) - Eixo X
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ipam-api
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
        image: ipam-api:latest
        env:
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: ipam-secrets
              key: connection-string
        ports:
        - containerPort: 8080
```

### Scan Worker - Eixo Y
```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: ipam-scanner
spec:
  replicas: 2 # Escala de acordo com a carga de rede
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
        image: ipam-scanner:latest
        securityContext:
          capabilities:
            add: ["NET_RAW"] # Necessário para ICMP raw sockets
        env:
        - name: RabbitMQ__Host
          value: "rabbitmq-service"
```

---

## Diagrama de Arquitetura

```mermaid
graph TD
    User([Usuário/Frontend]) --> LB[Load Balancer K8s]
    LB --> API1[API Replica 1]
    LB --> API2[API Replica 2]
    
    API1 --> DB[(PostgreSQL)]
    API2 --> DB
    
    API1 --> RMQ[RabbitMQ/Redis]
    API2 --> RMQ
    
    RMQ --> Worker1[Scanner Worker 1]
    RMQ --> Worker2[Scanner Worker 2]
    
    Worker1 --> Network[Rede Local/VLANs]
    Worker2 --> Network
```
