// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILoginHistoryPopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22646
{

	// Fields
	private UILoginHistoryPopupWndView m_View; // 0xF0
	private UIModelSetting m_ModeSetting; // 0xF8
	private List<UILoginHistoryItemController> m_UILoginHistoryItemControllerList; // 0x100

	// Methods

	// RVA: 0x3BE737C Offset: 0x3BE737C VA: 0x3BE737C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BE7428 Offset: 0x3BE7428 VA: 0x3BE7428 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BE79FC Offset: 0x3BE79FC VA: 0x3BE79FC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3BE7A60 Offset: 0x3BE7A60 VA: 0x3BE7A60 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3BE7B2C Offset: 0x3BE7B2C VA: 0x3BE7B2C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3BE7744 Offset: 0x3BE7744 VA: 0x3BE7744
	public void SetViewData() { }

	// RVA: 0x3BE7BB8 Offset: 0x3BE7BB8 VA: 0x3BE7BB8
	private void OnLogoutAllBtnClick() { }

	// RVA: 0x3BE6C90 Offset: 0x3BE6C90 VA: 0x3BE6C90
	public void SetOTPBindTips() { }

	// RVA: 0x3BE7E08 Offset: 0x3BE7E08 VA: 0x3BE7E08
	private void OnGotoBtnClick() { }

	// RVA: 0x3BE7F3C Offset: 0x3BE7F3C VA: 0x3BE7F3C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3BE7FC8 Offset: 0x3BE7FC8 VA: 0x3BE7FC8
	private void <OnLogoutAllBtnClick>b__9_0() { }

	// RVA: 0x3BE8064 Offset: 0x3BE8064 VA: 0x3BE8064
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BE806C Offset: 0x3BE806C VA: 0x3BE806C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
