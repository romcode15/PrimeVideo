# PrimeVideo

Aplicación académica de catálogo audiovisual con ASP.NET Core MVC, .NET 10, Entity Framework Core y PostgreSQL. Incluye autenticación con Identity, roles, reportes LINQ y segundo factor TOTP.

## Funcionalidades

- Catálogo protegido para usuarios autenticados: título, tipo, año, clasificación y detalles.
- Filtros por título y tipo; paginación de 20 registros que conserva los filtros y la página al volver del detalle.
- Reporte A: distribución de películas y series por tipo.
- Reporte B: cinco años con más contenidos, excluyendo años nulos y ordenando por cantidad descendente.
- Registro, inicio/cierre de sesión y administración de la cuenta con páginas de Identity generadas en el proyecto.
- Roles `Administrador` y `Consulta`. El registro público asigna `Consulta`; reportes y gestión de roles requieren `Administrador`.
- MFA mediante QR o clave manual, validación TOTP y códigos de recuperación.
- Entidad `Favorito` y migración Code First en el contexto de Identity. Se incluye el modelo y la tabla; no se implementó una interfaz para gestionar favoritos.

SMTP y Google OAuth **no están implementados**. Usar Google Authenticator para TOTP no equivale a iniciar sesión con Google. La confirmación del correo no es obligatoria en esta versión.

## Requisitos

- SDK de .NET 10.
- PostgreSQL 14 o superior, con un usuario autorizado a crear tablas en `primevideodb`.
- `dotnet-ef` de la rama 10.x para aplicar migraciones.

## Ejecutar en otra máquina

### 1. Obtener el proyecto y restaurar paquetes

```powershell
git clone https://github.com/romcode15/PrimeVideo.git
cd PrimeVideo
dotnet restore
```

### 2. Crear e importar la base comercial

Si la base no existe, crearla en pgAdmin con el nombre `primevideodb`, o ejecutar:

```powershell
createdb -h localhost -p 5432 -U postgres primevideodb
psql -h localhost -p 5432 -U postgres -d primevideodb -v ON_ERROR_STOP=1 -f database/PrimeVideoDB_Examen_PostgreSQL_90min.sql
```

En pgAdmin: abrir Query Tool conectado a `primevideodb`, cargar el archivo SQL de `database/` y ejecutarlo. El script crea siete tablas comerciales y la vista `vw_content_summary`; carga 500 contenidos: 325 películas y 175 series.

**Importar únicamente en una base nueva o de laboratorio sin datos que deban conservarse.** El script elimina y vuelve a crear las tablas comerciales. Si la base ya está importada, omitir este paso.

### 3. Configurar conexiones locales sin publicar contraseñas

Ejecutar en la carpeta que contiene `p2ExamenWeb.csproj`. Sustituir los valores de ejemplo por la conexión propia:

```powershell
dotnet user-secrets set "ConnectionStrings:PrimeVideoConnection" "Host=localhost;Port=5432;Database=primevideodb;Username=postgres;Password=TU_CLAVE"
dotnet user-secrets set "ConnectionStrings:PrimeVideoIdentity" "Host=localhost;Port=5432;Database=primevideodb;Username=postgres;Password=TU_CLAVE"
```

El proyecto ya declara un `UserSecretsId`. Los secretos se guardan fuera del repositorio y se cargan en el entorno `Development`. No hay una contraseña predeterminada para la aplicación. No usar las credenciales de PostgreSQL para iniciar sesión en la web.

### 4. Aplicar la migración de Identity y Favoritos

Si falta la herramienta EF:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.9
```

Si ya existe una versión 10.x compatible, omitir la instalación. Después:

```powershell
dotnet ef database update --context ApplicationIdentityContext
```

No generar ni aplicar migraciones para `PrimeVideoContext`: representa el esquema comercial obtenido por Database First.

### 5. Preparar un administrador e iniciar

El registro normal crea cuentas `Consulta`. Para disponer de un administrador en una base nueva, configurar explícitamente un correo y una contraseña que cumpla la política de Identity:

```powershell
dotnet user-secrets set "BootstrapAdmin:Email" "admin@ejemplo.com"
dotnet user-secrets set "BootstrapAdmin:Password" "TU_CLAVE_SEGURA"
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

`TU_CLAVE_SEGURA` es un marcador: elegir una contraseña de al menos seis caracteres con mayúscula, minúscula, número y símbolo. El seed crea los roles y la cuenta indicada si faltan; no cambia la contraseña de una cuenta existente. Si la base ya tiene un administrador, puede usarse esa cuenta sin configurar otra.

Abrir **https://localhost:7019**. Si la compilación indica que el ejecutable está en uso, detener primero la ejecución anterior desde el IDE o con `Ctrl+C` en su terminal.

Después de crear el administrador se pueden retirar los secretos de bootstrap:

```powershell
dotnet user-secrets remove "BootstrapAdmin:Email"
dotnet user-secrets remove "BootstrapAdmin:Password"
```

## Permisos y rutas

| Ruta | Acceso |
| --- | --- |
| `/Identity/Account/Register`, `/Identity/Account/Login` | Público |
| `/Catalogo` y `/Catalogo/Details/{id}` | Usuario autenticado |
| `/Reportes` | Administrador |
| `/Usuarios` | Administrador |
| `/Identity/Account/Manage/TwoFactorAuthentication` | Usuario autenticado, sobre su propia cuenta |

La asignación de roles se realiza desde **Usuarios y roles**. Un administrador no puede quitarse su propio rol mediante esa pantalla. Un cambio de rol invalida las sesiones anteriores del usuario afectado; debe iniciar sesión de nuevo.

## Activar MFA

1. Iniciar sesión y abrir **Seguridad MFA**.
2. Seleccionar **Configurar MFA**.
3. Escanear el QR con Google Authenticator o Microsoft Authenticator, o introducir la clave manual.
4. Introducir el código temporal y guardar los códigos de recuperación en privado.
5. Cerrar sesión y comprobar que el siguiente acceso solicita contraseña y segundo factor.

No publicar QR, claves de autenticación, códigos de recuperación ni contraseñas en las capturas.

## Estructura

```text
Areas/Identity/Pages/       Páginas Identity y MFA con sus PageModels
Controllers/               Catálogo, reportes y administración de usuarios
Data/PrimeVideoContext.cs  Contexto comercial Database First
Data/ApplicationIdentityContext.cs  Contexto Identity y Favoritos
Data/Migrations/Identity/  Migración y snapshot Code First
Models/PrimeVideo/         Entidades comerciales
Models/Favorito.cs         Entidad adicional del usuario
Security/                  Inicialización de roles y errores en español
Views/                     Vistas MVC y layouts
database/                  SQL comercial entregado para el examen
docs/                      Informe Word editable y guía de capturas
wwwroot/                   CSS, JavaScript y bibliotecas locales
```

Las tablas de unión `content_country` y `content_genre` se representan en el contexto con relaciones muchos a muchos y colecciones, sin exigir una clase independiente por cada unión.

`Favorito.UsuarioId` tiene relación con Identity y un índice único con `ContenidoId`. `ContenidoId` guarda el identificador comercial sin incorporar la entidad `Content` al contexto de Identity.

## Nota sobre la migración incluida

La base de trabajo ya contenía Identity, Favoritos y la migración `20261218123757_IdentityYFavoritos`, registrada con EF 10.0.4. Faltaban los archivos de esa implementación en esta carpeta. Se reconstruyeron la migración y el snapshot y se contrastaron columnas, claves, índices y relaciones con el esquema existente dentro de una transacción revertida, conservando el identificador histórico.

Los archivos reconstruidos tienen metadatos de EF 10.0.9. En la base existente, `database update` informa que no hay migraciones pendientes; no recrea las tablas. En una base nueva con solo el SQL comercial, crea Identity y Favoritos.

## Validación y entrega

Se comprobó la compilación y se realizaron pruebas HTTP contra PostgreSQL de registro, permisos, reportes, paginación y TOTP, con cuentas temporales eliminadas al terminar. Las pruebas visuales y la vinculación con el teléfono las realiza el estudiante.

Las versiones de paquetes de la guía mantienen tres advertencias NuGet: NU1902 en Identity.EntityFrameworkCore 10.0.0 y NU1901 en NuGet.Packaging/NuGet.Protocol 6.12.1, dependencias del scaffolding.

- [Informe Word editable](docs/Informe_PrimeVideo.docx): seis fragmentos principales de código, explicaciones y espacios para figuras.
- [Guía de capturas](docs/GUIA_CAPTURAS.md): pasos para obtener las evidencias y preparar el PDF final.

El informe es un borrador editable: completar los datos pendientes, insertar capturas reales y ajustarlo a la plantilla institucional antes de exportar a PDF. SMTP y Google OAuth quedan fuera del desarrollo documentado.

El ZIP de entrega se genera con los archivos versionados, excluyendo `.git`, `bin`, `obj`, `.vs`, `tmp`, publicaciones y secretos. El límite solicitado es 20 MB.
