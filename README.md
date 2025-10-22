# ccl-techtest-dotnet-api-sal
PRUEBAS TECNICAS - CARGO: DESARROLLADOR SENIOR CCL CORPORACION NACIONAL DE LOGISTICA BOGOTA

-- ==============================================
-- BASE DE DATOS: DB_CCL_techtest_SAL
-- Desarrollado por: Sebastián Acero León (Walas)
-- ==============================================

-- Crear base de datos
CREATE DATABASE "DB_CCL_techtest_SAL"
    WITH
    OWNER = postgres
    ENCODING = 'UTF8'
    LOCALE_PROVIDER = 'libc'
    CONNECTION LIMIT = -1
    IS_TEMPLATE = False;

-- Conectarse a la base de datos
\c DB_CCL_techtest_SAL

-- ==============================================
-- Crear tabla Productos
-- ==============================================
CREATE TABLE public."Productos"
(
    "Id" serial NOT NULL,
    "Name" character varying(100) NOT NULL,
    "Quantity" integer NOT NULL,
    PRIMARY KEY ("Id")
);

ALTER TABLE IF EXISTS public."Productos"
    OWNER TO postgres;

-- ==============================================
-- Insertar datos iniciales
-- ==============================================
INSERT INTO public."Productos" ("Name", "Quantity") VALUES
('Laptop CCL TechBook 14"', 25),
('Monitor CCL Vision 24"', 40),
('Teclado mecánico CCL K500', 60),
('Mouse inalámbrico CCL AirClick', 75),
('Servidor CCL DataPro 1U', 5),
('Router CCL NetMaster 3000', 15),
('Switch CCL Connect 24p', 20),
('Cámara de seguridad CCL GuardCam', 30),
('Fuente de poder CCL PowerMax 650W', 45),
('SSD CCL SpeedDrive 512GB', 50),
('Cable HDMI CCL UltraLink 2m', 80),
('Audífonos CCL SoundPro', 55),
('Micrófono CCL StreamMic', 25),
('Tablet CCL Tab10X', 18),
('Docking Station CCL HubPro', 22),
('UPS CCL SafePower 1000VA', 10),
('Disco Duro CCL DataStore 2TB', 35),
('Ventilador CCL CoolAir RGB', 60),
('Silla ergonómica CCL ErgoSeat', 12),
('Mousepad CCL GlideXL', 100);

-- ==============================================
-- Verificar datos
-- ==============================================
SELECT * FROM public."Productos";




-- ==============================================
CCL TechTest App
-- ==============================================

Prueba técnica para Desarrollador Senior en CCL Corporación Nacional de Logística - Bogotá.
Proyecto Fullstack con .NET 8 en el backend y Angular 20 con Material en el frontend.

-- ==============================================
📌 Requisitos
-- ==============================================

Backend

.NET 8 SDK
Visual Studio 2022/2023 (opcional, para depuración)
SQL Server (LocalDB o cualquier instancia accesible)

Frontend

Node.js >= 20
Angular CLI >= 20
Navegador moderno (Chrome, Edge, Firefox)

-- ==============================================
🗄️ Base de datos
-- ==============================================

Abrir tu cliente SQL favorito (SSMS, Azure Data Studio, etc.).
Ejecutar el script proporcionado para crear la base de datos y tabla Producto.
Verificar que los datos iniciales estén insertados correctamente.
El script ya incluye productos de ejemplo para probar la aplicación.

-- ==============================================
🔧 Backend (.NET 8 API)
-- ==============================================

Clonar el repositorio:
-- ==============================================
git clone https://github.com/Walas11/ccl-techtest-dotnet-api-sal.git
cd ccl-techtest-dotnet-api-sal
-- ==============================================


Abrir la solución en Visual Studio.
Configurar la cadena de conexión en appsettings.json:
"ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CCLTechTest;Trusted_Connection=True;"
}


Restaurar paquetes NuGet y compilar la solución.
Ejecutar el proyecto (F5 o dotnet run).
Por defecto, correrá en: https://localhost:44388.

Endpoints principales:
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | /auth/login | Autenticación de usuario (credenciales fijas) |
| PATCH | /Inventory/{id}/quantity | Actualizar cantidad de producto |
| GET | /Inventory | Consultar inventario actual |


-- ==============================================
🖥️ Frontend (Angular 20)
-- ==============================================

Clonar el repositorio:

-- ==============================================
git clone https://github.com/Walas11/ccl-techtest-angular-app-sal.git
cd ccl-techtest-angular-app-sal
-- ==============================================


Instalar dependencias:
npm install


Configurar baseUrl en src/app/Infraestructure/api.ts:
private readonly baseUrl = 'https://localhost:44388';


Levantar la app:
ng serve


Abrir navegador en:
http://localhost:4200

-- ==============================================
🔑 Credenciales de prueba
-- ==============================================
Usuario: sacero
Contraseña: !QAZxsw2

-- ==============================================
🚀 Flujo de prueba
-- ==============================================

Acceder al login con las credenciales de prueba.
Una vez logueado, se accederá al Dashboard.
Probar sumar o restar stock con los botones + y -.
Usar el buscador para filtrar productos por nombre.

Los productos se muestran ordenados automáticamente por ID ascendente.

-- ==============================================
📂 Repositorios
-- ==============================================

Backend (.NET 8): ccl-techtest-dotnet-api-sal
Frontend (Angular 20): ccl-techtest-angular-app-sal

-- ==============================================
⚡ Tips
-- ==============================================

Verifica que el backend esté corriendo antes de levantar el frontend.
Los tokens de autenticación se guardan en localStorage para mantener sesión.
Se recomienda abrir la app en Chrome o Edge para evitar problemas de CORS.




