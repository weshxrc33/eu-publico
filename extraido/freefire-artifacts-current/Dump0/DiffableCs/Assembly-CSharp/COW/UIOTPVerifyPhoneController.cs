// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPVerifyPhoneController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18156
{

	// Fields
	private UIOTPVerifyPhoneView m_View; // 0xB0
	private UIModelOTP m_ModelOTP; // 0xB8
	private UIPopMenuSmallControler m_AreaPopMenuCtrl; // 0xC0
	private List<string> m_AreaCodeList; // 0xC8

	// Methods

	// RVA: 0x2660E3C Offset: 0x2660E3C VA: 0x2660E3C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2660EE8 Offset: 0x2660EE8 VA: 0x2660EE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2661394 Offset: 0x2661394 VA: 0x2661394 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26613F8 Offset: 0x26613F8 VA: 0x26613F8 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x2661884 Offset: 0x2661884 VA: 0x2661884
	private void OnConfirmBtnClick() { }

	// RVA: 0x2661B84 Offset: 0x2661B84 VA: 0x2661B84
	private void OnSendVerifyCodeBtnClick() { }

	// RVA: 0x266236C Offset: 0x266236C VA: 0x266236C
	private void OnSMSBtnClick() { }

	// RVA: 0x26625C0 Offset: 0x26625C0 VA: 0x26625C0
	private void OnWhatsAppBtnClick() { }

	// RVA: 0x26626C0 Offset: 0x26626C0 VA: 0x26626C0
	private void OnInputPhoneNumberChange() { }

	// RVA: 0x2662728 Offset: 0x2662728 VA: 0x2662728
	private void OnInputVerifyCodeChange() { }

	// RVA: 0x266246C Offset: 0x266246C VA: 0x266246C
	private void UpdateConfirmBtn() { }

	// RVA: 0x26620F8 Offset: 0x26620F8 VA: 0x26620F8
	private void UpdateSendBtn() { }

	// RVA: 0x2661464 Offset: 0x2661464 VA: 0x2661464
	private void InitUIData() { }

	// RVA: 0x266291C Offset: 0x266291C VA: 0x266291C
	private void InitPopMenu() { }

	// RVA: 0x2662ED8 Offset: 0x2662ED8 VA: 0x2662ED8
	private void GenerateAreaCodeList() { }

	// RVA: 0x266320C Offset: 0x266320C VA: 0x266320C
	private void OnAreaCodeSelect(object obj) { }

	// RVA: 0x2662D80 Offset: 0x2662D80 VA: 0x2662D80
	private void SwapSMSAndWhatsApp() { }

	// RVA: 0x2662788 Offset: 0x2662788 VA: 0x2662788
	private bool CheckVerifyCodeValid() { }

	// RVA: 0x2662820 Offset: 0x2662820 VA: 0x2662820
	private bool CheckPhoneNumberInputNotEmpty() { }

	// RVA: 0x26628A0 Offset: 0x26628A0 VA: 0x26628A0
	private bool CheckVerifyAccessSelected() { }

	// RVA: 0x26632DC Offset: 0x26632DC VA: 0x26632DC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2663694 Offset: 0x2663694 VA: 0x2663694 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2663720 Offset: 0x2663720 VA: 0x2663720
	public void .ctor() { }

	// RVA: 0x26637A8 Offset: 0x26637A8 VA: 0x26637A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26637B0 Offset: 0x26637B0 VA: 0x26637B0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x26637B8 Offset: 0x26637B8 VA: 0x26637B8
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
