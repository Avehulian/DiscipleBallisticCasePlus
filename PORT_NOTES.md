# DiscipleBallisticPlateCasePlus — Port Notes

Port of **DiscipleBallisticPlateCasePlus** (`com.disciples.ballisticcaseplus`), originally by
**RepublicanJesus**, maintained by **Avehulian**.

- **1.4.0** — re-ported to SPT 5.0.0 (SPTushonka) with a data-driven, wipe-proof filter.
- **1.3.0** — SPT 4.1.6 port.
- **1.2.0** — SPT 5.0 (SPTushonka) port (curated list + armored face-cover scan).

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

- Builds with **0 errors / 0 warnings** against `SPTushonka.* 5.0.0-pre.202612181427` (.NET 10).
- Output DLL references `SPTarkov.Server.Core/Common/DI, Version=5.0.0.0`, matching the shipped
  runtime assemblies, so the mod loader accepts it.
- Smoke-tested on the actual SPT 5.0.0 install: the server starts and the load hook runs:
  `[BCP] ... done. Filter has 101 entries (100 armored items added).`
