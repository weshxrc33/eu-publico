// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewTimelineBarController : UIBaseController // TypeDefIndex: 16083
{

	// Fields
	private const int MAX_EVENT_MARKERS = 10;
	private const int TIMELINE_MARKER_DEPTH_STEP = 16;
	private UIBRMatchReviewTimelineBarView m_View; // 0xB0
	private bool m_IsDragging; // 0xB8
	private EPlaybackState m_StateBeforeDrag; // 0xBC
	private List<UIBRMatchReviewTimelineEventController> m_MarkerControllers; // 0xC0
	private List<EJOOBILOJIF> m_CachedEvents; // 0xC8
	private List<EJOOBILOJIF> m_CachedMarkerEvents; // 0xD0
	private List<FPNNMAIHADJ> m_CachedSafeZones; // 0xD8
	private long m_CachedTotalDurationMs; // 0xE0
	private HashSet<uint> m_VisiblePlayerFilter; // 0xE8
	private uint m_LocalPlayerID; // 0xF0
	private bool m_IsTeammatesKillShow; // 0xF4
	private List<KFEKHDCHDGH> m_MyTeamPlayers; // 0xF8
	private Dictionary<uint, int> m_TeamSlotByPlayerId; // 0x100
	private const long CLUSTER_WINDOW_MS = 5000;

	// Properties
	private UIBRMatchReviewController ReviewCtrl { get; }

	// Methods

	// RVA: 0x1C1AF60 Offset: 0x1C1AF60 VA: 0x1C1AF60
	private UIBRMatchReviewController get_ReviewCtrl() { }

	// RVA: 0x1C1B020 Offset: 0x1C1B020 VA: 0x1C1B020
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C1B0CC Offset: 0x1C1B0CC VA: 0x1C1B0CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C1B420 Offset: 0x1C1B420 VA: 0x1C1B420 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C1B660 Offset: 0x1C1B660 VA: 0x1C1B660 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C1B6BC Offset: 0x1C1B6BC VA: 0x1C1B6BC
	private void OnTimelineSliderChanged() { }

	// RVA: 0x1C1BB64 Offset: 0x1C1BB64 VA: 0x1C1BB64
	private void OnTimelineSliderDragFinished() { }

	// RVA: 0x1C1C024 Offset: 0x1C1C024 VA: 0x1C1C024
	public void RefreshPlaybackUI(float currentTimeMs, float totalTimeMs, EPlaybackState state) { }

	// RVA: 0x1C1C15C Offset: 0x1C1C15C VA: 0x1C1C15C
	private void OnPauseClick() { }

	// RVA: 0x1C1C53C Offset: 0x1C1C53C VA: 0x1C1C53C
	public void SetEventMarkerData(List<EJOOBILOJIF> events, List<FPNNMAIHADJ> safeZones, long totalDurationMs, uint localPlayerID, List<KFEKHDCHDGH> myTeamPlayers, uint groupMode = 0, bool isTeammatesKillShow = true) { }

	// RVA: 0x1C1CB6C Offset: 0x1C1CB6C VA: 0x1C1CB6C
	private void BuildTeamSlotLookup(List<KFEKHDCHDGH> myTeamPlayers) { }

	// RVA: 0x1C1D678 Offset: 0x1C1D678 VA: 0x1C1D678
	private Color ResolveBubbleTint(EJOOBILOJIF evt) { }

	// RVA: 0x1C1D80C Offset: 0x1C1D80C VA: 0x1C1D80C
	private bool TryGetVisibleTeamSlot(uint playerId, out int slot) { }

	// RVA: 0x1C1DA88 Offset: 0x1C1DA88 VA: 0x1C1DA88
	private bool TryGetTeamSlot(uint playerId, out int slot) { }

	// RVA: 0x1C1D900 Offset: 0x1C1D900 VA: 0x1C1D900
	private bool TryGetVisibleRevivedTeamSlot(EJOOBILOJIF evt, out int slot) { }

	// RVA: 0x1C1DB50 Offset: 0x1C1DB50 VA: 0x1C1DB50
	private bool TryGetRevivedTeamSlot(EJOOBILOJIF evt, out int slot) { }

	// RVA: 0x1C1DCD0 Offset: 0x1C1DCD0 VA: 0x1C1DCD0
	public void SetVisiblePlayerFilter(HashSet<uint> visiblePlayerIds) { }

	// RVA: 0x1C1CCBC Offset: 0x1C1CCBC VA: 0x1C1CCBC
	private void RebuildMarkers() { }

	// RVA: 0x1C1F330 Offset: 0x1C1F330 VA: 0x1C1F330
	private void OnEventMarkerClicked(long timeMs) { }

	// RVA: 0x1C1E3F8 Offset: 0x1C1E3F8 VA: 0x1C1E3F8
	private void RemoveMarkersAfterDuration(List<UIBRMatchReviewTimelineBarController.MarkerCandidate> candidates) { }

	// RVA: 0x1C1F0E8 Offset: 0x1C1F0E8 VA: 0x1C1F0E8
	private void ApplyMarkerStackingOrder(List<UIBRMatchReviewTimelineBarController.MarkerStackEntry> markers) { }

	// RVA: 0x1C1DD40 Offset: 0x1C1DD40 VA: 0x1C1DD40
	private List<EJOOBILOJIF> FilterEventsByVisibility(List<EJOOBILOJIF> events) { }

	// RVA: 0x1C1F7F8 Offset: 0x1C1F7F8 VA: 0x1C1F7F8
	private bool ShouldShowKillEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C1FB84 Offset: 0x1C1FB84 VA: 0x1C1FB84
	private static bool IsTimelineKillEvent(EJOOBILOJIF evt) { }

	// RVA: 0x1C1B4D4 Offset: 0x1C1B4D4 VA: 0x1C1B4D4
	private void ClearMarkers() { }

	// RVA: 0x1C1FBFC Offset: 0x1C1FBFC VA: 0x1C1FBFC
	private int GetEventPriority(EJOOBILOJIF evt) { }

	// RVA: 0x1C1FD50 Offset: 0x1C1FD50 VA: 0x1C1FD50
	private int GetBooyahPriority(EJOOBILOJIF evt) { }

	// RVA: 0x1C1F8DC Offset: 0x1C1F8DC VA: 0x1C1F8DC
	private bool IsRepresentativeBooyahEventVisible(EJOOBILOJIF evt) { }

	// RVA: 0x1C20368 Offset: 0x1C20368 VA: 0x1C20368
	private bool IsPlayerVisible(uint playerId) { }

	// RVA: 0x1C1DFC4 Offset: 0x1C1DFC4 VA: 0x1C1DFC4
	private void CollectAirlineMarker(List<EJOOBILOJIF> events, List<UIBRMatchReviewTimelineBarController.MarkerCandidate> candidates) { }

	// RVA: 0x1C1E1A0 Offset: 0x1C1E1A0 VA: 0x1C1E1A0
	private void CollectSafeZoneShrinkMarkers(List<FPNNMAIHADJ> safeZones, List<UIBRMatchReviewTimelineBarController.MarkerCandidate> candidates) { }

	// RVA: 0x1C2043C Offset: 0x1C2043C VA: 0x1C2043C
	private static long GetMarkerAnchorMs(EJOOBILOJIF evt) { }

	// RVA: 0x1C1E50C Offset: 0x1C1E50C VA: 0x1C1E50C
	private void CollectPrioritizedEventMarkers(List<EJOOBILOJIF> events, List<UIBRMatchReviewTimelineBarController.MarkerCandidate> candidates) { }

	// RVA: 0x1C20578 Offset: 0x1C20578 VA: 0x1C20578
	private bool IsSelfMarkerEvent(EJOOBILOJIF evt) { }

	// RVA: -1 Offset: -1
	private static int CountList<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CCDD0 Offset: 0x79CCDD0 VA: 0x79CCDD0
	|-UIBRMatchReviewTimelineBarController.CountList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1C20718 Offset: 0x1C20718 VA: 0x1C20718
	private int GetVisibleFilterLogValue() { }

	// RVA: 0x1C207A8 Offset: 0x1C207A8 VA: 0x1C207A8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C208C0 Offset: 0x1C208C0 VA: 0x1C208C0
	private int <CollectPrioritizedEventMarkers>b__49_1(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x1C209D8 Offset: 0x1C209D8 VA: 0x1C209D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C209E0 Offset: 0x1C209E0 VA: 0x1C209E0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C209E8 Offset: 0x1C209E8 VA: 0x1C209E8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MarkerCandidate // TypeDefIndex: 16080
{

	// Fields
	public long TimeMs; // 0x10
	public EJOOBILOJIF EventData; // 0x18
	public UIBRMatchReviewTimelineEventController.ETimelineMarkerType LowerType; // 0x20
	public bool IsSelfEvent; // 0x24
	public Color BubbleTint; // 0x28

	// Methods

	// RVA: 0x1C20434 Offset: 0x1C20434 VA: 0x1C20434
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MarkerStackEntry // TypeDefIndex: 16081
{

	// Fields
	public long TimeMs; // 0x10
	public int CreateOrder; // 0x18
	public UIBRMatchReviewTimelineEventController Controller; // 0x20

	// Methods

	// RVA: 0x1C1F010 Offset: 0x1C1F010 VA: 0x1C1F010
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16082
{

	// Fields
	public static readonly UIBRMatchReviewTimelineBarController.<>c <>9; // 0x0
	public static Comparison<UIBRMatchReviewTimelineBarController.MarkerCandidate> <>9__33_0; // 0x8
	public static Comparison<UIBRMatchReviewTimelineBarController.MarkerStackEntry> <>9__36_0; // 0x10
	public static Comparison<EJOOBILOJIF> <>9__49_0; // 0x18

	// Methods

	// RVA: 0x1C209F0 Offset: 0x1C209F0 VA: 0x1C209F0
	private static void .cctor() { }

	// RVA: 0x1C20A54 Offset: 0x1C20A54 VA: 0x1C20A54
	public void .ctor() { }

	// RVA: 0x1C20A5C Offset: 0x1C20A5C VA: 0x1C20A5C
	internal int <RebuildMarkers>b__33_0(UIBRMatchReviewTimelineBarController.MarkerCandidate a, UIBRMatchReviewTimelineBarController.MarkerCandidate b) { }

	// RVA: 0x1C20A88 Offset: 0x1C20A88 VA: 0x1C20A88
	internal int <ApplyMarkerStackingOrder>b__36_0(UIBRMatchReviewTimelineBarController.MarkerStackEntry a, UIBRMatchReviewTimelineBarController.MarkerStackEntry b) { }

	// RVA: 0x1C20AE0 Offset: 0x1C20AE0 VA: 0x1C20AE0
	internal int <CollectPrioritizedEventMarkers>b__49_0(EJOOBILOJIF a, EJOOBILOJIF b) { }
}
