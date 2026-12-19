// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMicroPhoneMuteController : UIBaseController // TypeDefIndex: 21689
{

	// Fields
	private bool m_IsShowSelfLowVoice; // 0xAA
	private UIhudMicroPhoneMuteView m_View; // 0xB0
	private UIModelVoice m_ModelVoice; // 0xB8
	private bool m_IsDisconnect; // 0xC0
	private bool m_IsUGCVoiceDisabled; // 0xC1

	// Methods

	// RVA: 0x370E140 Offset: 0x370E140 VA: 0x370E140
	public static ResourceID GetResourceID() { }

	// RVA: 0x370E1EC Offset: 0x370E1EC VA: 0x370E1EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x370EB38 Offset: 0x370EB38 VA: 0x370EB38
	private void RefreshMicBtnPresssedState() { }

	// RVA: 0x370F0FC Offset: 0x370F0FC VA: 0x370F0FC
	public void ShowHideMicPressedVFX(bool show) { }

	// RVA: 0x370EA00 Offset: 0x370EA00 VA: 0x370EA00
	private void InitIsNewUI() { }

	// RVA: 0x370F1C0 Offset: 0x370F1C0 VA: 0x370F1C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x370F358 Offset: 0x370F358 VA: 0x370F358
	private void OnLocalPlayerAdd() { }

	// RVA: 0x370F510 Offset: 0x370F510 VA: 0x370F510
	private void OnMicrophoneChanged(bool res) { }

	// RVA: 0x370F950 Offset: 0x370F950 VA: 0x370F950
	public void RefreshToogleState() { }

	// RVA: 0x370F5C8 Offset: 0x370F5C8 VA: 0x370F5C8
	public void RefreshMicSprite() { }

	// RVA: 0x370FC50 Offset: 0x370FC50 VA: 0x370FC50
	private bool IsOpenAreaTalk() { }

	// RVA: 0x370FCF0 Offset: 0x370FCF0 VA: 0x370FCF0
	private bool ShouldForceEnableVoiceEntry() { }

	// RVA: 0x370F040 Offset: 0x370F040 VA: 0x370F040
	private bool GetVoiceEntryEnabled(bool defaultValue) { }

	// RVA: 0x370FD48 Offset: 0x370FD48 VA: 0x370FD48
	private bool IsCommsVoiceRestricted() { }

	// RVA: 0x370FDF8 Offset: 0x370FDF8 VA: 0x370FDF8
	private void ShowCommunicationRestrictionHint() { }

	// RVA: 0x370FED4 Offset: 0x370FED4 VA: 0x370FED4
	public void RefreshDisconnect(bool isDisconnect) { }

	// RVA: 0x370FFC8 Offset: 0x370FFC8 VA: 0x370FFC8
	private void OnDisConnectedBtn() { }

	// RVA: 0x371026C Offset: 0x371026C VA: 0x371026C
	private void OnMicroPhoneMuteToggleChange() { }

	// RVA: 0x370E870 Offset: 0x370E870 VA: 0x370E870
	private void OnDataInit() { }

	// RVA: 0x37106FC Offset: 0x37106FC VA: 0x37106FC
	public void SetMicMute(bool flag) { }

	// RVA: 0x37107B4 Offset: 0x37107B4 VA: 0x37107B4
	public void SetButtonEnable(bool flag) { }

	// RVA: 0x371084C Offset: 0x371084C VA: 0x371084C
	private void ShowTurnOnMicTutorial() { }

	// RVA: 0x370F490 Offset: 0x370F490 VA: 0x370F490
	public void ProcessUGCMute(bool mute) { }

	// RVA: 0x3710944 Offset: 0x3710944 VA: 0x3710944
	public void ShowMicPermissionDenialTip() { }

	// RVA: 0x37101E0 Offset: 0x37101E0 VA: 0x37101E0
	public void ShowDisconnectTips() { }

	// RVA: 0x3710D30 Offset: 0x3710D30 VA: 0x3710D30
	private void ShowSelfLowVoiceTip() { }

	// RVA: 0x3710A6C Offset: 0x3710A6C VA: 0x3710A6C
	private void ShowMicTip(string key) { }

	// RVA: 0x370FA58 Offset: 0x370FA58 VA: 0x370FA58
	public void RefreshMicBanView() { }

	// RVA: 0x3710E14 Offset: 0x3710E14 VA: 0x3710E14
	public Transform GetMemberVoiceContainer() { }

	// RVA: 0x370EF50 Offset: 0x370EF50 VA: 0x370EF50
	private void ShowTutorialForMicPressed() { }

	// RVA: 0x3710F2C Offset: 0x3710F2C VA: 0x3710F2C
	public void .ctor() { }

	// RVA: 0x3710FB4 Offset: 0x3710FB4 VA: 0x3710FB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3710FBC Offset: 0x3710FBC VA: 0x3710FBC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
