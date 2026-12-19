// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GrenadeLine : MonoBehaviour // TypeDefIndex: 13596
{

	// Fields
	public LineRenderer SplitLine; // 0x20
	protected List<LineRenderer> m_SplitLines; // 0x28
	protected bool m_ShowGrenadeLine; // 0x30
	protected bool m_ShowThrowSkillLine; // 0x31
	protected LineRenderer m_GrenadeLine; // 0x38
	private float interval; // 0x40
	private const int pos_count = 75;
	private const float grenadeLauncher1stPosRatio = 0.15;
	private const float defaultEffectRadius = 4.75;
	private SkillLineType m_IsSkill; // 0x44
	private Vector3 m_KickBallStartPos; // 0x48
	private Vector3 m_KickBallVelocity; // 0x54
	protected float m_EffectRadius; // 0x60
	protected float m_EffectDefaultRadius; // 0x64
	protected bool ShowEffectPlayerOutline; // 0x68
	protected bool m_IsDefaultSplitState; // 0x69
	protected bool m_CanSplit; // 0x6A
	protected int m_SplitNum; // 0x6C
	protected float m_RemainTime; // 0x70
	protected float m_SplitVelocityFactor; // 0x74
	protected bool m_EffectPlayed; // 0x78
	protected GameObject m_EffectOnce; // 0x80
	protected GameObject m_EffectLoop; // 0x88
	private const uint SAMPLE_INTERVAL = 8;
	private JNHPMNJDKEN m_HitObjectInfo; // 0x90
	public string HitHintResid; // 0x98
	public GameObject hitHint; // 0xA0
	public GameObject exploredHint; // 0xA8
	[HideInInspector]
	public GameObject effectRangeHint; // 0xB0
	protected ResourceID m_EffectRangeHintResid; // 0xB8
	private ResourceID m_LoadedEffectRangeHintResid; // 0xBC
	private Vector3[] SegVectors; // 0xC0
	private float[] distanceArr; // 0xC8
	private float m_GrenadeSplitTime; // 0xD0
	private List<GameObject> m_SplitHitHints; // 0xD8
	private List<GameObject> m_SplitExploredHints; // 0xE0
	private const int MAX_BISECTION_STEP = 4;
	private const int SPLIT_SEGMENT_POINT_COUNT = 8;
	private List<Vector3> m_PointsList; // 0xE8
	private bool m_Init; // 0xF0
	private bool m_EventRegistered; // 0xF1
	private ResourceID m_LineResID; // 0xF4
	private static readonly Dictionary<ResourceID, GrenadeLine> s_GrenadeLines; // 0x0
	private static Material s_SharedOutlineMaterial; // 0x8
	private Dictionary<HMGPJFPFGNN, int> m_PlayerOutlineTickets; // 0xF8
	private Material m_OutlineMaterial; // 0x100

	// Properties
	protected bool ShowGrenadeLine { get; set; }
	protected bool ShowThrowSkillLine { get; set; }

	// Methods

	// RVA: 0x61AFAE0 Offset: 0x61AFAE0 VA: 0x61AFAE0
	protected bool get_ShowGrenadeLine() { }

	// RVA: 0x61AFB38 Offset: 0x61AFB38 VA: 0x61AFB38
	protected void set_ShowGrenadeLine(bool value) { }

	// RVA: 0x61AFD24 Offset: 0x61AFD24 VA: 0x61AFD24
	protected bool get_ShowThrowSkillLine() { }

	// RVA: 0x61AFD7C Offset: 0x61AFD7C VA: 0x61AFD7C
	protected void set_ShowThrowSkillLine(bool value) { }

	// RVA: 0x61AFBB4 Offset: 0x61AFBB4 VA: 0x61AFBB4
	private void OnShowGrenadeLineChanged() { }

	// RVA: 0x61B0278 Offset: 0x61B0278 VA: 0x61B0278
	private void Start() { }

	// RVA: 0x61B02D0 Offset: 0x61B02D0 VA: 0x61B02D0
	private void InitLineIfNeeded() { }

	// RVA: 0x61B0A14 Offset: 0x61B0A14 VA: 0x61B0A14 Slot: 4
	protected virtual ResourceID GetDefaultLineResID() { }

	// RVA: 0x61B0AC8 Offset: 0x61B0AC8 VA: 0x61B0AC8
	private ResourceID GetCurrentLineResID() { }

	// RVA: 0x61B0BC0 Offset: 0x61B0BC0 VA: 0x61B0BC0
	private bool IsDefaultLine() { }

	// RVA: 0x61B0CC0 Offset: 0x61B0CC0 VA: 0x61B0CC0
	protected bool IsTargetLine(ResourceID targetLineResID) { }

	// RVA: 0x61B0780 Offset: 0x61B0780 VA: 0x61B0780
	public void SetLineResID(ResourceID resID) { }

	// RVA: 0x61B0E0C Offset: 0x61B0E0C VA: 0x61B0E0C
	public static ResourceID PrepareGrenadeLine(ResourceID resID) { }

	// RVA: 0x61AFDF8 Offset: 0x61AFDF8 VA: 0x61AFDF8
	protected void SetEnabled(bool value) { }

	// RVA: 0x61B1250 Offset: 0x61B1250 VA: 0x61B1250
	protected void DelayCreate() { }

	// RVA: 0x61B1720 Offset: 0x61B1720 VA: 0x61B1720
	protected void EnsureEffectRangeHintGo() { }

	// RVA: 0x61B156C Offset: 0x61B156C VA: 0x61B156C
	private ResourceID GetHitHintResID() { }

	// RVA: 0x61B1960 Offset: 0x61B1960 VA: 0x61B1960
	private void OnDestroy() { }

	// RVA: 0x61B1DF8 Offset: 0x61B1DF8 VA: 0x61B1DF8
	private void Update() { }

	// RVA: 0x61B47FC Offset: 0x61B47FC VA: 0x61B47FC
	private void UpdateEffectRangePlayerOutline() { }

	// RVA: 0x61B4E88 Offset: 0x61B4E88 VA: 0x61B4E88
	private int AttachOutlineEffect(Player player) { }

	// RVA: 0x61B516C Offset: 0x61B516C VA: 0x61B516C
	private void DetachOutlineEffect(Player player, int ticket) { }

	// RVA: 0x61AFF88 Offset: 0x61AFF88 VA: 0x61AFF88
	private void DetachAllOutlineEffect() { }

	// RVA: 0x61B2EE8 Offset: 0x61B2EE8 VA: 0x61B2EE8
	private float ExplodeLeftTime(float exlodeTime, float triggerEndTime) { }

	// RVA: 0x61B3B5C Offset: 0x61B3B5C VA: 0x61B3B5C
	private int DrawLine(Vector3 throwPos, Vector3 throwVel, Vector3 gravity, float explodeTime, uint layer) { }

	// RVA: 0x61B66C4 Offset: 0x61B66C4 VA: 0x61B66C4
	private bool BisectionFindHit(int startIndex, int endIndex, Vector3 throwVel, uint layer, int layerMask, ref bool onceHitted, ref int middleIndex, ref Vector3 middlePos) { }

	// RVA: 0x61B525C Offset: 0x61B525C VA: 0x61B525C
	private int SetLinePositionOp(bool needReCalPos, int timeStep, Vector3 starPos, Vector3 throwVel, Vector3 gravity, uint layer, LineRenderer grenadeLine, GameObject hitEffect, GameObject exploredEffect, GameObject effectRangeHint) { }

	// RVA: 0x61B6B20 Offset: 0x61B6B20 VA: 0x61B6B20
	private Vector3 FindMiddlePos(Vector3 hitPostion, int startIndex, int endIndex, Vector3 velocity, out int middleIndex) { }

	// RVA: 0x61B702C Offset: 0x61B702C VA: 0x61B702C
	private int SetLinePositions(bool needReCalPos, int timeStep, Vector3 starPos, Vector3 throwVel, Vector3 gravity, uint layer, LineRenderer grenadeLine, GameObject hitEffect, GameObject exploredEffect) { }

	// RVA: 0x61B7D34 Offset: 0x61B7D34 VA: 0x61B7D34 Slot: 5
	protected virtual void DrawSplitLine(Vector3 throwPos, Vector3 throwVel, Vector3 gravity, float splitVelFactor, float remainTime, int splitNum, float leftTime, uint layer, int hitIndex) { }

	// RVA: 0x61B3D38 Offset: 0x61B3D38 VA: 0x61B3D38
	private void DrawLine2(Vector3 throwPos, Vector3 throwVel, Vector3 gravity) { }

	// RVA: 0x61B44F4 Offset: 0x61B44F4 VA: 0x61B44F4
	private void DrawStraightLine(Vector3 throwPos, Vector3 throwVel, float maxDistance) { }

	// RVA: 0x61B460C Offset: 0x61B460C VA: 0x61B460C
	private void DrawKickBallLine(Vector3 startPos, Vector3 velocity, Vector3 gravity) { }

	// RVA: 0x61B3FC0 Offset: 0x61B3FC0 VA: 0x61B3FC0
	private void DrawStraightLineWithHitHint(Vector3 throwPos, Vector3 throwVel, float maxDistance, bool checkHitObject = true) { }

	// RVA: 0x61B6FC4 Offset: 0x61B6FC4 VA: 0x61B6FC4
	private float GetEffectDefaultRadius() { }

	// RVA: 0x61B8430 Offset: 0x61B8430 VA: 0x61B8430 Slot: 6
	protected virtual void OnGrenadeCrosshairFireChange(UiGrenadeCrosshairFireContext ctx) { }

	// RVA: 0x61B8788 Offset: 0x61B8788 VA: 0x61B8788 Slot: 7
	protected virtual void OnThrowSkillFireChange(UiThrowskillCrosshairFireContext ctx) { }

	// RVA: 0x61B8938 Offset: 0x61B8938 VA: 0x61B8938 Slot: 8
	protected virtual void OnKickFootballLineChange(UiKickfootballLineContext ctx) { }

	// RVA: 0x61B8B14 Offset: 0x61B8B14 VA: 0x61B8B14 Slot: 9
	protected virtual void GenerateSplitLineNum(int splitNum) { }

	// RVA: 0x61B90C0 Offset: 0x61B90C0 VA: 0x61B90C0 Slot: 10
	protected virtual void EnableAllSplitLine(bool isEnabled) { }

	// RVA: 0x61B9880 Offset: 0x61B9880 VA: 0x61B9880 Slot: 11
	protected virtual void UpdateAllSplitLineEnabled(bool isEnabled) { }

	// RVA: 0x61B9A2C Offset: 0x61B9A2C VA: 0x61B9A2C Slot: 12
	protected virtual void OnGrenadeCrosshairSplitChange(int data) { }

	// RVA: 0x61B9C18 Offset: 0x61B9C18 VA: 0x61B9C18
	private void AddGrenageSplitEffect(float remainTime, Player localPlayer) { }

	// RVA: 0x61B9664 Offset: 0x61B9664 VA: 0x61B9664
	protected void RemoveGrenageSplitEffect() { }

	// RVA: 0x61B2FC0 Offset: 0x61B2FC0 VA: 0x61B2FC0
	private uint GetLayerMask(LKPCMJACNML grenade) { }

	// RVA: 0x61AFE80 Offset: 0x61AFE80 VA: 0x61AFE80
	private void SetGameObjectActive(GameObject go, bool flag) { }

	// RVA: 0x61B32B4 Offset: 0x61B32B4 VA: 0x61B32B4
	private uint GetGrenadeStartBlockLayer(uint layer) { }

	// RVA: 0x61B33FC Offset: 0x61B33FC VA: 0x61B33FC
	private bool TryGetGrenadeStartBlockHitPos(Vector3 firePos, Vector3 throwPos, uint layer, out Vector3 hitPos) { }

	// RVA: 0x61B36E0 Offset: 0x61B36E0 VA: 0x61B36E0
	private int DrawGrenadeStartBlockedLine(Vector3 firePos, Vector3 hitPos) { }

	// RVA: 0x61BA218 Offset: 0x61BA218 VA: 0x61BA218
	private void RecycleGrenadeLineHitObjectInfo() { }

	// RVA: 0x61BA2D0 Offset: 0x61BA2D0 VA: 0x61BA2D0
	public void .ctor() { }

	// RVA: 0x61BA470 Offset: 0x61BA470 VA: 0x61BA470
	private static void .cctor() { }
}
