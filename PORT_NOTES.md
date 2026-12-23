# DiscipleBallisticPlateCasePlus — Port Notes

Port of **DiscipleBallisticPlateCasePlus** (`com.disciples.ballisticcaseplus`), originally by
**RepublicanJesus**, maintained by **Avehulian**.

- **1.5.0** — retargeted to the SPT 5.0.0 (SPTushonka) release; verified against a live install.
- **1.4.0** — re-ported to SPT 5.0.0 (SPTushonka) with a data-driven, wipe-proof filter.
- **1.3.0** — SPT 4.1.6 port.
- **1.2.0** — SPT 5.0 (SPTushonka) port (curated list + armored face-cover scan).

## 1.5.0 — SPT 5.0.0 release

1.4.0 was built against the `5.0.0-pre.202612181427` packages. SPT 5.0.0 has since shipped as a
stable release (`SPTarkov.Server.Core 5.0.0-RELEASE+6f2bddd.20261222`, client `1.3.5.1.48982`), so
the project now targets the matching stable packages:

| Concern | Value |
|---|---|
| Packages | `SPTushonka.Common` / `SPTushonka.DI` / `SPTushonka.Server.Core` **5.0.0** |
| Feed | `https://nuget.sp-tushonka.com/v3/index.json` (pinned by `nuget.config` source mapping) |
| Target framework | `net10.0` |
| SPT version range | `~5.0.0` |

There were no API changes between the pre-release and the release that affect the mod — it still
compiles with 0 warnings/0 errors — but the reference assemblies now match the shipped server
exactly, so the mod loads without any binding surprises.

New in this version:

- `nuget.config` pins `SPTushonka.*` to the Single Player Tushonka feed, so a machine-wide feed
  cannot shadow the packages with a differently-versioned build.
- `CopyLocalLockFileAssemblies=false`: the output folder holds only the mod DLL, never the SPT
  assemblies the server already ships.
- The **Glorious E** and **Shattered** masks from the original 4.x item list are added explicitly
  again. The 1.0 item data reports `armorClass = 0` for them, so the data-driven scan alone would
  have dropped items the old mod supported. Filter is now **1 → 103 entries**
  (100 armored items + 2 legacy masks + the `ArmorPlate` base class).

Verified against a real install: server starts, loader reports
`Mod: DiscipleBallisticCasePlus version: 1.5.0 (...) loaded`, and the load hook logs
`[BCP] ... done. Filter has 103 entries (102 items added).`

## 1.4.0 — SPT 5.0.0, data-driven filter

Targeted the SPT 5.0.0 `BLEEDINGEDGEMODS` server build (`SPTushonka.*`, assembly version
`5.0.0.0`, .NET 10).

### API surface (verified by reflection on the shipped DLLs)

| Concern | Value |
|---|---|
| Packages | `SPTushonka.Common/DI/Server.Core` (`5.0.0-pre.*`, assembly version `5.0.0.0`) |
| Target framework | `net10.0` |
| Metadata | `IModMetadata` interface (incl. `HasPrepatcher`; no `IsBundleMod`) |
| SPT version range | `~5.0.0` |
| Load hook | `IOnLoad.OnLoadAsync(CancellationToken)` |
| Load stage | `OnLoadOrder.PostLoad + 1` |
| Item DB access | injected `TemplateTable.Items` |
| Logger | `SPTarkov.Common.Models.Logging.ISptLogger` |
| `ItemTpl` / `BaseClasses` | `SPTarkov.Server.Core.Models.Enums` |
| Grid filter type | `HashSet<MongoId>` |

### Why the hard-coded item list was removed

SPT 5.0.0 rebased item TPL names on the live naming scheme and split the old
`ARMOREDEQUIPMENT_*` / `FACECOVER_*` constants into granular categories
(`FACESHIELDS_*`, `BALLISTICMASK_*`, `BUILTININSERTS_*`, `PLATES_*`, …), and several previously
"armored" cosmetic masks (Glorious E, Shattered) now report `armorClass = 0`. A hard-coded list
would have to be rewritten every wipe and would silently drop items.

Instead the mod now:

1. Looks up `ItemTpl.CONTAINER_BALLISTIC_PLATE_CASE` (`67600929bd0a0549d70993f6`).
2. Ensures the `BaseClasses.ARMOR_PLATE` entry is present (armor plates).
3. Walks `TemplateTable.Items` and, for every item with `ArmorClass > 0` whose parent chain
   reaches `BaseClasses.HELMET_GEAR` or `BaseClasses.FACE_COVER`, adds the item's TPL to the
   case filter. Parent-chain walking picks up sub-categories such as `FaceShields`,
   `HelmetArmor`, `HelmetCover` and `BallisticMask`.

### Result on the shipped 5.0.0 database

- `ArmorPlate`: 424 armored items (already accepted via the base-class entry)
- `HelmetGear`: 79 armored items (face shields, ear covers, mandibles, side armor, …)
- `FaceCover`: 21 armored items (ballistic masks, welding masks, boss mask, …)
- Filter: **1 → 101 entries** (100 specific armored items + the `ArmorPlate` base class)

Two dev-only balaclavas (`balaclava_development`, `test_balaclava`, armor class 10) are also
matched; they are unobtainable in normal play and harmless in the filter.

## Verification

- Builds with **0 errors / 0 warnings** against `SPTushonka.* 5.0.0` (.NET 10).
- Output DLL references `SPTarkov.Server.Core/Common/DI, Version=5.0.0.0`, matching the shipped
  runtime assemblies, so the mod loader accepts it.
- Smoke-tested on the actual SPT 5.0.0 install (library: `SPTarkov.Server.Core
  5.0.0-RELEASE+6f2bddd.20261222`): the server starts and the load hook runs:
  `[BCP] ... done. Filter has 103 entries (102 items added).`
