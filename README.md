# GodotNeos

## Building

1. Clone the repo into a folder

2. Extract [GodotNeosPatcher.zip](https://github.com/Frozenreflex/GodotNeos/files/9995811/GodotNeosPatcher.zip) into the same root folder, so the two projects are side by side

2.1 If your Neos installation is in a different location, add it to the csproj files of both GodotNeos and GodotNeosPatcher

3. ``dotnet build`` GodotNeosPatcher

4. ``dotnet build`` GodotNeos, or build within Godot's menu

5. On Windows, all native library .dlls should be copied into the build output folder, and no errors should occur from missing libraries. On Linux, since Mono doesn't load .so's from the working directory, the ``LD_LIBRARY_PATH`` environment variable must be set, either from a launch script with the Godot executible, or set within the IDE's debugger environment variables

## Information

This project uses the Godot 4 Beta as of now, and will use the Godot 4 Release when it comes out

If you run the project within the editor, you MUST restart the editor between every run or it will crash

This is because Godot 4 uses collectible assemblies to reload C# assemblies in the editor, but Harmony and MonoMod.Common don't support being loaded in a collectible assembly yet. GodotNeosPatcher loads them into a non-collectible assembly, but a side effect is that Godot will crash.

If you don't need to edit the base scene or use the scene inspectors, it's recommended to use an external debugger in an IDE like Rider
