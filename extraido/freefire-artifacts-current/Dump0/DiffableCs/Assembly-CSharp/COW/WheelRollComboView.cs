// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class WheelRollComboView : MonoBehaviour // TypeDefIndex: 31972
{

	// Fields
	public Transform ShowRoot; // 0x20
	public GameObject NumberMesh0; // 0x28
	public GameObject NumberMesh1; // 0x30
	public GameObject NumberMesh2; // 0x38
	public GameObject VFXGo; // 0x40
	public List<Texture> NumberTextureConfigs; // 0x48
	private Material m_NumberMaterial0; // 0x50
	private Material m_NumberMaterial1; // 0x58
	private Material m_NumberMaterial2; // 0x60

	// Methods

	// RVA: 0x5495B8C Offset: 0x5495B8C VA: 0x5495B8C
	private void Awake() { }

	// RVA: 0x5495C20 Offset: 0x5495C20 VA: 0x5495C20
	public void SetCombo(int combo) { }

	// RVA: 0x5495ECC Offset: 0x5495ECC VA: 0x5495ECC
	private Material GetNumberMaterial(GameObject numberMesh, ref Material material) { }

	// RVA: 0x5496000 Offset: 0x5496000 VA: 0x5496000
	private void OnDestroy() { }

	// RVA: 0x549607C Offset: 0x549607C VA: 0x549607C
	private void ReleaseNumberMaterial(ref Material material) { }

	// RVA: 0x549618C Offset: 0x549618C VA: 0x549618C
	private void LateUpdate() { }

	// RVA: 0x54962A8 Offset: 0x54962A8 VA: 0x54962A8
	public void .ctor() { }
}
