// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIPrivilegeIconController : UIBaseController // TypeDefIndex: 23058
{

	// Fields
	private GameObject m_VFX; // 0xB0
	private Dictionary<ResourceID, GameObject> m_VFXDict; // 0xB8
	private PrimePrivilegeDetail m_PrimeInfo; // 0xC0
	private bool m_AddClickMask; // 0xC8
	private UIModelRole m_ModelRole; // 0xD0
	private UIModelProfile m_ModelProfile; // 0xD8
	private bool m_IsPrimeTipsOpen; // 0xE0
	private UIPrivilegeIconView m_View; // 0xE8
	private Vector3 m_OriginalIconScale; // 0xF0
	private Vector3 m_OriginalVFXScale; // 0xFC
	private float m_IconScale; // 0x108

	// Methods

	// RVA: 0x3D9ABC0 Offset: 0x3D9ABC0 VA: 0x3D9ABC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D9AC6C Offset: 0x3D9AC6C VA: 0x3D9AC6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D9AF7C Offset: 0x3D9AF7C VA: 0x3D9AF7C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D9AFE0 Offset: 0x3D9AFE0 VA: 0x3D9AFE0
	public void EnbaleBtn(PrimePrivilegeDetail primeInfo, bool addClickMask = false) { }

	// RVA: 0x3D9B0B0 Offset: 0x3D9B0B0 VA: 0x3D9B0B0
	public void SetIconData(uint type, uint levelID, bool isInGame = false) { }

	// RVA: 0x3D9B458 Offset: 0x3D9B458 VA: 0x3D9B458
	private void SetVFX(ResourceID iconVfxRes) { }

	// RVA: 0x3D9B290 Offset: 0x3D9B290 VA: 0x3D9B290
	private void SetScale() { }

	// RVA: 0x3D9B748 Offset: 0x3D9B748 VA: 0x3D9B748
	private void OnIconBtnClick() { }

	// RVA: 0x3D9BA4C Offset: 0x3D9BA4C VA: 0x3D9BA4C
	public void TryClosePrimeTips() { }

	// RVA: 0x3D9BAF4 Offset: 0x3D9BAF4 VA: 0x3D9BAF4
	public void .ctor() { }

	// RVA: 0x3D9BBB8 Offset: 0x3D9BBB8 VA: 0x3D9BBB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D9BBC0 Offset: 0x3D9BBC0 VA: 0x3D9BBC0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
