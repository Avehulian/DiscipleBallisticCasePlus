using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace DiscipleBallisticCasePlus;

[Injectable (TypePriority = OnLoadOrder.PostLoad + 1)]
public class DiscipleBallisiticCasePlus(TemplateTable templateTable, ISptLogger<DiscipleBallisiticCasePlus> logger) : IOnLoad
{
    private MongoId[] _mongoIds =
    [
        ItemTpl.ARMOREDEQUIPMENT_OPSCORE_SLAAP_ARMOR_HELMET_PLATE_TAN,
        ItemTpl.ARMOREDEQUIPMENT_TEAM_WENDY_EXFIL_EAR_COVERS_BLACK,
        ItemTpl.ARMOREDEQUIPMENT_TEAM_WENDY_EXFIL_EAR_COVERS_COYOTE_BROWN,
        ItemTpl.ARMOREDEQUIPMENT_TEAM_WENDY_EXFIL_BALLISTIC_FACE_SHIELD_BLACK,
        ItemTpl.ARMOREDEQUIPMENT_TEAM_WENDY_EXFIL_BALLISTIC_FACE_SHIELD_COYOTE_BROWN,
        ItemTpl.ARMOREDEQUIPMENT_ALTYN_HELMET_FACE_SHIELD,
        ItemTpl.ARMOREDEQUIPMENT_RYST_FACE_SHIELD,
        ItemTpl.ARMOREDEQUIPMENT_MASKA1SCH_FACE_SHIELD_KILLA_EDITION,
        ItemTpl.ARMOREDEQUIPMENT_MASKA1SCH_FACE_SHIELD_OLIVE_DRAB,
        ItemTpl.ARMOREDEQUIPMENT_KOLPAK1S_FACE_SHIELD,
        ItemTpl.ARMOREDEQUIPMENT_LSHZ2DTM_FACE_SHIELD,
        ItemTpl.ARMOREDEQUIPMENT_NPP_KLASS_TOR2_HELMET_FACE_SHIELD,
        ItemTpl.ARMOREDEQUIPMENT_OPSCORE_FAST_VISOR,
        ItemTpl.ARMOREDEQUIPMENT_OPSCORE_FAST_MULTIHIT_BALLISTIC_FACE_SHIELD,
        ItemTpl.ARMOREDEQUIPMENT_KIVERM_FACE_SHIELD,
        ItemTpl.ARMOREDEQUIPMENT_CRYE_PRECISION_AIRFRAME_EARS,
        ItemTpl.ARMOREDEQUIPMENT_CRYE_PRECISION_AIRFRAME_CHOPS,
        ItemTpl.ARMOREDEQUIPMENT_OPSCORE_FAST_SIDE_ARMOR,
        ItemTpl.ARMOREDEQUIPMENT_OPSCORE_FAST_GUNSIGHT_MANDIBLE,
        ItemTpl.ARMOREDEQUIPMENT_TACKEK_HEAVY_TROOPER_MASK_FOR_OPSCORETYPE_HELMETS,
        ItemTpl.ARMOREDEQUIPMENT_DIAMOND_AGE_NEOSTEEL_HELMET_BALLISTIC_MANDIBLE,
        ItemTpl.ARMOREDEQUIPMENT_DIAMOND_AGE_BASTION_HELMET_ARMOR_PLATE,
        ItemTpl.ARMOREDEQUIPMENT_VULKAN5_HELMET_FACE_SHIELD,
        ItemTpl.ARMOREDEQUIPMENT_ZSH12M_FACE_SHIELD,
        ItemTpl.FACECOVER_DEATH_SHADOW_LIGHTWEIGHT_ARMORED_MASK,
        ItemTpl.FACECOVER_ATOMIC_DEFENSE_CQCM_BALLISTIC_MASK_DEMON,
        ItemTpl.FACECOVER_ATOMIC_DEFENSE_CQCM_BALLISTIC_MASK_EL_DA_DE_MUERTOS,
        ItemTpl.FACECOVER_ATOMIC_DEFENSE_CQCM_BALLISTIC_MASK_SCARS,
        ItemTpl.FACECOVER_ATOMIC_DEFENSE_CQCM_BALLISTIC_MASK_SKULL,
        ItemTpl.FACECOVER_ATOMIC_DEFENSE_CQCM_BALLISTIC_MASK_SMILE,
        ItemTpl.FACECOVER_ATOMIC_DEFENSE_CQCM_BALLISTIC_MASK_STOP_ME,
        ItemTpl.FACECOVER_ATOMIC_DEFENSE_CQCM_BALLISTIC_MASK_TARGET,
        ItemTpl.FACECOVER_ATOMIC_DEFENSE_CQCM_UP_ARMORED_BALLISTIC_MASK_BLACK,
        ItemTpl.FACECOVER_GLORIOUS_E_LIGHTWEIGHT_ARMORED_MASK,
        ItemTpl.FACECOVER_SHATTERED_LIGHTWEIGHT_ARMORED_MASK
    ];
    
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var itemsdb = templateTable.Items;
        if (!itemsdb.TryGetValue(ItemTpl.CONTAINER_BALLISTIC_PLATE_CASE, out var item)) return Task.CompletedTask;
        var props = item.Properties;
        var grids = props!.Grids;
        if (grids == null) return Task.CompletedTask;
        var grid = grids.FirstOrDefault();
        var filters = grid?.Properties?.Filters;
        if (filters == null) return Task.CompletedTask;
        var filter = filters.FirstOrDefault();
        if (filter == null || filter.Filter == null)
        {
            logger.Warning("[BCP] Ballistic plate case filter not found; no items were added.");
            return Task.CompletedTask;
        }

        logger.Info("[BCP] Adding items to ballistic case filter...");
        var listed = 0;
        foreach (var id in _mongoIds)
        {
            filter.Filter.Add(id);
            listed++;
        }

        // Allow every face cover that provides armor (armor class > 0). Scanning the db instead of
        // hardcoding picks up armored masks added by game updates automatically.
        var armoredFaceCovers = 0;
        foreach (var (id, template) in itemsdb)
        {
            if (template.Parent != BaseClasses.FACE_COVER) continue;
            if ((template.Properties?.ArmorClass ?? 0) <= 0) continue;
            filter.Filter.Add(id);
            armoredFaceCovers++;
        }

        logger.Info($"[BCP] ... done. Filter has {filter.Filter.Count} entries ({listed} from the item list, {armoredFaceCovers} armored face covers).");
        return Task.CompletedTask;
    }
}