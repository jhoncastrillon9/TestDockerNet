# Instrucciones de Despliegue - TestDockerNet

## Requisitos Previos

- Ubuntu 20.04 o superior
- Acceso a internet para descargar Docker
- Usuario con permisos sudo
- **Base de datos SQL Server existente** en 192.168.1.168:1433

## Preparación de la Base de Datos

### 1. Crear la Tabla TestData

**IMPORTANTE:** La base de datos `TestNet` ya debe existir. Solo necesitas crear la tabla.

Ejecuta el script SQL `create-table-only.sql` en tu SQL Server:

```sql
-- Conectarse a SQL Server Management Studio o usar sqlcmd
-- Ejecutar el archivo: create-table-only.sql
```

**O ejecutar manualmente:**

```sql
USE TestNet;
GO

-- Crear la tabla TestData
CREATE TABLE TestData (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    Value DECIMAL(18,2) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsActive BIT NOT NULL DEFAULT 1
);

-- Crear índices
CREATE INDEX IX_TestData_IsActive ON TestData(IsActive);
CREATE INDEX IX_TestData_CreatedAt ON TestData(CreatedAt);

-- Asignar permisos al usuario TestNetUser
GRANT SELECT, INSERT, UPDATE, DELETE ON TestData TO TestNetUser;
```

## Opción 1: Despliegue Automático (Recomendado)

1. **Copiar archivos al servidor Ubuntu:**
   ```bash
   # Desde tu máquina local, copia la carpeta TestDockerNet al servidor
   scp -r TestDockerNet/ usuario@192.168.1.168:/home/usuario/
   ```

2. **Ejecutar el script de despliegue:**
   ```bash
   # Conectarse al servidor
   ssh usuario@192.168.1.168
   
   # Navegar al directorio
   cd TestDockerNet
   
   # Dar permisos de ejecución al script
   chmod +x deploy-ubuntu.sh
   
   # Ejecutar el script
   ./deploy-ubuntu.sh
   ```

## Opción 2: Despliegue Manual

### 1. Instalar Docker

```bash
# Actualizar repositorios
sudo apt-get update

# Instalar dependencias
sudo apt-get install -y apt-transport-https ca-certificates curl gnupg lsb-release

# Agregar clave GPG de Docker
curl -fsSL https://download.docker.com/linux/ubuntu/gpg | sudo gpg --dearmor -o /usr/share/keyrings/docker-archive-keyring.gpg

# Agregar repositorio de Docker
echo "deb [arch=amd64 signed-by=/usr/share/keyrings/docker-archive-keyring.gpg] https://download.docker.com/linux/ubuntu $(lsb_release -cs) stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null

# Instalar Docker
sudo apt-get update
sudo apt-get install -y docker-ce docker-ce-cli containerd.io

# Agregar usuario al grupo docker
sudo usermod -aG docker $USER

# Reiniciar sesión o ejecutar:
newgrp docker
```

### 2. Instalar Docker Compose

```bash
# Descargar Docker Compose
sudo curl -L "https://github.com/docker/compose/releases/latest/download/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose

# Dar permisos de ejecución
sudo chmod +x /usr/local/bin/docker-compose

# Verificar instalación
docker-compose --version
```

### 3. Desplegar la Aplicación

```bash
# Navegar al directorio de la aplicación
cd TestDockerNet

# Construir y ejecutar
docker-compose up -d --build

# Verificar que esté ejecutándose
docker-compose ps
```

## Verificación del Despliegue

### 1. Verificar Contenedores

```bash
# Ver contenedores ejecutándose
docker ps

# Ver logs de la aplicación
docker-compose logs -f
```

### 2. Probar la API

```bash
# Probar endpoint de salud
curl http://localhost:8080/swagger

# Crear un dato de prueba
curl -X POST "http://localhost:8080/api/testdata" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Dato de Prueba",
    "description": "Descripción del dato de prueba",
    "value": 42.50
  }'

# Obtener todos los datos
curl http://localhost:8080/api/testdata
```

## Comandos Útiles

```bash
# Detener la aplicación
docker-compose down

# Reiniciar la aplicación
docker-compose restart

# Ver logs en tiempo real
docker-compose logs -f

# Reconstruir la aplicación
docker-compose up -d --build

# Ver uso de recursos
docker stats
```

## Configuración de la Base de Datos

La aplicación está configurada para conectarse a:
- **Servidor:** 192.168.1.168,1433
- **Base de datos:** TestNet (debe existir)
- **Usuario:** TestNetUser
- **Contraseña:** M7k!pR9sV2qL
- **Trust Server Certificate:** true
- **Encrypt:** Optional

## Solución de Problemas

### Error de Conexión a la Base de Datos
- ✅ **Verificar que la base de datos TestNet existe**
- ✅ **Verificar que la tabla TestData existe**
- ✅ **Verificar que SQL Server esté ejecutándose en 192.168.1.168:1433**
- ✅ **Verificar credenciales de acceso**
- ✅ **Verificar firewall y reglas de red**

### Error de Tabla No Encontrada
```sql
-- Verificar que la tabla existe
USE TestNet;
SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'TestData';

-- Si no existe, ejecutar el script create-table-only.sql
```

### Error de Puerto en Uso
```bash
# Ver qué proceso usa el puerto 8080
sudo netstat -tlnp | grep :8080

# Cambiar puerto en docker-compose.yml si es necesario
```

### Error de Permisos Docker
```bash
# Agregar usuario al grupo docker
sudo usermod -aG docker $USER

# Reiniciar sesión
newgrp docker
```

## Estructura de la API

- **GET /api/testdata** - Obtener todos los datos
- **GET /api/testdata/{id}** - Obtener dato por ID
- **POST /api/testdata** - Crear nuevo dato
- **PUT /api/testdata/{id}** - Actualizar dato existente
- **DELETE /api/testdata/{id}** - Eliminar dato

## Monitoreo

La aplicación expone logs detallados que se pueden monitorear con:

```bash
# Logs en tiempo real
docker-compose logs -f

# Logs de un servicio específico
docker-compose logs -f testdockernet
```

## Checklist de Despliegue

- [ ] Base de datos TestNet existe
- [ ] Tabla TestData creada con estructura correcta
- [ ] Usuario TestNetUser tiene permisos en la tabla
- [ ] Docker instalado en Ubuntu
- [ ] Docker Compose instalado
- [ ] Archivos de la aplicación copiados al servidor
- [ ] Aplicación ejecutándose en Docker
- [ ] API respondiendo en puerto 8080
- [ ] Conexión a base de datos exitosa
