# Cat Facts & GIFs - Prueba Técnica

Aplicación web que consume APIs públicas (Cat Facts y Giphy) mostrando hechos sobre gatos con GIFs relacionados. Implementada con .NET 8 y React, siguiendo principios SOLID y patrones de diseño.

## Funcionalidades Implementadas

- **Pestaña 1**: Hecho aleatorio sobre gatos + GIF relacionado (centrado verticalmente)
- **Pestaña 2**: Historial de búsquedas con tabla de resultados
- **Backend**: API REST con persistencia en SQL Server
- **Frontend**: Interfaz responsiva con Chakra UI

## Requisitos Técnicos

- .NET 8 SDK
- Node.js 18+
- SQL Server

## Configuración

### Backend
- Modificar cadena de conexión en y api key `appsettings.json`
- CORS configurado para `localhost:3000`

### Frontend
- Conecta automáticamente a `localhost:5001`
- Configuración en `src/constants/index.ts`


## Instrucciones de Ejecución

### 1. Base de Datos
```sql
-- Ejecutar en SQL Server
CatFactsAPI/init-db.sql
```

### 2. Backend
```bash
cd CatFactsAPI
dotnet run
# Puerto: 5001
```

### 3. Frontend
```bash
cd CatFactsWeb
npm install
npm start
# Puerto: 3000
```

## Endpoints API

- `GET /api/catfacts/fact` - Hecho aleatorio
- `GET /api/catfacts/gif?query=...` - Búsqueda GIF
- `GET /api/catfacts/history` - Historial


## Solución de Problemas

| Problema | Solución |
|----------|----------|
| Error BD | Verificar SQL Server ejecutándose |
| CORS | Backend ya configurado |
| HTTPS | Cambiar a HTTP si es necesario |

## Arquitectura

- **Backend**: .NET 8 + Entity Framework + SQL Server
- **Frontend**: React + TypeScript + Chakra UI
- **Principios**: SOLID + Repository Pattern + DI
- **Notación**: Húngara para variables internas

## Documentación API

Swagger: `https://localhost:5001/swagger`


