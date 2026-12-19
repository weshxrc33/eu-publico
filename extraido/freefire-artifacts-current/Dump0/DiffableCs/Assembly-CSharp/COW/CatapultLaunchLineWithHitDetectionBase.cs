// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class CatapultLaunchLineWithHitDetectionBase : MonoBehaviour // TypeDefIndex: 13591
{

	// Fields
	public bool IsMainLine; // 0x20
	public int StartPosIndex; // 0x24
	public int EndDistance; // 0x28
	public float StartWidth; // 0x2C
	public float StartTime; // 0x30
	public float EndWidth; // 0x34
	public float EndTime; // 0x38
	private LineRenderer m_LineRender; // 0x40
	private float m_CurInterval; // 0x48
	private int m_CurMaxPosCount; // 0x4C
	private JNHPMNJDKEN m_HitObjectInfo; // 0x50
	private VisualInstanceHolder m_HitHolder; // 0x58
	private List<Vector3> m_PointsList; // 0x60
	private Vector3 m_CacheMainThrowerPos; // 0x68
	private Vector3 m_CacheMainEndPos; // 0x74
	private bool m_CacheMainActive; // 0x80
	private Vector3 m_CacheThrowerPos; // 0x84
	private Vector3 m_CacheVel; // 0x90
	private bool m_CacheActive; // 0x9C
	private int m_CachedLayerMask; // 0xA0
	private AnimationCurve m_CachedConstantCurve; // 0xA8
	private AnimationCurve m_CachedDynamicCurve; // 0xB0
	private float m_LastDistance; // 0xB8
	private Vector3[] m_CachedPositions; // 0xC0
	private Player m_CachedTrackingPlayer; // 0xC8
	private bool m_HasLandingPoint; // 0xD0
	private Vector3 m_LandingPoint; // 0xD4

	// Methods

	//  Slot: 4
	internal abstract bool TryGetLaunchData(Player trackingPlayer, out Vector3 throwPos, out Vector3 throwVel);

	// RVA: 0x61ACD84 Offset: 0x61ACD84 VA: 0x61ACD84
	protected void Start() { }

	// RVA: 0x61AC2D4 Offset: 0x61AC2D4 VA: 0x61AC2D4 Slot: 5
	protected virtual void OnDisable() { }

	// RVA: 0x61ACC24 Offset: 0x61ACC24 VA: 0x61ACC24
	protected void InvalidateLaunchData() { }

	// RVA: 0x61ACEF4 Offset: 0x61ACEF4 VA: 0x61ACEF4
	protected void OnDestroy() { }

	// RVA: 0x61ACF70 Offset: 0x61ACF70 VA: 0x61ACF70
	protected void LateUpdate() { }

	// RVA: 0x61AC5A8 Offset: 0x61AC5A8 VA: 0x61AC5A8
	internal bool RefreshLaunchLine(Player trackingPlayer, out Vector3 landingPoint) { }

	// RVA: 0x61ADD8C Offset: 0x61ADD8C VA: 0x61ADD8C
	private void DelayCreate() { }

	// RVA: 0x61AD0CC Offset: 0x61AD0CC VA: 0x61AD0CC
	private void DrawLineWithHitDetection(Vector3 throwPos, Vector3 throwVel, Vector3 gravity) { }

	// RVA: 0x61ADEFC Offset: 0x61ADEFC VA: 0x61ADEFC
	private void SelectParametersByAngle(Vector3 velocity) { }

	// RVA: 0x61AE310 Offset: 0x61AE310 VA: 0x61AE310
	private void SetLineRendererPositions(bool hasHit, Vector3 hitPosition, int hitIndex) { }

	// RVA: 0x61AE600 Offset: 0x61AE600 VA: 0x61AE600
	private float CalculateHitHintScale(float distance) { }

	// RVA: 0x61AE0A4 Offset: 0x61AE0A4 VA: 0x61AE0A4
	private int FindHitIndex(Vector3 hitPosition, int startIndex, int endIndex) { }

	// RVA: 0x61ACD00 Offset: 0x61ACD00 VA: 0x61ACD00
	protected void .ctor() { }
}
