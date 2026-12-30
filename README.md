# 📅 Bitácora IT

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![WPF](https://img.shields.io/badge/WPF-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Portable](https://img.shields.io/badge/Portable-Sí-16A34A?style=for-the-badge)

[![GitHub Release](https://img.shields.io/github/v/release/ClaudioTilbe/bitacora-it?style=for-the-badge&label=Release&color=2EA44F)](https://github.com/ClaudioTilbe/bitacora-it/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/ClaudioTilbe/bitacora-it/total?style=for-the-badge&label=Descargas&color=0078D4)](https://github.com/ClaudioTilbe/bitacora-it/releases)

**Bitácora IT** es una aplicación de escritorio portable desarrollada en C# con WPF y .NET 10, destinada al registro, organización y consulta de actividades diarias en entornos de soporte técnico e infraestructura informática.

Este proyecto nació durante una tarde de domingo, como parte de mi afición por el desarrollo de software y con la intención de modernizar una herramienta que utilizábamos para registrar las novedades del sector IT.

Uno de sus principales objetivos fue conservar el historial de la aplicación anterior, lo que implicó desarrollar un mecanismo de importación y conversión de aproximadamente **4.321 archivos en formato RTF**.

La aplicación permite trabajar de manera individual o simultánea desde múltiples equipos mediante un directorio compartido, incorporando mecanismos de guardado automático, sincronización, control de concurrencia y recuperación de información, sin requerir una base de datos ni un servidor de aplicaciones.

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
- [3. Portabilidad y almacenamiento](#3-portabilidad-y-almacenamiento)
- [4. Sincronización y control de concurrencia](#4-sincronización-y-control-de-concurrencia)
- [5. Protección y recuperación de información](#5-protección-y-recuperación-de-información)
- [6. Importación de registros](#6-importación-de-registros)
- [7. Interfaz gráfica](#7-interfaz-gráfica)
- [8. Tecnologías utilizadas](#8-tecnologías-utilizadas)
- [9. Estructura del proyecto](#9-estructura-del-proyecto)
- [10. Descarga y ejecución](#10-descarga-y-ejecución)
- [11. Compilación del proyecto](#11-compilación-del-proyecto)

<br>

# 1. Objetivo

En los departamentos de soporte técnico e infraestructura informática es habitual realizar múltiples intervenciones durante una jornada laboral, muchas de las cuales pueden resultar relevantes para futuras consultas.

Disponer de un registro histórico permite conocer los antecedentes de una incidencia, identificar problemas recurrentes y facilitar la comunicación entre los integrantes del equipo.

Bitácora IT permite registrar actividades como:

- Resolución de incidencias.
- Mantenimiento preventivo y correctivo.
- Instalación y configuración de equipos.
- Intervenciones sobre infraestructura de red.
- Actualizaciones de software.
- Seguimiento de problemas técnicos.
- Comunicaciones con proveedores.
- Novedades y tareas pendientes entre turnos.

Si bien fue concebida para su utilización dentro del sector IT, puede adaptarse a cualquier ámbito que requiera mantener una bitácora de actividades diarias.

<br>

# 2. Funcionalidades

## 2.1. Calendario interactivo

- Navegación entre días, meses y años.
- Selección automática de la fecha actual al iniciar.
- Identificación visual del día seleccionado.
- Acceso rápido a la fecha actual.
- Visualización del día de la semana, mes y año.

## 2.2. Editor de anotaciones

- Edición de texto plano multilínea.
- Guardado automático de modificaciones.
- Ajuste automático de líneas.
- Menú contextual personalizado.
- Operaciones de copiar, cortar y pegar.
- Funciones de deshacer y rehacer.
- Inserción de firmas personalizadas.
- Actualización de contenido modificado desde otros equipos.

## 2.3. Motor de búsqueda

El buscador permite localizar información dentro del historial de anotaciones sin necesidad de recorrer manualmente cada jornada del calendario.

Dispone de dos modalidades de búsqueda.

| Modalidad | Descripción |
|---|---|
| Palabra completa | Localiza coincidencias de términos completos. |
| Coincidencia parcial | Localiza términos que contienen el texto ingresado. |

Ejemplo de búsqueda utilizando el término `Caja`.

| Contenido | Palabra completa | Coincidencia parcial |
|---|:---:|:---:|
| Caja | ✅ | ✅ |
| Caja 01 | ✅ | ✅ |
| Caja01 | ❌ | ✅ |
| Cajas | ❌ | ✅ |

El sistema incorpora además las siguientes funcionalidades.

- Resaltado visual de coincidencias.
- Vista previa del contenido encontrado.
- Cantidad de coincidencias por anotación.
- Cantidad total de resultados.
- Ordenamiento cronológico descendente.
- Indicador de progreso.
- Cancelación de búsquedas en ejecución.
- Acceso directo mediante doble clic o Enter.

## 2.4. Administración de firmas

La aplicación permite crear y administrar firmas personalizadas para identificar al responsable de cada registro.

Las firmas pueden insertarse mediante el menú contextual del editor, en la posición actual del cursor.

- Creación, modificación y eliminación de firmas.
- Inserción mediante clic derecho.
- Almacenamiento independiente por usuario.
- Utilización como plantillas de texto reutilizables.

## 2.5. Personalización

La aplicación dispone de dos temas visuales que pueden alternarse directamente desde la barra de herramientas.

- ☀️ **Light Mode**
- 🌙 **Dark Mode**

Ambos temas cuentan con estilos personalizados para calendarios, botones, menús contextuales, campos de texto, barras de desplazamiento y ventanas de diálogo.

<br>

# 3. Portabilidad y almacenamiento

## 3.1. Aplicación portable

Bitácora IT se distribuye como un ejecutable autocontenido (*Self-Contained*) para Windows x64, incluyendo las dependencias necesarias del runtime de .NET.

Esto permite ejecutar la aplicación directamente desde diferentes ubicaciones.

- Directorios locales.
- Unidades de almacenamiento externas.
- Unidades de red.
- Directorios compartidos mediante SMB.

| Característica | Disponibilidad |
|---|:---:|
| Ejecución sin instalación | ✅ |
| Runtime de .NET incluido | ✅ |
| Ejecutable único | ✅ |
| Almacenamiento local | ✅ |
| Almacenamiento compartido en red | ✅ |
| Uso simultáneo desde múltiples equipos | ✅ |
| Motor de base de datos requerido | ❌ |
| Servidor de aplicaciones requerido | ❌ |
| Conexión a Internet requerida | ❌ |

## 3.2. Organización de la información

Las anotaciones se almacenan en archivos independientes de texto plano con codificación UTF-8, organizados cronológicamente por año y mes.

Al iniciar la aplicación se comprueba la existencia del archivo correspondiente a la fecha actual. Si todavía no existe, se genera automáticamente junto con los directorios necesarios.

Ejemplo de almacenamiento:

```text
Calendario/
│
├── Calendario.exe
│
├── Data/
│   └── Entries/
│       ├── 2025/
│       │   └── 12/
│       │       └── 2025-12-31.txt
│       │
│       └── 2026/
│           ├── 01/
│           │   └── 2026-01-01.txt
│           │
│           └── 12/
│               ├── 2026-12-28.txt
│               ├── 2026-12-29.txt
│               └── 2026-12-30.txt
│
└── Backups/
```

Esta organización facilita la consulta externa de los registros, la realización de copias de seguridad y el traslado de información entre equipos.

## 3.3. Información local del usuario

Las firmas personalizadas y los archivos de recuperación se almacenan de forma independiente en el perfil local de cada usuario de Windows.

```text
%LOCALAPPDATA%\Calendario\
│
├── signatures.json
└── Recovery/
```

De esta manera, varios usuarios pueden trabajar sobre una misma bitácora compartida manteniendo sus propias firmas y archivos de recuperación.

<br>

# 4. Sincronización y control de concurrencia

Una de las principales características de Bitácora IT es la posibilidad de utilizar la aplicación simultáneamente desde varios equipos dentro de una misma red.

El sistema utiliza un almacenamiento compartido y combina sincronización periódica, control de concurrencia optimista y bloqueo exclusivo durante las operaciones de escritura.

## 4.1. Arquitectura de funcionamiento

La aplicación puede alojarse en un directorio compartido dentro de un equipo o servidor de archivos, permitiendo que los demás equipos accedan al mismo ejecutable y conjunto de anotaciones.

```mermaid
flowchart TD
    A["Equipo A<br/>Bitácora IT"]
    B["Equipo B<br/>Bitácora IT"]
    C["Equipo C<br/>Bitácora IT"]

    D["Directorio compartido SMB"]
    E["Anotaciones diarias"]
    F["Control de bloqueos"]
    G["Copias de seguridad"]

    A <--> D
    B <--> D
    C <--> D

    D --- E
    D --- F
    D --- G
```

Cada instancia de la aplicación ejecuta sus propios mecanismos de guardado y sincronización, utilizando los archivos compartidos como fuente común de información.

## 4.2. Guardado automático

El sistema implementa un mecanismo de *debounce* para reducir la cantidad de operaciones de escritura y evitar que cada pulsación del teclado genere un acceso al almacenamiento.

| Evento | Comportamiento |
|---|---|
| Modificación del contenido | Marca la anotación como pendiente de guardado. |
| 700 ms de inactividad | Solicita el guardado automático. |
| Escritura continua | Solicita el guardado cada 5 segundos. |
| Cambio de fecha | Intenta guardar las modificaciones pendientes. |
| Cierre de la aplicación | Intenta guardar los cambios antes de finalizar. |

Las operaciones de acceso a archivos se realizan de forma asíncrona para mantener la fluidez de la interfaz gráfica.

## 4.3. Sincronización entre equipos

Mediante un mecanismo de consulta periódica (*polling*), cada instancia comprueba aproximadamente cada 2 segundos si la anotación seleccionada ha sido modificada externamente.

La sincronización permanece activa incluso cuando la aplicación se encuentra minimizada.

Cuando se detecta una modificación externa, el comportamiento depende del estado del editor.

| Estado del editor | Comportamiento |
|---|---|
| Sin cambios locales | Actualiza automáticamente el contenido. |
| Con cambios locales pendientes | Conserva el contenido local y detecta el conflicto. |
| Guardado en ejecución | Evita interferir durante la escritura. |
| Almacenamiento inaccesible | Informa del problema de conexión. |

También se realizan comprobaciones al recuperar el foco de la aplicación.

## 4.4. Control de concurrencia optimista

Al cargar una anotación, la aplicación conserva una representación de su estado original mediante un `EntrySnapshot`.

Esta representación contiene información como:

- Fecha de la anotación.
- Contenido original.
- Existencia del archivo.
- Fecha de última modificación.

Antes de guardar, el sistema vuelve a consultar el archivo compartido y compara su contenido con la versión originalmente cargada.

Si otro usuario realizó modificaciones durante ese intervalo, se detecta un conflicto y se evita la sobrescritura automática.

## 4.5. Bloqueo exclusivo de escritura

Para evitar que dos equipos escriban simultáneamente sobre una misma anotación, se implementó un sistema de bloqueo independiente por fecha mediante archivos `.lock`.

El mecanismo utiliza `FileStream` junto con `FileShare.None` para obtener acceso exclusivo durante la operación de guardado.

El bloqueo se mantiene únicamente durante el procesamiento de la escritura y se libera al finalizar la operación.

Esto permite que diferentes usuarios trabajen sobre distintas fechas de manera independiente.

## 4.6. Flujo de guardado

```mermaid
flowchart TD
    A[Modificación del contenido] --> B[Guardado automático]
    B --> C{Bloqueo disponible}

    C -- No --> D[Reintentar posteriormente]
    D --> B

    C -- Sí --> E[Leer archivo compartido]
    E --> F{Cambios externos}

    F -- Sí --> G[Detectar conflicto]
    G --> H[Conservar cambios locales]

    F -- No --> I{Cambio potencialmente destructivo}

    I -- Sí --> J[Solicitar confirmación]
    J -- Cancelar --> H
    J -- Confirmar --> K[Crear copia de seguridad]

    I -- No --> K

    K --> L[Escribir archivo temporal]
    L --> M[Revalidar versión compartida]

    M --> N{Versión vigente}
    N -- No --> G
    N -- Sí --> O[Reemplazar archivo]
    O --> P[Actualizar estado local]
```

## 4.7. Ejemplo de utilización concurrente

Supongamos que dos integrantes del departamento de soporte técnico se encuentran utilizando la aplicación simultáneamente.

| Paso | Equipo A | Equipo B |
|---|---|---|
| 1 | Abre la anotación del día. | Abre la misma anotación. |
| 2 | Escribe una intervención técnica. | Mantiene la aplicación minimizada. |
| 3 | Guarda automáticamente los cambios. | Detecta la modificación externa. |
| 4 | Continúa trabajando. | Actualiza automáticamente el contenido. |
| 5 | Modifica nuevamente la anotación. | Comienza a escribir simultáneamente. |
| 6 | Guarda primero los cambios. | Detecta el conflicto al sincronizar o guardar. |

El objetivo es evitar que una instancia con información desactualizada sobrescriba accidentalmente el trabajo realizado por otro usuario.

> [!NOTE]
> El sistema proporciona sincronización y protección frente a escrituras concurrentes. Cuando dos usuarios modifican simultáneamente una misma anotación, las diferencias requieren resolución del conflicto. La aplicación no realiza una combinación automática de ambos textos.

<br>

# 5. Protección y recuperación de información

## 5.1. Escritura mediante archivos temporales

Para reducir el riesgo de corrupción durante el guardado, el contenido se escribe inicialmente en un archivo temporal dentro del mismo directorio de destino.

Una vez completada la escritura y realizadas las validaciones correspondientes, se reemplaza el archivo original mediante operaciones de `System.IO`.

Este procedimiento reduce la posibilidad de dejar una anotación parcialmente escrita ante una interrupción del proceso.

## 5.2. Prevención de modificaciones destructivas

La aplicación incorpora validaciones destinadas a detectar posibles eliminaciones accidentales de información.

Se solicita confirmación cuando se detectan situaciones como:

- Eliminación completa de una anotación existente.
- Reducción de al menos un 50 % del contenido de una anotación de 100 caracteres o más.

Por ejemplo, si una anotación contiene 2.000 caracteres y un usuario reemplaza accidentalmente todo su contenido por una palabra, el sistema identifica la modificación como potencialmente destructiva.

## 5.3. Copias de seguridad

Antes de reemplazar una anotación existente con contenido, se genera una copia de seguridad de su versión anterior.

Esto permite conservar versiones previas y facilita la recuperación manual de información ante modificaciones accidentales.

## 5.4. Recuperación local

Cuando una operación de guardado falla, la aplicación intenta conservar los cambios pendientes mediante archivos de recuperación locales en formato JSON.

Estos archivos permiten recuperar información ante situaciones como:

- Pérdida de conexión con el directorio compartido.
- Errores de escritura.
- Conflictos entre versiones.
- Falta de disponibilidad del almacenamiento.

Cada archivo de recuperación conserva tanto el contenido original como las modificaciones pendientes del usuario.

> [!IMPORTANT]
> Para utilizar la aplicación en entornos compartidos, los usuarios deben disponer de los permisos necesarios de lectura, escritura, creación y reemplazo de archivos. Se recomienda restringir el acceso al directorio compartido y mantener copias de seguridad externas.

<br>

# 6. Importación de registros

Uno de los principales desafíos del proyecto consistía en conservar aproximadamente **4.321 archivos históricos** procedentes de una aplicación anterior.

El formato original almacenaba las anotaciones en archivos sin extensión, utilizando una nomenclatura basada en el formato `yyyyMMdd` y contenido en formato RTF (*Rich Text Format*).

Se desarrolló una herramienta de importación encargada de interpretar estos archivos, eliminar las instrucciones de formato y convertir las anotaciones a texto plano UTF-8, conservando los caracteres especiales, las tildes y los saltos de línea.

Posteriormente, cada registro se reorganiza de acuerdo con su fecha.

| Archivo original | Archivo generado |
|---|---|
| 20141104 | 2014/11/2014-11-04.txt |
| 20180521 | 2018/05/2018-05-21.txt |
| 20230115 | 2023/01/2023-01-15.txt |
| 20261227 | 2026/12/2026-12-27.txt |

El proceso de importación incluye:

- Identificación y validación de fechas.
- Conversión de RTF a texto plano.
- Creación automática de directorios.
- Prevención de sobrescritura de anotaciones existentes.
- Procesamiento asíncrono.
- Visualización del progreso en tiempo real.
- Registro de errores y resumen de resultados.

Los archivos originales permanecen intactos durante el proceso.

<br>

# 7. Interfaz gráfica

La interfaz fue diseñada priorizando la simplicidad y la facilidad de uso, distribuyendo sus funcionalidades en cuatro áreas principales.

| Componente | Descripción |
|---|---|
| Barra de herramientas | Búsqueda, firmas, importación y personalización. |
| Panel de navegación | Visualización y selección de fechas. |
| Panel de contenido | Edición de anotaciones y consulta de resultados. |
| Barra de estado | Información sobre conexión, sincronización, guardado y progreso de operaciones. |

<!-- Agregar capturas de pantalla con información ficticia -->

<!--

## 7.1. Tema claro

![Light Mode](./assets/screenshots/light-mode.png)

<br>

## 7.2. Tema oscuro

![Dark Mode](./assets/screenshots/dark-mode.png)

<br>

## 7.3. Buscador

![Search](./assets/screenshots/search.png)

<br>

## 7.4. Administración de firmas

![Signatures](./assets/screenshots/signatures.png)

<br>

## 7.5. Importación de registros

![Import](./assets/screenshots/import.png)

-->

<br>

# 8. Tecnologías utilizadas

| Tecnología | Utilización |
|---|---|
| C# | Lenguaje de programación. |
| .NET 10 | Plataforma de desarrollo. |
| WPF | Desarrollo de la interfaz gráfica de escritorio. |
| XAML | Definición de interfaces y plantillas visuales. |
| System.IO | Gestión de archivos y directorios. |
| System.Text.Json | Serialización de firmas y archivos de recuperación. |
| async / await | Procesamiento asíncrono de operaciones. |
| DispatcherTimer | Temporización del guardado automático. |
| SemaphoreSlim | Coordinación de operaciones asíncronas dentro de cada instancia. |
| FileStream | Control de acceso exclusivo a archivos de bloqueo. |
| CancellationToken | Cancelación de operaciones. |
| IProgress | Comunicación del progreso de operaciones. |
| SMB | Acceso a directorios compartidos en red. |

El proyecto utiliza una arquitectura basada en eventos y *Code-Behind*, separando las responsabilidades mediante controles reutilizables, servicios, modelos y clases auxiliares.

Se optó por mantener una estructura sencilla, aprovechando las funcionalidades proporcionadas por .NET y evitando dependencias externas innecesarias.

<br>

# 9. Estructura del proyecto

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
│       │   ├── AutoSaveService.cs
│       │   ├── BackupService.cs
│       │   ├── EntryLockService.cs
│       │   ├── FileService.cs
│       │   ├── ImportService.cs
│       │   ├── RecoveryService.cs
│       │   ├── SearchService.cs
│       │   ├── SignatureService.cs
│       │   ├── SynchronizationService.cs
│       │   └── ThemeService.cs
│       │
│       ├── Views/
│       │   ├── AboutWindow.xaml
│       │   ├── MainWindow.xaml
│       │   ├── MainWindow.xaml.cs
│       │   ├── MainWindow.Persistence.cs
│       │   ├── MainWindow.Synchronization.cs
│       │   └── SignaturesWindow.xaml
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

## 9.1. Distribución de responsabilidades

| Directorio | Responsabilidad |
|---|---|
| Assets | Recursos gráficos e iconos. |
| Controls | Componentes gráficos reutilizables. |
| Helpers | Funciones auxiliares y utilidades. |
| Models | Representación de entidades, estados y resultados. |
| Resources | Estilos, temas y recursos visuales. |
| Services | Procesamiento, persistencia y sincronización. |
| Views | Ventanas y coordinación de la aplicación. |

## 9.2. Servicios

| Servicio | Responsabilidad |
|---|---|
| `AutoSaveService` | Administración de los intervalos de guardado automático. |
| `BackupService` | Generación de copias de seguridad. |
| `EntryLockService` | Gestión de bloqueos exclusivos por fecha. |
| `FileService` | Lectura, escritura y validación de versiones de anotaciones. |
| `ImportService` | Importación y conversión de registros históricos. |
| `RecoveryService` | Persistencia y recuperación de cambios pendientes. |
| `SearchService` | Procesamiento de búsquedas. |
| `SignatureService` | Administración y persistencia de firmas. |
| `SynchronizationService` | Detección periódica de modificaciones externas. |
| `ThemeService` | Administración de los temas visuales. |

<br>

# 10. Descarga y ejecución

Las versiones compiladas de la aplicación se distribuyen mediante **GitHub Releases**.

[![Descargar](https://img.shields.io/badge/Descargar%20Bitácora%20IT-2EA44F?style=for-the-badge&logo=github&logoColor=white)](https://github.com/ClaudioTilbe/bitacora-it/releases/latest)

## 10.1. Requisitos del sistema

- Windows 10 o Windows 11 compatible con .NET 10.
- Arquitectura de 64 bits (x64).
- Permisos de lectura y escritura sobre los directorios de almacenamiento.
- Acceso al directorio compartido en caso de utilización en red.

## 10.2. Ejecución local

1. Acceder a la [última versión publicada](https://github.com/ClaudioTilbe/bitacora-it/releases/latest).
2. Descargar el archivo `.zip` de la aplicación desde la sección **Assets**.
3. Descomprimir el contenido en el directorio deseado.
4. Ejecutar `Calendario.exe`.

La distribución portable incluye el runtime de .NET y todas las dependencias necesarias para su ejecución.

## 10.3. Ejecución desde múltiples equipos

Para utilizar una misma bitácora desde diferentes equipos de una red local:

1. Crear un directorio compartido en un equipo o servidor de archivos.
2. Descomprimir la aplicación dentro del directorio compartido.
3. Configurar los permisos correspondientes para los usuarios autorizados.
4. Acceder al mismo directorio desde los diferentes equipos.
5. Ejecutar `Calendario.exe` desde cada equipo.

Ejemplo de ruta de acceso:

```text
\\Servidor\BitacoraIT\Calendario.exe
```

Las diferentes instancias compartirán las anotaciones y sus mecanismos de control de concurrencia.

> [!NOTE]
> Todos los equipos deben acceder al mismo almacenamiento compartido. Si cada usuario ejecuta una copia independiente de la aplicación en su directorio local, cada instancia administrará su propio conjunto de anotaciones.

## 10.4. Actualización de la aplicación

1. Cerrar todas las instancias de Bitácora IT.
2. Realizar una copia de seguridad de la información existente.
3. Descargar la nueva versión.
4. Reemplazar el archivo `Calendario.exe`.
5. Conservar los directorios de datos y copias de seguridad.
6. Ejecutar nuevamente la aplicación.

Todas las versiones y sus respectivos registros de cambios pueden consultarse desde la sección [Releases](https://github.com/ClaudioTilbe/bitacora-it/releases).

<br>

# 11. Compilación del proyecto

## 11.1. Requisitos de desarrollo

- Windows 10 o Windows 11.
- .NET 10 SDK.
- Visual Studio con la carga de trabajo de desarrollo de escritorio de .NET, en caso de utilizar el IDE.

## 11.2. Clonar el repositorio

```bash
git clone https://github.com/ClaudioTilbe/bitacora-it.git
```

## 11.3. Acceder al directorio del proyecto

```bash
cd bitacora-it/src/Calendario
```

## 11.4. Restaurar las dependencias

```bash
dotnet restore Calendario.slnx
```

## 11.5. Compilar la solución

```bash
dotnet build Calendario.slnx
```

## 11.6. Ejecutar la aplicación

```bash
dotnet run --project Calendario.csproj
```

## 11.7. Generar una distribución portable

```bash
dotnet publish Calendario.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false
```

El ejecutable generado estará disponible en el siguiente directorio, salvo que se haya personalizado la ruta de publicación.

```text
bin/Release/net10.0-windows/win-x64/publish/
```

También es posible abrir directamente el archivo `Calendario.slnx` desde Visual Studio y utilizar las herramientas de compilación, depuración y publicación proporcionadas por el IDE.