// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewMapController : UIMapBaseController // TypeDefIndex: 19909
{

	// Fields
	private UIBRMatchReviewMapView m_View; // 0xC0
	private readonly Dictionary<long, UIBRMatchReviewPlayerPathController> m_PathControllers; // 0xC8
	private readonly Dictionary<long, List<EJOOBILOJIF>> m_PlayerMapEvents; // 0xD0
	private readonly HashSet<uint> m_VisiblePlayerIds; // 0xD8
	private Dictionary<byte, uint> m_ShortToFullPlayerId; // 0xE0
	private BRMatchReviewClientData m_MatchData; // 0xE8
	private List<KFEKHDCHDGH> m_LocalTeamPlayers; // 0xF0
	private bool m_IsTeammatesKillShow; // 0xF8
	private int m_CurrentSafeZonePhase; // 0xFC
	private bool m_AirLineVisible; // 0x100
	private long m_LastTickMs; // 0x108
	private const float MAX_MAP_SCALE = 4;
	private const float MAX_MAP_INIT_SIZE = 750;
	private readonly Dictionary<int, LeanFinger> m_CacheFinger; // 0x110
	private readonly List<Vector2> m_ActiveNodeLocalPositions; // 0x118
	private const float MIN_AUTO_SCALE_SIDE_METER = 1;
	private const int BOOYAH_TRIGGER_EVENT_MAX_DELTA_MS = 1000;
	private const int ENERGY_DEVICE_REVIVE_SUPPRESS_DISTANCE_X100 = 2000;
	private readonly List<UIBRMatchReviewPlayerPathController.EventLayerInfo> m_EventLayerInfos; // 0x120
	private bool m_IsAutoScaleMode; // 0x128
	private bool m_IsAutoScaleAdjusting; // 0x129
	private float m_LastMapOperationRealtime; // 0x12C
	private EPlaybackState m_PlaybackState; // 0x130
	private float m_AutoScaleActiveWindowSec; // 0x134
	private float m_AutoScaleSafeMarginMeter; // 0x138
	private float m_AutoScaleDiffThresholdMeter; // 0x13C
	private float m_AutoScaleStopThresholdMeter; // 0x140
	private float m_AutoScaleManualIdleSec; // 0x144
	private float m_AutoScaleMaxScale; // 0x148
	private float m_AutoScaleCenterLerpAlpha; // 0x14C
	private float m_AutoScaleScaleLerpAlpha; // 0x150
	private static readonly Color[] s_MemberColors; // 0x0
	[CompilerGenerated]
	private Action<Vector3> OnIconScaleChanged; // 0x158

	// Methods

	// RVA: 0x2E2AD48 Offset: 0x2E2AD48 VA: 0x2E2AD48
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E2ADFC Offset: 0x2E2ADFC VA: 0x2E2ADFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E2B2A4 Offset: 0x2E2B2A4 VA: 0x2E2B2A4 Slot: 56
	protected override UIMapContentController OpenMapContentController(Transform tr) { }

	// RVA: 0x2E2B384 Offset: 0x2E2B384 VA: 0x2E2B384 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E2B6BC Offset: 0x2E2B6BC VA: 0x2E2B6BC
	public Transform GetMapPanelTransform() { }

	// RVA: 0x2E2B790 Offset: 0x2E2B790 VA: 0x2E2B790
	public UIMapUtil.MapOffsetContext GetMapOffsetContext() { }

	[CompilerGenerated]
	// RVA: 0x2E2B864 Offset: 0x2E2B864 VA: 0x2E2B864
	public void add_OnIconScaleChanged(Action<Vector3> value) { }

	[CompilerGenerated]
	// RVA: 0x2E2B918 Offset: 0x2E2B918 VA: 0x2E2B918
	public void remove_OnIconScaleChanged(Action<Vector3> value) { }

	// RVA: 0x2E2B9CC Offset: 0x2E2B9CC VA: 0x2E2B9CC
	public Vector3 GetCurrentIconScale() { }

	// RVA: 0x2E2BB9C Offset: 0x2E2BB9C VA: 0x2E2BB9C
	public float GetMapZoomProgress() { }

	// RVA: 0x2E2BDE4 Offset: 0x2E2BDE4 VA: 0x2E2BDE4
	public int GetMaxPanelDepth() { }

	// RVA: 0x2E2BF50 Offset: 0x2E2BF50 VA: 0x2E2BF50 Slot: 66
	protected virtual void OnEnable() { }

	// RVA: 0x2E2C250 Offset: 0x2E2C250 VA: 0x2E2C250 Slot: 67
	protected virtual void OnDisable() { }

	// RVA: 0x2E2C5D4 Offset: 0x2E2C5D4 VA: 0x2E2C5D4
	public void LoadData(BRMatchReviewClientData data) { }

	// RVA: 0x2E2D028 Offset: 0x2E2D028 VA: 0x2E2D028
	public void Tick(long currentMs, bool isTimelineJump = false) { }

	// RVA: 0x2E2DE80 Offset: 0x2E2DE80 VA: 0x2E2DE80
	public void SetPlaybackState(EPlaybackState state) { }

	// RVA: 0x2E2DEE0 Offset: 0x2E2DEE0 VA: 0x2E2DEE0
	public void SetAutoScaleMode(bool isAuto) { }

	// RVA: 0x2E2DF58 Offset: 0x2E2DF58 VA: 0x2E2DF58
	public void ToggleAutoScaleMode() { }

	// RVA: 0x2E2E014 Offset: 0x2E2E014 VA: 0x2E2E014
	public bool IsAutoScaleMode() { }

	// RVA: 0x2E2C814 Offset: 0x2E2C814 VA: 0x2E2C814
	private void LoadAutoScaleConfig(BRMatchReviewAutoScaleConfig config) { }

	// RVA: 0x2E2E074 Offset: 0x2E2E074 VA: 0x2E2E074
	public void SetTeammatesKillVisible(bool visible) { }

	// RVA: 0x2E2E780 Offset: 0x2E2E780 VA: 0x2E2E780
	public void SetPlayerPathVisible(long playerID, bool visible) { }

	// RVA: 0x2E2D0CC Offset: 0x2E2D0CC VA: 0x2E2D0CC
	private void UpdateSafeZone(long ms) { }

	// RVA: 0x2E2D50C Offset: 0x2E2D50C VA: 0x2E2D50C
	private void UpdateAirLine(long ms) { }

	// RVA: 0x2E2D70C Offset: 0x2E2D70C VA: 0x2E2D70C
	private void UpdatePlayerPaths(long ms) { }

	// RVA: 0x2E2E3DC Offset: 0x2E2E3DC VA: 0x2E2E3DC
	private void RefreshEventItemLayers(long ms) { }

	// RVA: 0x2E2D904 Offset: 0x2E2D904 VA: 0x2E2D904
	private void UpdateAutoScale(long currentMs, bool forceRefresh = false) { }

	// RVA: 0x2E2EF64 Offset: 0x2E2EF64 VA: 0x2E2EF64
	private void ResetReplayMapToInitialView() { }

	// RVA: 0x2E2EEC4 Offset: 0x2E2EEC4 VA: 0x2E2EEC4
	private bool IsAirLineFinished(long currentMs) { }

	// RVA: 0x2E2FBAC Offset: 0x2E2FBAC VA: 0x2E2FBAC
	private bool IsLocalRectVisible(float minX, float maxX, float minY, float maxY, float clipWidth, float currentScale, float toleranceLocal) { }

	// RVA: 0x2E2F8F0 Offset: 0x2E2F8F0 VA: 0x2E2F8F0
	private void FitReplayMapToLocalSquare(Vector2 centerLocalPos, float squareSideLocal, float clipWidth, bool snapToTarget = false) { }

	// RVA: 0x2E2FDB8 Offset: 0x2E2FDB8 VA: 0x2E2FDB8
	private void ClampReplayMapPanelPosition(Transform mapPanel, float clipWidth) { }

	// RVA: 0x2E2BCF8 Offset: 0x2E2BCF8 VA: 0x2E2BCF8
	private float GetAutoScaleMaxScale() { }

	// RVA: 0x2E2F460 Offset: 0x2E2F460 VA: 0x2E2F460
	private void CollectActiveInfoNodes(long currentMs, UIMapUtil.MapOffsetContext ctx, List<Vector2> result) { }

	// RVA: 0x2E2FFFC Offset: 0x2E2FFFC VA: 0x2E2FFFC
	private bool TryAddWorldIntNode(int worldIntX, int worldIntZ, UIMapUtil.MapOffsetContext ctx, List<Vector2> result) { }

	// RVA: 0x2E2FF44 Offset: 0x2E2FF44 VA: 0x2E2FF44
	private bool IsVisibleLocalTeamPlayer(uint playerID) { }

	// RVA: 0x2E2C9B8 Offset: 0x2E2C9B8 VA: 0x2E2C9B8
	private void CreateLocalTeamPaths() { }

	// RVA: 0x2E303B0 Offset: 0x2E303B0 VA: 0x2E303B0
	private void CreatePlayerPath(KFEKHDCHDGH playerInfo, Color color, bool isLocalPlayer) { }

	// RVA: 0x2E312EC Offset: 0x2E312EC VA: 0x2E312EC
	private bool GetPathIsHiddenAfterDeath() { }

	// RVA: 0x2E2CDEC Offset: 0x2E2CDEC VA: 0x2E2CDEC
	private void RefreshPathIconScale() { }

	// RVA: 0x2E2BA24 Offset: 0x2E2BA24 VA: 0x2E2BA24
	private Vector3 CalcFixedScreenIconScale() { }

	// RVA: 0x2E307D4 Offset: 0x2E307D4 VA: 0x2E307D4
	private List<EJOOBILOJIF> CollectPlayerEvents(long playerID) { }

	// RVA: 0x2E31B6C Offset: 0x2E31B6C VA: 0x2E31B6C
	private bool IsMapKillDisplayEventDuringPlayerDeath(EJOOBILOJIF evt, uint playerID) { }

	// RVA: 0x2E31ED0 Offset: 0x2E31ED0 VA: 0x2E31ED0
	private static bool IsMapKillDisplayEvent(EJOOBILOJIF evt) { }

	// RVA: 0x2E31F48 Offset: 0x2E31F48 VA: 0x2E31F48
	private static bool IsReviveReceivedByPlayer(EJOOBILOJIF evt, uint playerID) { }

	// RVA: 0x2E3197C Offset: 0x2E3197C VA: 0x2E3197C
	private bool IsEnergyDeviceReviveSuppressedOnMap(EJOOBILOJIF evt) { }

	// RVA: 0x2E31FEC Offset: 0x2E31FEC VA: 0x2E31FEC
	private static bool IsWithinEnergyDeviceReviveSuppressDistance(EJOOBILOJIF reviveEvent, EJOOBILOJIF highRiskPointEvent) { }

	// RVA: 0x2E31824 Offset: 0x2E31824 VA: 0x2E31824
	private bool IsBooyahTriggerMapEvent(EJOOBILOJIF evt) { }

	// RVA: 0x2E32078 Offset: 0x2E32078 VA: 0x2E32078
	private EJOOBILOJIF FindBooyahTriggerEvent(int booyahMs) { }

	// RVA: 0x2E321FC Offset: 0x2E321FC VA: 0x2E321FC
	private bool IsSameEvent(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x2E30C8C Offset: 0x2E30C8C VA: 0x2E30C8C
	private List<EJBLJMCCHFG> CollectPlayerTeleportEvents(long playerID) { }

	// RVA: 0x2E30F40 Offset: 0x2E30F40 VA: 0x2E30F40
	private List<long> CollectPlayerReviveReceivedMs(long playerID) { }

	// RVA: 0x2E2AFD8 Offset: 0x2E2AFD8 VA: 0x2E2AFD8
	private void InitMapPanelScale() { }

	// RVA: 0x2E3233C Offset: 0x2E3233C VA: 0x2E3233C
	private void OnGesture(List<LeanFinger> fingers) { }

	// RVA: 0x2E32948 Offset: 0x2E32948 VA: 0x2E32948
	private void EnterManualScaleMode() { }

	// RVA: 0x2E329B4 Offset: 0x2E329B4 VA: 0x2E329B4
	private void OnFingerSet(LeanFinger finger) { }

	// RVA: 0x2E32B14 Offset: 0x2E32B14 VA: 0x2E32B14
	private void OnFingerDown(LeanFinger finger) { }

	// RVA: 0x2E32780 Offset: 0x2E32780 VA: 0x2E32780
	private bool IsMapTouched(LeanFinger finger) { }

	// RVA: 0x2E32BB8 Offset: 0x2E32BB8 VA: 0x2E32BB8
	private bool IsMapObject(GameObject go) { }

	// RVA: 0x2E2B3F0 Offset: 0x2E2B3F0 VA: 0x2E2B3F0
	private void ClearPaths() { }

	// RVA: 0x2E2F158 Offset: 0x2E2F158 VA: 0x2E2F158
	private bool TryGetAutoScaleWindowBounds(long currentMs, out Vector2 min, out Vector2 max) { }

	// RVA: 0x2E302F0 Offset: 0x2E302F0 VA: 0x2E302F0
	private static Color GetMemberColor(int idx) { }

	// RVA: 0x2E330BC Offset: 0x2E330BC VA: 0x2E330BC
	public void .ctor() { }

	// RVA: 0x2E33338 Offset: 0x2E33338 VA: 0x2E33338
	private static void .cctor() { }

	// RVA: 0x2E33404 Offset: 0x2E33404 VA: 0x2E33404
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E3340C Offset: 0x2E3340C VA: 0x2E3340C
	public UIMapContentController <>iFixBaseProxy_OpenMapContentController(Transform P0) { }

	// RVA: 0x2E33414 Offset: 0x2E33414 VA: 0x2E33414
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19908
{

	// Fields
	public static readonly UIBRMatchReviewMapController.<>c <>9; // 0x0
	public static Comparison<EJOOBILOJIF> <>9__74_0; // 0x8
	public static Comparison<EJOOBILOJIF> <>9__75_0; // 0x10
	public static Comparison<long> <>9__84_0; // 0x18

	// Methods

	// RVA: 0x2E3341C Offset: 0x2E3341C VA: 0x2E3341C
	private static void .cctor() { }

	// RVA: 0x2E33480 Offset: 0x2E33480 VA: 0x2E33480
	public void .ctor() { }

	// RVA: 0x2E33488 Offset: 0x2E33488 VA: 0x2E33488
	internal int <CollectPlayerEvents>b__74_0(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x2E334B4 Offset: 0x2E334B4 VA: 0x2E334B4
	internal int <IsMapKillDisplayEventDuringPlayerDeath>b__75_0(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x2E334E8 Offset: 0x2E334E8 VA: 0x2E334E8
	internal int <CollectPlayerReviveReceivedMs>b__84_0(long a, long b) { }
}
