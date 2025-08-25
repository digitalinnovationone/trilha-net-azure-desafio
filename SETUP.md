# Setup Local - Sistema de RH

## Pré-requisitos

1. **SQL Server** rodando localmente na porta 1433
2. **Azure Storage Emulator** ou **Azurite** para desenvolvimento local
3. **.NET 8 SDK** instalado

## Configuração do Banco de Dados

### 1. SQL Server Local

Certifique-se que o SQL Server está rodando com as seguintes configurações:
- **Servidor**: `localhost,1433`
- **Usuário**: `sa`
- **Senha**: `SenhaForte123!`
- **Database**: `AzureDesafio` (será criada automaticamente)

#### Usando Docker (Recomendado)

```bash
# Executar SQL Server em container Docker
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=SenhaForte123!" \
   -p 1433:1433 --name sql-server-desafio \
   -d mcr.microsoft.com/mssql/server:2022-latest

# Verificar se está rodando
docker ps
```

### 2. Azure Storage Emulator (Azurite)

```bash
# Instalar Azurite globalmente
npm install -g azurite

# Executar Azurite
azurite --silent --location c:\azurite --debug c:\azurite\debug.log
```

## Executando a Aplicação

### 1. Aplicar Migrations

```bash
# Na pasta raiz do projeto
dotnet ef database update
```

### 2. Executar a Aplicação

```bash
# Executar em modo desenvolvimento
dotnet run

# Ou executar com watch (recompila automaticamente)
dotnet watch run
```

### 3. Testar a API

Acesse: `https://localhost:7090/swagger` (ou a porta que aparece no terminal)

## Testando os Endpoints

### Criar Funcionário (POST)

```bash
curl -X POST "https://localhost:7090/Funcionario" \
     -H "Content-Type: application/json" \
     -d '{
       "nome": "João Silva",
       "endereco": "Rua das Flores, 123",
       "ramal": "1234",
       "emailProfissional": "joao.silva@empresa.com",
       "departamento": "TI",
       "salario": 5000.00,
       "dataAdmissao": "2024-01-15T09:00:00Z"
     }'
```

### Buscar Funcionário (GET)

```bash
curl -X GET "https://localhost:7090/Funcionario/1"
```

### Atualizar Funcionário (PUT)

```bash
curl -X PUT "https://localhost:7090/Funcionario/1" \
     -H "Content-Type: application/json" \
     -d '{
       "nome": "João Silva Santos",
       "endereco": "Rua das Flores, 456",
       "ramal": "1234",
       "emailProfissional": "joao.santos@empresa.com",
       "departamento": "TI",
       "salario": 5500.00,
       "dataAdmissao": "2024-01-15T09:00:00Z"
     }'
```

### Deletar Funcionário (DELETE)

```bash
curl -X DELETE "https://localhost:7090/Funcionario/1"
```

## Verificando os Logs

Os logs de todas as operações são armazenados na Azure Table `FuncionarioLog`. 

### Usando Azure Storage Explorer

1. Baixe e instale o [Azure Storage Explorer](https://azure.microsoft.com/en-us/features/storage-explorer/)
2. Conecte ao emulador local
3. Navegue até Tables > FuncionarioLog
4. Visualize os logs das operações

## Estrutura do Projeto

```
trilha-net-azure-desafio/
├── Controllers/
│   └── FuncionarioController.cs    # API endpoints
├── Context/
│   └── RHContext.cs                # Entity Framework context
├── Models/
│   ├── Funcionario.cs              # Modelo principal
│   ├── FuncionarioLog.cs           # Modelo para logs
│   └── TipoAcao.cs                 # Enum para tipos de ação
├── Migrations/                     # Migrations do EF
├── infra/                          # Templates de infraestrutura
├── appsettings.json                # Configurações da aplicação
├── appsettings.Development.json    # Configurações de desenvolvimento
├── azure.yaml                     # Configuração do Azure Developer CLI
└── Program.cs                      # Ponto de entrada da aplicação
```

## Troubleshooting

### Erro de conexão com SQL Server
- Verifique se o SQL Server está rodando
- Confirme usuário e senha
- Teste a conexão com SQL Server Management Studio

### Erro de conexão com Storage
- Verifique se o Azurite está rodando
- Confirme se a porta 10002 está disponível (Tables)

### Migrations não aplicam
```bash
# Verificar status das migrations
dotnet ef migrations list

# Aplicar migrations pendentes
dotnet ef database update
```

## Próximos Passos

Após testar localmente, você pode fazer o deployment no Azure seguindo o guia em `DEPLOYMENT.md`.
