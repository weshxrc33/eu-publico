// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class BRMatchReviewEventSourceUtil // TypeDefIndex: 16093
{

	// Methods

	// RVA: 0x1C226D8 Offset: 0x1C226D8 VA: 0x1C226D8
	public static List<EJOOBILOJIF> BuildEventsWithSyntheticTeamEliminatedKills(List<EJOOBILOJIF> events) { }

	// RVA: 0x1C22AF8 Offset: 0x1C22AF8 VA: 0x1C22AF8
	private static bool ShouldCreateSyntheticKill(EJOOBILOJIF evt, HashSet<BRMatchReviewEventSourceUtil.KillIdentityKey> killKeys) { }

	// RVA: 0x1C22CC0 Offset: 0x1C22CC0 VA: 0x1C22CC0
	public static bool IsSyntheticTeamEliminatedKill(EJOOBILOJIF evt) { }

	// RVA: 0x1C22BE0 Offset: 0x1C22BE0 VA: 0x1C22BE0
	private static EJOOBILOJIF CreateSyntheticKillFromTeamEliminated(EJOOBILOJIF teamEliminatedEvent) { }

	// RVA: 0x1C22A4C Offset: 0x1C22A4C VA: 0x1C22A4C
	private static BRMatchReviewEventSourceUtil.KillIdentityKey BuildKillIdentityKey(EJOOBILOJIF evt) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class KillIdentityKey // TypeDefIndex: 16092
{

	// Fields
	public int Ms; // 0x10
	public uint SrcPlayerID; // 0x14
	public uint DstPlayerID; // 0x18

	// Methods

	// RVA: 0x1C22D84 Offset: 0x1C22D84 VA: 0x1C22D84 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C22E88 Offset: 0x1C22E88 VA: 0x1C22E88 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C22D7C Offset: 0x1C22D7C VA: 0x1C22D7C
	public void .ctor() { }

	// RVA: 0x1C22EFC Offset: 0x1C22EFC VA: 0x1C22EFC
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x1C22F04 Offset: 0x1C22F04 VA: 0x1C22F04
	public int <>iFixBaseProxy_GetHashCode() { }
}
