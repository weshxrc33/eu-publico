// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewBattleLogController : UIBaseController // TypeDefIndex: 16070
{

	// Fields
	private static readonly Vector2 LOG_ITEM_SIZE; // 0x0
	private static readonly UITable2.Margin LOG_ITEM_MARGIN; // 0x8
	private const int LOG_ITEM_TYPE = 0;
	private const string LOG_ITEM_SLIDE_IN_SOUND = "SOUND_UI_BRMATCHREVIEW_SLIDEIN";
	private UIBRMatchReviewBattleLogView m_View; // 0xB0
	private List<EJOOBILOJIF> m_Events; // 0xB8
	private Dictionary<uint, KFEKHDCHDGH> m_DictPlayerIdToInfo; // 0xC0
	private Dictionary<uint, int> m_DictPlayerTeamIndex; // 0xC8
	private List<KFEKHDCHDGH> m_MyTeamPlayers; // 0xD0
	private List<UIBRMatchReviewBattleLogController.IntegrateGroup> m_Groups; // 0xD8
	private readonly Dictionary<int, BRMatchReviewDisplayEvent> m_MergedReviveDisplayEvents; // 0xE0
	private readonly HashSet<int> m_SurfacedGroupIndices; // 0xE8
	private HashSet<uint> m_VisiblePlayerFilter; // 0xF0
	private EJOOBILOJIF m_SelectedEvent; // 0xF8
	private uint m_LocalPlayerID; // 0x100
	private uint m_MapID; // 0x104
	private uint m_MapLayerID; // 0x108
	private CGNABIPCLIJ m_ActivityType; // 0x10C
	private bool m_IsTeammatesKillShow; // 0x110
	private long m_PlaybackEndTimeMs; // 0x118
	private ResourceID m_LogItemSlideInSound; // 0x120
	private bool m_LogItemSlideInSoundResolved; // 0x124
	private int m_LastLogItemSlideInSoundFrame; // 0x128
	private readonly HashSet<EJOOBILOJIF> m_PendingEntranceEvents; // 0x130

	// Properties
	private UIBRMatchReviewController ReviewCtrl { get; }

	// Methods

	// RVA: 0x1C0055C Offset: 0x1C0055C VA: 0x1C0055C
	private UIBRMatchReviewController get_ReviewCtrl() { }

	// RVA: 0x1C0061C Offset: 0x1C0061C VA: 0x1C0061C
	public Dictionary<uint, KFEKHDCHDGH> GetPlayerIdToInfo() { }

	// RVA: 0x1C00674 Offset: 0x1C00674 VA: 0x1C00674
	public bool IsLocalPlayer(uint playerId) { }

	// RVA: 0x1C006F0 Offset: 0x1C006F0 VA: 0x1C006F0
	public int GetPlayerTeamIndex(uint playerId) { }

	// RVA: 0x1C007B4 Offset: 0x1C007B4 VA: 0x1C007B4
	public uint GetMapID() { }

	// RVA: 0x1C00868 Offset: 0x1C00868 VA: 0x1C00868
	public uint GetMapLayerID() { }

	// RVA: 0x1C008C0 Offset: 0x1C008C0 VA: 0x1C008C0
	public CGNABIPCLIJ GetActivityType() { }

	// RVA: 0x1C00918 Offset: 0x1C00918 VA: 0x1C00918
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C009C4 Offset: 0x1C009C4 VA: 0x1C009C4
	public void NotifyLogItemInAnimationPlayed() { }

	// RVA: 0x1C00AE8 Offset: 0x1C00AE8 VA: 0x1C00AE8
	private ResourceID GetLogItemSlideInSound() { }

	// RVA: 0x1C00C24 Offset: 0x1C00C24 VA: 0x1C00C24
	public bool TryConsumeEntranceAnimation(EJOOBILOJIF eventData) { }

	// RVA: 0x1C00D58 Offset: 0x1C00D58 VA: 0x1C00D58
	private static EJOOBILOJIF GetEntranceKey(EJOOBILOJIF eventData) { }

	// RVA: 0x1C00DC0 Offset: 0x1C00DC0 VA: 0x1C00DC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C01080 Offset: 0x1C01080 VA: 0x1C01080 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C010DC Offset: 0x1C010DC VA: 0x1C010DC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C01320 Offset: 0x1C01320 VA: 0x1C01320 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C0137C Offset: 0x1C0137C VA: 0x1C0137C
	public void SetData(List<EJOOBILOJIF> events, Dictionary<uint, KFEKHDCHDGH> dictPlayerIdToInfo, uint localPlayerID, List<KFEKHDCHDGH> myTeamPlayers, long playbackEndTimeMs = 0, uint mapID = 0, uint mapLayerID = 0, uint groupMode = 0, bool isTeammatesKillShow = true, CGNABIPCLIJ activityType = 0) { }

	// RVA: 0x1C0186C Offset: 0x1C0186C VA: 0x1C0186C
	private void BuildIntegrateGroups() { }

	// RVA: 0x1C01FD0 Offset: 0x1C01FD0 VA: 0x1C01FD0
	private static void SortIntegrateGroupsByCloseTime(List<UIBRMatchReviewBattleLogController.IntegrateGroup> groups) { }

	// RVA: 0x1C0213C Offset: 0x1C0213C VA: 0x1C0213C
	private static int CompareIntegrateGroups(UIBRMatchReviewBattleLogController.IntegrateGroup a, UIBRMatchReviewBattleLogController.IntegrateGroup b) { }

	// RVA: 0x1C020C4 Offset: 0x1C020C4 VA: 0x1C020C4
	private static bool IsImmediateBattleLogEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C01F60 Offset: 0x1C01F60 VA: 0x1C01F60
	private long ClampGroupCloseMs(long closeMs) { }

	// RVA: 0x1C01EC0 Offset: 0x1C01EC0 VA: 0x1C01EC0
	private static long GetLogIntegrateMs() { }

	// RVA: 0x1C021E0 Offset: 0x1C021E0 VA: 0x1C021E0
	public void UpdateData(float currentTimeMs) { }

	// RVA: 0x1C024BC Offset: 0x1C024BC VA: 0x1C024BC
	private bool InsertGroupRows(UIBRMatchReviewBattleLogController.IntegrateGroup grp, HashSet<int> mergedReviveEventIndices, bool allowMergedKillUpdate, List<EJOOBILOJIF> pendingMergedKillFxEvents) { }

	// RVA: 0x1C032D0 Offset: 0x1C032D0 VA: 0x1C032D0
	private void RebuildSurfacedLog(bool resetPos) { }

	// RVA: 0x1C03584 Offset: 0x1C03584 VA: 0x1C03584
	private List<EJOOBILOJIF> BuildSurfacedLogRows() { }

	// RVA: 0x1C038A0 Offset: 0x1C038A0 VA: 0x1C038A0
	private static void AddRebuildLogRow(List<EJOOBILOJIF> rows, Dictionary<BRMatchReviewDisplayEvent, int> mergedKillRowIndexMap, EJOOBILOJIF displayEvent) { }

	// RVA: 0x1C02EF8 Offset: 0x1C02EF8 VA: 0x1C02EF8
	private bool TryRefreshMergedKillRow(EJOOBILOJIF displayEvent, List<EJOOBILOJIF> pendingMergedKillFxEvents) { }

	// RVA: 0x1C03DE4 Offset: 0x1C03DE4 VA: 0x1C03DE4
	private bool TryFindMergedKillLogItem(BRMatchReviewDisplayEvent mergeRoot, out int itemIndex, out UIBRMatchReviewLogItemController logItemCtrl) { }

	// RVA: 0x1C02A4C Offset: 0x1C02A4C VA: 0x1C02A4C
	private void ReplayPendingMergedKillFx(List<EJOOBILOJIF> pendingMergedKillFxEvents) { }

	// RVA: 0x1C03180 Offset: 0x1C03180 VA: 0x1C03180
	private static void AddPendingMergedKillFx(EJOOBILOJIF displayEvent, List<EJOOBILOJIF> pendingMergedKillFxEvents) { }

	// RVA: 0x1C04144 Offset: 0x1C04144 VA: 0x1C04144
	private static bool IsSameMergedKillRoot(EJOOBILOJIF eventData, BRMatchReviewDisplayEvent mergeRoot) { }

	// RVA: 0x1C03D64 Offset: 0x1C03D64 VA: 0x1C03D64
	private static bool IsKillRootDisplayEvent(BRMatchReviewDisplayEvent displayEvent) { }

	[IDTag(1)]
	// RVA: 0x1C02DA4 Offset: 0x1C02DA4 VA: 0x1C02DA4
	private static bool IsMergedKillUpdateEvent(EJOOBILOJIF eventData) { }

	[IDTag(0)]
	// RVA: 0x1C03CD8 Offset: 0x1C03CD8 VA: 0x1C03CD8
	private static bool IsMergedKillUpdateEvent(BRMatchReviewDisplayEvent displayEvent) { }

	// RVA: 0x1C01140 Offset: 0x1C01140 VA: 0x1C01140
	public void ClearLog() { }

	[IDTag(1)]
	// RVA: 0x1C04258 Offset: 0x1C04258 VA: 0x1C04258
	public void OnLogItemClicked(EJOOBILOJIF eventData) { }

	[IDTag(0)]
	// RVA: 0x1C044D8 Offset: 0x1C044D8 VA: 0x1C044D8
	public void OnLogItemClicked(long timeMs) { }

	// RVA: 0x1C04790 Offset: 0x1C04790 VA: 0x1C04790
	public bool IsEventSelected(EJOOBILOJIF eventData) { }

	// RVA: 0x1C043E8 Offset: 0x1C043E8 VA: 0x1C043E8
	private void SetSelectedEvent(EJOOBILOJIF eventData) { }

	// RVA: 0x1C04470 Offset: 0x1C04470 VA: 0x1C04470
	private static long GetLogClickTimeMs(EJOOBILOJIF eventData) { }

	// RVA: 0x1C027C0 Offset: 0x1C027C0 VA: 0x1C027C0
	private void RefreshVisibleItemSelectedState() { }

	[IDTag(1)]
	// RVA: 0x1C04A8C Offset: 0x1C04A8C VA: 0x1C04A8C
	public void SetVisiblePlayerFilter(HashSet<uint> visiblePlayerIds) { }

	[IDTag(0)]
	// RVA: 0x1C04CC8 Offset: 0x1C04CC8 VA: 0x1C04CC8
	public void SetVisiblePlayerFilter(HashSet<uint> visiblePlayerIds, float currentTimeMs) { }

	// RVA: 0x1C04DBC Offset: 0x1C04DBC VA: 0x1C04DBC
	private static HashSet<uint> CloneVisiblePlayerFilter(HashSet<uint> visiblePlayerIds) { }

	// RVA: 0x1C04E80 Offset: 0x1C04E80 VA: 0x1C04E80
	private void SyncSurfacedGroupsToTime(long currentTimeMs) { }

	// RVA: 0x1C02D04 Offset: 0x1C02D04 VA: 0x1C02D04
	private bool IsEventVisible(EJOOBILOJIF evt) { }

	// RVA: 0x1C04FC0 Offset: 0x1C04FC0 VA: 0x1C04FC0
	private bool ShouldShowKillEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C053E0 Offset: 0x1C053E0 VA: 0x1C053E0
	private static bool IsBattleLogKillEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C052D4 Offset: 0x1C052D4 VA: 0x1C052D4
	private bool IsEventPlayerVisible(EJOOBILOJIF evt) { }

	// RVA: 0x1C0513C Offset: 0x1C0513C VA: 0x1C0513C
	private bool IsRepresentativeBooyahEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C05458 Offset: 0x1C05458 VA: 0x1C05458
	private bool IsPlayerVisible(uint playerId) { }

	// RVA: 0x1C05524 Offset: 0x1C05524 VA: 0x1C05524
	private int GetVisibleFilterLogValue() { }

	// RVA: 0x1C055B4 Offset: 0x1C055B4 VA: 0x1C055B4
	public void .ctor() { }

	// RVA: 0x1C0575C Offset: 0x1C0575C VA: 0x1C0575C
	private static void .cctor() { }

	// RVA: 0x1C05800 Offset: 0x1C05800 VA: 0x1C05800
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C05808 Offset: 0x1C05808 VA: 0x1C05808
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C05810 Offset: 0x1C05810 VA: 0x1C05810
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C05818 Offset: 0x1C05818 VA: 0x1C05818
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IntegrateGroup // TypeDefIndex: 16068
{

	// Fields
	public int HeadIdx; // 0x10
	public int EndIdxExclusive; // 0x14
	public long CloseMs; // 0x18

	// Methods

	// RVA: 0x1C01F58 Offset: 0x1C01F58 VA: 0x1C01F58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 16069
{

	// Fields
	public UIBRMatchReviewBattleLogController <>4__this; // 0x10
	public UITable2 tableRef; // 0x18

	// Methods

	// RVA: 0x1C01078 Offset: 0x1C01078 VA: 0x1C01078
	public void .ctor() { }

	// RVA: 0x1C05820 Offset: 0x1C05820 VA: 0x1C05820
	internal UITable2.IUITable2Item <OnUIInit>b__0() { }
}
