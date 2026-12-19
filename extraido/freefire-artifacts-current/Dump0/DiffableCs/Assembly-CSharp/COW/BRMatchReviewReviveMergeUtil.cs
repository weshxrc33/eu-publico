// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class BRMatchReviewReviveMergeUtil // TypeDefIndex: 16095
{

	// Methods

	// RVA: 0x1C1C880 Offset: 0x1C1C880 VA: 0x1C1C880
	public static List<EJOOBILOJIF> BuildMergedReviveDisplayEvents(List<EJOOBILOJIF> events) { }

	// RVA: 0x1C2355C Offset: 0x1C2355C VA: 0x1C2355C
	public static EJOOBILOJIF CreateMergedReviveEventIfNeeded(List<EJOOBILOJIF> events, int eventIndex, HashSet<int> mergedReviveEventIndices, Dictionary<int, BRMatchReviewDisplayEvent> mergedReviveDisplayEvents) { }

	// RVA: 0x1C1F9D8 Offset: 0x1C1F9D8 VA: 0x1C1F9D8
	public static bool ContainsVisibleRevivedPlayer(EJOOBILOJIF evt, HashSet<uint> visiblePlayerFilter) { }

	// RVA: 0x1C2061C Offset: 0x1C2061C VA: 0x1C2061C
	public static bool ContainsRevivedPlayer(EJOOBILOJIF evt, uint playerId) { }

	// RVA: 0x1C23C3C Offset: 0x1C23C3C VA: 0x1C23C3C
	public static bool TryGetRevivedPlayerId(EJOOBILOJIF evt, out uint revivedPlayerId) { }

	// RVA: 0x1C23AF8 Offset: 0x1C23AF8 VA: 0x1C23AF8
	private static bool IsReviveMergeCandidate(EJOOBILOJIF evt) { }

	// RVA: 0x1C23B6C Offset: 0x1C23B6C VA: 0x1C23B6C
	private static bool IsSameReviveMergeEvent(EJOOBILOJIF root, EJOOBILOJIF candidate) { }

	// RVA: 0x1C23E70 Offset: 0x1C23E70 VA: 0x1C23E70
	private static bool IsSingleActorReviveSubType(MFAMMGKOIGG subType) { }

	// RVA: 0x1C23D44 Offset: 0x1C23D44 VA: 0x1C23D44
	private static void AddUniquePlayerId(List<uint> playerIds, uint playerId) { }
}
