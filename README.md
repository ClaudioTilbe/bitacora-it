# 📅 Bitácora IT

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=for-the-badge&logo=windows&logoColor=white)

[![GitHub Release](https://img.shields.io/github/v/release/ClaudioTilbe/bitacora-it?style=for-the-badge&label=Release&color=2EA44F)](https://github.com/ClaudioTilbe/bitacora-it/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/ClaudioTilbe/bitacora-it/total?style=for-the-badge&label=Descargas&color=0078D4)](https://github.com/ClaudioTilbe/bitacora-it/releases)

**Bitácora IT** es una aplicación de escritorio desarrollada en C# con WPF y .NET 10, destinada al registro y consulta de actividades diarias en entornos de soporte técnico e infraestructura informática.

Este proyecto nació durante una tarde de domingo, como parte de mi afición por el desarrollo de software y con la intención de modernizar una herramienta que utilizábamos para registrar las novedades del sector IT.

Uno de los principales objetivos fue conservar el historial de anotaciones de la aplicación anterior, lo que implicaba desarrollar un mecanismo de importación y conversión de aproximadamente **4.321 archivos en formato RTF**, facilitando su organización y posterior consulta.

<br>

<p align="center">
  <a href="https://github.com/ClaudioTilbe/bitacora-it/releases/latest">
    <img src="https://img.shields.io/badge/Descargar%20última%20versión-2EA44F?style=for-the-badge&logo=github&logoColor=white" alt="Descargar última versión">
  </a>
</p>

<br>

# :link: Índice

- [1. Objetivo](#1-objetivo)
- [2. Funcionalidades](#2-funcionalidades)
- [3. Interfaz gráfica](#3-interfaz-gráfica)
- [4. Tecnologías utilizadas](#4-tecnologías-utilizadas)
- [5. Estructura del proyecto](#5-estructura-del-proyecto)
- [6. Almacenamiento de información](#6-almacenamiento-de-información)
- [7. Importación de registros](#7-importación-de-registros)
- [8. Descarga de la aplicación](#8-descarga-de-la-aplicación)
- [9. Compilación y ejecución](#9-compilación-y-ejecución)

<br>

# 1. Objetivo

En los departamentos de soporte técnico e infraestructura informática es habitual realizar múltiples intervenciones a lo largo de una jornada laboral, muchas de las cuales pueden resultar relevantes para futuras consultas.

Disponer de un registro histórico permite conocer los antecedentes de una incidencia, identificar problemas recurrentes y facilitar el seguimiento de las tareas realizadas por los integrantes del equipo.

Bitácora IT pretende facilitar el registro de actividades como:

- Resolución de incidencias.
- Mantenimiento preventivo y correctivo.
- Instalación y configuración de equipos.
- Intervenciones sobre infraestructura de red.
- Actualizaciones de software.
- Seguimiento de problemas técnicos.
- Registro de comunicaciones con proveedores.
- Novedades y tareas pendientes entre turnos.

Si bien la aplicación fue concebida para su utilización dentro del sector IT, su funcionamiento permite adaptarla a cualquier ámbito que requiera mantener una bitácora de actividades diarias.

<br>

# 2. Funcionalidades

## 2.1. Calendario interactivo

La aplicación dispone de un calendario que permite seleccionar una fecha y consultar las anotaciones correspondientes a dicha jornada.

- Navegación entre días, meses y años.
- Selección automática de la fecha actual al iniciar.
- Identificación visual del día seleccionado.
- Acceso rápido a la fecha actual.
- Visualización del día de la semana, mes y año.

## 2.2. Editor de anotaciones

El editor permite redactar y modificar información utilizando texto plano, manteniendo una interfaz limpia y con el mayor espacio posible disponible para la escritura.

Entre sus características se encuentran:

- Edición de texto multilínea.
- Ajuste automático de líneas.
- Desplazamiento vertical.
- Menú contextual personalizado.
- Operaciones de copiar, cortar y pegar.
- Funciones de deshacer y rehacer.
- Inserción de firmas personalizadas.

## 2.3. Motor de búsqueda

Una de las principales funcionalidades de la aplicación es la posibilidad de localizar información dentro del historial de anotaciones.

El buscador permite consultar registros de diferentes fechas sin necesidad de recorrer manualmente cada jornada del calendario.

Dispone de dos modalidades de búsqueda.

| Modalidad | Descripción |
|---|---|
| Palabra completa | Localiza coincidencias de términos completos. |
| Coincidencia parcial | Localiza términos que contienen el texto ingresado. |

Por ejemplo, realizando una búsqueda utilizando el término `Caja`:

| Contenido | Palabra completa | Coincidencia parcial |
|---|:---:|:---:|
| Caja | ✅ | ✅ |
| Caja 01 | ✅ | ✅ |
| Caja01 | ❌ | ✅ |
| Cajas | ❌ | ✅ |

El sistema de búsqueda incorpora además:

- Resaltado visual de coincidencias.
- Vista previa del contenido encontrado.
- Cantidad de coincidencias por anotación.
- Cantidad total de resultados.
- Ordenamiento cronológico descendente.
- Indicador de progreso.
- Cancelación de búsquedas en ejecución.
- Acceso directo a la fecha del resultado mediante doble clic o Enter.

## 2.4. Administración de firmas

La aplicación permite crear y administrar firmas personalizadas para facilitar la identificación de los responsables de cada registro.

Las firmas pueden insertarse directamente desde el menú contextual del editor, en la posición actual del cursor.

Entre las operaciones disponibles se encuentran:

- Creación de firmas.
- Modificación de firmas existentes.
- Eliminación de firmas.
- Inserción mediante clic derecho.
- Almacenamiento local de las firmas del usuario.

Esta funcionalidad también permite utilizar las firmas como pequeñas plantillas de texto para anotaciones frecuentes.

## 2.5. Importación de registros

Con el objetivo de conservar la información histórica de la aplicación anterior, se desarrolló una herramienta de importación capaz de procesar registros almacenados en formato RTF.

Durante el proceso de importación se realizan las siguientes operaciones:

- Identificación de archivos mediante su nombre.
- Validación de las fechas.
- Conversión del contenido RTF a texto plano.
- Organización de los registros por año y mes.
- Generación de archivos de texto individuales.
- Prevención de sobrescritura de anotaciones existentes.
- Registro de errores durante el procesamiento.
- Presentación de un resumen de la importación.

Los archivos originales permanecen intactos durante el proceso.

## 2.6. Personalización de la interfaz

La aplicación cuenta con dos temas visuales que pueden alternarse desde la barra de herramientas.

- ☀️ **Light Mode**
- 🌙 **Dark Mode**

Ambos temas incluyen estilos personalizados para los diferentes componentes de la aplicación.

- Calendario.
- Botones.
- Menús contextuales.
- Campos de texto.
- Barras de desplazamiento.
- Barras de progreso.
- Resultados de búsqueda.
- Ventanas de diálogo.

<br>

# 3. Interfaz gráfica

La interfaz fue diseñada priorizando la simplicidad y la facilidad de uso, distribuyendo sus principales funcionalidades en cuatro áreas.

| Componente | Descripción |
|---|---|
| Barra de herramientas | Acceso a las principales funcionalidades. |
| Panel de navegación | Visualización y selección de fechas. |
| Panel de contenido | Edición de anotaciones y consulta de resultados. |
| Barra de estado | Información sobre el estado de las operaciones. |

<!-- Agregar capturas de pantalla con información ficticia -->

<!--

## 3.1. Tema claro

![Light Mode](./assets/screenshots/light-mode.png)

<br>

## 3.2. Tema oscuro

![Dark Mode](./assets/screenshots/dark-mode.png)

<br>

## 3.3. Buscador

![Search](./assets/screenshots/search.png)

<br>

## 3.4. Administración de firmas

![Signatures](./assets/screenshots/signatures.png)

<br>

## 3.5. Importación de registros

![Import](./assets/screenshots/import.png)

-->

<br>

# 4. Tecnologías utilizadas

| Tecnología | Utilización |
|---|---|
| C# | Lenguaje de programación. |
| .NET 10 | Plataforma de desarrollo. |
| WPF | Desarrollo de la interfaz gráfica de escritorio. |
| XAML | Definición de interfaces y plantillas visuales. |
| System.IO | Gestión de archivos y directorios. |
| System.Text.Json | Serialización y deserialización de información. |
| Task-based Asynchronous Programming | Procesamiento asíncrono de operaciones. |
| CancellationToken | Cancelación de búsquedas. |
| IProgress | Comunicación del progreso de operaciones. |

El proyecto fue desarrollado utilizando una arquitectura sencilla basada en eventos y Code-Behind, separando las responsabilidades mediante controles reutilizables, servicios, modelos y clases auxiliares.

Debido al alcance de la aplicación, se optó por mantener una estructura de desarrollo simple, aprovechando las funcionalidades proporcionadas por el propio framework y evitando dependencias externas innecesarias.

<br>

# 5. Estructura del proyecto

```text
bitacora-it/
│
├── src/
│   └── Calendario/
│       │
│       ├── Assets/
│       │   └── Icons/
│       │
│       ├── Controls/
│       ├── Helpers/
│       ├── Models/
│       │
│       ├── Resources/
│       │   ├── Styles/
│       │   ├── Themes/
│       │   └── Typography.xaml
│       │
│       ├── Services/
│       ├── Views/
│       │
│       ├── App.xaml
│       ├── App.xaml.cs
│       ├── AssemblyInfo.cs
│       ├── Calendario.csproj
│       └── Calendario.slnx
│
├── .gitignore
└── README.md
```

## 5.1. Distribución de responsabilidades

| Directorio | Responsabilidad |
|---|---|
| Assets | Recursos gráficos e iconos. |
| Controls | Componentes gráficos reutilizables. |
| Helpers | Funciones auxiliares y utilidades. |
| Models | Representación de las entidades de la aplicación. |
| Resources | Estilos, temas y recursos visuales. |
| Services | Lógica de procesamiento y acceso a archivos. |
| Views | Ventanas de la aplicación. |

## 5.2. Servicios

| Servicio | Responsabilidad |
|---|---|
| FileService | Acceso a los archivos de anotaciones. |
| ImportService | Importación y conversión de registros históricos. |
| SearchService | Procesamiento de búsquedas. |
| SignatureService | Administración y persistencia de firmas. |
| ThemeService | Administración de los temas visuales. |

<br>

# 6. Almacenamiento de información

La aplicación utiliza un sistema de almacenamiento basado en archivos de texto plano, prescindiendo de la necesidad de instalar o administrar un motor de base de datos.

Los registros importados se representan mediante archivos independientes, organizados en una estructura jerárquica de directorios según su año y mes.

Ejemplo de almacenamiento:

```text
Data/
└── Entries/
    ├── 2025/
    │   ├── 11/
    │   │   ├── 2025-11-01.txt
    │   │   └── 2025-11-02.txt
    │   └── 12/
    │       └── 2025-12-15.txt
    │
    └── 2026/
        ├── 01/
        │   └── 2026-01-01.txt
        └── 12/
            ├── 2026-12-25.txt
            ├── 2026-12-26.txt
            └── 2026-12-27.txt
```

Esta organización ofrece diferentes ventajas:

- Facilidad para realizar copias de seguridad.
- Acceso a los registros mediante cualquier editor de texto.
- Independencia de motores de bases de datos.
- Organización cronológica de la información.
- Facilidad para trasladar los registros entre equipos.

Las firmas personalizadas se almacenan de forma independiente mediante archivos JSON en el directorio de configuración local del usuario.

<br>

# 7. Importación de registros

Uno de los principales desafíos del proyecto consistía en mantener la compatibilidad con aproximadamente **4.321 archivos históricos** procedentes de una aplicación anterior.

El formato original almacenaba las anotaciones en archivos sin extensión, utilizando una nomenclatura basada en el formato `yyyyMMdd` y contenido en formato RTF (Rich Text Format).

Para resolver esta necesidad, se desarrolló un proceso de importación encargado de interpretar el contenido de cada archivo, eliminar las instrucciones de formato RTF y convertir las anotaciones a texto plano UTF-8, conservando los caracteres especiales, las tildes y los saltos de línea.

Posteriormente, cada registro se reorganiza en su correspondiente directorio según el año y mes de la anotación.

| Archivo original | Archivo generado |
|---|---|
| 20141104 | 2014/11/2014-11-04.txt |
| 20180521 | 2018/05/2018-05-21.txt |
| 20230115 | 2023/01/2023-01-15.txt |
| 20261227 | 2026/12/2026-12-27.txt |

El procesamiento se realiza de forma asíncrona, permitiendo visualizar en tiempo real el progreso de la operación, el archivo que se está procesando y la cantidad de registros procesados.

Una vez finalizada la importación, se presenta un resumen con la siguiente información:

- Total de archivos encontrados.
- Total de archivos importados.
- Total de archivos omitidos.
- Total de archivos con errores.
- Detalle de los errores detectados.

<br>

# 8. Descarga de la aplicación

Para quienes deseen utilizar o probar la aplicación sin necesidad de descargar el código fuente ni disponer de un entorno de desarrollo, las versiones compiladas se distribuirán mediante **GitHub Releases**.

[![Descargar](https://img.shields.io/badge/Descargar%20Bitácora%20IT-2EA44F?style=for-the-badge&logo=github&logoColor=white)](https://github.com/ClaudioTilbe/bitacora-it/releases/latest)

## 8.1. Requisitos del sistema

- Windows 10 o Windows 11.
- Arquitectura de 64 bits (x64).
- Permisos de escritura en el directorio de la aplicación.

## 8.2. Ejecución de la versión portable

1. Acceder a la [última versión publicada](https://github.com/ClaudioTilbe/bitacora-it/releases/latest).
2. Descargar el archivo `.zip` correspondiente a la aplicación desde la sección **Assets**.
3. Descomprimir el contenido en el directorio deseado.
4. Ejecutar el archivo `Calendario.exe`.

La versión portable está pensada para utilizarse sin necesidad de realizar un proceso de instalación.

Todas las versiones publicadas y sus respectivos registros de cambios podrán consultarse desde la sección [Releases](https://github.com/ClaudioTilbe/bitacora-it/releases).

<br>

# 9. Compilación y ejecución

Para quienes deseen explorar, modificar o compilar el código fuente del proyecto, se detallan a continuación los pasos necesarios para configurar el entorno de desarrollo.

## 9.1. Requisitos

- Windows 10 o Windows 11.
- .NET 10 SDK.
- Visual Studio con la carga de trabajo de desarrollo de escritorio de .NET, en caso de utilizar el IDE.

## 9.2. Clonar el repositorio

```bash
git clone https://github.com/ClaudioTilbe/bitacora-it.git
```

## 9.3. Acceder al directorio del proyecto

```bash
cd bitacora-it/src/Calendario
```

## 9.4. Restaurar las dependencias

```bash
dotnet restore Calendario.slnx
```

## 9.5. Compilar la solución

```bash
dotnet build Calendario.slnx
```

## 9.6. Ejecutar la aplicación

```bash
dotnet run --project Calendario.csproj
```

También es posible abrir directamente el archivo `Calendario.slnx` desde Visual Studio y ejecutar la aplicación mediante el depurador.