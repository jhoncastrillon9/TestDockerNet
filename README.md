# TestDockerNet

Aplicación .NET 8 Web API que se conecta a SQL Server y permite operaciones CRUD en una tabla de datos de prueba.

## Características

- **.NET 8** - Framework más reciente de Microsoft
- **Entity Framework Core** - ORM para acceso a datos
- **Patrón Repository** - Separación de responsabilidades
- **Patrón Service** - Lógica de negocio centralizada
- **Docker** - Containerización completa
- **SQL Server** - Base de datos robusta y escalable
- **Swagger/OpenAPI** - Documentación automática de la API

## Arquitectura

La aplicación sigue los principios SOLID y utiliza una arquitectura en capas:

```
TestDockerNet/
├── Controllers/          # Controladores de la API
├── Services/             # Lógica de negocio
├── Repositories/         # Acceso a datos
├── Models/               # Entidades de dominio
├── DTOs/                 # Objetos de transferencia de datos
├── Data/                 # Contexto de Entity Framework
└── Docker/               # Archivos de containerización
```

## Endpoints de la API

### TestData Controller

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/testdata` | Obtener todos los datos de prueba |
| GET | `/api/testdata/{id}` | Obtener dato por ID |
| POST | `/api/testdata` | Crear nuevo dato |
| PUT | `/api/testdata/{id}` | Actualizar dato existente |
| DELETE | `/api/testdata/{id}` | Eliminar dato (soft delete) |

## Modelo de Datos

### TestData
- **Id**: Identificador único (int, auto-increment)
- **Name**: Nombre del dato (string, max 100 chars, requerido)
- **Description**: Descripción opcional (string, max 500 chars)
- **Value**: Valor numérico (decimal, requerido)
- **CreatedAt**: Fecha de creación (DateTime, UTC)
- **IsActive**: Estado activo (bool, default true)

## Configuración de Base de Datos

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=192.168.1.168,1433;Database=TestNet;User Id=TestNetUser;Password=M7k!pR9sV2qL;TrustServerCertificate=true;Encrypt=Optional;MultipleActiveResultSets=true"
  }
}
```

## Despliegue

### Requisitos
- Ubuntu 20.04+
- Docker
- Docker Compose
- **Base de datos SQL Server TestNet existente**

### Despliegue Rápido
```bash
# Copiar archivos al servidor
scp -r TestDockerNet/ usuario@servidor:/home/usuario/

# Ejecutar script de despliegue
chmod +x deploy-ubuntu.sh
./deploy-ubuntu.sh
```

### Despliegue Manual
```bash
# Construir y ejecutar
docker-compose up -d --build

# Verificar estado
docker-compose ps
```

## Desarrollo Local

### Prerrequisitos
- .NET 8 SDK
- SQL Server (local o remoto)
- Visual Studio 2022 o VS Code

### Ejecutar
```bash
# Restaurar dependencias
dotnet restore

# Ejecutar aplicación
dotnet run

# Construir
dotnet build

# Ejecutar tests
dotnet test
```

## Docker

### Construir Imagen
```bash
docker build -t testdockernet .
```

### Ejecutar Contenedor
```bash
docker run -p 8080:80 testdockernet
```

### Docker Compose
```bash
# Ejecutar
docker-compose up -d

# Ver logs
docker-compose logs -f

# Detener
docker-compose down
```

## Estructura del Proyecto

```
TestDockerNet/
├── Controllers/
│   └── TestDataController.cs      # Controlador principal de la API
├── Services/
│   ├── ITestDataService.cs        # Interfaz del servicio
│   └── TestDataService.cs         # Implementación del servicio
├── Repositories/
│   ├── ITestDataRepository.cs     # Interfaz del repositorio
│   └── TestDataRepository.cs      # Implementación del repositorio
├── Models/
│   └── TestData.cs                # Modelo de entidad
├── DTOs/
│   └── TestDataDto.cs             # DTOs para entrada/salida
├── Data/
│   └── ApplicationDbContext.cs    # Contexto de Entity Framework
├── Dockerfile                     # Configuración de Docker
├── docker-compose.yml             # Orquestación de servicios
├── deploy-ubuntu.sh               # Script de despliegue para Ubuntu
├── create-table-only.sql          # Script para crear la tabla TestData
├── DEPLOYMENT.md                  # Instrucciones detalladas de despliegue
└── README.md                      # Este archivo
```

## Patrones de Diseño Implementados

1. **Repository Pattern**: Abstracción del acceso a datos
2. **Service Pattern**: Lógica de negocio centralizada
3. **DTO Pattern**: Separación de modelos de dominio y transferencia
4. **Dependency Injection**: Inyección de dependencias
5. **Async/Await**: Operaciones asíncronas para mejor rendimiento

## Seguridad

- Validación de entrada con Data Annotations
- Manejo de errores centralizado
- Logging de operaciones
- Soft delete para preservar integridad de datos

## Monitoreo y Logging

- Logs estructurados con ILogger
- Métricas de rendimiento
- Manejo de excepciones detallado
- Health checks integrados

## Escalabilidad

- Arquitectura stateless
- Conexiones de base de datos optimizadas
- Caching integrado
- Soporte para múltiples instancias

## Contribución

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## Licencia

Este proyecto está bajo la Licencia MIT. Ver el archivo `LICENSE` para más detalles.

## Soporte

Para soporte técnico o preguntas:
- Crear un issue en el repositorio
- Contactar al equipo de desarrollo
- Revisar la documentación de despliegue

## Changelog

### v1.0.0
- Implementación inicial de la API
- Soporte completo para operaciones CRUD
- Containerización con Docker
- Scripts de despliegue para Ubuntu
- Documentación completa
- Conexión a base de datos TestNet existente
