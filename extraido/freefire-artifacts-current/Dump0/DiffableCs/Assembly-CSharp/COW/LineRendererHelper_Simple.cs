// Dll : Assembly-CSharp.dll
// Namespace: COW
[ExecuteInEditMode]
[RequireComponent]
public class LineRendererHelper_Simple : MonoBehaviour // TypeDefIndex: 24534
{

	// Fields
	public List<Transform> dummyPositions; // 0x20
	[Range(0, 2)]
	[HideInInspector]
	public int interDummyCount; // 0x28
	[HideInInspector]
	public List<float> tensions; // 0x30
	private int dummyCountLimit; // 0x38
	private bool isLowQuality; // 0x3C
	private bool isLobby; // 0x3D
	private Vector3[] positionsArray; // 0x40
	private LineRenderer LineRenderer; // 0x48
	[HideInInspector]
	public bool FoldTesion; // 0x50

	// Properties
	public LineRenderer lineRenderer { get; set; }

	// Methods

	// RVA: 0x4431E20 Offset: 0x4431E20 VA: 0x4431E20
	public LineRenderer get_lineRenderer() { }

	// RVA: 0x4431F38 Offset: 0x4431F38 VA: 0x4431F38
	public void set_lineRenderer(LineRenderer value) { }

	// RVA: 0x4431FA8 Offset: 0x4431FA8 VA: 0x4431FA8
	private void Awake() { }

	// RVA: 0x44320C8 Offset: 0x44320C8 VA: 0x44320C8
	private void LateUpdate() { }

	// RVA: 0x4432128 Offset: 0x4432128 VA: 0x4432128
	public void UpdateLineDots() { }

	// RVA: 0x4432204 Offset: 0x4432204 VA: 0x4432204
	private void UpdateLineRendererLobby() { }

	// RVA: 0x44327A8 Offset: 0x44327A8 VA: 0x44327A8
	private void UpdateLineRendererInGame() { }

	// RVA: 0x44329EC Offset: 0x44329EC VA: 0x44329EC
	private Vector3 CatmullRomTension(Vector3 P0, Vector3 P1, Vector3 P2, Vector3 P3, float t, float tension) { }

	// RVA: 0x4432B98 Offset: 0x4432B98 VA: 0x4432B98
	public void .ctor() { }
}
