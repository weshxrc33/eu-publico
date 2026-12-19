// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudQuickChatV2ComboController : UIBaseController // TypeDefIndex: 21853
{

	// Fields
	private UIHudQuickChatV2ComboController.EQuickChatV2State m_QuickChatV2State; // 0xAC
	private UIHudQuickChatV2ComboView m_View; // 0xB0
	private UIHudAutoQuickChatV2Controller m_AutoQuickChatV2Ctrl; // 0xB8
	private UIHudThumbUpChatBtnController m_ThumbUpCtrl; // 0xC0
	private UIHudResponseChatBtnController m_ResponseChatCtrl; // 0xC8

	// Methods

	// RVA: 0x3818EF4 Offset: 0x3818EF4 VA: 0x3818EF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3818FA8 Offset: 0x3818FA8 VA: 0x3818FA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x381973C Offset: 0x381973C VA: 0x381973C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x38197A0 Offset: 0x38197A0 VA: 0x38197A0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3819988 Offset: 0x3819988 VA: 0x3819988
	public void SetViewData() { }

	// RVA: 0x38199E4 Offset: 0x38199E4 VA: 0x38199E4
	private void InitAutoQuickChatV2Ctrl() { }

	// RVA: 0x3819C74 Offset: 0x3819C74 VA: 0x3819C74
	private bool EnsureAutoQuickChatV2Ctrl() { }

	// RVA: 0x381923C Offset: 0x381923C VA: 0x381923C
	private void InitResponseChatCtrl() { }

	// RVA: 0x3819478 Offset: 0x3819478 VA: 0x3819478
	private void InitThumbUpCtrl() { }

	// RVA: 0x3819D38 Offset: 0x3819D38 VA: 0x3819D38
	public bool RequestShowQuickChatV2(uint configId) { }

	// RVA: 0x3819DA0 Offset: 0x3819DA0 VA: 0x3819DA0
	private void OnQuickChatV2Trigger(InGameQuickChatV2Message ctx) { }

	// RVA: 0x3819E2C Offset: 0x3819E2C VA: 0x3819E2C
	public bool RequestChangeHudChatVisibility(UIHudQuickChatV2ComboController.EQuickChatV2State state, bool show) { }

	// RVA: 0x38196B4 Offset: 0x38196B4 VA: 0x38196B4
	private void TryUpdateQuickChatV2State(UIHudQuickChatV2ComboController.EQuickChatV2State state) { }

	// RVA: 0x3819F9C Offset: 0x3819F9C VA: 0x3819F9C
	private void ApplyContainerVisibility(UIHudQuickChatV2ComboController.EQuickChatV2State state) { }

	// RVA: 0x381A17C Offset: 0x381A17C VA: 0x381A17C
	public void .ctor() { }

	// RVA: 0x381A214 Offset: 0x381A214 VA: 0x381A214
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x381A21C Offset: 0x381A21C VA: 0x381A21C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x381A224 Offset: 0x381A224 VA: 0x381A224
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EQuickChatV2State // TypeDefIndex: 21852
{

	// Fields
	public int value__; // 0x0
	public const UIHudQuickChatV2ComboController.EQuickChatV2State AutoQuickChatV2 = 1;
	public const UIHudQuickChatV2ComboController.EQuickChatV2State ResponseChat = 2;
	public const UIHudQuickChatV2ComboController.EQuickChatV2State ThumbUp = 3;
	public const UIHudQuickChatV2ComboController.EQuickChatV2State None = 99;
}
