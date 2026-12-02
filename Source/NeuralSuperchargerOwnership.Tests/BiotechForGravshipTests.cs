using DevTools.Testing;
using NeuralSuperchargerOwnership.Comps;
using Verse.AI;

namespace NeuralSuperchargerOwnership.Tests;

// Biotech for Gravship's floor neural supercharger, which comes with its own job giver. These run
// through the BiotechForGravship test plan, which loads that mod.
internal static class BiotechForGravship
{
    internal const string PackageId = "als.biotechgravship";

    internal static ThingDef SuperchargerDef =>
        DefDatabase<ThingDef>.GetNamed("BfG_NeuralSupercharger");

    // Biotech for Gravship adds its job giver to the colonists' think tree, which is how colonists
    // get to use its supercharger on their own.
    internal static ThinkNode? JobGiver =>
        DefDatabase<ThinkTreeDef>
            .GetNamed("MainColonistBehaviorCore")
            .thinkRoot.ThisAndChildrenRecursive.FirstOrDefault(node =>
                node.GetType().FullName == "als.BfG.JobGiver_GetNeuralSupercharge_BfG"
            );
}

[TestFixture(TestType.MainMenu)]
[LoadIfModsActive(BiotechForGravship.PackageId)]
internal sealed class BiotechForGravshipDefTests
{
    [Test]
    public static void FloorSuperchargerCanBeOwned()
    {
        var def = BiotechForGravship.SuperchargerDef;

        Expect.AreEqual(
            1,
            def.comps.Count(c => c.compClass == typeof(CompAssignableToPawn_NeuralSupercharger))
        );
        Expect.IsTrue(def.drawGUIOverlay, "The owner's name isn't drawn on it");
    }

    [Test]
    public static void ColonistsThinkTreeHasTheFloorSuperchargerJobGiver() =>
        Expect.IsNotNull(BiotechForGravship.JobGiver);
}

// Regression guard for GitHub issue #2: without the ownership comp on the floor supercharger,
// colonists sent to it stood still while the log filled with NullReferenceExceptions.
[TestFixture(TestType.Playing)]
[LoadIfModsActive(BiotechForGravship.PackageId)]
internal sealed class BiotechForGravshipSuperchargerTests
{
    private const int AutoUseTicks = 2500;

    private static Building MakeFloorSupercharger(
        SuperchargerScene scene,
        CompNeuralSupercharger.AutoUseMode autoUseMode =
            CompNeuralSupercharger.AutoUseMode.AutoUseForEveryone
    ) => scene.MakeSupercharger(autoUseMode: autoUseMode, def: BiotechForGravship.SuperchargerDef);

    private static Job? JobFromGiver(Pawn pawn)
    {
        var giver = BiotechForGravship.JobGiver;
        Expect.IsNotNull(giver, "Biotech for Gravship's job giver isn't in the think tree");
        return giver?.TryIssueJobPackage(pawn, default).Job;
    }

    private static bool IsGoingToUse(Pawn pawn, Building supercharger) =>
        pawn.CurJob is { } job
        && job.def == JobDefOf.GetNeuralSupercharge
        && job.targetA.Thing == supercharger;

    private static bool IsSupercharged(Pawn pawn) =>
        pawn.health.hediffSet.HasHediff(HediffDefOf.NeuralSupercharge);

    private static bool IsCharged(Building supercharger) =>
        supercharger.GetComp<CompNeuralSupercharger>().Charged;

    [Test]
    public static void JobGiverSendsAnyoneToAnUnownedFloorSupercharger()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = MakeFloorSupercharger(scene);
        var pawn = scene.MakeColonist();

        var job = JobFromGiver(pawn);

        Expect.IsNotNull(job, $"{pawn} wasn't given a job");
        Expect.ReferencesAreEqual(supercharger, job?.targetA.Thing);
    }

    [Test]
    public static void JobGiverSendsOnlyTheOwnerToAnOwnedFloorSupercharger()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = MakeFloorSupercharger(scene);
        var owner = scene.MakeColonist();
        var other = scene.MakeColonist();
        supercharger.AssignedOwnership().TryAssignPawn(owner);

        Expect.ReferencesAreEqual(supercharger, JobFromGiver(owner)?.targetA.Thing);
        Expect.IsNull(JobFromGiver(other), $"{other} was given a job");
    }

    [Test]
    public static void NonOwnerIsToldTheFloorSuperchargerIsOwned()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = MakeFloorSupercharger(scene);
        var owner = scene.MakeColonist();
        var other = scene.MakeColonist();
        supercharger.AssignedOwnership().TryAssignPawn(owner);

        List<FloatMenuOption> options =
        [
            .. supercharger.GetComp<CompNeuralSupercharger>().CompFloatMenuOptions(other),
        ];

        Expect.AreEqual(1, options.Count);
        Expect.IsTrue(options.All(o => o.Disabled), "The option isn't disabled");
    }

    [Test]
    public static IEnumerator ColonistUsesAnUnownedFloorSuperchargerOnTheirOwn()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = MakeFloorSupercharger(scene);
        var pawn = scene.MakeColonist();

        yield return SuperchargerScene.TickUntil(() => IsSupercharged(pawn), AutoUseTicks);

        Expect.IsTrue(IsSupercharged(pawn), $"{pawn} didn't get supercharged");
        Expect.IsFalse(IsCharged(supercharger), "The supercharger wasn't used");
    }

    [Test]
    public static IEnumerator NonOwnerNeverSetsOffForAnOwnedFloorSupercharger()
    {
        using var scene = new SuperchargerScene(Find.CurrentMap);
        var supercharger = MakeFloorSupercharger(scene);
        var owner = scene.MakeColonist();
        var other = scene.MakeColonist(supercharger.InteractionCell);
        supercharger.AssignedOwnership().TryAssignPawn(owner);
        // A pawn supercharged this recently doesn't look for a supercharger, so the owner stays away.
        owner.health.lastReceivedNeuralSuperchargeTick = Find.TickManager.TicksGame;

        yield return SuperchargerScene.TickUntil(
            () => IsGoingToUse(other, supercharger),
            AutoUseTicks
        );

        Expect.IsFalse(IsGoingToUse(other, supercharger), $"{other} set off for it");
        Expect.IsFalse(IsSupercharged(other), $"{other} got supercharged");
        Expect.IsTrue(IsCharged(supercharger), "The supercharger was used");
    }
}
