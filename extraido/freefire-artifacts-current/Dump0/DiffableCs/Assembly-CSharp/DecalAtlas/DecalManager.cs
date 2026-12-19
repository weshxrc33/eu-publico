// Dll : Assembly-CSharp.dll
// Namespace: DecalAtlas
public class DecalManager : MonoBehaviour // TypeDefIndex: 959
{

	// Fields
	[SerializeField]
	public Rect TerrainRect; // 0x20
	[SerializeField]
	[HideInInspector]
	public GranularityDatum[] GranularityData; // 0x30
	[SerializeField]
	public ProjectionDecalGroup[] ProjectionDecalGroups; // 0x38
	[SerializeField]
	public QuadDecalGroup[] QuadDecalGroups; // 0x40
	public Dictionary<int, DecalDatum> EditorData; // 0x48
	private int _SwapDataIndex; // 0x50
	public Vector2[] CameraTriangles; // 0x58
	public Camera _Camera; // 0x60
	private Vector3 cameraPosition; // 0x68
	private Vector2 cameraForward; // 0x74
	private float halfHorizontalCos; // 0x7C
	private Vector3 _LastCameraForward; // 0x80
	private Vector3 _LastCameraPosition; // 0x8C
	private readonly Vector3 _midDown; // 0x98
	private readonly List<Vector2> _3Points; // 0xA8
	private readonly List<Vector2> _4Points; // 0xB0
	private List<Vector2> _Points; // 0xB8
	private Vector3 cameraForward3D; // 0xC0
	[HideInInspector]
	public bool camLookingDown; // 0xCC
	private bool camLookingBack; // 0xCD
	private float leftRightScale; // 0xD0
	private int distanceIndex; // 0xD4

	// Properties
	public int SwapDataIndex { get; }

	// Methods

	// RVA: 0x16C08D4 Offset: 0x16C08D4 VA: 0x16C08D4
	public int get_SwapDataIndex() { }

	// RVA: 0x16C08DC Offset: 0x16C08DC VA: 0x16C08DC
	private void Start() { }

	// RVA: 0x16C0EC8 Offset: 0x16C0EC8 VA: 0x16C0EC8
	private void LateUpdate() { }

	// RVA: 0x16C11D4 Offset: 0x16C11D4 VA: 0x16C11D4
	private void _UpdateCameraData() { }

	// RVA: 0x16C1920 Offset: 0x16C1920 VA: 0x16C1920
	public void _UpdateCellVisiblity() { }

	// RVA: 0x16C25A8 Offset: 0x16C25A8 VA: 0x16C25A8
	private void SortByCamDistance(ref List<Vector2Int> cells, int mid, Vector2Int camCoord) { }

	// RVA: 0x16C2740 Offset: 0x16C2740 VA: 0x16C2740
	private int DistanceSqr(Vector2Int p0, Vector2Int p1) { }

	// RVA: 0x16C03F8 Offset: 0x16C03F8 VA: 0x16C03F8
	public bool IsInTrapezoid(ref Vector2 position, ref Vector2 v0, ref Vector2 v1, ref Vector2 v2, ref Vector2 v3) { }

	// RVA: 0x16C02E8 Offset: 0x16C02E8 VA: 0x16C02E8
	public bool IsGOVisible(Vector2 point) { }

	// RVA: 0x16C275C Offset: 0x16C275C VA: 0x16C275C
	public void .ctor() { }
}
