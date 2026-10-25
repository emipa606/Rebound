# GitHub Copilot Instructions for Rebound (Continued) Mod

## Mod Overview and Purpose
Rebound (Continued) is an update of the AKreedz mod for RimWorld. It introduces a new trait called "Sword Master" that automatically appears when a pawn reaches a Melee skill of 20. The mod allows bullets to be rebounded by melee-wielding pawns, with the rebound chance determined by their Melee skill. It also includes support for customizable settings and translations.

## Key Features and Systems
- **Sword Master Trait:** Automatically added to pawns with a Melee skill of 20.
- **Rebound Mechanics:** Bullets can be rebounded with a chance based on the pawn's Melee skill.
- **Weapon Durability:** Rebound actions cause weapon durability damage, with weapons being thrown to the ground when durability reaches 1.
- **Settings:** Customizable settings for rebound chance, weapon damage, and block mechanics.
- **Support for Mod Extensions:** Any trait can be a rebound trait through mod extensions.
- **Customizable Trait Learning Levels:** Adjusts the level at which traits are learned.
- **CE Support:** Compatibility with CE (Colonization Enhanced).

## Coding Patterns and Conventions
- **Harmony Patching:** The mod uses Harmony for patching vanilla RimWorld methods.
- **C# Classes and Methods:** All custom functionality is encapsulated in C# classes and methods.
- **XML Definitions:** XML files are used for defining traits and other mod-specific content.

## XML Integration
The mod uses XML files for defining new content such as traits. The main XML files are:
- `Traits_PI.xml`: Defines the new Sword Master trait.
- `AddInversionToTrait.xml`: Patches to add inversion capabilities to traits.

## Harmony Patching
Harmony is used to patch vanilla RimWorld methods to integrate the mod's functionality. Key patches include:
- `SkillRecord_Learn`: Postfix patch to add the Sword Master trait when a pawn reaches a Melee skill of 20.
- `BulletCE_Impact`: Prefix patch to handle bullet rebound logic.
- `CEAPI`: Methods for checking projectile inversion and weapon durability.

## Suggestions for Copilot
1. **Harmony Patching:** When suggesting code snippets, provide examples of Harmony patches similar to those used in the mod.
2. **XML Definitions:** When suggesting XML content, refer to the existing `Traits_PI.xml` and `AddInversionToTrait.xml` files for structure and naming conventions.
3. **C# Classes and Methods:** When suggesting C# code, follow the existing class and method structures, ensuring that new methods are properly encapsulated within their respective classes.
4. **Durability and Rebound Logic:** When suggesting logic for rebounding bullets and handling weapon durability, provide examples based on the existing `BulletCE_Impact` and `CEAPI` classes.
5. **Settings and Configuration:** When suggesting settings and configuration options, refer to the existing settings in the mod and ensure they follow the same pattern and naming conventions.

## Example Usage
### Harmony Patch Example
csharp
using HarmonyLib;
using Verse;

public class SkillRecord_Learn
{
    [HarmonyPostfix]
    public static void Postfix(SkillRecord __instance, SkillDef skill, ref int xpChange)
    {
        if (skill == SkillDefOf.Melee && __instance.Level == 20)
        {
            __instance.pawn.story.traits.GainTrait(new Trait(TraitDefOf.PI_SwordMaster, 1));
        }
    }
}


### XML Definition Example
xml
<TraitDef name="PI_SwordMaster" label="Sword Master" description="A master of the sword who can deflect bullets." category="Skill" defName="PI_SwordMaster">
    <degreeDatas>
        <li degree="0" label="Sword Master" description="You can deflect bullets with your sword." />
    </degreeDatas>
</TraitDef>


### C# Class Example
csharp
public class CERebound
{
    public CERebound()
    {
        // Constructor logic
    }

    public void CERebound()
    {
        // Main logic
    }
}


By following these guidelines, GitHub Copilot can provide relevant and consistent suggestions for your Rebound (Continued) mod development.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

