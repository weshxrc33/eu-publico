// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePrivilegeSmallItemController : UIBaseController // TypeDefIndex: 18303
{

	// Fields
	private UIPrimePrivilegeSmallItemView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private bool m_Selected; // 0xC0
	private uint m_PrivilegeId; // 0xC4
	private uint m_Level; // 0xC8

	// Methods

	// RVA: 0x2701FD4 Offset: 0x2701FD4 VA: 0x2701FD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2702080 Offset: 0x2702080 VA: 0x2702080 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2702300 Offset: 0x2702300 VA: 0x2702300 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2700AF0 Offset: 0x2700AF0 VA: 0x2700AF0
	public void SetViewData(uint privilegeId, uint level) { }

	// RVA: 0x2701148 Offset: 0x2701148 VA: 0x2701148
	public void RefreshSelected(uint privilegeId, uint level) { }

	// RVA: 0x2702364 Offset: 0x2702364 VA: 0x2702364
	private void OnSelected() { }

	// RVA: 0x2702540 Offset: 0x2702540 VA: 0x2702540
	public void .ctor() { }

	// RVA: 0x27025C8 Offset: 0x27025C8 VA: 0x27025C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27025D0 Offset: 0x27025D0 VA: 0x27025D0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
