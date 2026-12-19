// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewPrivilegeShowItemController : UIBaseController // TypeDefIndex: 20513
{

	// Fields
	private UIFrontEndPreviewPrivilegeShowItemView m_View; // 0xB0
	private UIModelTailor m_ModelTailor; // 0xB8
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xC0
	private bool m_IsWeaponPrivilege; // 0xC8
	private uint m_DataID; // 0xCC
	private bool m_IsExpandItem; // 0xD0

	// Methods

	// RVA: 0x30EAF28 Offset: 0x30EAF28 VA: 0x30EAF28
	public static ResourceID GetResourceID() { }

	// RVA: 0x30EAFDC Offset: 0x30EAFDC VA: 0x30EAFDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30E6CB0 Offset: 0x30E6CB0 VA: 0x30E6CB0
	public void SetWeaponPrivilegeData(uint featureId, bool isExpandItem = false) { }

	// RVA: 0x30E6FA4 Offset: 0x30E6FA4 VA: 0x30E6FA4
	public void SetTriggerEffectData(uint triggerID, bool isExpandItem = false) { }

	// RVA: 0x30EB2EC Offset: 0x30EB2EC VA: 0x30EB2EC
	private void OnItemClick() { }

	// RVA: 0x30E6BF0 Offset: 0x30E6BF0 VA: 0x30E6BF0
	public bool IsWeaponPrivilege() { }

	// RVA: 0x30E6C50 Offset: 0x30E6C50 VA: 0x30E6C50
	public uint GetDataID() { }

	// RVA: 0x30EB43C Offset: 0x30EB43C VA: 0x30EB43C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30EB4A0 Offset: 0x30EB4A0 VA: 0x30EB4A0
	public void .ctor() { }

	// RVA: 0x30EB528 Offset: 0x30EB528 VA: 0x30EB528
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30EB530 Offset: 0x30EB530 VA: 0x30EB530
	public void <>iFixBaseProxy_OnUIDestory() { }
}
