using DevTools.Testing;
using NeuralSuperchargerOwnership.Comps;

namespace NeuralSuperchargerOwnership.Tests;

// Which race defs get the ownership comp, so modded humanlike races can own a supercharger, and
// which defs get the assignable comp, so modded superchargers can be owned.
[TestFixture(TestType.MainMenu)]
internal sealed class OwnershipCompInjectorTests
{
    private static ThingDef MakeRaceDef(Intelligence intelligence, List<CompProperties>? comps) =>
        new()
        {
            defName = "NeuralSuperchargerOwnership_TestRace",
            race = new RaceProperties { intelligence = intelligence },
            comps = comps,
        };

    private static int OwnershipCompCount(ThingDef def) =>
        def.comps.Count(c => c.compClass == typeof(CompNeuralSuperchargerOwnership));

    [Test]
    public static void EveryLoadedHumanlikeRaceHasTheComp()
    {
        foreach (var def in DefDatabase<ThingDef>.AllDefs.Where(d => d.race?.Humanlike == true))
        {
            Expect.AreEqual(1, OwnershipCompCount(def), def.defName);
        }
    }

    [Test]
    public static void AHumanlikeRaceGetsTheComp()
    {
        var def = MakeRaceDef(Intelligence.Humanlike, []);

        OwnershipCompInjector.AddOwnershipComp([def]);

        Expect.AreEqual(1, OwnershipCompCount(def));
    }

    [Test]
    public static void AHumanlikeRaceWithoutACompListGetsTheComp()
    {
        var def = MakeRaceDef(Intelligence.Humanlike, null);

        OwnershipCompInjector.AddOwnershipComp([def]);

        Expect.AreEqual(1, OwnershipCompCount(def));
    }

    [Test]
    public static void ARaceThatAlreadyHasTheCompDoesNotGetASecondOne()
    {
        var def = MakeRaceDef(Intelligence.Humanlike, []);

        OwnershipCompInjector.AddOwnershipComp([def]);
        OwnershipCompInjector.AddOwnershipComp([def]);

        Expect.AreEqual(1, OwnershipCompCount(def));
    }

    [Test]
    public static void AnAnimalRaceDoesNotGetTheComp()
    {
        var def = MakeRaceDef(Intelligence.Animal, []);

        OwnershipCompInjector.AddOwnershipComp([def]);

        Expect.AreEqual(0, OwnershipCompCount(def));
    }

    [Test]
    public static void ANonRaceDefDoesNotGetTheComp()
    {
        var def = new ThingDef { defName = "NeuralSuperchargerOwnership_TestThing", comps = [] };

        OwnershipCompInjector.AddOwnershipComp([def]);

        Expect.AreEqual(0, OwnershipCompCount(def));
    }

    private static ThingDef MakeBuildingDef(List<CompProperties>? comps) =>
        new() { defName = "NeuralSuperchargerOwnership_TestBuilding", comps = comps };

    private static int AssignableCompCount(ThingDef def) =>
        def.comps?.Count(c => c.compClass == typeof(CompAssignableToPawn_NeuralSupercharger)) ?? 0;

    [Test]
    public static void EveryLoadedSuperchargerHasTheAssignableComp()
    {
        var superchargers = DefDatabase<ThingDef>
            .AllDefs.Where(d => d.HasComp<CompNeuralSupercharger>())
            .ToList();
        Expect.IsTrue(
            superchargers.Contains(ThingDefOf.NeuralSupercharger),
            "The vanilla supercharger isn't among them"
        );

        foreach (var def in superchargers)
        {
            Expect.AreEqual(1, AssignableCompCount(def), def.defName);
            Expect.IsTrue(def.drawGUIOverlay, $"{def.defName} doesn't draw its GUI overlay");
        }
    }

    [Test]
    public static void ASuperchargerGetsTheAssignableComp()
    {
        var def = MakeBuildingDef([new CompProperties_NeuralSupercharger()]);

        OwnershipCompInjector.AddAssignableComp([def]);

        Expect.AreEqual(1, AssignableCompCount(def));
        Expect.IsTrue(def.drawGUIOverlay);
        var props = def.comps.OfType<CompProperties_AssignableToPawn>().Single();
        Expect.AreEqual(1, props.maxAssignedPawnsCount);
        Expect.IsTrue(props.drawAssignmentOverlay);
        Expect.IsFalse(props.drawUnownedAssignmentOverlay);
    }

    [Test]
    public static void ASuperchargerThatAlreadyHasTheAssignableCompDoesNotGetASecondOne()
    {
        var def = MakeBuildingDef([new CompProperties_NeuralSupercharger()]);

        OwnershipCompInjector.AddAssignableComp([def]);
        OwnershipCompInjector.AddAssignableComp([def]);

        Expect.AreEqual(1, AssignableCompCount(def));
    }

    [Test]
    public static void ANonSuperchargerDoesNotGetTheAssignableComp()
    {
        var def = MakeBuildingDef([new CompProperties_Power()]);

        OwnershipCompInjector.AddAssignableComp([def]);

        Expect.AreEqual(0, AssignableCompCount(def));
        Expect.IsFalse(def.drawGUIOverlay);
    }

    [Test]
    public static void ADefWithoutACompListDoesNotGetTheAssignableComp()
    {
        var def = MakeBuildingDef(null);

        OwnershipCompInjector.AddAssignableComp([def]);

        Expect.AreEqual(0, AssignableCompCount(def));
    }
}
