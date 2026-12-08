# DiscipleBallisticPlateCasePlus — SPT 5.0 (SPTushonka) Port Notes

Port of **DiscipleBallisticPlateCasePlus** (`com.disciples.ballisticcaseplus`) from
SPT 4.x (net9.0) to SPT 5.0 / SPTushonka (net10.0). Version **1.0.0 → 1.2.0**.

## What changed (1.1.0 — the port)

| Area | SPT 4.x | SPT 5.0 |
|---|---|---|
| Target framework | `net9.0` | `net10.0` |
| Packages | `SPTarkov.Common/DI/Server.Core 4.0.1` | `SPTushonka.Common/DI/Server.Core 5.0.0-pre.202609141239` |
| Metadata | `AbstractModMetadata` | `IModMetadata` (interface; `IsBundleMod` → `HasPrepatcher`) |
| SPT version range | `~4.0.0` | `~5.0.0` (required, or the mod loader refuses to load) |
| Load hook | `IOnLoad.OnLoad()` | `IOnLoad.OnLoadAsync(CancellationToken)` |
| Load stage | `OnLoadOrder.PostDBModLoader + 1` | `OnLoadOrder.PostLoad + 1` |
| Item DB access | `DatabaseServer.GetTables().Templates.Items` | injected `TemplateTable.Items` |
| Logger | `SPTarkov.Server.Core.Models.Utils.ISptLogger` | `SPTarkov.Common.Models.Logging.ISptLogger` |
| `ItemTpl` | `SPTarkov.Server.Core.Models.Common` | `SPTarkov.Server.Core.Models.Enums` |
| Grid filter type | `List<MongoId>` | `HashSet<MongoId>` (`.Add` usage unchanged) |

Notes:

- Server package names changed to `SPTushonka.*`, but the namespaces inside the DLLs are still
  `SPTarkov.*`, so no namespace renames were needed beyond the moves above.
- `DatabaseServer` no longer exists; the database tables are injected directly as
  (`TemplateTable`, `GlobalTable`, ...) and are already populated when a mod's load hook runs.
- `OnLoadOrder.Database` / `OnLoadOrder.PostDBModLoader` were removed upstream; `PostLoad` runs
  after DB import and the callback stages, which is all this mod needs.

### Renamed `ItemTpl` constants (same items, new names in 5.0)

| 4.x constant | 5.0 constant | MongoId |
|---|---|---|
| `ARMOREDEQUIPMENT_OPSCORE_SLAAP_ARMOR_HELMET_PLATE_TAN` | `ARMOREDEQUIPMENT_VELOCITY_SYSTEMS_SLAAP_PLATE_TAN` | `5c0e66e2d174af02a96252f4` |
| `FACECOVER_DEATH_SHADOW_LIGHTWEIGHT_ARMORED_MASK` | `FACECOVER_DEATH_SHADOW_MASK` | `6570aead4d84f81fd002a033` |
| `FACECOVER_ATOMIC_DEFENSE_CQCM_UP_ARMORED_BALLISTIC_MASK_BLACK` | `FACECOVER_ATOMIC_DEFENSE_CQCM_BALLISTIC_MASK_BLACK` | `657089638db3adca1009f4ca` |
| `FACECOVER_GLORIOUS_E_LIGHTWEIGHT_ARMORED_MASK` | `FACECOVER_GLORIOUS_E_MASK` | `62a09e08de7ac81993580532` |
| `FACECOVER_SHATTERED_LIGHTWEIGHT_ARMORED_MASK` | `FACECOVER_SHATTERED_MASK` | `5b432b2f5acfc4771e1c6622` |

Small behavioral addition while porting: the mod now logs a warning if the case/filter is missing
instead of silently doing nothing, and the "done" line includes the resulting filter size.

## 1.2.0 — every armored face cover

Added a data-driven pass in `OnLoadAsync`: after the curated `_mongoIds` list, the mod scans
`TemplateTable.Items` for face covers (`Parent == BaseClasses.FACE_COVER`) with `ArmorClass > 0`
and allows them in the case. In the 5.0 db that is 21 armored face covers, 13 of which were not
in the list:

- CQCM ballistic mask variants: arena ping, blasted ice, Loui Peeton (`ballistic_mask_white_lp`)
- Armored Death Shadow bp2 masks: mannequin, rad, lp, g demon (`strikeball_mask_*_bp2`)
- Welding masks: Kill, Gorilla, Minotaur (`welding_*`, armor class 5-6)
- Black Knight boss mask (`mask_boss_blackknight`, armor class 1)

Notes:

- In the 5.0 model `TemplateItemProperties.ArmorClass` is `int?` (`armorClass` in the raw JSON is
  a string, e.g. `"3"`, converted by the server's json settings) — verified via reflection on the
  `SPTushonka.Server.Core` 5.0.0-pre assembly.
- The scan also matches two dev-only balaclavas (`test_balaclava`, `balaclava_development`,
  armor class 10) that exist in the item db. They are unobtainable in normal play, so they are
  harmless in the filter; excluding them would need name-based heuristics.
- Face covers that only *look* armored but have armor class 0 (Death Shadow, Glorious E,
  Shattered, the `bp2` gold/white/grey strikeball masks, ...) are not matched by the scan — the
  ones the mod explicitly listed before stay in via `_mongoIds`.

Result on a fresh 5.0 db: the filter goes from 36 → 49 entries (1 vanilla + 35 list + 13 scan).

## Verification

- Builds with **0 errors / 0 warnings** against `SPTushonka.* 5.0.0-pre.202609141239` (.NET 10).
- Smoke-tested against a live **SPT 5.0.0 BLEEDINGEDGE** server build (ec15a40 / 20260914):
  - mod loader reports `Mod: DiscipleBallisticCasePlus version: 1.2.0 ... targets SPT: ~5.0.0 loaded`
  - load hook executes and the filter update is applied:
    `[BCP] ... done. Filter has 49 entries (35 from the item list, 13 armored face covers).`
    (1 vanilla entry — the `ArmorPlate` base class — plus the 35 listed items and the 13 armored
    face covers found by the scan; matches the raw database analysis of `items.json`).
