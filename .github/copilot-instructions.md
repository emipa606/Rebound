# GitHub Copilot Instructions for Rebound (Continued)

## Mod Overview and Purpose

Rebound (Continued) is an update to the AKreedz mod, adding new features and improvements to the RimWorld game. The mod introduces a new trait called "Sword Master" and enhances the ability to rebound bullets, making melee combat more dynamic and strategic.

## Key Features and Systems

### New Trait: Sword Master
- **Automatic Addition**: The "Sword Master" trait is automatically added to pawns when their melee skill reaches 20.
- **Natural Chance**: Pawns can also obtain this trait through random occurrence with a low probability.

### Bullet Rebounding
- **Melee Weapon Requirement**: Pawns must have a melee weapon to rebound bullets.
- **Player Pawns**: Player-pawns must be drafted to rebound bullets.
- **Rebound Chance Calculation**: The rebound chance is calculated as 0.5 * (Melee Skill / 10).
- **Targeted Projectiles Only**: Only projectiles that would have hit the pawn can be rebounded.
- **Weapon Durability**: Rebounding bullets has a chance to damage the weapon's durability.
- **Durability Threshold**: At 1 durability, the weapon is thrown to the ground to prevent destruction.
- **Speed Limit**: Projectiles that are too fast cannot be rebounded, with a configurable speed limit in settings.

### Additional Features
- **Trait Value Support**: Added support for trait values.
- **Traditional Chinese Translation**: Added thanks to shiuanyue.
- **Projectile Blocking Setting**: Added a setting to block projectiles.
- **Trait Learning Level Setting**: Added a setting to change the level where the trait is learned.
- **CE Support**: Added support for CE (Community Expanded).
- **Custom Rebound Traits**: Any trait can be a rebound trait by adding a mod extension.
- **Melee Combat Rebound Disable**: Added a setting to disable rebound chance during melee combat.
- **Weapon Damage and Base Rebound Chance Settings**: Added settings for weapon damage and base rebound chance.

## Coding Patterns and Conventions

- **Namespaces**: Use clear and descriptive namespaces to organize code.
- **Code Comments**: Provide clear and concise comments for complex logic.
- **Error Handling**: Implement robust error handling and logging for debugging.
- **Performance Optimization**: Optimize code for performance, especially for frequently executed methods.
- **Code Reusability**: Utilize inheritance and interfaces to promote code reusability.
- **Modular Design**: Structure the mod into modular components for easier maintenance and updates.

## XML Integration

### Defs XML Files
- **TraitDef**: Define new traits using the `TraitDef` XML structure.
- **Patch XML Files**: Use Harmony patch XML files to modify existing game behavior.

### Example XML Structure
xml
<TraitDef>
  <defName>SwordMaster</defName>
  <label>Sword Master</label>
  <description>A master of melee combat.</description>
  <frequency>0.05</frequency>
  <isBad>false</isBad>
</TraitDef>


## Harmony Patching

Rebound (Continued) uses Harmony to patch existing game code for additional functionality. Harmony allows developers to modify the game's behavior without altering the original source code.

### Key Harmony Patches
- **StartUp**: Initialize mod settings and configurations.
- **SkillRecord_Learn**: Modify the skill learning process to add the "Sword Master" trait.
- **BulletCE_Impact**: Patch the bullet impact method to handle rebounding logic.
- **CEAPI**: Provide integration with Community Expanded (CE).

### Example Harmony Patch
csharp
[HarmonyPatch(typeof(Projectile), "Impact")]
public static class Patch_Projectile_Impact
{
    public static void Prefix(Projectile __instance)
    {
        // Custom rebound logic
        ReboundLogic(__instance);
    }

    private static void ReboundLogic(Projectile projectile)
    {
        // Implementation of rebound logic
    }
}


## Suggestions for Copilot

### C# Code Snippets
- **Trait Definition**: Define a new trait with necessary properties.
- **Harmony Patch**: Create a Harmony patch to modify an existing method.
- **Rebound Logic**: Implement the logic for bullet rebounding.
- **Mod Settings**: Add settings for mod customization.

### XML Code Snippets
- **TraitDef XML**: Define a new trait in the `TraitDef` XML structure.
- **Patch XML**: Create a Harmony patch XML file to modify existing game behavior.

### Examples

#### Trait Definition
csharp
public class SwordMasterTrait : Trait
{
    public SwordMasterTrait() : base("SwordMaster", "Sword Master")
    {
        // Initialize trait properties
    }
}


#### Harmony Patch
csharp
[HarmonyPatch(typeof(SkillRecord), "Learn")]
public static class Patch_SkillRecord_Learn
{
    public static void Postfix(SkillRecord __instance)
    {
        if (__instance.def == SkillDefOf.Melee && __instance.level >= 20)
        {
            __instance.pawn.health.AddHediff(HediffDefOf.SwordMaster);
        }
    }
}


#### TraitDef XML
xml
<TraitDef>
  <defName>SwordMaster</defName>
  <label>Sword Master</label>
  <description>A master of melee combat.</description>
  <frequency>0.05</frequency>
  <isBad>false</isBad>
</TraitDef>


By following these guidelines, developers can contribute effectively to the Rebound (Continued) mod and enhance the gameplay experience for RimWorld players.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

