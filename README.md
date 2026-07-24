\## Configuración de Proyecto ´Gestion de Tareas´ por Ulises González



Sigue estos pasos para levantar el proyecto en tu entorno local:



\### 1. Configurar la Base de Datos (SQL Server)

Antes de ejecutar cualquier comando de migración, debes apuntar el proyecto a tu instancia local de SQL Server.



1\. Abre el archivo `appsettings.json` en el proyecto de la API (PruebaVentusUlisesGlz).

2\. Modifica la cadena de conexión `DefaultConnection` con los datos de tu servidor local (usuario, contraseña o autenticación de Windows):



Copia y Pega una vez que hayas arreglado tu cadena de conexión.

´´´´json

"ConnectionStrings": {

&#x20; "DefaultConnection": "Server=TU\_SERVIDOR\_LOCAL;Database=TaskManagementDb;Trusted\_Connection=True;TrustServerCertificate=True;"

},

### 2. Compilar la Solución (.NET)

Antes de aplicar las migraciones, asegúrate de que el código compila correctamente:



1\. Abre tu terminal a nivel de program.cs quedando de la siguiente manera preferentemente
	\\repos\\PruebaVentusUlisesGlz\\PruebaVentusUlisesGlz



2\. Restaura los paquetes y compila la solución ejecutando:

&#x20;  ´´´´bash

&#x20;  dotnet restore

&#x20;  dotnet build

### 3. Aplicar Migraciones y Base de Datos

Una vez compilado el proyecto y configurada tu cadena de conexión, aplica las migraciones de Entity Framework Core para crear la base de datos, los catálogos y el trigger de auditoría de forma automática:


Ubicarse en la siguiente ruta y ejecutar:

´´´´bash
	\\repos\\PruebaVentusUlisesGlz\\PruebaVentusUlisesGlz


dotnet ef database update



\### 4. Ejecutar la Aplicación



Backend (API .NET):

Navega a la carpeta de la API e inicia el servidor o click en Iniciar (Ctrl + F5) desde Visual Studio 2026

&#x09;\\repos\\PruebaVentusUlisesGlz\\PruebaVentusUlisesGlz


´´´´bash
dotnet run

















