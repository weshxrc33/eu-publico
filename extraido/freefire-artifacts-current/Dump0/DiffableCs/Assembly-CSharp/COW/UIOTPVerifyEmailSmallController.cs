// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPVerifyEmailSmallController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18154
{

	// Fields
	private UIOTPVerifyEmailSmallView m_View; // 0xB0
	private UIModelOTP m_ModelOTP; // 0xB8

	// Methods

	// RVA: 0x265DF58 Offset: 0x265DF58 VA: 0x265DF58
	public static ResourceID GetResourceID() { }

	// RVA: 0x265E004 Offset: 0x265E004 VA: 0x265E004 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x265E8B4 Offset: 0x265E8B4 VA: 0x265E8B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x265E918 Offset: 0x265E918 VA: 0x265E918
	private void OnConfirmBtnClick() { }

	// RVA: 0x265EC80 Offset: 0x265EC80 VA: 0x265EC80
	private void OnSendVerifyCodeBtnClick() { }

	// RVA: 0x265F420 Offset: 0x265F420 VA: 0x265F420
	private void OnInputEmailChange() { }

	// RVA: 0x265F5D0 Offset: 0x265F5D0 VA: 0x265F5D0
	private void OnInputVerifyCodeChange() { }

	// RVA: 0x265F488 Offset: 0x265F488 VA: 0x265F488
	private void UpdateConfirmBtn() { }

	// RVA: 0x265F1BC Offset: 0x265F1BC VA: 0x265F1BC
	private void UpdateSendBtn() { }

	// RVA: 0x265E40C Offset: 0x265E40C VA: 0x265E40C
	private void InitUIData() { }

	// RVA: 0x265F6C8 Offset: 0x265F6C8 VA: 0x265F6C8
	private bool CheckInputEmailNotEmpty() { }

	// RVA: 0x265F630 Offset: 0x265F630 VA: 0x265F630
	private bool CheckVerifyCodeValid() { }

	// RVA: 0x265F748 Offset: 0x265F748 VA: 0x265F748 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x265FA08 Offset: 0x265FA08 VA: 0x265FA08 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x265FA94 Offset: 0x265FA94 VA: 0x265FA94
	public void .ctor() { }

	// RVA: 0x265FB1C Offset: 0x265FB1C VA: 0x265FB1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x265FB24 Offset: 0x265FB24 VA: 0x265FB24
	public void <>iFixBaseProxy_OnUIDestory() { }
}
