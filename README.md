# Proyecto Crypto Prog III

Este repositorio contiene la aplicación de Backend en .NET y el Frontend en Vue/Vite.

## Estructura

- `CryptoBackend/` - Backend en .NET
- `CryptoFrontend/` - Frontend en Vue con Vite

## Requisitos previos

- .NET 10 SDK
- Node.js 20+ / npm
- Git

## Instalación y ejecución

### Backend

1. Abrir terminal en `CryptoBackend`
2. Restaurar paquetes:
   ```bash
   dotnet restore
   ```
3. Ejecutar la aplicación:
   ```bash
   dotnet run
   ```

El backend quedará disponible en `https://localhost:5001` o `http://localhost:5000` según la configuración local.

### Frontend

1. Abrir terminal en `CryptoFrontend`
2. Instalar dependencias:
   ```bash
   npm install
   ```
3. Ejecutar la aplicación:
   ```bash
   npm run dev
   ```

El frontend se sirve por defecto en `http://localhost:5173`.

## Notas importantes

- `node_modules/` no está en el repositorio. Se instala con `npm install`.
- Si el backend utiliza base de datos local, asegúrate de tener acceso al archivo `CryptoBackend/crypto_portfolio.db`.

## Comandos útiles

```bash
cd CryptoBackend
dotnet restore
dotnet run

cd ../CryptoFrontend
npm install
npm run dev
```
