// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePrivilegeBigItemController : UIBaseController // TypeDefIndex: 18297
{

	// Fields
	private UIPrimePrivilegeBigItemView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private bool m_Selected; // 0xC0
	private uint m_PrivilegeId; // 0xC4
	private uint m_Level; // 0xC8

	// Methods

	// RVA: 0x26F99EC Offset: 0x26F99EC VA: 0x26F99EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x26F9A98 Offset: 0x26F9A98 VA: 0x26F9A98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26F9D24 Offset: 0x26F9D24 VA: 0x26F9D24 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26F9D88 Offset: 0x26F9D88 VA: 0x26F9D88
	public void SetViewData(uint privilegeId, uint level) { }

	// RVA: 0x26FA538 Offset: 0x26FA538 VA: 0x26FA538
	private void OnSelected() { }

	// RVA: 0x26FAFC0 Offset: 0x26FAFC0 VA: 0x26FAFC0
	public void RefreshSelected(uint privilegeId, uint level) { }

	// RVA: 0x26FB0A8 Offset: 0x26FB0A8 VA: 0x26FB0A8
	public void .ctor() { }

	// RVA: 0x26FB130 Offset: 0x26FB130 VA: 0x26FB130
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26FB138 Offset: 0x26FB138 VA: 0x26FB138
	public void <>iFixBaseProxy_OnUIDestory() { }
}
