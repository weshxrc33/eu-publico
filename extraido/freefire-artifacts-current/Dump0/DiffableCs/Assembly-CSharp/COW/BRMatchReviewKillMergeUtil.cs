// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class BRMatchReviewKillMergeUtil // TypeDefIndex: 16096
{

	// Fields
	public const string TeamEliminatedMapNameLocKey = "T_54_TSY_MATCHREVIEW_MAP_TEAM_WIPEOUT";
	private const float DEFAULT_KILL_MERGE_RANGE = 50;
	private const float DEFAULT_KILL_MERGE_TIME_SEC = 60;

	// Methods

	// RVA: 0x1C204A0 Offset: 0x1C204A0 VA: 0x1C204A0
	public static EJOOBILOJIF GetKillMergeAnchorEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C23ED8 Offset: 0x1C23ED8 VA: 0x1C23ED8
	public static List<EJOOBILOJIF> BuildMapMergedKillDisplayEvents(List<EJOOBILOJIF> events) { }

	// RVA: 0x1C23070 Offset: 0x1C23070 VA: 0x1C23070
	public static List<EJOOBILOJIF> BuildTimelineMergedKillDisplayEvents(List<EJOOBILOJIF> events) { }

	// RVA: 0x1C23F3C Offset: 0x1C23F3C VA: 0x1C23F3C
	private static List<EJOOBILOJIF> BuildKillMergedDisplayEvents(List<EJOOBILOJIF> events, bool requireSameKiller, bool mergeTeamEliminatedEvents, bool keepMergedTeamEliminatedEvent) { }

	// RVA: 0x1C22F68 Offset: 0x1C22F68 VA: 0x1C22F68
	public static List<EJOOBILOJIF> BuildBattleLogMergedKillDisplayEvents(List<EJOOBILOJIF> events) { }

	// RVA: 0x1C24DEC Offset: 0x1C24DEC VA: 0x1C24DEC
	private static int CompareBattleLogDisplayEvents(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x1C250B8 Offset: 0x1C250B8 VA: 0x1C250B8
	private static int CompareKillMergeDisplayEvents(BRMatchReviewDisplayEvent a, BRMatchReviewDisplayEvent b) { }

	// RVA: 0x1C251D0 Offset: 0x1C251D0 VA: 0x1C251D0
	private static int CompareDisplayEventOrder(BRMatchReviewDisplayEvent a, BRMatchReviewDisplayEvent b) { }

	// RVA: 0x1C25284 Offset: 0x1C25284 VA: 0x1C25284
	private static int CompareEventIdentity(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x1C24F44 Offset: 0x1C24F44 VA: 0x1C24F44
	private static int CompareMapDisplayEvents(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x1C25388 Offset: 0x1C25388 VA: 0x1C25388
	private static int GetMapDisplayEventPriority(EJOOBILOJIF evt) { }

	// RVA: 0x1C249AC Offset: 0x1C249AC VA: 0x1C249AC
	private static bool IsMapKillMergeCandidate(EJOOBILOJIF evt) { }

	// RVA: 0x1C24B9C Offset: 0x1C24B9C VA: 0x1C24B9C
	private static BRMatchReviewDisplayEvent CreateMapKillDisplayEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C24AD0 Offset: 0x1C24AD0 VA: 0x1C24AD0
	private static BRMatchReviewDisplayEvent CreateKillMergeUpdateEvent(EJOOBILOJIF evt, BRMatchReviewDisplayEvent mergeRoot, int mergeCount, string mapEventNameLocKey) { }

	// RVA: 0x1C25408 Offset: 0x1C25408 VA: 0x1C25408
	private static BRMatchReviewDisplayEvent CloneDisplayEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C254D8 Offset: 0x1C254D8 VA: 0x1C254D8
	private static bool IsInKillMergeRange(EJOOBILOJIF evt, EJOOBILOJIF mergeRoot, long mergeRangeSqr) { }

	// RVA: 0x1C24C64 Offset: 0x1C24C64 VA: 0x1C24C64
	private static bool CanMergeKillWithRoot(EJOOBILOJIF evt, EJOOBILOJIF mergeRoot, long mergeTimeMs, long mergeRangeSqr, bool requireSameKiller) { }

	// RVA: 0x1C25570 Offset: 0x1C25570 VA: 0x1C25570
	private static bool IsSameKiller(EJOOBILOJIF evt, EJOOBILOJIF mergeRoot) { }

	// RVA: 0x1C24A24 Offset: 0x1C24A24 VA: 0x1C24A24
	private static ulong BuildMapEventKey(EJOOBILOJIF evt) { }
}
