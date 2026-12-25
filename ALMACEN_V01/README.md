# Sistema de Gestión de Almacén

### Sistema web para el control y seguimiento de operaciones de almacén en una empresa del sector agrícola.

![Estado](https://img.shields.io/badge/Estado-En%20desarrollo-blue)
![.NET](https://img.shields.io/badge/.NET-ASP.NET%20Core%20MVC-512BD4)
![C%23](https://img.shields.io/badge/Lenguaje-C%23-239120)
![SQL Server](https://img.shields.io/badge/Base%20de%20datos-SQL%20Server-CC2927)

---

## Descripción del proyecto

**SistemaAlmacenV01** es un proyecto de desarrollo de software creado de manera personalizada para una empresa del sector agrícola.

La aplicación fue diseñada tomando como referencia los procesos operativos, necesidades de almacenamiento y reglas de negocio de la empresa, por lo que incorpora lógica adaptada a su funcionamiento y no solamente las características de un sistema de inventario genérico.

Su propósito es centralizar la información relacionada con los movimientos de almacén, facilitar el control de existencias y proporcionar herramientas para consultar y dar seguimiento a las operaciones realizadas.

## Objetivos

- Digitalizar y centralizar la información de las operaciones de almacén.
- Adaptar el sistema a los procesos y reglas de negocio de la empresa.
- Mejorar el control de entradas, salidas y existencias.
- Facilitar la consulta del historial de movimientos.
- Mantener información organizada para apoyar la toma de decisiones.
- Contar con una estructura que permita incorporar posteriormente la autenticación y el control de acceso de usuarios.

## Funcionalidades principales

### 1. Gestión de entradas

- Registro de entradas de productos al almacén.
- Administración de los detalles de cada entrada.
- Registro de proveedores y ubicaciones.
- Validación de información.
- Actualización de existencias a partir de los movimientos registrados.

### 2. Gestión de salidas

- Registro de salidas de productos.
- Asociación de productos con sus entradas de origen.
- Validación de existencias disponibles.
- Relación de movimientos con maquinaria y centros de costo, según corresponda.
- Actualización de inventario al registrar, modificar o eliminar movimientos.

### 3. Control de inventario

- Consulta general de existencias.
- Consulta de productos por ubicación.
- Visualización de cantidades disponibles.
- Seguimiento de productos relacionados con sus entradas.
- Consulta de información para facilitar el control de los recursos almacenados.

### 4. Kardex

- Consulta cronológica de movimientos de inventario.
- Visualización de entradas y salidas.
- Seguimiento de saldos después de cada movimiento.
- Filtros por periodo y ubicación.

### 5. Gestión de catálogos

Módulo destinado a la administración de información base utilizada en las operaciones del almacén.

- Administración de registros de los catálogos del sistema.
- Organización de información de referencia para los procesos de entradas y salidas.
- Mantenimiento de datos que permiten estandarizar la captura de información.
- Centralización de información para facilitar su reutilización en los diferentes módulos.

### 6. Administración de usuarios

Módulo destinado a la gestión de los usuarios registrados en el sistema.

Entre sus funcionalidades implementadas se encuentran:

- Registro de nuevos usuarios.
- Consulta de usuarios registrados.
- Asignación y visualización de roles.
- Edición de información de usuarios.
- Activación y desactivación de cuentas.
- Cambio de contraseñas.

**Nota:** La autenticación de usuarios, el manejo de sesiones y el control de acceso mediante roles y permisos se encuentran contemplados como mejoras futuras.

## Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# | Lenguaje de programación |
| ASP.NET Core MVC | Desarrollo de la aplicación web bajo el patrón Modelo-Vista-Controlador |
| Entity Framework Core | ORM para el acceso y manipulación de datos mediante C# |
| LINQ | Construcción de consultas y filtrado de información desde el backend |
| SQL Server | Motor de base de datos relacional para el almacenamiento de información |
| JavaScript | Interactividad del lado del cliente |
| Fetch API | Comunicación asíncrona entre el frontend y el backend |
| Bootstrap | Diseño adaptable y componentes de interfaz |
| DataTables | Organización, búsqueda y paginación de tablas |
| SweetAlert2 | Alertas y mensajes interactivos |

## Implementación técnica

El proyecto utiliza una arquitectura basada en el patrón **Modelo-Vista-Controlador (MVC)**.

Entre los aspectos técnicos implementados se encuentran:

- Modelado de entidades y relaciones mediante Entity Framework Core.
- Operaciones CRUD para la administración de información.
- Consultas y manipulación de datos mediante LINQ y Entity Framework Core.
- Persistencia de información en SQL Server.
- Validaciones de información en los procesos de captura.
- Comunicación entre vistas y controladores mediante Fetch API.
- Actualización dinámica de información en la interfaz.
- Aplicación de reglas de negocio para controlar los movimientos de inventario.
- Organización de módulos para separar las diferentes responsabilidades del sistema.

## Capturas de pantalla

A continuación se muestran algunas de las interfaces principales del sistema.

### Inventario

Permite consultar las existencias disponibles, el valor del inventario y los productos con pocas piezas o agotados.

![Módulo de inventario](docs/screenshots/inventario.png)

### Kardex de movimientos

Permite consultar el historial de movimientos de cada producto, incluyendo entradas, salidas, referencias, ubicaciones, importes y existencias acumuladas. Cuenta con filtros por mes, año y ubicación.

![Kardex de movimientos](docs/screenshots/kardex.png)



### Entradas de almacén

Permite registrar y consultar las entradas de productos al almacén, con filtros por fecha y proveedor, además de opciones para editar y eliminar registros.

![Módulo de entradas](docs/screenshots/entradas.png)

### Salidas de almacén

Permite registrar y consultar las salidas de productos del almacén, identificando al receptor y la fecha del movimiento. Incluye filtros de búsqueda y opciones para editar o eliminar registros.

![Módulo de salidas](docs/screenshots/salidas.png)



### Catálogos

El sistema cuenta con diferentes catálogos que permiten administrar y organizar la información utilizada en las operaciones del almacén.

Entre ellos se encuentran:

- **Productos:** registro y administración de productos, códigos, unidades de medida y clasificación.
- **Categorías:** organización de los productos por categoría.
- **Tipos de inventario:** clasificación de los productos según su tipo.
- **Centros de costo:** administración de los centros de costo asociados a las operaciones.

También cuenta con otros catálogos de apoyo para mantener la información centralizada y facilitar su consulta.

![Catálogo de productos](docs/screenshots/catalogo-productos.png)

### Administración de usuarios

El sistema incluye un módulo para gestionar los usuarios registrados, permitiendo administrar su información y los roles asociados a sus cuentas.

![Administración de usuarios](docs/screenshots/administracion-usuarios.png)

## Instalación y configuración

### Requisitos previos

- Visual Studio 2022.
- .NET SDK compatible con el proyecto.
- SQL Server.
- SQL Server Management Studio (SSMS).

### 1. Clonar el repositorio

Clonar el repositorio desde GitHub:

```bash
git clone https://github.com/leslilopezcorrea-dev/SistemaAlmacenV01.git
```

### 2. Restaurar la base de datos de demostración

El repositorio incluye un respaldo de SQL Server ubicado en la carpeta `database/`.

##### 1. Descargar el archivo `SistemaAlmacen_Demo.bak`.
##### 2. Abrir SQL Server Management Studio y conectarse a una instancia local.
##### 3. Hacer clic derecho en **Bases de datos** y seleccionar **Restaurar base de datos**.
##### 4. Seleccionar **Dispositivo** como origen y agregar el archivo `.bak`.
##### 5. Establecer `SistemaAlmacen_Demo` como nombre de la base de datos de destino.
##### 6. Revisar las rutas de los archivos de datos y registro.
##### 7. Ejecutar la restauración.

La base de datos contiene información ficticia para realizar pruebas del sistema.

### 3. Abrir el proyecto

Abrir el archivo de solución `ALMACEN_V01.sln` desde Visual Studio 2022.

### 4. Configurar la conexión a la base de datos

Crear el archivo `appsettings.Development.json` dentro de la carpeta del proyecto `ALMACEN_V01` y configurar la conexión a la instancia local de SQL Server.

Ejemplo utilizando autenticación de Windows:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SERVIDOR;Database=SistemaAlmacen_Demo;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Sustituir `SERVIDOR` por el nombre de la instancia local de SQL Server.

### 5. Ejecutar la aplicación

Iniciar el proyecto desde Visual Studio 2022 y acceder a la dirección local proporcionada por el entorno de desarrollo.

**Nota:** La base de datos de demostración ya contiene estructura y registros de prueba, por lo que no es necesario ejecutar migraciones para restaurarla y utilizarla.

## Estado del proyecto

**En desarrollo.**

El sistema cuenta con los módulos principales de gestión de almacén implementados. Se contemplan mejoras futuras relacionadas con la autenticación, el manejo de sesiones y el control de acceso mediante roles y permisos.

## Autora

**Lesli Alexandra Lopez Correa**

Ingeniería en Sistemas Computacionales y Diseño de Software.

- **Portafolio:** [lesli-portfolio.vercel.app](https://lesli-portfolio.vercel.app)
- **GitHub:** [leslilopezcorrea-dev](https://github.com/leslilopezcorrea-dev)

---

*Proyecto desarrollado de manera independiente y personalizada para una empresa del sector agrícola.*