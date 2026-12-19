// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartDiscountCodeGeneratePopupWindowController : UIPopupWindowController // TypeDefIndex: 18400
{

	// Fields
	private UIRelayMartDiscountCodeGeneratePopupWindowView m_View; // 0xF0
	private UIModelRelayMart m_ModelRelayMart; // 0xF8
	private RelayMartDiscountCodeInfo m_ItemData; // 0x100
	private UIStandardItemMiniController m_ItemCtrl; // 0x108
	private Action m_CloseAction; // 0x110

	// Methods

	// RVA: 0x2753F5C Offset: 0x2753F5C VA: 0x2753F5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2754010 Offset: 0x2754010 VA: 0x2754010 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2754620 Offset: 0x2754620 VA: 0x2754620 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x27549C8 Offset: 0x27549C8 VA: 0x27549C8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2754C00 Offset: 0x2754C00 VA: 0x2754C00 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x275468C Offset: 0x275468C VA: 0x275468C
	public void SetUIData() { }

	// RVA: 0x2754D1C Offset: 0x2754D1C VA: 0x2754D1C
	private void OnCloseBtnClick() { }

	// RVA: 0x2754D80 Offset: 0x2754D80 VA: 0x2754D80
	private void OnShareFriendBtnClick() { }

	// RVA: 0x2754E74 Offset: 0x2754E74 VA: 0x2754E74
	private void OnSharePublicBtnClick() { }

	// RVA: 0x2755090 Offset: 0x2755090 VA: 0x2755090
	private void OnCopyBtnClick() { }

	// RVA: 0x27544A4 Offset: 0x27544A4 VA: 0x27544A4
	private void RefreshBGCDN() { }

	// RVA: 0x2754A5C Offset: 0x2754A5C VA: 0x2754A5C
	private void RequestSharePublicDiscountCode(bool isShared) { }

	// RVA: 0x2755260 Offset: 0x2755260 VA: 0x2755260
	public void SetCloseAction(Action closeAction) { }

	// RVA: 0x27552D0 Offset: 0x27552D0 VA: 0x27552D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x27552D8 Offset: 0x27552D8 VA: 0x27552D8
	private void <OnUIInit>b__6_0(string data) { }

	// RVA: 0x27552E0 Offset: 0x27552E0 VA: 0x27552E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27552E8 Offset: 0x27552E8 VA: 0x27552E8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x27552F0 Offset: 0x27552F0 VA: 0x27552F0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x27552F8 Offset: 0x27552F8 VA: 0x27552F8
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}
