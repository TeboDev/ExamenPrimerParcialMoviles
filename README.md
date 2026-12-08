# Empaque de Rosas — App maestro/detalle (.NET MAUI + SQLite)

**Autor:** Christopher Carrion  
**Asignatura:** Aplicaciones Móviles — Examen Primer Parcial  
**Repositorio:** <https://github.com/TeboDev/ExamenPrimerParcialMoviles>

Aplicación móvil que funciona sin conexión a internet para registrar el empaque de cajas de rosas de exportación y el control de calidad en postcosecha.

---

## 1. Requisitos generales

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 o superior |
| Workload de .NET MAUI | `maui` (o al menos `maui-android`) |
| Android SDK | API 21+ (se recomienda un emulador con API 34 o superior) |
| Java JDK | 17 (Microsoft OpenJDK 17 recomendado) |

Paquetes NuGet del proyecto (se restauran solos al compilar):

- `Microsoft.Maui.Controls`
- `sqlite-net-pcl` 1.11.285 (incluye el motor SQLite nativo)

Plataformas de destino según el sistema operativo (definidas en `ExamenPrimerParcial.csproj`):

| Sistema operativo | Plataformas que se compilan |
|---|---|
| Windows | Android, Windows (WinUI) |
| macOS | Android, iOS, Mac Catalyst |
| Linux | Android |

### 1.1 Descargar el proyecto

El código está en GitHub: <https://github.com/TeboDev/ExamenPrimerParcialMoviles>

**Opción A — con Git** (requiere [Git](https://git-scm.com/downloads)):
```bash
git clone https://github.com/TeboDev/ExamenPrimerParcialMoviles.git
cd ExamenPrimerParcialMoviles
```

**Opción B — sin Git:** en la página del repositorio pulse **Code → Download ZIP** y descomprima el archivo.

**Opción C — desde el IDE:**
- Visual Studio: en la ventana de inicio elija **Clonar un repositorio** y pegue la URL.
- Rider: en la pantalla de bienvenida elija **Clone Repository** (o *File → Open → Get from Version Control*) y pegue la URL.
- VS Code: `Ctrl/Cmd + Shift + P` → **Git: Clone** y pegue la URL.

En la carpeta descargada está el archivo `ExamenPrimerParcial.sln` (la solución que se abre en el IDE) y la carpeta `ExamenPrimerParcial/` con el proyecto.

---

## 2. Windows

### 2.1 Visual Studio 2026 Community (o Visual Studio 2022 17.14+)

1. Instale Visual Studio Community desde <https://visualstudio.microsoft.com/es/vs/community/>.
2. En el **Visual Studio Installer** marque la carga de trabajo **«Desarrollo de interfaz de usuario de aplicaciones multiplataforma de .NET» (.NET MAUI)**. Esto instala el SDK de .NET, el Android SDK, el JDK y el emulador.
3. Descargue el proyecto (ver [1.1](#11-descargar-el-proyecto)) y abra `ExamenPrimerParcial.sln`.
4. Si aparece el aviso de cargas de trabajo faltantes, acepte instalarlas, o ejecute en una terminal:
   ```powershell
   dotnet workload restore
   ```
5. En la barra superior, en la lista de destinos de depuración:
   - **Windows Machine**: ejecuta la app como aplicación de escritorio de Windows (la forma más rápida).
   - **Android Emulators → Android Emulator**: si no hay ninguno, use *Herramientas → Android → Administrador de dispositivos Android* y cree uno (por ejemplo, Pixel 7, API 35).
6. Pulse **F5** (o el botón ▶).

> Si la compilación para Windows falla por el *Modo de desarrollador*, actívelo en *Configuración → Privacidad y seguridad → Para desarrolladores*.

### 2.2 JetBrains Rider (Windows)

1. Instale el SDK de .NET 10: <https://dotnet.microsoft.com/download>.
2. Instale las cargas de trabajo de MAUI en una terminal (PowerShell como administrador):
   ```powershell
   dotnet workload install maui
   ```
3. En Rider: *Settings → Build, Execution, Deployment → Android* y configure la ruta del **Android SDK** y del **JDK 17**. Si no los tiene, Rider ofrece descargarlos; también puede usar los de Android Studio.
4. Descargue el proyecto (ver [1.1](#11-descargar-el-proyecto)) y abra `ExamenPrimerParcial.sln`.
5. En la barra superior elija la configuración de ejecución **ExamenPrimerParcial**, y como destino **Windows** o un emulador/dispositivo **Android** (el administrador de dispositivos está en *Tools → Android → Device Manager*).
6. Pulse **Run** (Mayús + F10) o **Debug** (Mayús + F9).

---

## 3. Linux (JetBrains Rider)

En Linux .NET MAUI solo compila para **Android**.

1. Instale el SDK de .NET 10 (por ejemplo con el script oficial):
   ```bash
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 10.0
   export PATH="$HOME/.dotnet:$PATH"
   ```
2. Instale la carga de trabajo de Android para MAUI:
   ```bash
   dotnet workload install maui-android
   ```
3. Instale un JDK 17 (Fedora: `sudo dnf install java-17-openjdk-devel`; Ubuntu: `sudo apt install openjdk-17-jdk`).
4. Instale el Android SDK y cree un emulador. La forma más sencilla es instalar Android Studio y usar su *Device Manager*; el SDK queda en `~/Android/Sdk`. Alternativa por terminal:
   ```bash
   dotnet build -t:InstallAndroidDependencies -f net10.0-android \
     -p:AndroidSdkDirectory=$HOME/Android/Sdk -p:AcceptAndroidSDKLicenses=True
   ```
5. Para usar el emulador con aceleración, su usuario debe poder acceder a `/dev/kvm` (`sudo usermod -aG kvm $USER` y volver a iniciar sesión).
6. En Rider: *Settings → Build, Execution, Deployment → Android* → indique `~/Android/Sdk` y la ruta del JDK 17.
7. Descargue el proyecto (ver [1.1](#11-descargar-el-proyecto)) y abra `ExamenPrimerParcial.sln`, elija un emulador Android en la barra superior y pulse **Run**.

Ejecución solo desde terminal:
```bash
cd ExamenPrimerParcialMoviles/ExamenPrimerParcial   # carpeta clonada en el paso 1.1
dotnet build -f net10.0-android -t:Run
```

---

## 4. macOS (Rider o Visual Studio Code)

En macOS se puede ejecutar en **Android**, **iOS (simulador)** y **Mac Catalyst** (app de escritorio).

1. Instale el SDK de .NET 10 para macOS: <https://dotnet.microsoft.com/download>.
2. Instale las cargas de trabajo:
   ```bash
   sudo dotnet workload install maui
   ```
3. Para iOS y Mac Catalyst instale **Xcode** desde la App Store (la versión que pida la versión de MAUI instalada), ábralo una vez para aceptar la licencia y ejecute:
   ```bash
   sudo xcode-select -s /Applications/Xcode.app
   xcodebuild -runFirstLaunch
   ```
4. Para Android instale el JDK 17 y el Android SDK (con Android Studio o con Rider).
5. **Rider:** abra `ExamenPrimerParcial.sln`, elija el destino (*Mac Catalyst*, un simulador de iOS o un emulador Android) y pulse **Run**.
   **VS Code:** instale la extensión **.NET MAUI** (incluye C# Dev Kit), abra la carpeta descargada en el paso [1.1](#11-descargar-el-proyecto), elija el destino en la barra de estado y pulse **F5**.

Ejecución desde terminal:
```bash
cd ExamenPrimerParcialMoviles/ExamenPrimerParcial   # carpeta clonada en el paso 1.1
dotnet build -f net10.0-maccatalyst -t:Run   # Mac Catalyst
dotnet build -f net10.0-ios -t:Run           # Simulador de iOS
dotnet build -f net10.0-android -t:Run       # Android
```

> Visual Studio para Mac ya no tiene soporte; use Rider o VS Code.

---

## 5. Problemas comunes

| Problema | Solución |
|---|---|
| `NETSDK1147: To build this project, the following workloads must be installed` | `dotnet workload restore` dentro de la carpeta del proyecto |
| No aparece ningún dispositivo Android | Cree un emulador en el Device Manager o conecte un teléfono con *Depuración USB* activada |
| `XA5300: The Android SDK directory could not be found` | Configure la ruta del Android SDK en el IDE o pase `-p:AndroidSdkDirectory=<ruta>` |
| `Java SDK 17 or above is required` | Instale el JDK 17 y configure su ruta en el IDE |
| Quiere empezar con la base de datos vacía | Desinstale la app del dispositivo, o borre sus datos en *Ajustes → Apps* |

---

## 6. Estructura del proyecto

```
ExamenPrimerParcial/
├── Models/        Variedad (catálogo), Caja (maestro), Bonche (detalle), ResumenCaja
├── Services/      DatabaseService (SQLite local), ReglasNegocio (validaciones)
└── Views/         Páginas XAML
    ├── CajasPage            Lista de cajas (búsqueda e indicadores)
    ├── CajaDetallePage      Caja + bonches + resumen en tiempo real, cerrar/reabrir
    ├── BoncheFormPage       Registro y edición de un bonche (validación en vivo)
    ├── ReporteRechazosPage  Rechazos por causa, variedad y cosechador
    └── VariedadesPage       Mantenimiento del catálogo
```

La navegación usa `NavigationPage` con `Navigation.PushAsync` / `PopAsync`.
La base `postcosecha.db` se crea en `FileSystem.AppDataDirectory` la primera vez que se abre la app, con 8 variedades de ejemplo.

## 7. Diseño de la interfaz

- Paleta morada propia, con cabeceras en degradado y tarjetas con sombra suave.
- Cajas como «etiquetas de exportación», con el tipo QB/HB en un bloque lateral y un sello «CERRADA» inclinado.
- Ranuras de la caja: 4 u 8 casilleros que se llenan con el color de cada variedad.
- Bonches con una pastilla circular del color de la variedad y su largo en cm.
- Formulario por pasos (Origen, Medida, Calidad) y reporte con barras por causa, variedad y cosechador.

El informe con las capturas de la ejecución está en `Informe_Ejecucion_Christopher_Carrion.docx` (editable en Word) y en PDF.

## 8. Reglas de negocio implementadas (`Services/ReglasNegocio.cs`)

| Regla | Dónde se aplica |
|---|---|
| QB máx. 4 bonches, HB máx. 8; los rechazados no cuentan | Al guardar un bonche y al cambiar el tipo de caja |
| Longitud dentro del rango de la variedad | Formulario (en vivo) y al guardar |
| 25 tallos por bonche; 20 si mide ≥ 80 cm | Se calcula automáticamente |
| Número de bonches, total de tallos y variedades distintas en tiempo real | Resumen en la pantalla de la caja |
| Una caja cerrada no se edita; para reabrirla el motivo es obligatorio | Interfaz bloqueada y validación en el servicio |
| No se cierra una caja vacía ni una con solo bonches rechazados | Botón «Cerrar caja» y el servicio |

Las reglas se validan en la interfaz (para avisar al usuario) **y** otra vez en `DatabaseService` antes de escribir en la base de datos.
