# Configuração do Azure Storage Emulator (Azurite)

## Instalação do Azurite

### Opção 1: Via NPM (Recomendado)

```bash
# Instalar Node.js se não tiver
sudo apt install nodejs npm

# Instalar Azurite globalmente
sudo npm install -g azurite

# Executar Azurite
azurite --silent --location /tmp/azurite --debug /tmp/azurite/debug.log
```

### Opção 2: Via Docker

```bash
# Executar Azurite em container Docker
docker run -p 10000:10000 -p 10001:10001 -p 10002:10002 \
  -v /tmp/azurite:/data \
  mcr.microsoft.com/azure-storage/azurite

# Ou em background
docker run -d -p 10000:10000 -p 10001:10001 -p 10002:10002 \
  -v /tmp/azurite:/data \
  --name azurite \
  mcr.microsoft.com/azure-storage/azurite
```

## Como Executar

### Terminal 1 - Azurite
```bash
# Iniciar Azurite
azurite --silent --location /tmp/azurite --debug /tmp/azurite/debug.log
```

### Terminal 2 - Aplicação
```bash
# Ir para o diretório do projeto
cd /home/haynner/HD/Documentos/Eng.Computação/Optativas/IA_dotNET_DIO/trilha-net-azure-desafio

# Executar a aplicação
dotnet run --urls "http://localhost:8080"
```

### Terminal 3 - SQL Server (se necessário)
```bash
# Executar SQL Server via Docker
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=SenhaForte123!" \
   -p 1433:1433 --name sql-server-desafio \
   -d mcr.microsoft.com/mssql/server:2022-latest
```

## Verificar se está funcionando

1. **Azurite está rodando?**
   ```bash
   curl http://127.0.0.1:10002/
   ```

2. **Aplicação está funcionando?**
   - Acesse: `http://localhost:8080/swagger`

3. **SQL Server está funcionando?**
   ```bash
   # Aplicar migrations
   dotnet ef database update
   ```

## Portas utilizadas

- **8080**: Aplicação Web API
- **1433**: SQL Server
- **10000**: Azurite Blob Service
- **10001**: Azurite Queue Service  
- **10002**: Azurite Table Service (usado pela aplicação)

## Connection Strings

### Desenvolvimento (appsettings.Development.json)
```json
{
  "ConnectionStrings": {
    "ConexaoPadrao": "Server=localhost,1433; Initial Catalog=AzureDesafio; User Id=sa; Password=SenhaForte123!; Encrypt=False;",
    "SAConnectionString": "UseDevelopmentStorage=true",
    "AzureTableName": "FuncionarioLog"
  }
}
```

### Produção (Azure)
```json
{
  "ConnectionStrings": {
    "ConexaoPadrao": "Server=your-sql-server.database.windows.net;Database=AzureDesafio;User Id=sqladmin;Password=P@ssw0rd123!;",
    "SAConnectionString": "DefaultEndpointsProtocol=https;AccountName=yourstorageaccount;AccountKey=yourkey;EndpointSuffix=core.windows.net",
    "AzureTableName": "FuncionarioLog"
  }
}
```

## Testando a API sem Azurite

Se o Azurite não estiver rodando, a aplicação ainda funcionará, mas não salvará logs. Para testar:

1. Acesse: `http://localhost:8080/swagger`
2. Teste o POST para criar um funcionário
3. Teste o GET para buscar o funcionário criado
4. Teste o PUT para atualizar
5. Teste o DELETE para deletar

## Troubleshooting

### Erro "Connection refused (127.0.0.1:10002)"
- O Azurite não está rodando
- Execute: `azurite --silent --location /tmp/azurite`

### Erro de SQL Server
- Execute o SQL Server via Docker
- Aplique as migrations: `dotnet ef database update`

### Porta em uso
- Use portas diferentes: `dotnet run --urls "http://localhost:9090"`
