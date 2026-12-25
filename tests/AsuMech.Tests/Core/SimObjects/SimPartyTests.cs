using AsuMech.Core.Game;
using AsuMech.Core.Game.Party;
using AsuMech.Core.SimObjects;
using static AsuMech.Core.Game.Party.PartyRole;

namespace AsuMech.Tests;

public class SimPartyTests
{
    private static readonly PartyListOrder Reversed = new("Reversed", Enum.GetValues<PartyRole>().Reverse().ToArray());

    [TestCase(MainTank)]
    [TestCase(MeleeDpsB)]
    [TestCase(ShieldHealer)]
    public void WithoutAnOrderThePlayerIsListedFirstThenTheRestByRole(PartyRole seat)
        => Assert.That(Listed(Seat(seat)), Is.EqualTo(Enum.GetValues<PartyRole>().OrderBy(r => r == seat ? 0 : 1)));

    [TestCase(MainTank)]
    [TestCase(MeleeDpsB)]
    [TestCase(ShieldHealer)]
    public void AnOrderPlacesThePlayerLikeAnyoneElse(PartyRole seat)
    {
        var party = Seat(seat);
        party.ListOrder = Reversed;
        Assert.That(Listed(party), Is.EqualTo(Reversed.Roles));
    }

    [Test]
    public void ClearingTheOrderListsThePlayerFirstAgain()
    {
        var party = Seat(MeleeDpsB);
        party.ListOrder = Reversed;
        party.ListOrder = null;
        Assert.That(Listed(party).First(), Is.EqualTo(MeleeDpsB));
    }

    [Test]
    public void AnOrderSkipsEmptySeats()
    {
        var party = Seat(MeleeDpsB, empty: [OffTank, CasterDps]);
        party.ListOrder = Reversed;
        Assert.That(Listed(party), Is.EqualTo(Reversed.Roles.Except([OffTank, CasterDps])));
    }

    private static SimParty Seat(PartyRole player, params PartyRole[] empty)
    {
        FakeGame.Install();
        var world = new SimWorld(new EventScheduler());
        var roster = new LocalPartyProvider { RoleOverride = player }.Roster(playerJob: 0);
        world.SeatParty(roster.Select((slot, i) => empty.Contains((PartyRole)i) ? null : slot).ToList());
        return world.Party;
    }

    private static IEnumerable<PartyRole> Listed(SimParty party)
        => party.ListedMembers().Select(m => ((ISimPartyMember)m).Role);
}
