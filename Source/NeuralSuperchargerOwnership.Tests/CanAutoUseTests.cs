using DevTools.Testing;
using NeuralSuperchargerOwnership.Comps;

namespace NeuralSuperchargerOwnership.Tests;

// Every job giver that sends pawns to a supercharger on their own, modded ones included, asks
// CanAutoUse, so it only allows the owner of an owned supercharger.
[TestFixture(TestType.Playing)]
internal sealed class CanAutoUseTests
{
    private static bool CanAutoUse(Building supercharger, Pawn pawn) =>
        supercharger.GetComp<CompNeuralSupercharger>().CanAutoUse(pawn);

    [Test]
    public static void AnyoneMayAutoUseAnUnownedSupercharger()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = scene.MakeSupercharger();
        var pawn = scene.MakeColonist();

        Expect.IsTrue(CanAutoUse(supercharger, pawn));
    }

    [Test]
    public static void OnlyTheOwnerMayAutoUseAnOwnedSupercharger()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = scene.MakeSupercharger();
        var owner = scene.MakeColonist();
        var other = scene.MakeColonist();
        supercharger.AssignedOwnership().TryAssignPawn(owner);

        Expect.IsTrue(CanAutoUse(supercharger, owner), $"{owner} may not auto-use it");
        Expect.IsFalse(CanAutoUse(supercharger, other), $"{other} may auto-use it");
    }

    [Test]
    public static void OwnerMayNotAutoUseASuperchargerSetToNoAutoUse()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = scene.MakeSupercharger(
            autoUseMode: CompNeuralSupercharger.AutoUseMode.NoAutoUse
        );
        var owner = scene.MakeColonist();
        supercharger.AssignedOwnership().TryAssignPawn(owner);

        Expect.IsFalse(CanAutoUse(supercharger, owner));
    }

    [Test]
    public static void AnyoneMayAutoUseASuperchargerWithoutTheOwnershipComp()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = scene.MakeSupercharger(withOwnership: false);
        var pawn = scene.MakeColonist();

        Expect.IsTrue(CanAutoUse(supercharger, pawn));
    }
}
