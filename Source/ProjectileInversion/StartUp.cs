using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ProjectileInversion;

[StaticConstructorOnStartup]
public static class StartUp
{
    public static readonly List<TraitDef> ValidTraitDefs;
    public static readonly bool UnlimitedSkillPossible;

    private static readonly FieldInfo cachedTotallyDisabledField =
        typeof(SkillRecord).GetField("cachedTotallyDisabled", BindingFlags.NonPublic | BindingFlags.Instance);

    private static readonly FieldInfo cachedPermanentlyDisabledField =
        typeof(SkillRecord).GetField("cachedPermanentlyDisabled", BindingFlags.NonPublic | BindingFlags.Instance);

    static StartUp()
    {
        new Harmony("net.papaz.projectileinversion").PatchAll(Assembly.GetExecutingAssembly());
        ValidTraitDefs = [];
        foreach (var traitDef in DefDatabase<TraitDef>.AllDefsListForReading.Where(t =>
                     t.HasModExtension<ProjectileInversion_ModExtension>()))
        {
            ValidTraitDefs.Add(traitDef);
        }

        var skillRecord = new SkillRecord
        {
            levelInt = 100
        };
        cachedPermanentlyDisabledField?.SetValue(skillRecord, BoolUnknown.False);
        cachedTotallyDisabledField?.SetValue(skillRecord, BoolUnknown.False);

        UnlimitedSkillPossible = skillRecord.GetLevel(false) != 20;

        Log.Message(
            $"[Rebound]: Added {ValidTraitDefs.Count} traits as rebound-traits. {string.Join(", ", ValidTraitDefs)}");
    }
}