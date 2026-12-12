# Resources

Most files in this folder are checked into the repository as-is (icons, pictures).

Three files are **not** committed and must be added manually before building the editor:

- `Game.exe`
- `SDL2.dll`
- `SDL2_mixer.dll`

These are the compiled game engine (built from the separate `Game/Source` project, an
SDL2-based raycasting engine) and its runtime dependencies. The editor embeds all three
as resources and writes them next to `game.pak` whenever you use **Game > Create Game**,
so a game the editor produces can run standalone.

## How to get them

1. Build the engine project in `Game/Source` (see its own `BUILD.md`).
2. Copy the resulting `Game.exe`, `SDL2.dll`, and `SDL2_mixer.dll` into this folder,
   overwriting nothing else here.
3. Build the editor as usual.

Without these three files present, the editor project will fail to build (they are
referenced directly as embedded resources in `RaycastingGameMaker.csproj`).
