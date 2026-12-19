// Dll : Assembly-CSharp.dll
// Namespace: 
[RequireComponent]
[ExecuteAlways]
[RequireComponent()]
public class AlignNormal : MonoBehaviour // TypeDefIndex: 742
{

	// Fields
	[Tooltip("射线检测距离")]
	public float rayLength; // 0x20
	[Tooltip("射线检测的层级")]
	public LayerMask layerMask; // 0x24
	public bool useGlobalDirection; // 0x28
	public Vector3 rayDirection; // 0x2C
	[Tooltip("额外的位置偏移")]
	public Vector3 positionOffset; // 0x38
	[Tooltip("射线检测的位置偏移")]
	public Vector3 raycastPositionOffset; // 0x44
	public bool isMovable; // 0x50
	private int SubmeshCount; // 0x54
	private List<Vector3> localVertices; // 0x58
	private List<Vector3> localNormal; // 0x60
	private Mesh mesh; // 0x68
	private Matrix4x4 cacheLocalToWorld; // 0x70
	private static readonly List<Vector3> originalVertices; // 0x0
	private static readonly List<Vector3> originalNormal; // 0x8
	private static readonly List<Vector2> uv; // 0x10
	private static readonly int[] triangles; // 0x18

	// Methods

	// RVA: 0x6FAA138 Offset: 0x6FAA138 VA: 0x6FAA138
	private void Awake() { }

	// RVA: 0x6FAA58C Offset: 0x6FAA58C VA: 0x6FAA58C
	private void OnEnable() { }

	// RVA: 0x6FAAC6C Offset: 0x6FAAC6C VA: 0x6FAAC6C
	private void Update() { }

	// RVA: 0x6FAAD04 Offset: 0x6FAAD04 VA: 0x6FAAD04
	private void OnDestroy() { }

	// RVA: 0x6FAA13C Offset: 0x6FAA13C VA: 0x6FAA13C
	private void CreateMesh() { }

	// RVA: 0x6FAA590 Offset: 0x6FAA590 VA: 0x6FAA590
	public void UpdateImp() { }

	// RVA: 0x6FAAE08 Offset: 0x6FAAE08 VA: 0x6FAAE08
	private void CalculateBasisVectors(Vector3 normal, out Vector3 basisx, out Vector3 basisz) { }

	// RVA: 0x6FAB144 Offset: 0x6FAB144 VA: 0x6FAB144
	public void .ctor() { }

	// RVA: 0x6FAB264 Offset: 0x6FAB264 VA: 0x6FAB264
	private static void .cctor() { }
}
