using AsuMech.Core.Game.Party;
using AsuMech.Scenarios;
using AsuMech.Scenarios.Top;
using static AsuMech.Core.Game.Party.PartyRole;

namespace AsuMech.Tests;

public class TopPartyListOrdersTests
{
    [Test]
    public void OnlyTopOffersAPartyListOrder()
    {
        var offering = ScenarioCatalog.Create().Scenarios.Select(s => s.Phase.Zone).Distinct().Where(z => z.PartyListOrders.Count > 0);
        Assert.That(offering, Is.EqualTo(new IZone[] { TopZone.Instance }));
    }

    [Test]
    public void EveryOrderListsEachSeatOnce()
    {
        foreach (var order in TopZone.Instance.PartyListOrders)
            Assert.That(order.Roles, Is.EquivalentTo(Enum.GetValues<PartyRole>()), order.Name);
    }

    [Test]
    public void G1G2ListsMtM1R1H1ThenOtM2R2H2()
        => Assert.That(TopPartyListOrders.G1G2.Roles, Is.EqualTo(new[]
        {
            MainTank, MeleeDpsA, PhysRangedDps, RegenHealer,
            OffTank, MeleeDpsB, CasterDps, ShieldHealer,
        }));

    [Test]
    public void G1G2ListsTheLpduLightPartiesOneAfterTheOther()
    {
        var roles = TopPartyListOrders.G1G2.Roles;
        Assert.That(roles.Take(4).All(TopLightParties.IsLpduNorth), Is.True);
        Assert.That(roles.Skip(4).Any(TopLightParties.IsLpduNorth), Is.False);
    }
}
