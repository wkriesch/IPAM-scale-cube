# 🎨 Plano de Desenvolvimento - Frontend IPAM UI

Este plano detalha a estruturação do frontend Angular para o projeto IPAM NextGen.

## 🏗️ Estrutura de Módulos e Componentes

A aplicação será organizada por funcionalidades (features):

- **Core/Shell**:
  - `LayoutComponent`: Sidenav (Navegação), Toolbar (Breadcrumbs/User), Content Area.
- **Features**:
  - `Dashboard`: Visão geral de estatísticas (Total IPs, Subnets, Utilization).
  - `Sections`: Listagem, Criação e Edição de Seções.
  - `Vlans`: Gerenciamento de VLANs.
  - `Subnets`: 
    - Listagem de Subredes por Seção.
    - Visualização Detalhada da Subrede (Grade de IPs).
    - Botão para Trigger de Scan.
  - `IPs`: Detalhes de um endereço IP específico.

## 🔧 Integração com Backend (.NET API)

- **Services**:
  - `SectionService`: CRUD para `/api/sections`.
  - `SubnetService`: CRUD para `/api/subnets` e trigger de `/api/subnets/{id}/scan`.
  - `VlanService`: CRUD para `/api/vlans`.
  - `IpAddressService`: Gerenciamento de IPs.
- **Models**: Interfaces TypeScript espelhando as entidades C#.

## 💅 UI/UX (Angular Material + Tailwind CSS)

- **Layout**: `MatSidenav` para navegação lateral.
- **Tabelas**: `MatTable` com Paginação e Filtros.
- **Diálogos**: `MatDialog` para formulários de criação/edição rápidos.
- **Feedback**: `MatSnackBar` para notificações de sucesso/erro.

## 🚀 Passos para Implementação (Code Mode)

1. **Configuração Inicial**:
   - Instalar Tailwind CSS e configurar `tailwind.config.js`.
   - Gerar componentes base do layout (Sidenav, Toolbar).
2. **Camada de Dados**:
   - Criar interfaces TypeScript em `src/app/core/models`.
   - Criar serviços baseados em `HttpClient`.
3. **Desenvolvimento de Telas (Iterativo)**:
   - Tela de Seções (Listagem -> CRUD).
   - Tela de Subredes (Navegação hierárquica).
   - Grade de IPs (Visualização visual do range /24).

## 🛠️ Dockerização

- Adicionar `Dockerfile.frontend` (Nginx para servir os arquivos estáticos).
- Atualizar `docker-compose.yml` para incluir o serviço `ipam-ui`.

---
*Plano gerado por Roo (Architect Mode) em 06/02/2026*
