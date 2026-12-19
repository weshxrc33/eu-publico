// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAntiAddictionBRPPTOPController : UIPopupWindowController // TypeDefIndex: 19735
{

	// Fields
	private UIAntiAddictionBRPPTOPView m_View; // 0xF0
	private string m_PrivacyURL; // 0xF8
	private string m_ServiceURL; // 0x100
	private bool m_IsAgreed; // 0x108
	public const string PREFS_KEY_AGREE_PP = "BR_AgreePrivacyPolicy";
	public const string PREFS_KEY_AGREE_TOS = "BR_AgreeTermsOfService";

	// Methods

	// RVA: 0x2D193AC Offset: 0x2D193AC VA: 0x2D193AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D19460 Offset: 0x2D19460 VA: 0x2D19460 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D19868 Offset: 0x2D19868 VA: 0x2D19868 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D195F0 Offset: 0x2D195F0 VA: 0x2D195F0
	private void InitBRMode() { }

	// RVA: 0x2D198CC Offset: 0x2D198CC VA: 0x2D198CC
	private void LoadToggleStates() { }

	// RVA: 0x2D19AE8 Offset: 0x2D19AE8 VA: 0x2D19AE8
	private void SaveToggleStates() { }

	// RVA: 0x2D19C2C Offset: 0x2D19C2C VA: 0x2D19C2C
	private void OnToggleChanged() { }

	// RVA: 0x2D19A00 Offset: 0x2D19A00 VA: 0x2D19A00
	private void RefreshBRButtonState() { }

	// RVA: 0x2D17BDC Offset: 0x2D17BDC VA: 0x2D17BDC
	public void SetData(bool privacyShow, bool serviceShow, string privacyURL, string serviceURL) { }

	// RVA: 0x2D19C8C Offset: 0x2D19C8C VA: 0x2D19C8C
	private void OnBtnPrivacyClick() { }

	// RVA: 0x2D19D40 Offset: 0x2D19D40 VA: 0x2D19D40
	private void OnBtnServiceClick() { }

	// RVA: 0x2D19DF4 Offset: 0x2D19DF4 VA: 0x2D19DF4
	private void OnBtnAgreeClick() { }

	// RVA: 0x2D19F30 Offset: 0x2D19F30 VA: 0x2D19F30 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D1A100 Offset: 0x2D1A100 VA: 0x2D1A100
	public void .ctor() { }

	// RVA: 0x2D1A108 Offset: 0x2D1A108 VA: 0x2D1A108
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D1A110 Offset: 0x2D1A110 VA: 0x2D1A110
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2D1A118 Offset: 0x2D1A118 VA: 0x2D1A118
	public void <>iFixBaseProxy_OnUIClose() { }
}
