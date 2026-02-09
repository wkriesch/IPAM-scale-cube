# 🐳 Plano de Atualização de Dockerfiles

Este plano detalha as atualizações necessárias nos Dockerfiles para o ambiente de produção Kubernetes.

## 1. `Dockerfile.api`

Atualizar as imagens base para `.NET 9.0`:

```dockerfile
# Stage de Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Copiar arquivos de projeto e restaurar dependências
COPY src/IPAM.sln ./
COPY src/IPAM.Core/*.csproj ./IPAM.Core/
COPY src/IPAM.Application/*.csproj ./IPAM.Application/
COPY src/IPAM.Infrastructure/*.csproj ./IPAM.Infrastructure/
COPY src/IPAM.WebAPI/*.csproj ./IPAM.WebAPI/

RUN dotnet restore ./IPAM.WebAPI/IPAM.WebAPI.csproj

# Copiar o restante do código e buildar
COPY src/ ./
RUN dotnet publish ./IPAM.WebAPI/IPAM.WebAPI.csproj -c Release -o out

# Stage de Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/out .

EXPOSE 8080
ENTRYPOINT ["dotnet", "IPAM.WebAPI.dll"]
```

## 2. `Dockerfile.worker`

Atualizar as imagens base para `.NET 9.0`:

```dockerfile
# Stage de Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Copiar arquivos de projeto e restaurar dependências
COPY src/IPAM.sln ./
COPY src/IPAM.Core/*.csproj ./IPAM.Core/
COPY src/IPAM.Scanner.Worker/*.csproj ./IPAM.Scanner.Worker/

RUN dotnet restore ./IPAM.Scanner.Worker/IPAM.Scanner.Worker.csproj

# Copiar o restante do código e buildar
COPY src/ ./
RUN dotnet publish ./IPAM.Scanner.Worker/IPAM.Scanner.Worker.csproj -c Release -o out

# Stage de Runtime
FROM mcr.microsoft.com/dotnet/runtime:9.0
WORKDIR /app
COPY --from=build /app/out .

# Necessário para ICMP Raw Sockets em alguns ambientes Linux
# RUN apt-get update && apt-get install -y iputils-ping snmp

ENTRYPOINT ["dotnet", "IPAM.Scanner.Worker.dll"]
```

## 3. `Dockerfile.frontend` (Novo Arquivo)

Criar um Dockerfile multi-stage para o frontend Angular:

```dockerfile
# Stage 1: Build da aplicação Angular
FROM node:20-alpine AS build
WORKDIR /app
COPY src/frontend/ipam-ui/package.json src/frontend/ipam-ui/package-lock.json ./
RUN npm install
COPY src/frontend/ipam-ui/ ./
RUN npm run build -- --configuration production

# Stage 2: Servir a aplicação com Nginx
FROM nginx:stable-alpine
COPY --from=build /app/dist/ipam-ui /usr/share/nginx/html
COPY nginx.conf /etc/nginx/nginx.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

**Nota**: O arquivo `nginx.conf` precisará ser criado separadamente, contendo a configuração para servir o Angular SPA e, possivelmente, fazer proxy para a API do backend.

---
*Plano gerado por Roo (Architect Mode) em 09/02/2026*
