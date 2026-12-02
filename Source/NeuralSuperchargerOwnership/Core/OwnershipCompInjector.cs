using NeuralSuperchargerOwnership.Comps;

namespace NeuralSuperchargerOwnership;

// Adds the comps that make neural superchargers ownable to the defs that need them, including
// modded races such as Humanoid Alien Races ones and modded superchargers.
internal static class OwnershipCompInjector
{
    // Gives every humanlike race the comp that tracks which neural supercharger a pawn owns.
    internal static void AddOwnershipComp(IEnumerable<ThingDef> defs)
    {
        foreach (var def in defs)
        {
            if (def.race?.Humanlike != true)
            {
                continue;
            }

            def.comps ??= [];
            if (!def.comps.Any(c => c.compClass == typeof(CompNeuralSuperchargerOwnership)))
            {
                def.comps.Add(
                    new CompProperties { compClass = typeof(CompNeuralSuperchargerOwnership) }
                );
            }
        }
    }

    // Gives every neural supercharger the comp that holds its owner, and shows the owner's name
    // on it.
    internal static void AddAssignableComp(IEnumerable<ThingDef> defs)
    {
        foreach (var def in defs)
        {
            if (def.comps?.Any(c => c is CompProperties_NeuralSupercharger) != true)
            {
                continue;
            }

            def.drawGUIOverlay = true;
            if (!def.comps.Any(c => c.compClass == typeof(CompAssignableToPawn_NeuralSupercharger)))
            {
                def.comps.Add(
                    new CompProperties_AssignableToPawn
                    {
                        maxAssignedPawnsCount = 1,
                        drawAssignmentOverlay = true,
                        drawUnownedAssignmentOverlay = false,
                        compClass = typeof(CompAssignableToPawn_NeuralSupercharger),
                    }
                );
            }
        }
    }
}
