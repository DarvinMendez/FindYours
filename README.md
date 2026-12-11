# FindYours

**Proyecto final de Programación III — ITLA**

Aplicación web académica para centralizar publicaciones comunitarias sobre personas desaparecidas en la República Dominicana.

FindYours es un proyecto comunitario académico. No constituye un sistema oficial de denuncias ni sustituye a las autoridades.

## Tecnologías

- C# y ASP.NET Core MVC (.NET 10).
- ASP.NET Core Identity.
- Entity Framework Core 10.
- SQL Server Express.
- HTML5 y CSS3.
- Selenium WebDriver.
- xUnit.

## Funcionalidades implementadas

- Registro, inicio y cierre de sesión.
- Publicación de casos por usuarios autenticados.
- Envío de publicaciones a revisión antes de su aparición pública.
- Directorio público de casos aprobados en estado «En búsqueda».
- Búsqueda por nombre y provincia.
- Consulta de detalles de los casos.
- Consulta, edición y eliminación de publicaciones propias.
- Las publicaciones editadas vuelven al estado pendiente de revisión.

## Seguridad y privacidad

- Cada usuario puede editar o eliminar únicamente sus propias publicaciones.
- Las acciones protegidas requieren autenticación.
- Las publicaciones nuevas y editadas quedan pendientes de aprobación.
- Se advierte sobre la protección de datos personales y ubicaciones sensibles.
- No se deben utilizar datos reales sensibles en las demostraciones.
- FindYours no es un canal oficial de denuncias ni sustituye a las autoridades.

## Funcionalidades pendientes

Esta versión no incluye un módulo administrativo para aprobar o rechazar publicaciones ni una gestión completa de los estados de los casos.

## Estructura de la solución

- FindYours.Web: aplicación web ASP.NET Core MVC.
- FindYours.Tests: pruebas automatizadas con Selenium y xUnit.
- FindYours.sln: solución de Visual Studio.
- global.json: configuración de la versión del SDK de .NET.

## Requisitos

- Windows.
- .NET SDK 10.
- SQL Server Express.
- Microsoft Edge para las pruebas Selenium.

## Configuración y ejecución

Restaurar dependencias:

    dotnet restore .\FindYours.sln

Verificar la cadena de conexión en FindYours.Web/appsettings.json.

Aplicar las migraciones existentes:

    dotnet ef database update -p .\FindYours.Web -s .\FindYours.Web

Ejecutar la aplicación:

    dotnet run --no-launch-profile --project .\FindYours.Web

Dirección local: http://localhost:5000.

## Pruebas automatizadas

Pruebas incluidas:

- Directorio_DebeMostrarBuscadorYFiltro.
- InicioSesion_DebeMostrarFormulario.
- Registro_DebeMostrarFormulario.
- CrearPublicacion_SinAutenticacion_DebeRedirigirAlLogin.
- FormularioCrearPublicacion_DebeMostrarCampos.
- PublicacionPropia_DebePermitirCrearEditarYEliminar.

Para ejecutarlas, mantener la aplicación activa en una terminal y ejecutar en otra:

    dotnet test .\FindYours.sln

Se requiere Microsoft Edge y la aplicación activa durante la ejecución.

## Estado de verificación

Última ejecución satisfactoria:

- Pruebas ejecutadas: 6.
- Pruebas aprobadas: 6.
- Pruebas fallidas: 0.
- Pruebas omitidas: 0.
- Compilación: correcta.
- Base de datos: actualizada, sin migraciones pendientes.

Estos resultados corresponden a las pruebas automatizadas incluidas en esta versión.

