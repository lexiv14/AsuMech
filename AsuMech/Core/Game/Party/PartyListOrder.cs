using System.Collections.Generic;

namespace AsuMech.Core.Game.Party;

// Roles holds all eight; a member whose role is missing would drop off the party list.
public sealed record PartyListOrder(string Name, IReadOnlyList<PartyRole> Roles);
