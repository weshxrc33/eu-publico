// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
public class SoulBond : MonoBehaviour // TypeDefIndex: 358
{

	// Fields
	public const int MAXREFREHFRAMECOUNT = 200;
	public GameObject AnchorGameObject; // 0x20
	public int Interpolation; // 0x28
	[SerializeField]
	private bool UseLocalPosition; // 0x2C
	[HideInInspector]
	public List<Transform> LinePoints; // 0x30
	[HideInInspector]
	public List<AnchorPoint> AnchorPoints; // 0x38
	[HideInInspector]
	public List<ControlPair> ControlPoints; // 0x40
	[HideInInspector]
	public List<RandomVertexRecorder> RandomPoints; // 0x48
	private LineRenderer m_lineRenderer; // 0x50
	private readonly List<Transform> m_linePoints; // 0x58
	private readonly List<ControlPair> m_controlPoints; // 0x60
	private Vector3[] m_pointArray; // 0x68
	private Vector3[] m_ditherArray; // 0x70
	private Vector3[] m_traingles; // 0x78
	private Dictionary<int, Vector3[]> m_RandomVertexs; // 0x80
	private Dictionary<int, int[]> m_RandomTriangles; // 0x88
	[HideInInspector]
	public bool Edit; // 0x90
	[HideInInspector]
	public bool Curve; // 0x91
	[HideInInspector]
	public bool Dither; // 0x92
	[HideInInspector]
	public float PointMaxSpeed; // 0x94
	[HideInInspector]
	public float PointMaxDrift; // 0x98
	[HideInInspector]
	public int CurrentMidPointIndex; // 0x9C
	[HideInInspector]
	public int ReFreshFrameCount; // 0xA0
	private Vector3 m_ditherUnitSpeed; // 0xA4
	private Vector3 m_currentPointOffset; // 0xB0
	private int m_frameCountForRandom; // 0xBC
	private Transform CachedTransform; // 0xC0

	// Methods

	// RVA: 0x2AAE414 Offset: 0x2AAE414 VA: 0x2AAE414
	private void Awake() { }

	// RVA: 0x2AAE444 Offset: 0x2AAE444 VA: 0x2AAE444
	private void Start() { }

	// RVA: 0x2AAE510 Offset: 0x2AAE510 VA: 0x2AAE510
	private void OnEnable() { }

	// RVA: 0x2AAE5CC Offset: 0x2AAE5CC VA: 0x2AAE5CC
	private void Update() { }

	// RVA: 0x2AAEE58 Offset: 0x2AAEE58 VA: 0x2AAEE58
	private void DrawStraight() { }

	// RVA: 0x2AAEBD4 Offset: 0x2AAEBD4 VA: 0x2AAEBD4
	private void DrawDither() { }

	// RVA: 0x2AAE6C0 Offset: 0x2AAE6C0 VA: 0x2AAE6C0
	private void DrawCurve() { }

	// RVA: 0x2AAF1D4 Offset: 0x2AAF1D4 VA: 0x2AAF1D4
	private Vector3 GetLinePoints(int index, bool isLessThanSet) { }

	// RVA: 0x2AAF5C0 Offset: 0x2AAF5C0 VA: 0x2AAF5C0
	private Vector3 RandomMeshPoint(int index) { }

	// RVA: 0x2AAF888 Offset: 0x2AAF888 VA: 0x2AAF888
	public void .ctor() { }
}
