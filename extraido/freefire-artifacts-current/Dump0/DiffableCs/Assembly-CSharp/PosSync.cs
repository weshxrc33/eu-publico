// Dll : Assembly-CSharp.dll
// Namespace: 
public class PosSync : MonoBehaviour // TypeDefIndex: 824
{

	// Fields
	public MeshRenderer targetMatObj; // 0x20
	public TechAirdropState State; // 0x28
	public Vector2 VfxPosYRange; // 0x30
	private List<Material> targetMats; // 0x38
	private int m_Custom_PlaneNormalID; // 0x40
	private int m_Custom_PlanePosID; // 0x44
	private Vector3 m_PlanePos; // 0x48
	private Vector3 m_PlaneNormal; // 0x54
	private bool m_Finish; // 0x60

	// Methods

	// RVA: 0x6FBF834 Offset: 0x6FBF834 VA: 0x6FBF834
	private void Start() { }

	// RVA: 0x6FBF83C Offset: 0x6FBF83C VA: 0x6FBF83C
	private void Init(bool test = false) { }

	// RVA: 0x6FBFB50 Offset: 0x6FBFB50 VA: 0x6FBFB50
	private void Refresh(bool test = false) { }

	// RVA: 0x6FC0024 Offset: 0x6FC0024 VA: 0x6FC0024
	private void Update() { }

	[ContextMenu("Exceute")]
	// RVA: 0x6FC002C Offset: 0x6FC002C VA: 0x6FC002C
	public void Exceute() { }

	// RVA: 0x6FC0058 Offset: 0x6FC0058 VA: 0x6FC0058
	public void InitStateCtrl(TechAirdropState mModelCtrl) { }

	// RVA: 0x6FC00A0 Offset: 0x6FC00A0 VA: 0x6FC00A0
	public void .ctor() { }
}
