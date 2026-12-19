// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGachaLimitRemoveConfirmController : UIPopupWindowController // TypeDefIndex: 20724
{

	// Fields
	private UICommonTinyMsgBoxView m_View; // 0xF0
	private UIModelGacha m_ModelGacha; // 0xF8
	private uint m_GachaID; // 0x100
	private uint m_SubID; // 0x104
	private bool m_IsDefaultRemove; // 0x108
	private uint[] m_RemoveItemIds; // 0x110

	// Methods

	// RVA: 0x31FCD40 Offset: 0x31FCD40 VA: 0x31FCD40
	public static ResourceID GetResourceID() { }

	// RVA: 0x31FCDEC Offset: 0x31FCDEC VA: 0x31FCDEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31FD1C8 Offset: 0x31FD1C8 VA: 0x31FD1C8
	private void OnOKClick() { }

	// RVA: 0x31FD2BC Offset: 0x31FD2BC VA: 0x31FD2BC
	public void SetViewData(uint gachaID, uint subID) { }

	// RVA: 0x31FD624 Offset: 0x31FD624 VA: 0x31FD624
	public void SetDefaultRemoveLogData(bool isDefaultRemove, uint[] removeItemIds) { }

	// RVA: 0x31FD6E8 Offset: 0x31FD6E8 VA: 0x31FD6E8
	public void .ctor() { }

	// RVA: 0x31FD758 Offset: 0x31FD758 VA: 0x31FD758
	public void <>iFixBaseProxy_OnUIInit() { }
}
