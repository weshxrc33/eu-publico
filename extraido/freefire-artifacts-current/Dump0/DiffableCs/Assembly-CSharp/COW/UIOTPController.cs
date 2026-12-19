// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18145
{

	// Fields
	private UIOTPView m_View; // 0xF0
	private UIModelOTP m_ModelOTP; // 0xF8
	private Stack<UIBaseController> m_StackShowedCtrls; // 0x100

	// Methods

	// RVA: 0x2655DD4 Offset: 0x2655DD4 VA: 0x2655DD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2655E80 Offset: 0x2655E80 VA: 0x2655E80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26561D4 Offset: 0x26561D4 VA: 0x26561D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2656258 Offset: 0x2656258 VA: 0x2656258 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2656430 Offset: 0x2656430 VA: 0x2656430 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x265648C Offset: 0x265648C VA: 0x265648C
	private void OnGoNextState(UiOtpGoNextStateContext ctx) { }

	// RVA: 0x26566FC Offset: 0x26566FC VA: 0x26566FC
	private void OnBackLastState() { }

	// RVA: 0x26568DC Offset: 0x26568DC VA: 0x26568DC
	private void OnBackJumpState(UiOtpBackJumpStateContext ctx) { }

	// RVA: 0x2656AD0 Offset: 0x2656AD0 VA: 0x2656AD0
	private void OnCloseBtnClick() { }

	// RVA: 0x26562C4 Offset: 0x26562C4 VA: 0x26562C4
	public void InitCloseBtnAndTitle() { }

	// RVA: 0x2656658 Offset: 0x2656658 VA: 0x2656658
	private void RefreshUIDataWhenPushStack() { }

	// RVA: 0x2656840 Offset: 0x2656840 VA: 0x2656840
	private void RefreshUIDataWhenPopStack() { }

	// RVA: 0x2656F14 Offset: 0x2656F14 VA: 0x2656F14
	private void RefreshTitle() { }

	// RVA: 0x2657124 Offset: 0x2657124 VA: 0x2657124
	private void RefreshCloseBtn() { }

	// RVA: 0x2656DBC Offset: 0x2656DBC VA: 0x2656DBC
	private bool CheckSecondConfirmPopupNeedShowWhenClose() { }

	// RVA: 0x26571BC Offset: 0x26571BC VA: 0x26571BC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2657248 Offset: 0x2657248 VA: 0x2657248 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2657444 Offset: 0x2657444 VA: 0x2657444
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x26574D0 Offset: 0x26574D0 VA: 0x26574D0
	private void <OnCloseBtnClick>b__11_0() { }

	// RVA: 0x26574EC Offset: 0x26574EC VA: 0x26574EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26574F4 Offset: 0x26574F4 VA: 0x26574F4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x26574FC Offset: 0x26574FC VA: 0x26574FC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2657504 Offset: 0x2657504 VA: 0x2657504
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
