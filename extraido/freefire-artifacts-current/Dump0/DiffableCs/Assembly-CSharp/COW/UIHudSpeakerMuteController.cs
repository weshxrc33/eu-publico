// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSpeakerMuteController : UIBaseController // TypeDefIndex: 22063
{

	// Fields
	private bool HasShowTeammateHighVoiceTip; // 0xAA
	private bool m_IsDisconnect; // 0xAB
	private bool m_IsUGCVoiceDisabled; // 0xAC
	private UIHudSpeakerMuteView m_View; // 0xB0

	// Methods

	// RVA: 0x38F7BC8 Offset: 0x38F7BC8 VA: 0x38F7BC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x38F7C74 Offset: 0x38F7C74 VA: 0x38F7C74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38F845C Offset: 0x38F845C VA: 0x38F845C
	private void InitIsNewUI() { }

	// RVA: 0x38F8594 Offset: 0x38F8594 VA: 0x38F8594
	public void RefreshDisconnect(bool isDisconnect) { }

	// RVA: 0x38F8738 Offset: 0x38F8738 VA: 0x38F8738
	public Transform GetMemberVoiceContainer() { }

	// RVA: 0x38F8798 Offset: 0x38F8798 VA: 0x38F8798
	private bool ShouldForceEnableVoiceEntry() { }

	// RVA: 0x38F8838 Offset: 0x38F8838 VA: 0x38F8838
	private bool GetVoiceEntryEnabled(bool defaultValue) { }

	// RVA: 0x38F8688 Offset: 0x38F8688 VA: 0x38F8688
	private bool IsCommsVoiceRestricted() { }

	// RVA: 0x38F88B8 Offset: 0x38F88B8 VA: 0x38F88B8
	private void ShowCommunicationRestrictionHint() { }

	// RVA: 0x38F82E4 Offset: 0x38F82E4 VA: 0x38F82E4
	private void TryOpenGuide() { }

	// RVA: 0x38F8994 Offset: 0x38F8994 VA: 0x38F8994
	private void ShowTeammateHighVoiceTip(string text) { }

	// RVA: 0x38F8E4C Offset: 0x38F8E4C VA: 0x38F8E4C
	private void OnClicked() { }

	// RVA: 0x38F8F3C Offset: 0x38F8F3C VA: 0x38F8F3C
	private void OnClickedDisconnected() { }

	// RVA: 0x38F9370 Offset: 0x38F9370 VA: 0x38F9370 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38F9490 Offset: 0x38F9490 VA: 0x38F9490
	private void OnLocalPlayerAdd() { }

	// RVA: 0x38F96F8 Offset: 0x38F96F8 VA: 0x38F96F8
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x38F9944 Offset: 0x38F9944 VA: 0x38F9944
	private void OnSpeakerMuteChanged(bool isSpeakerMute) { }

	// RVA: 0x38F8118 Offset: 0x38F8118 VA: 0x38F8118
	private void onDataInit() { }

	// RVA: 0x38F99AC Offset: 0x38F99AC VA: 0x38F99AC
	public void SetToggleEnable2(bool flag) { }

	// RVA: 0x38F9A88 Offset: 0x38F9A88 VA: 0x38F9A88
	public void SetCloseEnabled(bool flag) { }

	// RVA: 0x38F97CC Offset: 0x38F97CC VA: 0x38F97CC
	public void RefreshToogleState() { }

	// RVA: 0x38F95C8 Offset: 0x38F95C8 VA: 0x38F95C8
	public void ProcessUGCMute(bool mute) { }

	// RVA: 0x38F9AFC Offset: 0x38F9AFC VA: 0x38F9AFC
	public void .ctor() { }

	// RVA: 0x38F9B84 Offset: 0x38F9B84 VA: 0x38F9B84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38F9B8C Offset: 0x38F9B8C VA: 0x38F9B8C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
