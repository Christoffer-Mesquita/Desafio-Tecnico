# 📋 TaskManager - Sistema de Gerenciamento de Tarefas

Sistema completo de gerenciamento de projetos e tarefas, desenvolvido com .NET Core (backend) e Vue.js (frontend), incluindo autenticação JWT, notificações em tempo real via SignalR, testes unitários, logs estruturados e cache.

## 🚀 Tecnologias Utilizadas

### Backend
- **.NET 8.0** - Framework principal
- **Entity Framework Core** - ORM para SQL Server
- **AutoMapper** - Mapeamento de objetos
- **FluentValidation** - Validação de dados
- **Serilog** - Logging estruturado
- **JWT Bearer** - Autenticação e autorização
- **SignalR** - Notificações em tempo real
- **Swagger** - Documentação da API

### Frontend
- **Vue.js 3** - Framework JavaScript
- **Vite** - Build tool
- **Pinia** - Gerenciamento de estado
- **Vue Router** - Roteamento
- **Tailwind CSS** - Estilização
- **Chart.js** - Gráficos e visualizações
- **Heroicons** - Ícones SVG profissionais
- **Axios** - Cliente HTTP

### DevOps
- **Docker** - Containerização
- **Docker Compose** - Orquestração de containers
- **Nginx** - Servidor web e proxy reverso
- **SQL Server** - Banco de dados

## 📁 Estrutura do Projeto

```
Backend/
├── Backend/
│   ├── Controllers/          # Controllers da API
│   ├── Core/
│   │   ├── Entities/         # Entidades de domínio
│   │   └── Interfaces/       # Interfaces
│   ├── Infrastructure/
│   │   ├── Data/             # DbContext
│   │   └── Repositories/     # Implementação dos repositórios
│   ├── Application/
│   │   ├── DTOs/             # Data Transfer Objects
│   │   ├── Interfaces/       # Interfaces de serviços
│   │   ├── Services/         # Serviços de aplicação
│   │   └── Mappings/         # Perfis do AutoMapper
│   ├── Hubs/                 # SignalR Hubs
│   ├── Migrations/           # Migrações do EF Core
│   └── Program.cs            # Configuração da aplicação
├── Backend.Tests/            # Testes unitários
└── Dockerfile

frontend/
├── src/
│   ├── components/           # Componentes Vue
│   ├── views/                # Páginas/Vistas
│   ├── stores/               # Pinia stores
│   ├── services/             # Serviços API
│   ├── router/               # Configuração de rotas
│   ├── composables/          # Composables Vue
│   └── types/                # Tipos TypeScript
├── nginx.conf                # Configuração do Nginx
└── Dockerfile

docker-compose.yml             # Orquestração Docker
```

## 🛠️ Pré-requisitos

- **Docker Desktop** (Windows/Mac) ou **Docker Engine** (Linux)
- **Docker Compose** (geralmente incluído no Docker Desktop)

## 🐳 Executando com Docker Compose

### 1. Clonar o Repositório

```bash
cd Backend
```

### 2. Build e Execução

```bash
# Build de todas as imagens
docker-compose build

# Build sem cache (recomendado após mudanças)
docker-compose build --no-cache

# Iniciar todos os containers
docker-compose up -d

# Ver logs em tempo real
docker-compose logs -f

# Parar todos os containers
docker-compose down

# Parar e remover volumes (apaga dados do banco)
docker-compose down -v
```

### 3. Acessar a Aplicação

- **Frontend**: http://localhost:3000
- **Backend API**: http://localhost:5000
- **Swagger**: http://localhost:5000/swagger
- **SQL Server**: localhost:1433

### 4. Verificar Status dos Containers

```bash
docker-compose ps
```

## 📦 Build Manual de Containers

### Backend

```bash
cd Backend
docker build -t taskmanager-backend .
docker run -p 5000:8080 taskmanager-backend
```

### Frontend

```bash
cd frontend
docker build -t taskmanager-frontend .
docker run -p 3000:3000 taskmanager-frontend
```

## 🔧 Configuração

### Variáveis de Ambiente

O backend utiliza as seguintes configurações (em `Backend/appsettings.json`):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sqlserver,1433;Database=ProvaTeoricaDb;User Id=sa;Password=ProvaTeorica@123;TrustServerCertificate=true;",
    "RedisConnection": ""  // Opcional para cache distribuído
  },
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong123456789",
    "Issuer": "Backend",
    "Audience": "Backend",
    "ExpirationMinutes": "60"
  }
}
```

### Banco de Dados

O SQL Server é iniciado automaticamente via Docker Compose. As migrações são aplicadas automaticamente na inicialização do backend.

## 📚 API Endpoints

### Autenticação
- `POST /api/auth/register` - Registrar novo usuário
- `POST /api/auth/login` - Login e obter token JWT

### Projetos
- `GET /api/projetos` - Listar todos os projetos
- `GET /api/projetos/{id}` - Obter projeto por ID
- `POST /api/projetos` - Criar novo projeto
- `PUT /api/projetos/{id}` - Atualizar projeto
- `DELETE /api/projetos/{id}` - Excluir projeto

### Tarefas
- `GET /api/tarefas` - Listar tarefas (com filtros opcionais)
- `GET /api/tarefas/{id}` - Obter tarefa por ID
- `POST /api/tarefas` - Criar nova tarefa
- `PUT /api/tarefas/{id}` - Atualizar tarefa
- `PATCH /api/tarefas/{id}/status` - Atualizar apenas o status
- `DELETE /api/tarefas/{id}` - Excluir tarefa

### Dashboard
- `GET /api/dashboard/metricas` - Obter métricas gerais

**Documentação Completa**: Acesse `/swagger` quando o backend estiver rodando.

## ✅ Funcionalidades Implementadas

### Regras de Negócio
- ✅ Tarefa não pode ser excluída se estiver "Em Andamento"
- ✅ Projeto não pode ser excluído se possuir tarefas vinculadas
- ✅ Notificações automáticas ao atribuir/reatribuir tarefas
- ✅ Tarefas com prazo vencido são sinalizadas automaticamente
- ✅ Status segue fluxo: Pendente → Em Andamento → Concluída
- ✅ Data de conclusão definida automaticamente ao concluir tarefa

### Interface do Usuário
- ✅ Dashboard com métricas e gráficos
- ✅ Lista de projetos com cards visuais
- ✅ Lista de tarefas com filtros e ordenação
- ✅ Formulários de criação/edição com validação
- ✅ Modal de confirmação personalizado (substitui confirm/alert)
- ✅ Notificações toast para todas as ações
- ✅ Design responsivo e moderno
- ✅ Indicadores visuais de tarefas atrasadas

### Diferenciais Técnicos
- ✅ **Testes Unitários** (mínimo 50% cobertura nas regras de negócio)
- ✅ **Autenticação JWT** (registro, login, tokens)
- ✅ **SignalR** (notificações em tempo real)
- ✅ **Logs Estruturados** (Serilog com enriquecimento)
- ✅ **Cache** (Memory Cache / Redis opcional)

## 🧪 Executando Testes

```bash
cd Backend.Tests
dotnet test

# Com cobertura de código
dotnet test --collect:"XPlat Code Coverage"
```

## 🔐 Autenticação

### Criar Usuário

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "Usuario Teste",
    "email": "teste@example.com",
    "password": "senha123"
  }'
```

### Login

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "teste@example.com",
    "password": "senha123"
  }'
```

### Usar Token

Adicione o header em todas as requisições protegidas:
```
Authorization: Bearer {token}
```

## 📡 SignalR (Notificações em Tempo Real)

### Conectar ao Hub

```javascript
import * as signalR from '@microsoft/signalr';

const connection = new signalR.HubConnectionBuilder()
  .withUrl('http://localhost:5000/notificationHub')
  .build();

connection.on('ReceiveNotification', (notification) => {
  console.log('Notificação:', notification);
});

await connection.start();
```

### Endpoint WebSocket
- `/notificationHub` - Hub SignalR para notificações em tempo real

## 🐛 Troubleshooting

### Porta já em uso

```bash
# Verificar processos usando as portas
# Windows
netstat -ano | findstr :3000
netstat -ano | findstr :5000

# Linux/Mac
lsof -i :3000
lsof -i :5000
```

### Erro de conexão com banco

1. Verifique se o container SQL Server está rodando:
   ```bash
   docker-compose ps sqlserver
   ```

2. Verifique os logs:
   ```bash
   docker-compose logs sqlserver
   docker-compose logs backend
   ```

### Frontend não carrega

1. Limpe o cache do navegador (Ctrl+Shift+R)
2. Verifique se o container está rodando:
   ```bash
   docker-compose ps frontend
   ```
3. Verifique os logs:
   ```bash
   docker-compose logs frontend
   ```

### Rebuild completo

```bash
# Parar tudo
docker-compose down -v

# Limpar cache do Docker
docker builder prune -a

# Rebuild
docker-compose build --no-cache

# Iniciar
docker-compose up -d
```

## 📝 Desenvolvimento Local (sem Docker)

### Backend

```bash
cd Backend
dotnet restore
dotnet run
```

### Frontend

```bash
cd frontend
npm install
npm run dev
```

## 🗄️ Migrações do Banco de Dados

As migrações são aplicadas automaticamente na inicialização. Para criar nova migração:

```bash
cd Backend
dotnet ef migrations add NomeDaMigracao
dotnet ef database update
```

## 📊 Estrutura de Dados

### Projeto
- Id, Nome, Descrição, DataInicio, DataFim, Status, Responsavel

### Tarefa
- Id, Titulo, Descricao, Status, Prioridade, ProjetoId, Responsavel, DataPrazo, DataConclusao

### Usuario
- Id, Nome, Email, PasswordHash, Role, RefreshToken

## 🤝 Contribuindo

1. Faça um fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto foi desenvolvido como desafio técnico.

## 📖 Diferenciais Implementados

Para mais detalhes sobre os diferenciais técnicos (Testes, JWT, SignalR, Logs, Cache), consulte o arquivo [README_DIFERENCIAIS.md](./README_DIFERENCIAIS.md).

## 🎯 Próximos Passos

- [ ] Adicionar refresh token
- [ ] Implementar rate limiting
- [ ] Adicionar Redis ao docker-compose (cache distribuído)
- [ ] Implementar testes de integração
- [ ] Adicionar CI/CD pipeline

## 👨‍💻 Autor

Desenvolvido como parte de um desafio técnico completo.

---

**Versão**: 1.0.0  
**Última atualização**: Novembro 2025
"# Desafio-Tecnico" 
