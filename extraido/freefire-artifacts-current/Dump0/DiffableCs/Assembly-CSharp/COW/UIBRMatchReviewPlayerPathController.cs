// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewPlayerPathController : UIBaseController // TypeDefIndex: 19917
{

	// Fields
	private UIBRMatchReviewPlayerPathView m_View; // 0xB0
	private KFEKHDCHDGH m_PlayerInfo; // 0xB8
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xC0
	private Color m_Color; // 0xC8
	private List<BRMatchReviewPathNode> m_AllNodes; // 0xD8
	private Transform m_CurrentPosMarker; // 0xE0
	private UISprite m_CurrentPosMarkerSprite; // 0xE8
	private Vector3 m_EventIconScale; // 0xF0
	private Vector3 m_PlayerArrowScale; // 0xFC
	private readonly List<UIBRMatchReviewPlayerMoveLineController> m_MoveLines; // 0x108
	private readonly List<int> m_MoveLineWindowIndices; // 0x110
	private readonly List<UIBRMatchReviewPlayerPathController.EventItemEntry> m_EventItems; // 0x118
	private UIBRMatchReviewEventItemController m_LatestDeathIcon; // 0x120
	private int m_LastAppliedEventIdx; // 0x128
	private bool m_IsTeammatesKillShow; // 0x12C
	private bool m_IsLocalPlayer; // 0x12D
	private bool m_IsHiddenAfterDeath; // 0x12E
	private long m_AirLineStartMs; // 0x130
	private long m_LastCurrentMs; // 0x138
	private const float REVIVED_DEATH_ICON_ALPHA = 0.4;
	private const float AFTER_DEATH_LINE_ALPHA = 0.4;
	private const int EVENT_LAYER_STEP = 20;
	private const int TEAMMATE_PLAYER_ARROW_WIDGET_DEPTH = 3;
	public const int LOCAL_PLAYER_ARROW_WIDGET_DEPTH = 5;
	public const int EVENT_ITEM_MIN_WIDGET_DEPTH = 6;
	private const long EVENT_APPEAR_ANIM_MAX_FORWARD_DELTA_MS = 1000;
	private const long TELEPORT_SYNTHETIC_DURATION_MS = 1;
	private const float INITIAL_AIRLINE_POSITION_MAX_DISTANCE_METER = 200;
	private const float WORLD_INT_PER_METER = 100;
	private List<UIBRMatchReviewPlayerPathController.PathWindow> m_PathWindows; // 0x140
	private readonly List<UIBRMatchReviewPlayerPathController.OutOfMapInterval> m_OutOfMapIntervals; // 0x148

	// Methods

	// RVA: 0x2E36528 Offset: 0x2E36528 VA: 0x2E36528
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E365DC Offset: 0x2E365DC VA: 0x2E365DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E367D8 Offset: 0x2E367D8 VA: 0x2E367D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E3136C Offset: 0x2E3136C VA: 0x2E3136C
	public void SetData(KFEKHDCHDGH playerInfo, List<EJOOBILOJIF> events, List<EJBLJMCCHFG> teleportEvents, List<long> reviveReceivedMs, List<BJOMFDLNFOE> positionSnapshots, LNPCEDCDODO airLine, UIMapUtil.MapOffsetContext mapOffsetContext, Color color, bool isLocalPlayer = false, bool isTeammatesKillShow = true, bool isHiddenAfterDeath = true) { }

	// RVA: 0x2E2E9D4 Offset: 0x2E2E9D4 VA: 0x2E2E9D4
	public void SetCurrentMs(long currentMs) { }

	// RVA: 0x2E2E30C Offset: 0x2E2E30C VA: 0x2E2E30C
	public void RefreshKillEventVisibility(bool show, bool isLocalPlayer, long currentMs) { }

	// RVA: 0x2E31610 Offset: 0x2E31610 VA: 0x2E31610
	public void SetMapIconScale(Vector3 eventIconScale, Vector3 playerArrowScale) { }

	// RVA: 0x2E2E918 Offset: 0x2E2E918 VA: 0x2E2E918
	public void SetVisible(bool visible) { }

	// RVA: 0x2E32D6C Offset: 0x2E32D6C VA: 0x2E32D6C
	public bool TryGetAutoScaleWindowBounds(long currentMs, long activeWindowMs, out Vector2 min, out Vector2 max) { }

	// RVA: 0x2E3A040 Offset: 0x2E3A040 VA: 0x2E3A040
	private bool IsAutoScaleSegmentVisible(BRMatchReviewPathNode fromNode, BRMatchReviewPathNode toNode) { }

	// RVA: 0x2E3A288 Offset: 0x2E3A288 VA: 0x2E3A288
	private Vector2 InterpolateNodeLocalPos(BRMatchReviewPathNode fromNode, BRMatchReviewPathNode toNode, long ms) { }

	// RVA: 0x2E3A3A0 Offset: 0x2E3A3A0 VA: 0x2E3A3A0
	private static void AppendAutoScaleBoundPoint(Vector2 p, ref bool hasBounds, ref Vector2 min, ref Vector2 max) { }

	// RVA: 0x2E3683C Offset: 0x2E3683C VA: 0x2E3683C
	private void ResetTransientVisualState() { }

	// RVA: 0x2E36B2C Offset: 0x2E36B2C VA: 0x2E36B2C
	private List<BRMatchReviewPathNode> BuildSortedNodes(List<EJOOBILOJIF> events, List<EJBLJMCCHFG> teleportEvents, List<BJOMFDLNFOE> positionSnapshots, LNPCEDCDODO airLine) { }

	// RVA: 0x2E3A708 Offset: 0x2E3A708 VA: 0x2E3A708
	private static Nullable<long> GetFirstParachuteLandMs(List<EJOOBILOJIF> events) { }

	// RVA: 0x2E3A87C Offset: 0x2E3A87C VA: 0x2E3A87C
	private static bool ShouldSkipInitialAirlinePosition(long ms, int posX, int posZ, LNPCEDCDODO airLine, Nullable<long> firstParachuteLandMs) { }

	// RVA: 0x2E3B070 Offset: 0x2E3B070 VA: 0x2E3B070
	private static int GetEventDisplayOrder(EJOOBILOJIF eventData) { }

	// RVA: 0x2E3B130 Offset: 0x2E3B130 VA: 0x2E3B130
	private static int GetPathNodeDisplayOrder(BRMatchReviewPathNode node) { }

	// RVA: 0x2E3AAA4 Offset: 0x2E3AAA4 VA: 0x2E3AAA4
	private static void AppendTeleportNodes(List<BRMatchReviewPathNode> nodes, List<EJBLJMCCHFG> teleportEvents, uint pid) { }

	// RVA: 0x2E3B1D8 Offset: 0x2E3B1D8 VA: 0x2E3B1D8
	private static long EstimateTeleportStartMs(List<BRMatchReviewPathNode> positionNodes, int posX, int posZ) { }

	// RVA: 0x2E37590 Offset: 0x2E37590 VA: 0x2E37590
	private static List<UIBRMatchReviewPlayerPathController.PathWindow> BuildPathWindows(List<EJOOBILOJIF> events) { }

	// RVA: 0x2E3A47C Offset: 0x2E3A47C VA: 0x2E3A47C
	private static int GetPathWindowIndex(long ms, List<UIBRMatchReviewPlayerPathController.PathWindow> windows) { }

	// RVA: 0x2E386DC Offset: 0x2E386DC VA: 0x2E386DC
	private void BuildAndCreateMoveLines(List<BRMatchReviewPathNode> nodes, List<UIBRMatchReviewPlayerPathController.PathWindow> windows) { }

	// RVA: 0x2E3B514 Offset: 0x2E3B514 VA: 0x2E3B514
	private UIBRMatchReviewPlayerMoveLineController CreateMoveLineCtrl(long startMs, Vector2 startPos, bool isTeleport, int windowIdx) { }

	// RVA: 0x2E36A50 Offset: 0x2E36A50 VA: 0x2E36A50
	private void ApplyLocalPlayerLayerOrder() { }

	// RVA: 0x2E39020 Offset: 0x2E39020 VA: 0x2E39020
	private void UpdateMoveLineVisibility(long currentMs) { }

	// RVA: 0x2E3B938 Offset: 0x2E3B938 VA: 0x2E3B938
	private bool ShouldHideMoveLineAfterRevive(int moveLineIndex, long latestReviveMs) { }

	// RVA: 0x2E3B83C Offset: 0x2E3B83C VA: 0x2E3B83C
	private long GetLatestReviveReceivedMs(long currentMs) { }

	// RVA: 0x2E37B6C Offset: 0x2E37B6C VA: 0x2E37B6C
	private void PreCreateEventItems(List<BRMatchReviewPathNode> nodes) { }

	// RVA: 0x2E3BA9C Offset: 0x2E3BA9C VA: 0x2E3BA9C
	private bool ShouldHidePreAirLineDeathIcon(EJOOBILOJIF eventData) { }

	// RVA: 0x2E3835C Offset: 0x2E3835C VA: 0x2E3835C
	private void InsertReviveReceivedEntries(List<long> reviveReceivedMs) { }

	// RVA: 0x2E3BB68 Offset: 0x2E3BB68 VA: 0x2E3BB68
	private bool ShouldShowEventItem(UIBRMatchReviewPlayerPathController.EventItemEntry entry) { }

	// RVA: 0x2E3BBF8 Offset: 0x2E3BBF8 VA: 0x2E3BBF8
	private bool ShouldPlayEventAppearAnim(UIBRMatchReviewPlayerPathController.EventItemEntry entry, long currentMs, long previousMs) { }

	// RVA: 0x2E39280 Offset: 0x2E39280 VA: 0x2E39280
	private void UpdateEventItemsVisibility(long currentMs, long previousMs) { }

	// RVA: 0x2E39AD8 Offset: 0x2E39AD8 VA: 0x2E39AD8
	private void ResetEventItemsTo(long currentMs) { }

	// RVA: 0x2E38E78 Offset: 0x2E38E78 VA: 0x2E38E78
	private void HideAllMapEventNames() { }

	// RVA: 0x2E2EB38 Offset: 0x2E2EB38 VA: 0x2E2EB38
	public void CollectVisibleEventLayers(long currentMs, List<UIBRMatchReviewPlayerPathController.EventLayerInfo> layers, ref int sequence) { }

	// RVA: 0x2E2ECF8 Offset: 0x2E2ECF8 VA: 0x2E2ECF8
	public static void SortEventLayers(List<UIBRMatchReviewPlayerPathController.EventLayerInfo> layers) { }

	// RVA: 0x2E2EDD4 Offset: 0x2E2EDD4 VA: 0x2E2EDD4
	public static void ApplyEventLayerOrder(UIBRMatchReviewPlayerPathController.EventLayerInfo layer, int orderIndex) { }

	// RVA: 0x2E3BE24 Offset: 0x2E3BE24 VA: 0x2E3BE24
	private static void AddOrUpdateEventLayer(List<UIBRMatchReviewPlayerPathController.EventLayerInfo> layers, UIBRMatchReviewEventItemController ctrl, long ms, int sequence) { }

	// RVA: 0x2E3BCE0 Offset: 0x2E3BCE0 VA: 0x2E3BCE0
	private bool ShouldApplyEventLayer(UIBRMatchReviewPlayerPathController.EventItemEntry entry) { }

	// RVA: 0x2E3C03C Offset: 0x2E3C03C VA: 0x2E3C03C
	private static int FindEventLayerIndex(List<UIBRMatchReviewPlayerPathController.EventLayerInfo> layers, UIBRMatchReviewEventItemController ctrl) { }

	// RVA: 0x2E3C160 Offset: 0x2E3C160 VA: 0x2E3C160
	private static int CompareEventLayerEntry(UIBRMatchReviewPlayerPathController.EventLayerInfo a, UIBRMatchReviewPlayerPathController.EventLayerInfo b) { }

	// RVA: 0x2E3C1F0 Offset: 0x2E3C1F0 VA: 0x2E3C1F0
	private bool IsArrowVisible(long currentMs) { }

	// RVA: 0x2E3C454 Offset: 0x2E3C454 VA: 0x2E3C454
	private bool TryGetCurrentMoveLineTip(long currentMs, out Vector2 pos, out Vector2 dir) { }

	// RVA: 0x2E3C62C Offset: 0x2E3C62C VA: 0x2E3C62C
	private bool TryGetActiveOutOfMapInterval(long currentMs, out UIBRMatchReviewPlayerPathController.OutOfMapInterval interval) { }

	// RVA: 0x2E396D0 Offset: 0x2E396D0 VA: 0x2E396D0
	private void UpdateCurrentPosMarker(long currentMs) { }

	// RVA: 0x2E3C768 Offset: 0x2E3C768 VA: 0x2E3C768
	private bool TryGetFallbackNodePosition(long currentMs, out Vector2 pos, out Vector2 dir) { }

	// RVA: 0x2E3CD44 Offset: 0x2E3CD44 VA: 0x2E3CD44
	private long GetArrowPositionSearchStartMs(long currentMs) { }

	// RVA: 0x2E3CF54 Offset: 0x2E3CF54 VA: 0x2E3CF54
	private bool IsValidArrowPositionNode(BRMatchReviewPathNode node) { }

	// RVA: 0x2E3D3C0 Offset: 0x2E3D3C0 VA: 0x2E3D3C0
	private static bool IsParachuteLandEventNode(BRMatchReviewPathNode node) { }

	// RVA: 0x2E3D15C Offset: 0x2E3D15C VA: 0x2E3D15C
	private bool HasDeathEventBetween(long startMs, long endMs) { }

	// RVA: 0x2E3D034 Offset: 0x2E3D034 VA: 0x2E3D034
	private int FindNextValidArrowPositionNodeIndex(int startIdx, long minMs) { }

	// RVA: 0x2E3D2A0 Offset: 0x2E3D2A0 VA: 0x2E3D2A0
	private int FindPreviousValidArrowPositionNodeIndex(int startIdx, long minMs) { }

	// RVA: 0x2E3991C Offset: 0x2E3991C VA: 0x2E3991C
	private void UpdateNotInMapVFX(long currentMs) { }

	// RVA: 0x2E3A0E4 Offset: 0x2E3A0E4 VA: 0x2E3A0E4
	private bool IsWithinMapBounds(int worldIntX, int worldIntZ) { }

	// RVA: 0x2E3A59C Offset: 0x2E3A59C VA: 0x2E3A59C
	private Vector2 WorldIntToLocalPos(int worldIntX, int worldIntZ) { }

	// RVA: 0x2E3D448 Offset: 0x2E3D448 VA: 0x2E3D448
	public void .ctor() { }

	// RVA: 0x2E3D680 Offset: 0x2E3D680 VA: 0x2E3D680
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E3D688 Offset: 0x2E3D688 VA: 0x2E3D688
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class OutOfMapInterval // TypeDefIndex: 19912
{

	// Fields
	public long startMs; // 0x10
	public long endMs; // 0x18
	public Vector2 markerPos; // 0x20

	// Methods

	// RVA: 0x2E3D690 Offset: 0x2E3D690 VA: 0x2E3D690
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EventItemEntry // TypeDefIndex: 19913
{

	// Fields
	public long ms; // 0x10
	public MHMEKAFCFGB eventType; // 0x18
	public UIBRMatchReviewEventItemController ctrl; // 0x20
	public bool isKillType; // 0x28
	public bool isReviveReceived; // 0x29
	public bool isKillMergeUpdate; // 0x2A
	public int killMergeCount; // 0x2C
	public string mapEventNameLocKey; // 0x30

	// Methods

	// RVA: 0x2E3D698 Offset: 0x2E3D698 VA: 0x2E3D698
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EventLayerInfo // TypeDefIndex: 19914
{

	// Fields
	public long ms; // 0x10
	public int sequence; // 0x18
	public UIBRMatchReviewEventItemController ctrl; // 0x20

	// Methods

	// RVA: 0x2E3D6A0 Offset: 0x2E3D6A0 VA: 0x2E3D6A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PathWindow // TypeDefIndex: 19915
{

	// Fields
	public long startMs; // 0x10
	public long endMs; // 0x18

	// Methods

	// RVA: 0x2E3D6A8 Offset: 0x2E3D6A8 VA: 0x2E3D6A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19916
{

	// Fields
	public static readonly UIBRMatchReviewPlayerPathController.<>c <>9; // 0x0
	public static Comparison<BRMatchReviewPathNode> <>9__48_0; // 0x8
	public static Comparison<BRMatchReviewPathNode> <>9__53_0; // 0x10
	public static Comparison<EJOOBILOJIF> <>9__55_0; // 0x18
	public static Comparison<UIBRMatchReviewPlayerPathController.EventItemEntry> <>9__65_0; // 0x20

	// Methods

	// RVA: 0x2E3D6B0 Offset: 0x2E3D6B0 VA: 0x2E3D6B0
	private static void .cctor() { }

	// RVA: 0x2E3D714 Offset: 0x2E3D714 VA: 0x2E3D714
	public void .ctor() { }

	// RVA: 0x2E3D71C Offset: 0x2E3D71C VA: 0x2E3D71C
	internal int <BuildSortedNodes>b__48_0(BRMatchReviewPathNode a, BRMatchReviewPathNode b) { }

	// RVA: 0x2E3D804 Offset: 0x2E3D804 VA: 0x2E3D804
	internal int <AppendTeleportNodes>b__53_0(BRMatchReviewPathNode a, BRMatchReviewPathNode b) { }

	// RVA: 0x2E3D830 Offset: 0x2E3D830 VA: 0x2E3D830
	internal int <BuildPathWindows>b__55_0(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x2E3D85C Offset: 0x2E3D85C VA: 0x2E3D85C
	internal int <InsertReviveReceivedEntries>b__65_0(UIBRMatchReviewPlayerPathController.EventItemEntry a, UIBRMatchReviewPlayerPathController.EventItemEntry b) { }
}
