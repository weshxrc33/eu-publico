// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPVerifyPasswordController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18155
{

	// Fields
	private UIOTPVerifyPasswordView m_View; // 0xB0
	private UIModelOTP m_ModelOTP; // 0xB8

	// Methods

	// RVA: 0x265FB2C Offset: 0x265FB2C VA: 0x265FB2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x265FBD8 Offset: 0x265FBD8 VA: 0x265FBD8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26602DC Offset: 0x26602DC VA: 0x26602DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x265FFDC Offset: 0x265FFDC VA: 0x265FFDC
	private void InitUIData() { }

	// RVA: 0x2660340 Offset: 0x2660340 VA: 0x2660340
	private void OnForgetPasswordBtnClick() { }

	// RVA: 0x26603C4 Offset: 0x26603C4 VA: 0x26603C4
	private void OnConfirmBtnClick() { }

	// RVA: 0x2660808 Offset: 0x2660808 VA: 0x2660808
	private void OnEyeBtnClick() { }

	// RVA: 0x2660900 Offset: 0x2660900 VA: 0x2660900
	private void OnInputPhoneOrEmailChange() { }

	// RVA: 0x2660A98 Offset: 0x2660A98 VA: 0x2660A98
	private void OnInputPasswordChange() { }

	// RVA: 0x26609CC Offset: 0x26609CC VA: 0x26609CC
	private bool CheckCanConfirm() { }

	// RVA: 0x2660BC0 Offset: 0x2660BC0 VA: 0x2660BC0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2660D14 Offset: 0x2660D14 VA: 0x2660D14 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2660DA4 Offset: 0x2660DA4 VA: 0x2660DA4
	public void .ctor() { }

	// RVA: 0x2660E2C Offset: 0x2660E2C VA: 0x2660E2C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2660E34 Offset: 0x2660E34 VA: 0x2660E34
	public void <>iFixBaseProxy_OnUIDestory() { }
}
