// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BRMatchReviewHeatmapRenderer // TypeDefIndex: 16059
{

	// Fields
	private const int HEATMAP_DOT_SIZE = 100;
	private const float HEATMAP_DOT_ALPHA = 0.25;
	private const int PRECISE_DOT_SIZE_X = 28;
	private const int PRECISE_DOT_SIZE_Y = 36;
	private const float PRECISE_DOT_ALPHA = 1;
	private static readonly Color HEATMAP_DOT_COLOR; // 0x0
	private static readonly Color PRECISE_DOT_COLOR; // 0x10
	public static bool DebugColorFakeArrowBlack; // 0x20
	private static readonly Color FAKE_DEBUG_PRECISE_COLOR; // 0x24
	private static readonly Color FAKE_DEBUG_HEATMAP_COLOR; // 0x34
	private const string DOT_SCALE_NODE_NAME = "UIBRMatchReviewHeatmapDot_Scale";
	private const string HEATMAP_SPRITE_NAME = "FF_Quality_point";
	private const string PRECISE_SPRITE_NAME = "Minimap_enemeySign";
	private const byte DOT_SPRITE_MODE_NONE = 0;
	private const byte DOT_SPRITE_MODE_HEATMAP = 1;
	private const byte DOT_SPRITE_MODE_PRECISE = 2;
	private const string KILL_FX_ANIM_CLIP = "UIFX_UIBRMatchReviewHeatmapDot_Red";
	private const string KILL_FX_NODE_NAME = "UIFX_UIBRMatchReviewHeatmapDot_Red";
	private const float KILL_FX_DURATION_SEC = 1.1;
	private Transform m_MapPanel; // 0x10
	private Transform m_Container; // 0x18
	private GameObject m_DotPrefab; // 0x20
	private List<UISprite> m_DotPool; // 0x28
	private List<Transform> m_DotRootPool; // 0x30
	private List<byte> m_DotSpriteModes; // 0x38
	private readonly HashSet<int> m_RenderedSlotsThisTick; // 0x40
	private readonly HashSet<int> m_RealPlayerOwnedSlots; // 0x48
	private UIAtlas m_PreciseAtlas; // 0x50
	private UIAtlas m_HeatmapAtlas; // 0x58
	private List<float> m_DotFacingAngles; // 0x60
	private const int FACING_MIN_MOVE = 200;
	private List<BJOMFDLNFOE> m_Positions; // 0x68
	private Dictionary<uint, List<BRMatchReviewHeatmapRenderer.PlayerTimedPos>> m_PlayerPosTimeline; // 0x70
	private List<uint> m_PlayerOrder; // 0x78
	private Dictionary<uint, int> m_PlayerToDotIdx; // 0x80
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x88
	private bool m_Initialized; // 0x90
	private Vector3 m_DotScale; // 0x94
	private readonly List<BRMatchReviewHeatmapRenderer.PendingDot> m_PendingDots; // 0xA0
	private uint m_LocalPlayerID; // 0xA8
	private Dictionary<uint, KFEKHDCHDGH> m_PlayerInfoDict; // 0xB0
	private HashSet<uint> m_MyTeamPlayerIds; // 0xB8
	private Dictionary<byte, uint> m_ShortToFullPlayerId; // 0xC0
	private long m_EnemyLayerRevealTimeMs; // 0xC8
	private uint m_PrecisePosDistance; // 0xD0
	private uint m_AIHideDistance; // 0xD4
	private uint m_FullAIThreshold; // 0xD8
	private uint m_SemiAIRandomRadius; // 0xDC
	private float m_RefreshIntervalMs; // 0xE0
	private float m_PreciseRefreshIntervalMs; // 0xE4
	private float m_SemiAIDecoyIntervalMs; // 0xE8
	private const int FAKE_AI_ZONE_SAMPLE_ATTEMPTS = 6;
	private const float DEATH_GLIDE_MAX_SPEED_MPS = 60;
	private uint m_MinNeighborInRadius; // 0xEC
	private float m_GroupRadius; // 0xF0
	private float m_GroupRadiusSq; // 0xF4
	private float m_LastRenderTimeMs; // 0xF8
	private List<FPNNMAIHADJ> m_SafeZones; // 0x100
	private int m_CurrentSafeZoneCenterX; // 0x108
	private int m_CurrentSafeZoneCenterZ; // 0x10C
	private int m_CurrentSafeZoneRadius; // 0x110
	private bool m_HasActiveSafeZone; // 0x114
	private List<BRMatchReviewHeatmapRenderer.TeamMemberPos> m_TeamPositions; // 0x118
	private Dictionary<uint, List<BRMatchReviewHeatmapRenderer.FakeAIEntry>> m_FakeAITimeline; // 0x120
	private bool m_IsSemiAIMatch; // 0x128
	private readonly List<BRMatchReviewHeatmapRenderer.KillEvent> m_SortedKillEvents; // 0x130
	private readonly List<BRMatchReviewHeatmapRenderer.LifeStateEvent> m_SortedLifeStateEvents; // 0x138
	private int m_NextKillEventIdx; // 0x140
	private int m_NextLifeStateEventIdx; // 0x144
	private readonly HashSet<uint> m_DeadPlayerIds; // 0x148
	private long m_LastKillTickMs; // 0x150
	private long m_LastLifeStateTickMs; // 0x158
	private readonly List<BRMatchReviewHeatmapRenderer.KillFXEntry> m_ActiveKillFX; // 0x160
	private Dictionary<uint, List<BRMatchReviewHeatmapRenderer.LifeWindow>> m_PlayerLifeWindows; // 0x168
	private Dictionary<uint, List<BRMatchReviewHeatmapRenderer.PlayerTimedPos>> m_PlayerDeathSamples; // 0x170

	// Methods

	// RVA: 0x1BF1194 Offset: 0x1BF1194 VA: 0x1BF1194
	public void Init(Transform mapPanel, UIMapUtil.MapOffsetContext mapOffsetContext, GameObject dotPrefab) { }

	// RVA: 0x1BF16B8 Offset: 0x1BF16B8 VA: 0x1BF16B8
	public void SetPlayerContext(uint localPlayerId, Dictionary<uint, KFEKHDCHDGH> playerInfoDict, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1BF1EC0 Offset: 0x1BF1EC0 VA: 0x1BF1EC0
	public void SetEnemyLayerRevealTimeMs(long revealTimeMs) { }

	// RVA: 0x1BF1F28 Offset: 0x1BF1F28 VA: 0x1BF1F28
	public void SetConfig(MatchReviewParamData paramData) { }

	// RVA: 0x1BF20C4 Offset: 0x1BF20C4 VA: 0x1BF20C4
	private static uint ToWorldIntDistance(float meters) { }

	// RVA: 0x1BF2244 Offset: 0x1BF2244 VA: 0x1BF2244
	public void SetPositionData(List<BJOMFDLNFOE> positions) { }

	// RVA: 0x1BF19CC Offset: 0x1BF19CC VA: 0x1BF19CC
	private void BuildPlayerPosTimeline() { }

	// RVA: 0x1BF2B40 Offset: 0x1BF2B40 VA: 0x1BF2B40
	private void BuildPlayerLifeWindows() { }

	// RVA: 0x1BF2EF0 Offset: 0x1BF2EF0 VA: 0x1BF2EF0
	private void AddLifeWindow(uint playerId, long startMs, long endMs) { }

	// RVA: 0x1BF22B4 Offset: 0x1BF22B4 VA: 0x1BF22B4
	private void TagTimelineLifeSegments() { }

	// RVA: 0x1BF26C0 Offset: 0x1BF26C0 VA: 0x1BF26C0
	private void InjectDeathSamplesIntoTimeline() { }

	// RVA: 0x1BF3460 Offset: 0x1BF3460 VA: 0x1BF3460
	private static bool IsDeathSampleEntry(BRMatchReviewHeatmapRenderer.PlayerTimedPos p) { }

	// RVA: 0x1BF3180 Offset: 0x1BF3180 VA: 0x1BF3180
	private void RemoveAllInjectedDeathSamples() { }

	// RVA: 0x1BF34BC Offset: 0x1BF34BC VA: 0x1BF34BC
	private static int CompareTimedPosByMs(BRMatchReviewHeatmapRenderer.PlayerTimedPos a, BRMatchReviewHeatmapRenderer.PlayerTimedPos b) { }

	// RVA: 0x1BF3378 Offset: 0x1BF3378 VA: 0x1BF3378
	private static int FindClosingLifeSegment(List<BRMatchReviewHeatmapRenderer.LifeWindow> windows, long deathMs) { }

	// RVA: 0x1BF3560 Offset: 0x1BF3560 VA: 0x1BF3560
	private static int FindLifeSegmentAt(List<BRMatchReviewHeatmapRenderer.LifeWindow> windows, long ms) { }

	// RVA: 0x1BF3668 Offset: 0x1BF3668 VA: 0x1BF3668
	private bool IsSampleFromEndedLife(uint playerId, BRMatchReviewHeatmapRenderer.PlayerTimedPos prev, long curMs) { }

	// RVA: 0x1BF1760 Offset: 0x1BF1760 VA: 0x1BF1760
	private void BuildShortPlayerIdLookup() { }

	// RVA: 0x1BF385C Offset: 0x1BF385C VA: 0x1BF385C
	private int CountPositionTimelineSamples() { }

	// RVA: 0x1BF3A00 Offset: 0x1BF3A00 VA: 0x1BF3A00
	public void BuildFakeAITimeline(List<EJOOBILOJIF> allEvents) { }

	// RVA: 0x1BF41BC Offset: 0x1BF41BC VA: 0x1BF41BC
	private int GetRemainingFakeAI(uint playerId, float timeMs) { }

	// RVA: 0x1BF4340 Offset: 0x1BF4340 VA: 0x1BF4340
	public void SetSafeZoneData(List<FPNNMAIHADJ> safeZones) { }

	// RVA: 0x1BF43A8 Offset: 0x1BF43A8 VA: 0x1BF43A8
	public void SetKillEventData(List<EJOOBILOJIF> allEvents, HashSet<uint> myTeamPlayerIds) { }

	[IDTag(1)]
	// RVA: 0x1BF50E0 Offset: 0x1BF50E0 VA: 0x1BF50E0
	private void AddLifeStateEvent(EJOOBILOJIF evt, int sequence) { }

	[IDTag(0)]
	// RVA: 0x1BF51EC Offset: 0x1BF51EC VA: 0x1BF51EC
	private void AddLifeStateEvent(long ms, uint playerId, bool isDead, int priority, int sequence) { }

	// RVA: 0x1BF5370 Offset: 0x1BF5370 VA: 0x1BF5370
	private static int CompareLifeStateEvent(BRMatchReviewHeatmapRenderer.LifeStateEvent a, BRMatchReviewHeatmapRenderer.LifeStateEvent b) { }

	// RVA: 0x1BF4E30 Offset: 0x1BF4E30 VA: 0x1BF4E30
	private static long VictimMsKey(long ms, uint playerId) { }

	// RVA: 0x1BF4E94 Offset: 0x1BF4E94 VA: 0x1BF4E94
	private void CollectEnemyDeathSample(EJOOBILOJIF deathEvt, HashSet<uint> myTeamPlayerIds) { }

	// RVA: 0x1BF5414 Offset: 0x1BF5414 VA: 0x1BF5414
	public void UpdateToTime(float currentTimeMs) { }

	// RVA: 0x1BF5684 Offset: 0x1BF5684 VA: 0x1BF5684
	private bool ShouldHideEnemyLayer(long curMs) { }

	// RVA: 0x1BF56F0 Offset: 0x1BF56F0 VA: 0x1BF56F0
	private void HideEnemyLayerForSuppressedPhase(float currentTimeMs) { }

	// RVA: 0x1BF57E4 Offset: 0x1BF57E4 VA: 0x1BF57E4
	private void UpdateLifeState(long curMs) { }

	// RVA: 0x1BF5DD4 Offset: 0x1BF5DD4 VA: 0x1BF5DD4
	private void ApplyLifeStateEvent(BRMatchReviewHeatmapRenderer.LifeStateEvent evt) { }

	// RVA: 0x1BF5920 Offset: 0x1BF5920 VA: 0x1BF5920
	private void UpdateKillFXState(long curMs) { }

	// RVA: 0x1BF5AD0 Offset: 0x1BF5AD0 VA: 0x1BF5AD0
	private void RenderHeatmapTick(float currentTimeMs) { }

	// RVA: 0x1BF6F18 Offset: 0x1BF6F18 VA: 0x1BF6F18
	private void CollectRealPlayerPendingDots(long curMs) { }

	// RVA: 0x1BF78D8 Offset: 0x1BF78D8 VA: 0x1BF78D8
	private void RenderPendingDotsWithClusterFilter() { }

	// RVA: 0x1BF7B58 Offset: 0x1BF7B58 VA: 0x1BF7B58
	private void SweepUnrenderedDots() { }

	// RVA: 0x1BF8E60 Offset: 0x1BF8E60 VA: 0x1BF8E60
	public void ForceRefreshOnNextUpdate() { }

	// RVA: 0x1BF8F04 Offset: 0x1BF8F04 VA: 0x1BF8F04
	public void SetHeatmapVisible(bool visible) { }

	// RVA: 0x1BF8FFC Offset: 0x1BF8FFC VA: 0x1BF8FFC
	public void SetIconScale(Vector3 scale) { }

	// RVA: 0x1BF9158 Offset: 0x1BF9158 VA: 0x1BF9158
	public void ClearAll() { }

	// RVA: 0x1BF9390 Offset: 0x1BF9390 VA: 0x1BF9390
	public void Reset() { }

	// RVA: 0x1BF1560 Offset: 0x1BF1560 VA: 0x1BF1560
	private void DestroyContainer() { }

	// RVA: 0x1BF9788 Offset: 0x1BF9788 VA: 0x1BF9788
	private UISprite GetOrCreateDot(int index) { }

	// RVA: 0x1BF955C Offset: 0x1BF955C VA: 0x1BF955C
	private void DestroyPool() { }

	// RVA: 0x1BF5C5C Offset: 0x1BF5C5C VA: 0x1BF5C5C
	private void HideAllDots() { }

	// RVA: 0x1BF8D90 Offset: 0x1BF8D90 VA: 0x1BF8D90
	private Transform GetDotRootTransform(int slotIdx) { }

	// RVA: 0x1BF9E34 Offset: 0x1BF9E34 VA: 0x1BF9E34
	private void SetDotSpriteMode(UISprite dot, int slotIdx, byte mode) { }

	// RVA: 0x1BF7CE8 Offset: 0x1BF7CE8 VA: 0x1BF7CE8
	private static int BinarySearchAtOrBefore(List<BRMatchReviewHeatmapRenderer.PlayerTimedPos> list, long curMs) { }

	// RVA: 0x1BF5EC4 Offset: 0x1BF5EC4 VA: 0x1BF5EC4
	private void ResolveKillFXPose(BRMatchReviewHeatmapRenderer.KillEvent evt, out int posX, out int posZ, out int facingDX, out int facingDZ) { }

	// RVA: 0x1BF60CC Offset: 0x1BF60CC VA: 0x1BF60CC
	private void PlayKillFX(uint deadPlayerId, int posX, int posZ, int facingDX, int facingDZ) { }

	// RVA: 0x1BF5534 Offset: 0x1BF5534 VA: 0x1BF5534
	private void TickKillFXReleases() { }

	// RVA: 0x1BF4D20 Offset: 0x1BF4D20 VA: 0x1BF4D20
	private void ReleaseAllKillFXSlots() { }

	// RVA: 0x1BFA65C Offset: 0x1BFA65C VA: 0x1BFA65C
	private void ReleaseKillFXSlot(int slotIdx) { }

	// RVA: 0x1BFA964 Offset: 0x1BFA964 VA: 0x1BFA964
	private static void SetKillFXNodeActive(Transform root, bool active) { }

	// RVA: 0x1BFAAC4 Offset: 0x1BFAAC4 VA: 0x1BFAAC4
	private static Transform FindChildRecursive(Transform root, string name) { }

	// RVA: 0x1BF8CA8 Offset: 0x1BF8CA8 VA: 0x1BF8CA8
	private bool IsKillFXReserved(int idx) { }

	// RVA: 0x1BF8310 Offset: 0x1BF8310 VA: 0x1BF8310
	private int EnsureDotSlot(uint playerId) { }

	// RVA: 0x1BF7E84 Offset: 0x1BF7E84 VA: 0x1BF7E84
	private static void LerpAndFacing(BRMatchReviewHeatmapRenderer.PlayerTimedPos prev, bool hasNext, BRMatchReviewHeatmapRenderer.PlayerTimedPos next, long curMs, out int outX, out int outZ, out int facingDX, out int facingDZ) { }

	// RVA: 0x1BFAC70 Offset: 0x1BFAC70 VA: 0x1BFAC70
	private static bool IsFakeToRealPositionTransition(BRMatchReviewHeatmapRenderer.PlayerTimedPos prev, BRMatchReviewHeatmapRenderer.PlayerTimedPos next) { }

	// RVA: 0x1BFAD04 Offset: 0x1BFAD04 VA: 0x1BFAD04
	private static bool IsImplausibleDeathGlide(BRMatchReviewHeatmapRenderer.PlayerTimedPos prev, BRMatchReviewHeatmapRenderer.PlayerTimedPos next) { }

	// RVA: 0x1BF7E10 Offset: 0x1BF7E10 VA: 0x1BF7E10
	private static bool SameLifeSegment(BRMatchReviewHeatmapRenderer.PlayerTimedPos a, BRMatchReviewHeatmapRenderer.PlayerTimedPos b) { }

	// RVA: 0x1BF87A4 Offset: 0x1BF87A4 VA: 0x1BF87A4
	private void RenderDotAt(int slotIdx, int posX, int posZ, int facingDX, int facingDZ, bool isFromFake) { }

	// RVA: 0x1BFA3A4 Offset: 0x1BFA3A4 VA: 0x1BFA3A4
	private void ApplyFacingRotation(UISprite dot, int slotIdx, int facingDX, int facingDZ) { }

	// RVA: 0x1BFA0A8 Offset: 0x1BFA0A8 VA: 0x1BFA0A8
	private static bool HasUsableFacing(int facingDX, int facingDZ) { }

	// RVA: 0x1BFA120 Offset: 0x1BFA120 VA: 0x1BFA120
	private bool TryGetLastFacingAngle(uint playerId, out float angle) { }

	// RVA: 0x1BFA250 Offset: 0x1BFA250 VA: 0x1BFA250
	private void SetFacingAngle(int slotIdx, float angle) { }

	// RVA: 0x1BF73A0 Offset: 0x1BF73A0 VA: 0x1BF73A0
	private void CollectFakeAIPendingDots(long curMs) { }

	// RVA: 0x1BFAF58 Offset: 0x1BFAF58 VA: 0x1BFAF58
	private void ResolveDecoyOnRing(uint pid, int decoyIndex, long kf, float frac, int centerX, int centerZ, out int fakeX, out int fakeZ) { }

	// RVA: 0x1BFB768 Offset: 0x1BFB768 VA: 0x1BFB768
	private static float KeyframeAngle(uint pid, int decoyIndex, long kf, float frac) { }

	// RVA: 0x1BFBA88 Offset: 0x1BFBA88 VA: 0x1BFBA88
	private static ulong HashKeyframe(uint pid, int decoyIndex, long keyframe) { }

	// RVA: 0x1BFBB64 Offset: 0x1BFBB64 VA: 0x1BFBB64
	private static float Unit(ulong h) { }

	// RVA: 0x1BFB0A8 Offset: 0x1BFB0A8 VA: 0x1BFB0A8
	private bool TryResolveDecoyOnRingInsideZone(uint pid, int decoyIndex, long kf, float frac, int centerX, int centerZ, ref int fakeX, ref int fakeZ) { }

	// RVA: 0x1BFBBC0 Offset: 0x1BFBBC0 VA: 0x1BFBBC0
	private bool ClampPointIntoZone(ref int x, ref int z) { }

	// RVA: 0x1BFB5E4 Offset: 0x1BFB5E4 VA: 0x1BFB5E4
	private int AllocateAnonymousDotSlot(ref int cursor) { }

	// RVA: 0x1BF69B4 Offset: 0x1BF69B4 VA: 0x1BF69B4
	private void CollectTeamPositions(long curMs) { }

	// RVA: 0x1BF8130 Offset: 0x1BF8130 VA: 0x1BF8130
	private bool ShouldSkipPlayer(uint playerId, int posX, int posZ, bool isFromFake) { }

	// RVA: 0x1BFB46C Offset: 0x1BFB46C VA: 0x1BFB46C
	private bool IsWithinDistanceOfAnyTeammate(int posX, int posZ, int distance) { }

	// RVA: 0x1BF85F4 Offset: 0x1BF85F4 VA: 0x1BF85F4
	private bool IsWithinPreciseDistance(int posX, int posZ) { }

	// RVA: 0x1BFBD3C Offset: 0x1BFBD3C VA: 0x1BFBD3C
	private static int GridDistance(int x1, int z1, int x2, int z2) { }

	// RVA: 0x1BF6730 Offset: 0x1BF6730 VA: 0x1BF6730
	private void ComputeActiveSafeZone(float currentTimeMs) { }

	// RVA: 0x1BFAE4C Offset: 0x1BFAE4C VA: 0x1BFAE4C
	private bool IsInsideSafeZone(int posX, int posZ) { }

	// RVA: 0x1BF8488 Offset: 0x1BF8488 VA: 0x1BF8488
	public Vector2 WorldIntToLocalPos(int worldIntX, int worldIntZ) { }

	// RVA: 0x1BFBEB0 Offset: 0x1BFBEB0 VA: 0x1BFBEB0
	public void .ctor() { }

	// RVA: 0x1BFC37C Offset: 0x1BFC37C VA: 0x1BFC37C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x1BFC3F0 Offset: 0x1BFC3F0 VA: 0x1BFC3F0
	private int <BuildPlayerPosTimeline>b__86_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PlayerTimedPos // TypeDefIndex: 16050
{

	// Fields
	public long Ms; // 0x10
	public int PosX; // 0x18
	public int PosZ; // 0x1C
	public bool IsFromFake; // 0x20
	public bool IsDeathSample; // 0x21
	public int LifeSegment; // 0x24

	// Methods

	// RVA: 0x1BFC4F8 Offset: 0x1BFC4F8 VA: 0x1BFC4F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PendingDot // TypeDefIndex: 16051
{

	// Fields
	public int SlotIdx; // 0x10
	public int PosX; // 0x14
	public int PosZ; // 0x18
	public int FacingDX; // 0x1C
	public int FacingDZ; // 0x20
	public Vector2 UiPos; // 0x24
	public bool IsPrecise; // 0x2C
	public bool IsFromFake; // 0x2D

	// Methods

	// RVA: 0x1BFC500 Offset: 0x1BFC500 VA: 0x1BFC500
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TeamMemberPos // TypeDefIndex: 16052
{

	// Fields
	public int PosX; // 0x10
	public int PosZ; // 0x14

	// Methods

	// RVA: 0x1BFC508 Offset: 0x1BFC508 VA: 0x1BFC508
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FakeAIEntry // TypeDefIndex: 16053
{

	// Fields
	public int Ms; // 0x10
	public int RemainingCount; // 0x14
	public int Seq; // 0x18

	// Methods

	// RVA: 0x1BFC510 Offset: 0x1BFC510 VA: 0x1BFC510
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class KillEvent // TypeDefIndex: 16054
{

	// Fields
	public long Ms; // 0x10
	public uint VictimPlayerId; // 0x18
	public int PosX; // 0x1C
	public int PosZ; // 0x20
	public int DeathPosX; // 0x24
	public int DeathPosZ; // 0x28
	public bool HasDeathPos; // 0x2C

	// Methods

	// RVA: 0x1BFC518 Offset: 0x1BFC518 VA: 0x1BFC518
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LifeStateEvent // TypeDefIndex: 16055
{

	// Fields
	public long Ms; // 0x10
	public uint PlayerId; // 0x18
	public bool IsDead; // 0x1C
	public int Priority; // 0x20
	public int Sequence; // 0x24

	// Methods

	// RVA: 0x1BFC520 Offset: 0x1BFC520 VA: 0x1BFC520
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class KillFXEntry // TypeDefIndex: 16056
{

	// Fields
	public int PoolIdx; // 0x10
	public float ReleaseAtUnscaledTime; // 0x14

	// Methods

	// RVA: 0x1BFC528 Offset: 0x1BFC528 VA: 0x1BFC528
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LifeWindow // TypeDefIndex: 16057
{

	// Fields
	public long StartMs; // 0x10
	public long EndMs; // 0x18

	// Methods

	// RVA: 0x1BFC530 Offset: 0x1BFC530 VA: 0x1BFC530
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16058
{

	// Fields
	public static readonly BRMatchReviewHeatmapRenderer.<>c <>9; // 0x0
	public static Comparison<BRMatchReviewHeatmapRenderer.FakeAIEntry> <>9__102_0; // 0x8
	public static Comparison<BRMatchReviewHeatmapRenderer.KillEvent> <>9__105_0; // 0x10

	// Methods

	// RVA: 0x1BFC538 Offset: 0x1BFC538 VA: 0x1BFC538
	private static void .cctor() { }

	// RVA: 0x1BFC59C Offset: 0x1BFC59C VA: 0x1BFC59C
	public void .ctor() { }

	// RVA: 0x1BFC5A4 Offset: 0x1BFC5A4 VA: 0x1BFC5A4
	internal int <BuildFakeAITimeline>b__102_0(BRMatchReviewHeatmapRenderer.FakeAIEntry a, BRMatchReviewHeatmapRenderer.FakeAIEntry b) { }

	// RVA: 0x1BFC5F4 Offset: 0x1BFC5F4 VA: 0x1BFC5F4
	internal int <SetKillEventData>b__105_0(BRMatchReviewHeatmapRenderer.KillEvent a, BRMatchReviewHeatmapRenderer.KillEvent b) { }
}
