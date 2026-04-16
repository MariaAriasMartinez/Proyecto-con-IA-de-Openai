# 1. Usar una imagen oficial de Python ligera
FROM python:3.11-slim

# 2. Crear una carpeta dentro del contenedor
WORKDIR /app

# 3. Copiar las librerías necesarias e instalarlas
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

# 4. Copiar nuestro código de IA
COPY main.py .

# 5. Exponer el puerto para que ASP.NET pueda hablar con él
EXPOSE 8000

# 6. Encender el servidor (abierto hacia afuera con 0.0.0.0)
CMD ["uvicorn", "main:app", "--host", "0.0.0.0", "--port", "8000"]