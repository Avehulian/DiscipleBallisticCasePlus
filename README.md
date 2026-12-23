# DiscipleBallisticPlateCasePlus — SPT 5.0.0

SPT server mod that makes the **Ballistic Plate Case** (`item_container_plates`) accept armor
plates, helmet attachments and armored face covers — the gear a "plate case" should obviously
hold.

Server-only mod (no client plugin). Ported from the
[original SPT 4.x mod](https://gitlab.com/disciples-spt/discipleballisticplatecaseplus) by
**RepublicanJesus**, maintained by **Avehulian**.

## What gets added to the case

The mod is **data-driven**: at server start it walks the item database and allows anything that

1. provides protection (`ArmorClass > 0`), and
2. belongs to an armored category:
   - **Armor plates** — `ArmorPlate`
   - **Helmet attachments** — `HelmetGear` (face shields, ear covers, mandibles, side armor,
     helmet covers, gunsight mandibles, AirFrame ears/chops, …)
   - **Armored face covers / masks** — `FaceCover` (all ballistic masks, welding masks, the
     Black Knight boss mask, …)

Because it is matched by category and armor value instead of a hard-coded item list, it keeps
working across wipes and game updates and automatically picks up new armored gear.

Two masks from the original hand-written list — the **Glorious E** and **Shattered** lightweight
armored masks — are still added explicitly: the live 1.0 item data reports `armorClass = 0` for
them, but they remain heavy "armored mask" gear, so the mod keeps accepting them exactly like the
SPT 4.x version did.

On the SPT 5.0.0 database this adds **102 items** (79 helmet attachments + 21 armored face covers
+ the two legacy masks); the case filter goes from 1 to 103 entries. It includes the classic gear
the original mod listed, e.g.:

- **Face shields / visors**: Altyn, Rys-T, Maska-1SCh (Killa, VIDA), Kolpak-1S, LShZ-2DTM,
  NPP Klass Tor-2, Vulkan-5, ZSh-1-2M, Ops-Core FAST visor, K1C shield, Kiver-M
- **Helmet attachments**: Team Wendy Exfil ear covers + face shields + mandibles, Crye Precision
  AirFrame ears/chops, Ops-Core FAST side armor + gunsight mandible, Galvion mandibles,
  Gentex SLAAP, Neosteel mandibles/aventails, TAC-KEK heavy trooper
- **Armored masks / face covers**: Atomic Defense CQCM ballistic masks (all variants), welding
  masks (Kill, Gorilla, Minotaur), Black Knight boss mask, strikeball bp2 masks

## Installation (SPT 5.0.0)

1. Download the release zip (`DiscipleBallisticCasePlus_v1.5.0.zip`).
2. Extract it into your SPT folder so the DLL ends up at:

   ```
   SPT_Runtime/user/mods/Avehulian-DiscipleBallisticCasePlus/DiscipleBallisticCasePlus.dll
   ```

3. Start the server. The console/log should show:

   ```
   [BCP] Adding armored gear to ballistic case filter...
   [BCP] ... done. Filter has 103 entries (102 items added).
   ```

   (The count will grow if other mods also add items to the case.)

No client-side installation is needed — this is a server-only mod.

## Building from source

Requires the .NET 10 SDK. The `SPTushonka.*` server packages come from the Single Player Tushonka
feed (`https://nuget.sp-tushonka.com/v3/index.json`), which the repository's `nuget.config` already
routes them to:

```
dotnet build DiscipleBallisticCasePlus/DiscipleBallisticCasePlus.csproj -c Release
```

The DLL lands in
`DiscipleBallisticCasePlus/bin/Release/DiscipleBallisticCasePlus/DiscipleBallisticCasePlus.dll`.

## Compatibility

- SPT 5.0.0 (SPTushonka) — mod metadata targets `~5.0.0`
- Built against `SPTushonka.Common` / `SPTushonka.DI` / `SPTushonka.Server.Core` **5.0.0**
  (assembly version `5.0.0.0`), the same assemblies the shipped server loads

## License

MIT — see [LICENSE](LICENSE)
