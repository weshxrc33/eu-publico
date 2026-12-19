// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDMAInquiryWndController : UIPopupWindowController // TypeDefIndex: 20362
{

	// Fields
	private UIDMAInquiryWndView m_View; // 0xF0
	public bool OptionAnalytics; // 0xF8
	public bool OptionAdvertisement; // 0xF9
	private UIDMAInquiryWndController.WndInfo m_Config; // 0x100
	private UIModelLogin m_ModelLogin; // 0x108
	private DMAPolicyLinkData m_DMAPolicyLinkData; // 0x110

	// Methods

	// RVA: 0x304A2F4 Offset: 0x304A2F4 VA: 0x304A2F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x304A3A0 Offset: 0x304A3A0 VA: 0x304A3A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x304A6F4 Offset: 0x304A6F4 VA: 0x304A6F4
	private void OnRejectBtnClick() { }

	// RVA: 0x304A788 Offset: 0x304A788 VA: 0x304A788
	public void OnAllowBtnClick() { }

	// RVA: 0x304A828 Offset: 0x304A828 VA: 0x304A828
	public void OnConfirmBtnClick() { }

	// RVA: 0x304A8C0 Offset: 0x304A8C0 VA: 0x304A8C0
	private void OnMoreOptionBtnClick() { }

	// RVA: 0x304AB94 Offset: 0x304AB94 VA: 0x304AB94
	public void SetData(UIDMAInquiryWndController.WndInfo config) { }

	// RVA: 0x304AC3C Offset: 0x304AC3C VA: 0x304AC3C
	private void RefreshView() { }

	// RVA: 0x304AE9C Offset: 0x304AE9C VA: 0x304AE9C
	public void ChangeOption(bool optionAnalytics, bool optionAdvertisement) { }

	// RVA: 0x304AF1C Offset: 0x304AF1C VA: 0x304AF1C Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x304AFA8 Offset: 0x304AFA8 VA: 0x304AFA8
	public void .ctor() { }

	// RVA: 0x304AFB8 Offset: 0x304AFB8 VA: 0x304AFB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x304AFC0 Offset: 0x304AFC0 VA: 0x304AFC0
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class WndInfo // TypeDefIndex: 20361
{

	// Fields
	public Action<bool, bool> m_Allow; // 0x10
	public Action m_Reject; // 0x18
	public bool m_IsOpenFromSetting; // 0x20

	// Methods

	// RVA: 0x304AFC8 Offset: 0x304AFC8 VA: 0x304AFC8
	public void .ctor() { }
}
