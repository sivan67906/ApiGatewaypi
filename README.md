# API Gateway - Ocelot

This is the API Gateway project using Ocelot for the AuthService application.

## Features

- API Gateway using Ocelot
- JWT Authentication
- CORS Configuration
- Request Logging with Serilog
- Route Configuration for AuthService

## Configuration

### JWT Settings
Update `appsettings.json` to match your AuthService JWT configuration:
- SecretKey
- Issuer
- Audience

### Ocelot Routes
The `ocelot.json` file contains all route configurations for the AuthService endpoints.

## Running the Gateway

```bash
cd src/ApiGateway
dotnet run
```

The gateway will be available at:
- HTTPS: https://localhost:5001
- HTTP: http://localhost:5000

## AuthService Backend

Make sure the AuthService is running on:
- HTTPS: https://localhost:13706

## Available Routes

### Public Routes
- POST /auth/register
- POST /auth/verify-email
- POST /auth/login
- POST /auth/refresh-token
- POST /auth/forgot-password
- POST /auth/reset-password
- POST /auth/external-login

### Protected Routes (Require JWT Token)
- POST /auth/logout
- POST /auth/revoke-token
- POST /auth/change-password
- GET /user/profile
- PUT /user/profile
- GET /user/addresses
- POST /user/addresses
- PUT /user/addresses/{addressId}
- DELETE /user/addresses/{addressId}
- POST /twofactor/enable
- POST /twofactor/verify
- GET /twofactor/qrcode

### Health Check
- GET /health

## CORS Configuration

The gateway is configured to allow requests from:
- https://localhost:5002 (Blazor WASM HTTPS)
- http://localhost:5003 (Blazor WASM HTTP)

Update the CORS configuration in `Program.cs` if your frontend runs on different ports.
