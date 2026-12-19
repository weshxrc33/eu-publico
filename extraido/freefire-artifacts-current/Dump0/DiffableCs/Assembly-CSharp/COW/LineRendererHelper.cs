// Dll : Assembly-CSharp.dll
// Namespace: COW
[RequireComponent]
public class LineRendererHelper : MonoBehaviour // TypeDefIndex: 24533
{

	// Fields
	[SerializeField]
	private List<Transform> _dummyPositions; // 0x20
	[HideInInspector]
	public bool useTileAnimation; // 0x28
	[HideInInspector]
	public float animCtl; // 0x2C
	[HideInInspector]
	public float mainTexTiling; // 0x30
	[HideInInspector]
	public Texture MainTex; // 0x38
	[HideInInspector]
	public LineRenderer lineRenderer; // 0x40
	public bool UIFX_random; // 0x48
	private Color lineColor; // 0x4C
	public bool useDistanceFade; // 0x5C
	public float farDistance; // 0x60
	public float nearDistance; // 0x64
	private float lineDistance; // 0x68
	public Material mMat; // 0x70
	public Transform scaleRoot; // 0x78
	private int MainTex_ID; // 0x80
	private int MainTex_ST_ID; // 0x84
	private bool m_IsPlayAnimation; // 0x88

	// Properties
	public List<Transform> DummyPositions { get; set; }

	// Methods

	// RVA: 0x4430FC4 Offset: 0x4430FC4 VA: 0x4430FC4
	private void GetMaterial() { }

	// RVA: 0x443103C Offset: 0x443103C VA: 0x443103C
	private void GetScaleRoot() { }

	// RVA: 0x4431198 Offset: 0x4431198 VA: 0x4431198
	public void InitShaderID() { }

	// RVA: 0x4431250 Offset: 0x4431250 VA: 0x4431250
	private void OnEnable() { }

	// RVA: 0x44313CC Offset: 0x44313CC VA: 0x44313CC
	public void UpdateLineDots() { }

	// RVA: 0x44315F0 Offset: 0x44315F0 VA: 0x44315F0
	public void UpdateLineMats() { }

	// RVA: 0x443184C Offset: 0x443184C VA: 0x443184C
	public void UpdateLineColor() { }

	// RVA: 0x4431980 Offset: 0x4431980 VA: 0x4431980
	private float CalculateLineRendererLength() { }

	// RVA: 0x4431C74 Offset: 0x4431C74 VA: 0x4431C74
	public void set_DummyPositions(List<Transform> value) { }

	// RVA: 0x4431CEC Offset: 0x4431CEC VA: 0x4431CEC
	public List<Transform> get_DummyPositions() { }

	// RVA: 0x4431D4C Offset: 0x4431D4C VA: 0x4431D4C
	private void LateUpdate() { }

	// RVA: 0x4431DFC Offset: 0x4431DFC VA: 0x4431DFC
	public void .ctor() { }
}
