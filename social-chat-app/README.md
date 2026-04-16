# Documento de Diseño de la Aplicación Social Chat

## 1. Modelo de Datos

### Tablas

#### Users
- **Id**: int, PK, Identity
- **Username**: string, Unique
- **PasswordHash**: string
- **Email**: string, Unique
- **CreatedAt**: DateTime

#### Posts
- **Id**: int, PK, Identity
- **UserId**: int, FK (Users)
- **Content**: string
- **CreatedAt**: DateTime

#### ChatHistory
- **Id**: int, PK, Identity
- **UserId**: int, FK (Users)
- **Message**: string
- **Response**: string
- **CreatedAt**: DateTime

## 2. Arquitectura

El frontend de Angular se comunica con la API de .NET a través de HTTP utilizando el módulo HttpClient. Los servicios en Angular (auth.service.ts, posts.service.ts, chat.service.ts) realizan solicitudes a los endpoints REST definidos en el backend. La respuesta de la API se maneja en los componentes correspondientes, actualizando la interfaz de usuario según sea necesario.

## 3. Endpoints REST

### /api/auth
- **POST /register**: Registra un nuevo usuario.
- **POST /login**: Inicia sesión y devuelve un token de autenticación.

### /api/posts
- **GET /**: Obtiene la lista de posts.
- **POST /**: Crea un nuevo post.

### /api/ia/chat
- **POST /**: Envía un mensaje al chatbot y recibe una respuesta.

## 4. Plan de Integración IA

En la Semana 2, se integrará un microservicio de Python que manejará la lógica del chatbot. El backend de .NET se comunicará con este microservicio a través de HTTP. Se definirá un endpoint en el backend que enviará las solicitudes del usuario al microservicio de Python y devolverá la respuesta al frontend. Esto permitirá una separación clara de responsabilidades y facilitará la escalabilidad del sistema.