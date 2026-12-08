# DiscipleBallisticPlateCasePlus — SPT 4.1.6

SPT server mod that makes the **Ballistic Plate Case** (`item_container_plates_case`) accept
armor plates, helmet attachments and armored face covers — the gear a "plate case" should
obviously hold.

Server-only mod (no client plugin). Ported from the
[original SPT 4.x mod](https://gitlab.com/disciples-spt/discipleballisticplatecaseplus) by
**RepublicanJesus**, maintained by **Avehulian**.

## What gets added to the case

The case filter is extended at server start with the following curated gear (35 items):

- **Helmet plates**: Velocity Systems SLAAP (tan), Diamond Age Bastion plate, Neosteel ballistic mandible
- **Helmet attachments**: Team Wendy Exfil ear covers, Crye Precision AirFrame ears/chops,
  Ops-Core FAST side armor + gunsight mandible, TAC-KEK heavy trooper mask
- **Face shields / visors**: Altyn, Rys-T, Maska-1SCh (Killa Edition, Olive Drab), Kolpak-1S,
  LShZ-2DTM, NPP Klass Tor-2, Vulkan-5, ZSh-12M, Ops-Core FAST visor + multi-hit shield,
  Kiver-M
- **Armored masks / face covers**: Death Shadow, Atomic Defense CQCM (Demon, El Da De Muertos,
  Scars, Skull, Smile, Stop Me, Target, UP Black), Glorious E, Shattered

In addition, **every face cover in the item database that provides armor** (armor class > 0) is
detected automatically at startup and allowed — that covers the armored CQCM variants (Ping,
Blasted Ice, Loui Peeton), the armored Death Shadow bp2 masks (mannequin, rad, lp, demon), the
welding masks (Kill, Gorilla, Minotaur) and the Black Knight boss mask (13 extra items in the
current db), plus anything a future game update adds.

## Installation (SPT 4.1.6)

1. Download the release zip (`DiscipleBallisticCasePlus_v1.3.0.zip`).
2. Extract it into your SPT folder so the DLL ends up at:

   ```
   SPT_Runtime/user/mods/RepublicanJesus-DiscipleBallisticCasePlus/DiscipleBallisticCasePlus.dll
   ```

3. Start the server. The console/log should show:

   ```
   [BCP] Adding items to ballistic case filter...
   [BCP] ... done. Filter has 49 entries (35 from the item list, 13 armored face covers).
   ```

   (The count will grow if other mods also add items to the case.)

No client-side installation is needed — this is a server-only mod.

## Building from source

Requires the .NET 10 SDK. The `SPTarkov.*` server packages come from nuget.org:

```
dotnet build DiscipleBallisticCasePlus/DiscipleBallisticCasePlus.csproj -c Release
```

## Compatibility

- SPT 4.1.6 — mod metadata targets `~4.1.0`

## License

MIT — see [LICENSE](LICENSE)
