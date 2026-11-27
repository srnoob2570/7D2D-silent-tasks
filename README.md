# Silencio en tareas

Mod de cliente para **7 Days to Die** que silencia la caída y el golpeo de árboles, los cofres y las estaciones de crafteo. Los zombies, el combate, las voces y el ruido que atrae a la IA siguen igual.

## Requisitos

- 7 Days to Die con EAC desactivado.
- `0_TFP_Harmony` en `Mods/` (viene con el juego).
- No requiere instalar nada en el servidor. Es un mod solo de cliente.

## Instalación

```bash
./scripts/build.sh
./scripts/install.sh
```

`install.sh` crea un enlace simbólico desde `~/.local/share/7DaysToDie/Mods/SilencioTareas` a la carpeta del repositorio. Así puedes editar `blocked-sounds.txt` y recompilar sin copiar archivos a mano. Si prefieres una instalación normal, copia la carpeta `SilencioTareas/` a `Mods/` después de compilar.

Reinicia el juego con EAC desactivado. La estructura instalada debe quedar así:

```text
Mods/
└── SilencioTareas/
    ├── ModInfo.xml
    ├── SilencioTareas.dll
    └── blocked-sounds.txt
```

## Configuración

Edita `SilencioTareas/blocked-sounds.txt`:

- Un nombre de `SoundDataNode` por línea.
- Sin ruta ni extensión.
- No distingue mayúsculas.
- Las líneas que empiezan por `#` se ignoran.
- Reinicia el juego después de cambiar la lista.

La lista por defecto cubre árboles, estaciones y contenedores. Deja fuera puertas, UI, combate, zombies, voces y música. El archivo incluye líneas comentadas para añadir los golpes de hacha o la destrucción de bloques de madera si los quieres silenciar también.

Si el archivo no existe, el DLL usa una lista interna equivalente.

## Cómo funciona

El mod engancha con Harmony los dos métodos `Audio.Manager.Play` (el de posición y el de entidad) y los dos `Audio.Manager.PlayInsidePlayerHead` (sonidos dentro de la cabeza, como los clics de crafteo). Antes de que el juego cargue el clip, comprueba el nombre del sonido; si está en la lista, omite la reproducción.

La señal de ruido para la IA se conserva en `Play`: el prefijo llama a `Audio.Manager.SignalAI` con el nombre original antes de bloquear el audio. Abrir un cofre o talar un árbol sigue haciendo el mismo ruido para los zombies, solo que tú no lo oyes.

Esto también explica por qué un modlet XML no bastaba en un servidor remoto: el servidor envía su propio `sounds.xml` al conectarse y pisa el del cliente. Harmony actúa después de esa configuración, así que funciona con el `sounds.xml` que use el servidor.

## Comprobar

En el log del juego (`~/.local/share/7DaysToDie/logs/output_log_client__*.txt`) deben aparecer líneas como:

```text
[SilencioTareas] Lista cargada: .../blocked-sounds.txt (88 sonidos).
[SilencioTareas] Silenciado: open_chest
[SilencioTareas] Activo (88 sonidos bloqueados).
```

La línea `Silenciado:` aparece una sola vez por sonido, la primera vez que se reproduce. Sirve para confirmar que el nombre de la lista coincide con el que usa el juego.

## Compilar y probar

Requiere `mcs` (Mono) y una instalación local del juego:

```bash
./scripts/build.sh   # compila SilencioTareas/SilencioTareas.dll
./scripts/test.sh    # prueba el filtro y el lector de la lista
```

El build usa `Assembly-CSharp.dll`, `LogLibrary.dll`, `0Harmony.dll` y los módulos de Unity de la instalación local. Si el juego está en otra ruta:

```bash
GAME_DIR="/ruta/a/7 Days To Die" ./scripts/build.sh
```

## Estructura

```text
.
├── SilencioTareas/          # carpeta que se instala en Mods/
│   ├── ModInfo.xml
│   ├── SilencioTareas.dll
│   └── blocked-sounds.txt
├── src/
│   ├── SilencioTareas.cs    # mod, parches Harmony
│   └── SoundFilter.cs       # lista y normalización de nombres
├── scripts/
│   ├── build.sh
│   ├── install.sh
│   └── test.sh
├── tests/
│   └── SoundFilterTests.cs
├── CHANGELOG.md
└── README.md
```

`ModInfo.xml`, el DLL y la lista deben quedar en la raíz de `SilencioTareas/`: el cargador de mods solo busca DLLs en ese nivel.

## Limitaciones

- Cubre `Audio.Manager.Play` y `PlayInsidePlayerHead`. Los clips de UI que se reproducen directamente con `PlayXUiSound` no usan nombres de `SoundDataNode` y no se pueden filtrar por esta lista.
- Requiere EAC desactivado en el cliente.
- Pendiente de probar en una partida real.
