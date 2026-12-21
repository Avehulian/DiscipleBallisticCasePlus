using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace DiscipleBallisticCasePlus;

[Injectable (TypePriority = OnLoadOrder.PostLoad + 1)]
public class DiscipleBallisiticCasePlus(TemplateTable templateTable, ISptLogger<DiscipleBallisiticCasePlus> logger) : IOnLoad
{
    /// <summary>
    /// Base classes whose armored members belong in the plate case. Items are matched by walking
    /// their parent chain, so sub-categories (e.g. <c>FaceShields</c> and <c>HelmetArmor</c> under
    /// <c>HelmetGear</c>, or <c>BallisticMask</c> under <c>FaceCover</c>) are picked up too.
    /// </summary>
    private static readonly HashSet<MongoId> ArmoredCategoryScan =
    [
        BaseClasses.HELMET_GEAR, // face shields, ear covers, mandibles, side armor, helmet covers, ...
        BaseClasses.FACE_COVER   // armored masks / face covers
    ];

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var itemsDb = templateTable.Items;
        if (!itemsDb.TryGetValue(ItemTpl.CONTAINER_BALLISTIC_PLATE_CASE, out var caseItem))
        {
            logger.Warning("[BCP] Ballistic plate case item not found; no items were added.");
            return Task.CompletedTask;
        }

        var filter = caseItem.Properties?.Grids?.FirstOrDefault()?.Properties?.Filters?.FirstOrDefault();
        if (filter?.Filter == null)
        {
            logger.Warning("[BCP] Ballistic plate case filter not found; no items were added.");
            return Task.CompletedTask;
        }

        logger.Info("[BCP] Adding armored gear to ballistic case filter...");

        // Armor plates are already accepted by the vanilla case via this base-class entry; adding it
        // again is a harmless no-op and keeps plates working if the base filter ever changes.
        filter.Filter.Add(BaseClasses.ARMOR_PLATE);

        var added = 0;
        foreach (var (id, template) in itemsDb)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Only consider gear that actually provides protection.
            if ((template.Properties?.ArmorClass ?? 0) <= 0) continue;

            // ...and only if it belongs to one of the armored categories above.
            if (!IsInCategory(template.Parent, itemsDb, ArmoredCategoryScan)) continue;

            if (filter.Filter.Add(id)) added++;
        }

        logger.Info($"[BCP] ... done. Filter has {filter.Filter.Count} entries ({added} armored items added).");
        return Task.CompletedTask;
    }

    /// <summary>
    /// Walks up the item parent chain and reports whether any ancestor is one of
    /// <paramref name="categories"/>. The chain terminates at the empty root id, which is not a
    /// key in the item database.
    /// </summary>
    private static bool IsInCategory(MongoId parentId, IReadOnlyDictionary<MongoId, TemplateItem> items, HashSet<MongoId> categories)
    {
        var current = parentId;

        // Guard against malformed data / accidental cycles.
        for (var depth = 0; depth < 32; depth++)
        {
            if (!items.TryGetValue(current, out var node)) return false;
            if (categories.Contains(current)) return true;
            current = node.Parent;
        }

        return false;
    }
}