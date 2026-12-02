namespace NeuralSuperchargerOwnership.Comps;

internal static class CompExtensions
{
    public static CompNeuralSuperchargerOwnership NeuralSuperchargerOwnership(this Pawn pawn) =>
        pawn.GetComp<CompNeuralSuperchargerOwnership>();

    public static CompAssignableToPawn_NeuralSupercharger AssignedOwnership(
        this Building building
    ) => building.GetComp<CompAssignableToPawn_NeuralSupercharger>();

    // A supercharger without the ownership comp has no owner, so anyone may use it.
    public static bool SuperchargerMayBeUsedBy(this Thing supercharger, Pawn pawn) =>
        supercharger.TryGetComp<CompAssignableToPawn_NeuralSupercharger>()?.MayBeUsedBy(pawn)
        ?? true;
}
