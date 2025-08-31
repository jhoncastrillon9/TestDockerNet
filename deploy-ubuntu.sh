#!/bin/bash

# Script de despliegue para Ubuntu
# TestDockerNet - Aplicación .NET 8 con SQL Server

echo "=== Despliegue de TestDockerNet en Ubuntu ==="

# Verificar si Docker está instalado
if ! command -v docker &> /dev/null; then
    echo "Docker no está instalado. Instalando Docker..."
    sudo apt-get update
    sudo apt-get install -y apt-transport-https ca-certificates curl gnupg lsb-release
    
    # Agregar la clave GPG oficial de Docker
    curl -fsSL https://download.docker.com/linux/ubuntu/gpg | sudo gpg --dearmor -o /usr/share/keyrings/docker-archive-keyring.gpg
    
    # Agregar el repositorio de Docker
    echo "deb [arch=amd64 signed-by=/usr/share/keyrings/docker-archive-keyring.gpg] https://download.docker.com/linux/ubuntu $(lsb_release -cs) stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null
    
    # Instalar Docker
    sudo apt-get update
    sudo apt-get install -y docker-ce docker-ce-cli containerd.io
    
    # Agregar el usuario actual al grupo docker
    sudo usermod -aG docker $USER
    echo "Docker instalado. Por favor, cierre sesión y vuelva a iniciar sesión para que los cambios surtan efecto."
    exit 1
fi

# Verificar si Docker Compose está instalado
if ! command -v docker-compose &> /dev/null; then
    echo "Docker Compose no está instalado. Instalando Docker Compose..."
    sudo curl -L "https://github.com/docker/compose/releases/latest/download/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose
    sudo chmod +x /usr/local/bin/docker-compose
fi

echo "Docker y Docker Compose están instalados."

# Crear directorio de la aplicación si no existe
APP_DIR="/opt/testdockernet"
if [ ! -d "$APP_DIR" ]; then
    echo "Creando directorio de la aplicación: $APP_DIR"
    sudo mkdir -p $APP_DIR
fi

# Copiar archivos de la aplicación
echo "Copiando archivos de la aplicación..."
sudo cp -r . $APP_DIR/
sudo chown -R $USER:$USER $APP_DIR

# Navegar al directorio de la aplicación
cd $APP_DIR

# Construir y ejecutar la aplicación
echo "Construyendo y ejecutando la aplicación..."
docker-compose down
docker-compose build --no-cache
docker-compose up -d

echo "=== Aplicación desplegada exitosamente ==="
echo "La aplicación está disponible en: http://localhost:8080"
echo "Para ver los logs: docker-compose logs -f"
echo "Para detener: docker-compose down"
echo "Para reiniciar: docker-compose restart"
