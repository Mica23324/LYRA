# Lyra

Ein Unreal-Engine-5.9-Projekt auf Basis des Lyra-Sample-Games. Das Projekt enthaelt Lyra-Spielmodule, Game-Feature-Plugins und eine angepasste Railgun.

## Railgun

- HUD-Icon: `Content/UI/Railgun/T_RailgunIcon`
- HUD-Icon ist als UI-Textur konfiguriert (sRGB, RGBA8, keine Mipmaps).
- Munition: 5 Schuss im Magazin, 0 Ersatzmunition.
- Die Werte liegen im `InventoryFragment_SetStats` von `Plugins/GameFeatures/ShooterCore/Content/Weapons/Railgun/ID_Railgun`.

## Projekt oeffnen

1. Unreal Engine 5.9 installieren.
2. Dieses Repository mit Git LFS klonen und die LFS-Dateien herunterladen:

   ```powershell
   git lfs install
   git clone https://github.com/Mica23324/LYRA.git
   cd LYRA
   git lfs pull
   ```

3. `Lyra.uproject` im Unreal Editor oeffnen. Beim ersten Start kann Unreal Projektdateien erzeugen und C++-Module kompilieren.

## Verzeichnisstruktur

- `Content/` – Projekt-Assets und Benutzeroberflaechen.
- `Plugins/GameFeatures/` – Shooter-, Karten- und weitere Game-Feature-Plugins.
- `Plugins/` – projektbezogene Plugins.
- `Source/` – C++-Module und Target-Konfiguration.
- `Config/` – Unreal-Projekt- und Plattformkonfiguration.
- `Build/` und `Platforms/` – Build- und Plattformdateien.

Generierte Ordner wie `Binaries/`, `Intermediate/`, `DerivedDataCache/` und `Saved/` werden nicht versioniert; Unreal erstellt sie bei Bedarf erneut.

## Lizenzen und Assets

Die vorhandene `LICENSE` gilt nicht fuer Unreal Engine, das Lyra-Sample-Game oder Inhalte von Epic Games, Fab und anderen Drittanbietern. Diese Inhalte bleiben ihren jeweiligen Lizenzen und den geltenden Epic-Lizenzbedingungen unterstellt. Die private Repository-Einstellung aendert diese Bedingungen nicht.
