// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildPetSkillItemController : UIBaseController // TypeDefIndex: 19950
{

	// Fields
	private UIBuildPetSkillItemView m_View; // 0xB0
	private UIModelPet m_ModelPet; // 0xB8
	private UIModelLoadout m_ModelLoadout; // 0xC0
	private UIModelUser m_ModelUser; // 0xC8
	private UILockController m_LockCtrl; // 0xD0
	private uint m_PetSkillId; // 0xD8
	private bool m_NotNeedNotCarryPetIcon; // 0xDC
	private bool m_NotNeedMirrorIcon; // 0xDD

	// Methods

	// RVA: 0x2E6C004 Offset: 0x2E6C004 VA: 0x2E6C004 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E6C3B0 Offset: 0x2E6C3B0 VA: 0x2E6C3B0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E6C414 Offset: 0x2E6C414 VA: 0x2E6C414
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E6C4C0 Offset: 0x2E6C4C0 VA: 0x2E6C4C0
	private void OnClickItem() { }

	// RVA: 0x2E6C67C Offset: 0x2E6C67C VA: 0x2E6C67C
	private void OnClickMask() { }

	// RVA: 0x2E6C72C Offset: 0x2E6C72C VA: 0x2E6C72C
	public void RefreshData() { }

	// RVA: 0x2E6C600 Offset: 0x2E6C600 VA: 0x2E6C600
	public void SetSelectHighLight(bool state) { }

	// RVA: 0x2E6D068 Offset: 0x2E6D068 VA: 0x2E6D068
	public void SetData(uint petSkillId = 520159234) { }

	// RVA: 0x2E6D108 Offset: 0x2E6D108 VA: 0x2E6D108
	public void SetDisableTouch() { }

	// RVA: 0x2E6CFB8 Offset: 0x2E6CFB8 VA: 0x2E6CFB8
	private void SetPetNotEmpty(bool state) { }

	// RVA: 0x2E6D198 Offset: 0x2E6D198 VA: 0x2E6D198
	public void SetNotNeedShowNotCarryPet() { }

	// RVA: 0x2E6D1FC Offset: 0x2E6D1FC VA: 0x2E6D1FC
	public void SetNotNeedMirrorIcon() { }

	// RVA: 0x2E6D260 Offset: 0x2E6D260 VA: 0x2E6D260
	public void .ctor() { }

	// RVA: 0x2E6D2E8 Offset: 0x2E6D2E8 VA: 0x2E6D2E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E6D2F0 Offset: 0x2E6D2F0 VA: 0x2E6D2F0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
