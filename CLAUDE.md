# Chameleon: working rules

* **Always ship the plug-in binaries.** After any change to the code or project files, run
  `dotnet build -c Release`. It copies the Rhino 9 build to `dist/Rhino9/Chameleon.rhp` and the
  Rhino 8 build to `dist/Chameleon.rhp`. Commit **both** updated files in the same commit as the
  code change. The user installs new versions by pulling or downloading these files, so they must
  never lag behind the source.
* Don't move `dist/Chameleon.rhp` (Rhino 8) or `dist/Rhino9/Chameleon.rhp` (Rhino 9). Rhino loads
  the plug-in from the path it was installed from, so moving either file breaks existing installs.
* The Rhino 9 build (`net8.0`) compiles against RhinoCommon 9 and the Rhino 8 builds against
  RhinoCommon 8. A change must build cleanly for all three targets.
* Bump `<Version>` in `Chameleon.csproj` for each user-facing change.
* Keep `README.md` in sync with commands, options and layer names.
* The plug-in can't be run in the cloud container (there's no Rhino there). Compile-check against
  RhinoCommon, and say plainly that a change hasn't been tested in Rhino.
