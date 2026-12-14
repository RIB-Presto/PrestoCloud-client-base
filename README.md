# Presto Cloud – Cliente base (C#)

Esqueleto de aplicación de consola en **C#** para crear complementos y herramientas que se comunican con **Presto Cloud** mediante la **Presto Web API**.

Este proyecto está pensado como **punto de partida**: ya incluye la lectura de parámetros por línea de comandos, las referencias a las librerías cliente de Presto y utilidades para mostrar resultados y errores. Solo hay que añadir la lógica propia en el método `CallsExecution()`.

Los repositorios [PrestoCloud-massive-insertion](https://github.com/RIB-Presto/PrestoCloud-massive-insertion) y [PrestoCloud-massive-getting](https://github.com/RIB-Presto/PrestoCloud-massive-getting) están construidos sobre este mismo esqueleto y sirven como ejemplos de uso.

---

# 📦 Contenido

| Archivo                                 | Descripción                                                                 |
| --------------------------------------- | --------------------------------------------------------------------------- |
| `Program.cs`                            | Punto de entrada. Lee los parámetros, ejecuta `CallsExecution()` y mide el tiempo total. |
| `CommandLineOptions.cs`                 | Definición de los parámetros de línea de comandos.                          |
| `PrestoCommunication.cs`                | Clase donde se implementa la comunicación con Presto. `CallsExecution()` está vacío, listo para completar. |
| `Utils.cs`                              | Funciones auxiliares para mostrar respuestas JSON, información y errores en consola. |
| `libraries/PrestoCloudApiClient.dll`    | Librería cliente de la Presto Web API.                                      |
| `libraries/PrestoCloudJsonModel.dll`    | Modelo de datos JSON utilizado por la Web API.                              |
| `Properties/launchSettings.json`        | Perfil de depuración con argumentos de ejemplo.                             |

---

# ⚙️ Parámetros de línea de comandos

| Parámetro | Nombre largo | Descripción                 |
| --------- | ------------ | --------------------------- |
| `-s`      | `--server`   | URL de la Web API           |
| `-i`      | `--instance` | Instancia de Presto Cloud   |
| `-u`      | `--user`     | Usuario de Presto Cloud     |
| `-p`      | `--password` | Contraseña del usuario      |
| `-j`      | `--project`  | Nombre de la obra           |

Ejemplo:

```
PrestoCloudClientBase.exe -s URL/webapi -i INSTANCIA -u USUARIO -p CONTRASEÑA -j "Obra para pruebas.Presto"
```

---

# 🚀 Uso

## 1. Clonar el repositorio

```
git clone https://github.com/RIB-Presto/PrestoCloud-client-base.git
```

## 2. Implementar la lógica

Completar el método `CallsExecution()` de `PrestoCommunication.cs`. El flujo habitual es:

```csharp
PrestoClientApiUser user = new PrestoClientApiUser(m_Options!.Server);

if (user.Login(m_Options.User, m_Options.Password, m_Options.ServerInstance) == ResponseValue.Ok)
{
  PrestoClientApiProject project = new PrestoClientApiProject(user);

  if (project.Open(m_Options.Project) == ResponseValue.Ok)
  {
    // Operaciones sobre la obra (PrestoClientApiDataBaseOp, etc.)

    project.Close();
  }

  user.Logout();
}
```

## 3. Configurar los argumentos

Editar `Properties/launchSettings.json` con los datos reales del servidor, instancia, usuario, contraseña y obra para poder depurar desde Visual Studio.

## 4. Compilar y ejecutar

```
dotnet build
dotnet run -- -s URL/webapi -i INSTANCIA -u USUARIO -p CONTRASEÑA -j "Obra para pruebas.Presto"
```

Al terminar, la aplicación muestra el tiempo total de ejecución y espera a que se pulse una tecla.

---

# 👨‍💻 Requisitos

* .NET 8 SDK
* Visual Studio 2022 o cualquier entorno compatible con .NET 8
* Acceso a un servidor con **Presto Web API** (Presto Cloud)
* Credenciales válidas

Dependencias NuGet (se restauran automáticamente):

* `CommandLineParser` 2.9.1
* `Newtonsoft.Json` 13.0.4

---

# 📄 Licencia

Publicado bajo **The Unlicense** (dominio público).
Puedes adaptarlo y reutilizarlo según tus necesidades.
