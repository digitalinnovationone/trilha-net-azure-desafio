# Deployment Guide - Sistema de RH

Este guia explica como fazer o deployment da aplicação Sistema de RH no Microsoft Azure.

## Pré-requisitos

1. **Azure CLI** instalado
2. **Azure Developer CLI (azd)** instalado
3. **Conta Azure** com permissions para criar recursos
4. **.NET 6 SDK** instalado

## Deployment com Azure Developer CLI (Recomendado)

### 1. Instalar o Azure Developer CLI

```bash
# Windows (via winget)
winget install Microsoft.Azd

# macOS (via homebrew)
brew tap azure/azd && brew install azd

# Linux
curl -fsSL https://aka.ms/install-azd.sh | bash
```

### 2. Fazer login no Azure

```bash
azd auth login
```

### 3. Inicializar o projeto

Na pasta raiz do projeto, execute:

```bash
azd init
```

### 4. Fazer o deployment

```bash
azd up
```

Este comando irá:
- Criar todos os recursos Azure necessários (App Service, SQL Database, Storage Account)
- Fazer build da aplicação
- Fazer deploy da aplicação
- Configurar as connection strings automaticamente

### 5. Aplicar as migrations do banco de dados

Após o deployment, você precisa aplicar as migrations:

```bash
# Obter a connection string do banco
azd env get-values

# Aplicar migrations localmente apontando para o banco do Azure
dotnet ef database update --connection-string "SUA_CONNECTION_STRING_AQUI"
```

## Deployment Manual (Alternativo)

### 1. Criar os recursos Azure manualmente

```bash
# Criar resource group
az group create --name rg-funcionarios --location "East US"

# Criar SQL Server
az sql server create --name sql-funcionarios-unique --resource-group rg-funcionarios --location "East US" --admin-user sqladmin --admin-password "P@ssw0rd123!"

# Criar SQL Database
az sql db create --resource-group rg-funcionarios --server sql-funcionarios-unique --name funcionariodb --service-objective Basic

# Criar Storage Account
az storage account create --name stfuncionariosunique --resource-group rg-funcionarios --location "East US" --sku Standard_LRS

# Criar App Service Plan
az appservice plan create --name plan-funcionarios --resource-group rg-funcionarios --sku B1

# Criar App Service
az webapp create --resource-group rg-funcionarios --plan plan-funcionarios --name app-funcionarios-unique --runtime "DOTNET|6.0"
```

### 2. Configurar as connection strings

```bash
# Configurar connection string do SQL Database
az webapp config connection-string set --resource-group rg-funcionarios --name app-funcionarios-unique --connection-string-type SQLAzure --settings ConexaoPadrao="Server=sql-funcionarios-unique.database.windows.net;Database=funcionariodb;User Id=sqladmin;Password=P@ssw0rd123!;"

# Configurar connection string do Storage Account
STORAGE_KEY=$(az storage account keys list --resource-group rg-funcionarios --account-name stfuncionariosunique --query '[0].value' -o tsv)
az webapp config appsettings set --resource-group rg-funcionarios --name app-funcionarios-unique --settings ConnectionStrings__SAConnectionString="DefaultEndpointsProtocol=https;AccountName=stfuncionariosunique;AccountKey=$STORAGE_KEY;EndpointSuffix=core.windows.net"

# Configurar nome da tabela
az webapp config appsettings set --resource-group rg-funcionarios --name app-funcionarios-unique --settings ConnectionStrings__AzureTableName="FuncionarioLog"
```

### 3. Fazer deploy da aplicação

```bash
# Publicar aplicação
dotnet publish --configuration Release

# Fazer deploy
az webapp deployment source config-zip --resource-group rg-funcionarios --name app-funcionarios-unique --src publish.zip
```

## Testando a aplicação

Após o deployment, você pode testar a API:

1. **Acesse o Swagger**: `https://seu-app-service.azurewebsites.net/swagger`
2. **Teste os endpoints**:
   - `GET /Funcionario/{id}` - Obter funcionário por ID
   - `POST /Funcionario` - Criar novo funcionário
   - `PUT /Funcionario/{id}` - Atualizar funcionário
   - `DELETE /Funcionario/{id}` - Deletar funcionário

## Exemplo de JSON para teste

```json
{
  "nome": "João Silva",
  "endereco": "Rua das Flores, 123",
  "ramal": "1234",
  "emailProfissional": "joao.silva@empresa.com",
  "departamento": "TI",
  "salario": 5000.00,
  "dataAdmissao": "2024-01-15T09:00:00Z"
}
```

## Monitoramento

- **App Service Logs**: Disponíveis no portal Azure
- **SQL Database**: Métricas no portal Azure  
- **Storage Account**: Logs da tabela FuncionarioLog no portal Azure

## Troubleshooting

### Erro de conexão com banco de dados
- Verifique se o firewall do SQL Server permite conexões do Azure
- Confirme se a connection string está correta

### Erro ao salvar logs na Azure Table
- Verifique se a connection string do Storage Account está correta
- Confirme se a conta de storage foi criada corretamente

### Aplicação não inicia
- Verifique os logs no App Service
- Confirme se todas as configurações estão corretas
