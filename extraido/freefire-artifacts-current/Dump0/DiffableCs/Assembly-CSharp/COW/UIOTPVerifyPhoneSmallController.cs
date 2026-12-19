// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPVerifyPhoneSmallController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18157
{

	// Fields
	private UIOTPVerifyPhoneSmallView m_View; // 0xB0
	private UIModelOTP m_ModelOTP; // 0xB8
	private UIPopMenuSmallControler m_AreaPopMenuCtrl; // 0xC0
	private List<string> m_AreaCodeList; // 0xC8

	// Methods

	// RVA: 0x26637C0 Offset: 0x26637C0 VA: 0x26637C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x266386C Offset: 0x266386C VA: 0x266386C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2663D18 Offset: 0x2663D18 VA: 0x2663D18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2663D7C Offset: 0x2663D7C VA: 0x2663D7C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x2664268 Offset: 0x2664268 VA: 0x2664268
	private void OnConfirmBtnClick() { }

	// RVA: 0x26645E4 Offset: 0x26645E4 VA: 0x26645E4
	private void OnSendVerifyCodeBtnClick() { }

	// RVA: 0x2664DCC Offset: 0x2664DCC VA: 0x2664DCC
	private void OnSMSBtnClick() { }

	// RVA: 0x2665020 Offset: 0x2665020 VA: 0x2665020
	private void OnWhatsAppBtnClick() { }

	// RVA: 0x2665120 Offset: 0x2665120 VA: 0x2665120
	private void OnInputPhoneNumberChange() { }

	// RVA: 0x2665188 Offset: 0x2665188 VA: 0x2665188
	private void OnInputVerifyCodeChange() { }

	// RVA: 0x2664ECC Offset: 0x2664ECC VA: 0x2664ECC
	private void UpdateConfirmBtn() { }

	// RVA: 0x2664B58 Offset: 0x2664B58 VA: 0x2664B58
	private void UpdateSendBtn() { }

	// RVA: 0x2663DE8 Offset: 0x2663DE8 VA: 0x2663DE8
	private void InitUIData() { }

	// RVA: 0x26653AC Offset: 0x26653AC VA: 0x26653AC
	private void InitPopMenu() { }

	// RVA: 0x2665960 Offset: 0x2665960 VA: 0x2665960
	private void GenerateAreaCodeList() { }

	// RVA: 0x2665C94 Offset: 0x2665C94 VA: 0x2665C94
	private void OnAreaCodeSelect(object obj) { }

	// RVA: 0x2665810 Offset: 0x2665810 VA: 0x2665810
	private void SwapSMSAndWhatsApp() { }

	// RVA: 0x26651E8 Offset: 0x26651E8 VA: 0x26651E8
	private bool CheckVerifyCodeValid() { }

	// RVA: 0x2665280 Offset: 0x2665280 VA: 0x2665280
	private bool CheckPhoneNumberInputNotEmpty() { }

	// RVA: 0x2665300 Offset: 0x2665300 VA: 0x2665300
	private bool CheckVerifyAccessSelected() { }

	// RVA: 0x2665D64 Offset: 0x2665D64 VA: 0x2665D64 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x266614C Offset: 0x266614C VA: 0x266614C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26661D8 Offset: 0x26661D8 VA: 0x26661D8
	public void .ctor() { }

	// RVA: 0x2666260 Offset: 0x2666260 VA: 0x2666260
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2666268 Offset: 0x2666268 VA: 0x2666268
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2666270 Offset: 0x2666270 VA: 0x2666270
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
