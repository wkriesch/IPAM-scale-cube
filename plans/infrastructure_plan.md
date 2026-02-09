# 🛠️ Plano de Infraestrutura e Desenvolvimento Local

Este plano detalha as configurações necessárias para rodar o ambiente IPAM localmente usando Docker.

## 🐳 Configuração do Docker Compose

O arquivo `docker-compose.yml` (a ser criado no modo Code) deve orquestrar os seguintes serviços:

1.  **`postgres`**: Banco de dados PostgreSQL 16 com persistência de volume.
2.  **`rabbitmq`**: Broker de mensagens para comunicação entre API e Worker.
3.  **`api`**: Core API (.NET 8) conectada ao Postgres e RabbitMQ.
4.  **`worker`**: Serviço de Network Scanning com permissões `NET_RAW` para ICMP.
5.  **`frontend`**: Servidor de desenvolvimento Angular (ou Nginx para produção).

## 🚀 Estratégia de Migrations (EF Core)

Para garantir que o banco de dados reflita as entidades C#:

1.  Gerar migração inicial: `dotnet ef migrations add InitialCreate --project src/IPAM.Infrastructure --startup-project src/IPAM.WebAPI`.
2.  Aplicar migração: `dotnet ef database update --project src/IPAM.Infrastructure --startup-project src/IPAM.WebAPI`.

## 📂 Próximos Passos de Implementação

1.  **Criar `docker-compose.yml`** na raiz do projeto.
2.  **Ajustar `appsettings.json`** da API e do Worker para ler strings de conexão do Docker.
3.  **Executar migrações** iniciais.
4.  **Iniciar Frontend** e configurar proxy para a API.

---
*Plano gerado por Roo (Architect Mode) em 06/02/2026*
