// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewController : UIPopupWindowController // TypeDefIndex: 16072
{

	// Fields
	private UIBRMatchReviewView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private const int FOREGROUND_PANEL_DEPTH_STEP = 10;
	private UIBRMatchReviewTimelineBarController m_TimelineBarController; // 0x100
	private UIBRMatchReviewMapController m_MapController; // 0x108
	private UIBRMatchReviewBattleLogController m_BattleLogController; // 0x110
	private UIBRMatchReviewTeammatePanelController m_TeammatePanelController; // 0x118
	private UIBRMatchReviewLegendsController m_LegendsController; // 0x120
	private UIBRMatchReviewRecordController m_RecordController; // 0x128
	private LIPMBAIFHEG m_MatchData; // 0x130
	private BRMatchReviewHeatmapRenderer m_HeatmapRenderer; // 0x138
	private BRMatchReviewSurvivalTracker m_SurvivalTracker; // 0x140
	private BRMatchReviewMapObjectRenderer m_MapObjectRenderer; // 0x148
	private const int INVALID_SURVIVAL_DISPLAY_COUNT = -1;
	private const float MAP_OBJECT_BASE_SCALE_MIN = 0.7;
	private const float MAP_OBJECT_BASE_SCALE_MAX = 1;
	private int m_LastAliveTeamCount; // 0x150
	private int m_LastAlivePlayerCount; // 0x154
	private BRMatchReviewPlaybackEngine m_PlaybackEngine; // 0x158
	private bool m_RuntimeStateCleaned; // 0x160
	private float m_OpenRealtime; // 0x164
	private bool m_HasSentExitLog; // 0x168
	private float m_MaxReviewTimeMs; // 0x16C
	private long m_MatchDurationMs; // 0x170
	private bool m_GroupWaitingWasVisibleOnOpen; // 0x178
	private const float LAYOUT_REFERENCE_WIDTH = 1500;
	private const float LAYOUT_RIGHT_COMPACT_SCALE = 0.88;
	private const float LAYOUT_LEFT_OFFSET_FACTOR = 0.5;
	private const float LAYOUT_RIGHT_OFFSET_FACTOR = 0.25;
	private const long MIN_TIMELINE_DURATION_MS = 1000;
	private const long INVALID_TIMELINE_TIME_MS = -1;

	// Methods

	// RVA: 0x1C058D4 Offset: 0x1C058D4 VA: 0x1C058D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C05980 Offset: 0x1C05980 VA: 0x1C05980 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C06064 Offset: 0x1C06064 VA: 0x1C06064
	private void LiftViewPanelsAboveMap() { }

	// RVA: 0x1C06324 Offset: 0x1C06324 VA: 0x1C06324 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C06448 Offset: 0x1C06448 VA: 0x1C06448
	private void ApplyResolutionLayout() { }

	// RVA: 0x1C06824 Offset: 0x1C06824 VA: 0x1C06824
	private static void ApplyContainerLayout(GameObject container, float localX, float scale) { }

	// RVA: 0x1C065C8 Offset: 0x1C065C8 VA: 0x1C065C8
	private void TryLoadDataFromModel() { }

	// RVA: 0x1C070E8 Offset: 0x1C070E8 VA: 0x1C070E8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C066F8 Offset: 0x1C066F8 VA: 0x1C066F8
	private void HideUnderlyingWaitingViewsForReview() { }

	// RVA: 0x1C078A0 Offset: 0x1C078A0 VA: 0x1C078A0
	private void RestoreUnderlyingWaitingViewsAfterReview() { }

	// RVA: 0x1C07B38 Offset: 0x1C07B38 VA: 0x1C07B38
	private bool CanCurrentlyShowGroupWaiting(UIMatchMakingManager matchMaking) { }

	// RVA: 0x1C079F4 Offset: 0x1C079F4 VA: 0x1C079F4
	private UIMatchMakingManager GetCurrentSceneMatchMakingManager() { }

	// RVA: 0x1C07C54 Offset: 0x1C07C54 VA: 0x1C07C54 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C07580 Offset: 0x1C07580 VA: 0x1C07580
	private void CleanupRuntimeState() { }

	// RVA: 0x1C07D50 Offset: 0x1C07D50 VA: 0x1C07D50
	private void OnMapIconScaleChanged(Vector3 iconScale) { }

	// RVA: 0x1C07FF4 Offset: 0x1C07FF4 VA: 0x1C07FF4
	private LFHPFJJAJGN FindMyTeam(ulong localUserID) { }

	// RVA: 0x1C0816C Offset: 0x1C0816C VA: 0x1C0816C
	private HashSet<uint> CollectPlayerIds(List<KFEKHDCHDGH> players) { }

	// RVA: 0x1C082CC Offset: 0x1C082CC VA: 0x1C082CC
	private List<EJOOBILOJIF> FilterMyTeamEvents(HashSet<uint> myTeamPlayerIds, List<KFEKHDCHDGH> myTeamPlayers) { }

	// RVA: 0x1C08D30 Offset: 0x1C08D30 VA: 0x1C08D30
	private static List<EJOOBILOJIF> FilterPreFirstDeathParachuteLandEvents(List<EJOOBILOJIF> events) { }

	// RVA: 0x1C09074 Offset: 0x1C09074 VA: 0x1C09074
	private static bool IsPreFirstDeathParachuteLandEvent(EJOOBILOJIF evt, Dictionary<uint, int> firstDeathMsByPlayer) { }

	// RVA: 0x1C08660 Offset: 0x1C08660 VA: 0x1C08660
	private HashSet<ulong> BuildMyTeamDeathKeys(HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1C08C38 Offset: 0x1C08C38 VA: 0x1C08C38
	private static bool IsMyTeamKilledByEnemy(EJOOBILOJIF evt, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1C088F4 Offset: 0x1C088F4 VA: 0x1C088F4
	private static bool IsEnemyTeamEliminatedByMyTeam(EJOOBILOJIF evt, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1C08A18 Offset: 0x1C08A18 VA: 0x1C08A18
	private static bool IsMyTeamEliminatedByEnemy(EJOOBILOJIF evt, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1C08B10 Offset: 0x1C08B10 VA: 0x1C08B10
	private static void AddDisplayDeathEventIfNeeded(List<EJOOBILOJIF> result, HashSet<ulong> deathKeys, EJOOBILOJIF sourceEvent) { }

	// RVA: 0x1C0919C Offset: 0x1C0919C VA: 0x1C0919C
	private static ulong BuildDeathKey(uint playerId, int ms) { }

	// RVA: 0x1C09200 Offset: 0x1C09200 VA: 0x1C09200
	private static EJOOBILOJIF CreateDisplayDeathEvent(EJOOBILOJIF killEvent) { }

	// RVA: 0x1C092D0 Offset: 0x1C092D0 VA: 0x1C092D0
	private Dictionary<uint, KFEKHDCHDGH> BuildPlayerIdToInfo() { }

	// RVA: 0x1C09554 Offset: 0x1C09554 VA: 0x1C09554
	private void InitHeatmapRenderer(Dictionary<uint, KFEKHDCHDGH> playerInfoDict, HashSet<uint> myTeamPlayerIds, uint localPlayerId, long enemyLayerRevealTimeMs) { }

	// RVA: 0x1C09970 Offset: 0x1C09970 VA: 0x1C09970
	private uint FindLocalPlayerID() { }

	// RVA: 0x1C09B24 Offset: 0x1C09B24 VA: 0x1C09B24
	private void InitMapObjectRenderer(HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1C07E70 Offset: 0x1C07E70 VA: 0x1C07E70
	private void RefreshMapObjectBaseScale() { }

	// RVA: 0x1C09EF0 Offset: 0x1C09EF0 VA: 0x1C09EF0
	private void InitSurvivalTracker() { }

	// RVA: 0x1C09F64 Offset: 0x1C09F64 VA: 0x1C09F64
	private void RefreshSurvivalDisplay(float currentTimeMs) { }

	// RVA: 0x1C063EC Offset: 0x1C063EC VA: 0x1C063EC
	private void ResetSurvivalDisplayCache() { }

	// RVA: 0x1C0A084 Offset: 0x1C0A084 VA: 0x1C0A084
	private void EnsureLegendsController() { }

	// RVA: 0x1C0A274 Offset: 0x1C0A274 VA: 0x1C0A274
	private void InitLegends() { }

	// RVA: 0x1C0A550 Offset: 0x1C0A550 VA: 0x1C0A550
	public void OnLegendToggled(EBRMatchReviewLegendType type, bool isOn) { }

	// RVA: 0x1C0A658 Offset: 0x1C0A658 VA: 0x1C0A658
	private void OnLegendsClick() { }

	// RVA: 0x1C0A84C Offset: 0x1C0A84C VA: 0x1C0A84C
	public void OnTeamMemberVisibilityChanged(uint playerId, bool isVisible) { }

	// RVA: 0x1C0AA80 Offset: 0x1C0AA80 VA: 0x1C0AA80
	public HashSet<uint> GetVisiblePlayerIds() { }

	// RVA: 0x1C0AB54 Offset: 0x1C0AB54 VA: 0x1C0AB54
	private static HashSet<uint> ClonePlayerIdSet(HashSet<uint> playerIds) { }

	// RVA: 0x1C0AC18 Offset: 0x1C0AC18 VA: 0x1C0AC18
	public void LoadMockData() { }

	// RVA: 0x1C06948 Offset: 0x1C06948 VA: 0x1C06948
	public void LoadData(BRMatchReviewClientData data) { }

	// RVA: 0x1C0AC7C Offset: 0x1C0AC7C VA: 0x1C0AC7C
	private List<EJOOBILOJIF> FilterPreAirLineDeathEvents(List<EJOOBILOJIF> events) { }

	// RVA: 0x1C0B540 Offset: 0x1C0B540 VA: 0x1C0B540
	private static List<EJOOBILOJIF> FilterAutoSpeedEvents(List<EJOOBILOJIF> events, uint localPlayerId, bool isTeammatesKillShow) { }

	// RVA: 0x1C0B910 Offset: 0x1C0B910 VA: 0x1C0B910
	private static bool IsTeammateKillHiddenByConfig(EJOOBILOJIF evt, uint localPlayerId) { }

	// RVA: 0x1C0B338 Offset: 0x1C0B338 VA: 0x1C0B338
	private static List<EJOOBILOJIF> FilterEventsUntil(List<EJOOBILOJIF> events, long endTimeMs) { }

	// RVA: 0x1C0B1E0 Offset: 0x1C0B1E0 VA: 0x1C0B1E0
	private static long CalcTotalDuration(BRMatchReviewClientData data, List<EJOOBILOJIF> myTeamEvents, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1C0AED4 Offset: 0x1C0AED4 VA: 0x1C0AED4
	private static long FindEnemyLayerRevealTimeMs(List<EJOOBILOJIF> events, uint localPlayerId, HashSet<uint> myTeamPlayerIds, LNPCEDCDODO airLine) { }

	// RVA: 0x1C0C5C4 Offset: 0x1C0C5C4 VA: 0x1C0C5C4
	private static long GetAirLineEndMs(LNPCEDCDODO airLine) { }

	// RVA: 0x1C0B9B0 Offset: 0x1C0B9B0 VA: 0x1C0B9B0
	private static long FindMyTeamBooyahTimeMs(BRMatchReviewClientData data, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1C0BB38 Offset: 0x1C0BB38 VA: 0x1C0BB38
	private static long FindMyTeamAllDeadTimeMs(List<EJOOBILOJIF> myTeamEvents, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1C0C638 Offset: 0x1C0C638 VA: 0x1C0C638
	private static bool TryGetRevivedMyTeamPlayerId(EJOOBILOJIF evt, HashSet<uint> myTeamPlayerIds, out uint revivedPlayerId) { }

	// RVA: 0x1C0C7E0 Offset: 0x1C0C7E0 VA: 0x1C0C7E0
	private static bool IsSingleActorReviveSubType(MFAMMGKOIGG subType) { }

	// RVA: 0x1C0C0C8 Offset: 0x1C0C0C8 VA: 0x1C0C0C8
	private static bool HasMyTeamEventAfter(List<EJOOBILOJIF> myTeamEvents, long timeMs) { }

	// RVA: 0x1C0C1C4 Offset: 0x1C0C1C4 VA: 0x1C0C1C4
	private static long CalcFallbackTotalDuration(BRMatchReviewClientData data) { }

	// RVA: 0x1C07284 Offset: 0x1C07284 VA: 0x1C07284
	private void SendBRTacticalReviewExitLog() { }

	// RVA: 0x1C0CA18 Offset: 0x1C0CA18 VA: 0x1C0CA18
	private int GetMatchTimeSeconds() { }

	// RVA: 0x1C0C908 Offset: 0x1C0C908 VA: 0x1C0C908
	public void MarkReviewTimeReached(float reviewTimeMs) { }

	// RVA: 0x1C0C980 Offset: 0x1C0C980 VA: 0x1C0C980
	private static int MsToSecondsInt(long ms) { }

	// RVA: 0x1C04C44 Offset: 0x1C04C44 VA: 0x1C04C44
	public float GetCurrentTimeMs() { }

	// RVA: 0x1C0CB60 Offset: 0x1C0CB60 VA: 0x1C0CB60
	public float GetTotalTimeMs() { }

	// RVA: 0x1C0CBE4 Offset: 0x1C0CBE4 VA: 0x1C0CBE4
	public EPlaybackState GetPlaybackState() { }

	// RVA: 0x1C0CC68 Offset: 0x1C0CC68 VA: 0x1C0CC68
	public float GetPlaybackSpeed() { }

	// RVA: 0x1C0CCEC Offset: 0x1C0CCEC VA: 0x1C0CCEC
	public bool GetIsAutoPlay() { }

	// RVA: 0x1C0CD70 Offset: 0x1C0CD70 VA: 0x1C0CD70
	public float EvaluateAutoSpeed(float currentTimeMs) { }

	// RVA: 0x1C0CE7C Offset: 0x1C0CE7C VA: 0x1C0CE7C
	public LIPMBAIFHEG GetMatchData() { }

	// RVA: 0x1C06FF4 Offset: 0x1C06FF4 VA: 0x1C06FF4
	public void StartPlayback() { }

	// RVA: 0x1C0D240 Offset: 0x1C0D240 VA: 0x1C0D240
	public void StopPlayback() { }

	// RVA: 0x1C0D2EC Offset: 0x1C0D2EC VA: 0x1C0D2EC
	public void PausePlayback() { }

	// RVA: 0x1C0D39C Offset: 0x1C0D39C VA: 0x1C0D39C
	public void ResumePlayback() { }

	[IDTag(0)]
	// RVA: 0x1C0D44C Offset: 0x1C0D44C VA: 0x1C0D44C
	public void SeekPlaybackTime(float timeMs) { }

	[IDTag(1)]
	// RVA: 0x1C0472C Offset: 0x1C0472C VA: 0x1C0472C
	public void SeekPlaybackTime(long timeMs) { }

	// RVA: 0x1C0D5B4 Offset: 0x1C0D5B4 VA: 0x1C0D5B4
	public void SetPlaybackTime(float timeMs) { }

	// RVA: 0x1C0D6F4 Offset: 0x1C0D6F4 VA: 0x1C0D6F4
	private void Update() { }

	// RVA: 0x1C0CE08 Offset: 0x1C0CE08 VA: 0x1C0CE08
	private float EvaluatePlaybackSpeed(float currentTimeMs) { }

	// RVA: 0x1C0CED4 Offset: 0x1C0CED4 VA: 0x1C0CED4
	private void RefreshAllModules(bool isTimelineJump = false) { }

	// RVA: 0x1C0D940 Offset: 0x1C0D940 VA: 0x1C0D940
	private void OnCloseClick() { }

	// RVA: 0x1C0D99C Offset: 0x1C0D99C VA: 0x1C0D99C
	public void .ctor() { }

	// RVA: 0x1C0DAE8 Offset: 0x1C0DAE8 VA: 0x1C0DAE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C0DAF0 Offset: 0x1C0DAF0 VA: 0x1C0DAF0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C0DAF8 Offset: 0x1C0DAF8 VA: 0x1C0DAF8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C0DB00 Offset: 0x1C0DB00 VA: 0x1C0DB00
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16071
{

	// Fields
	public static readonly UIBRMatchReviewController.<>c <>9; // 0x0
	public static Comparison<EJOOBILOJIF> <>9__46_0; // 0x8
	public static Comparison<EJOOBILOJIF> <>9__83_0; // 0x10

	// Methods

	// RVA: 0x1C0DB08 Offset: 0x1C0DB08 VA: 0x1C0DB08
	private static void .cctor() { }

	// RVA: 0x1C0DB6C Offset: 0x1C0DB6C VA: 0x1C0DB6C
	public void .ctor() { }

	// RVA: 0x1C0DB74 Offset: 0x1C0DB74 VA: 0x1C0DB74
	internal int <FilterMyTeamEvents>b__46_0(EJOOBILOJIF a, EJOOBILOJIF b) { }

	// RVA: 0x1C0DBA0 Offset: 0x1C0DBA0 VA: 0x1C0DBA0
	internal int <FindMyTeamAllDeadTimeMs>b__83_0(EJOOBILOJIF a, EJOOBILOJIF b) { }
}
