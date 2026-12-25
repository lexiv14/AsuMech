using AsuMech.Core.Game.Party;

namespace AsuMech.Scenarios.Top;

public static class TopPartyListOrders
{
    // LPDU's light parties one after the other. NA's have the two ranged the other way round.
    public static readonly PartyListOrder G1G2 = new("G1-G2",
    [
        PartyRole.MainTank, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps, PartyRole.RegenHealer,
        PartyRole.OffTank, PartyRole.MeleeDpsB, PartyRole.CasterDps, PartyRole.ShieldHealer,
    ]);
}
