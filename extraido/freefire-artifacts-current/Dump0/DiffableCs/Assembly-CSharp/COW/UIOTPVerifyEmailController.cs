// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPVerifyEmailController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18153
{

	// Fields
	private UIOTPVerifyEmailView m_View; // 0xB0
	private UIModelOTP m_ModelOTP; // 0xB8

	// Methods

	// RVA: 0x265C530 Offset: 0x265C530 VA: 0x265C530
	public static ResourceID GetResourceID() { }

	// RVA: 0x265C5DC Offset: 0x265C5DC VA: 0x265C5DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x265CDB0 Offset: 0x265CDB0 VA: 0x265CDB0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x265CE14 Offset: 0x265CE14 VA: 0x265CE14
	private void OnConfirmBtnClick() { }

	// RVA: 0x265D0DC Offset: 0x265D0DC VA: 0x265D0DC
	private void OnSendVerifyCodeBtnClick() { }

	// RVA: 0x265D87C Offset: 0x265D87C VA: 0x265D87C
	private void OnInputEmailChange() { }

	// RVA: 0x265DA2C Offset: 0x265DA2C VA: 0x265DA2C
	private void OnInputVerifyCodeChange() { }

	// RVA: 0x265D8E4 Offset: 0x265D8E4 VA: 0x265D8E4
	private void UpdateConfirmBtn() { }

	// RVA: 0x265D618 Offset: 0x265D618 VA: 0x265D618
	private void UpdateSendBtn() { }

	// RVA: 0x265C9E4 Offset: 0x265C9E4 VA: 0x265C9E4
	private void InitUIData() { }

	// RVA: 0x265DB24 Offset: 0x265DB24 VA: 0x265DB24
	private bool CheckInputEmailNotEmpty() { }

	// RVA: 0x265DA8C Offset: 0x265DA8C VA: 0x265DA8C
	private bool CheckVerifyCodeValid() { }

	// RVA: 0x265DBA4 Offset: 0x265DBA4 VA: 0x265DBA4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x265DE34 Offset: 0x265DE34 VA: 0x265DE34 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x265DEC0 Offset: 0x265DEC0 VA: 0x265DEC0
	public void .ctor() { }

	// RVA: 0x265DF48 Offset: 0x265DF48 VA: 0x265DF48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x265DF50 Offset: 0x265DF50 VA: 0x265DF50
	public void <>iFixBaseProxy_OnUIDestory() { }
}
