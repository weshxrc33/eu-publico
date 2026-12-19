// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbySocialVoiceInfoController : UIBaseController // TypeDefIndex: 22572
{

	// Fields
	public int DefaultMicBgWidth; // 0xAC
	public int DefaultMicBgHeight; // 0xB0
	public static int WIDGET_WIDTH; // 0x0
	public static int WIDGET_HEIGHT; // 0x4
	private const float MicOffAlpha = 0.5;
	private bool IsSpeaker; // 0xB4
	private bool IsCustomRoomMic; // 0xB5
	private Action CustomRoomMicClick; // 0xB8
	private bool IsCustomRoomSpeaker; // 0xC0
	private UILobbySocialVoiceInfoView m_View; // 0xC8
	private UIModelVoice m_modelVoice; // 0xD0
	private UIModelCustomRoom m_ModelRoom; // 0xD8
	private Color SelectCol; // 0xE0
	private Color UnSelectCol; // 0xF0

	// Methods

	// RVA: 0x3B6B228 Offset: 0x3B6B228 VA: 0x3B6B228
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B6B2DC Offset: 0x3B6B2DC VA: 0x3B6B2DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B6BAC8 Offset: 0x3B6BAC8 VA: 0x3B6BAC8
	private bool IsSingleMicChannel() { }

	// RVA: 0x3B6BD84 Offset: 0x3B6BD84 VA: 0x3B6BD84
	private EGameVoiceListenMode GetSelectedMicChannel() { }

	// RVA: 0x3B6BEC4 Offset: 0x3B6BEC4 VA: 0x3B6BEC4
	private void OnPressToggleBtn() { }

	// RVA: 0x3B6C33C Offset: 0x3B6C33C VA: 0x3B6C33C
	private void OpenMicPressed(bool isAll) { }

	// RVA: 0x3B6C148 Offset: 0x3B6C148 VA: 0x3B6C148
	private void ResumeNormalTalk(EGameVoiceListenMode channel) { }

	// RVA: 0x3B6D7B8 Offset: 0x3B6D7B8 VA: 0x3B6D7B8
	private bool TrySwitchPressedChannel(bool isAll) { }

	// RVA: 0x3B6D918 Offset: 0x3B6D918 VA: 0x3B6D918
	private void OnGoSettingBtn() { }

	// RVA: 0x3B6DACC Offset: 0x3B6DACC VA: 0x3B6DACC
	private void CloseOrHide() { }

	// RVA: 0x3B6DBAC Offset: 0x3B6DBAC VA: 0x3B6DBAC
	private void OnToggleBtn() { }

	// RVA: 0x3B6BCE4 Offset: 0x3B6BCE4 VA: 0x3B6BCE4
	private bool IsNearVoiceMode() { }

	// RVA: 0x3B6DEB4 Offset: 0x3B6DEB4 VA: 0x3B6DEB4
	private void DispatchListenModeChange(EGameVoiceListenMode mode) { }

	// RVA: 0x3B6DF9C Offset: 0x3B6DF9C VA: 0x3B6DF9C
	private void DispatchSpeakerListenModeChange(EGameVoiceListenMode mode) { }

	// RVA: 0x3B6E074 Offset: 0x3B6E074 VA: 0x3B6E074
	private void DispatchSpeakerMuteChange() { }

	// RVA: 0x3B6D6B0 Offset: 0x3B6D6B0 VA: 0x3B6D6B0
	private void SetNearMicrophoneMode(EGameVoiceListenMode mode) { }

	// RVA: 0x3B6E198 Offset: 0x3B6E198 VA: 0x3B6E198
	public void SetSpeaker(bool isSpeaker) { }

	// RVA: 0x3B6E300 Offset: 0x3B6E300 VA: 0x3B6E300
	public void RefreshSingleBtn() { }

	// RVA: 0x3B6E648 Offset: 0x3B6E648 VA: 0x3B6E648
	private void OnPreMatchTeammateCountChange() { }

	// RVA: 0x3B6E728 Offset: 0x3B6E728 VA: 0x3B6E728
	public void SetRoomMicState(Action action) { }

	// RVA: 0x3B6C438 Offset: 0x3B6C438 VA: 0x3B6C438
	private void RefreshUI(EGameVoiceListenMode targetMode) { }

	// RVA: 0x3B6E9F8 Offset: 0x3B6E9F8 VA: 0x3B6E9F8
	private void RefreshPressToggle() { }

	// RVA: 0x3B6EB2C Offset: 0x3B6EB2C VA: 0x3B6EB2C Slot: 39
	public override void Show() { }

	// RVA: 0x3B6EB98 Offset: 0x3B6EB98 VA: 0x3B6EB98 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3B6E888 Offset: 0x3B6E888 VA: 0x3B6E888
	private void RefreshVoiceEffectName() { }

	// RVA: 0x3B6DD68 Offset: 0x3B6DD68 VA: 0x3B6DD68
	private void RefreshMagicSelected() { }

	// RVA: 0x3B6ECB0 Offset: 0x3B6ECB0 VA: 0x3B6ECB0
	private void JoinLobbySocialChannelRoom(EGameVoiceListenMode channel) { }

	// RVA: 0x3B6D344 Offset: 0x3B6D344 VA: 0x3B6D344
	private void ApplyCoupledLobbySocialMode(EGameVoiceListenMode mode) { }

	// RVA: 0x3B6EFBC Offset: 0x3B6EFBC VA: 0x3B6EFBC
	private void OnNoneTabClick() { }

	// RVA: 0x3B6F484 Offset: 0x3B6F484 VA: 0x3B6F484
	private void OnPreMatchTabClick() { }

	// RVA: 0x3B6F980 Offset: 0x3B6F980 VA: 0x3B6F980
	private void OnAllTabClick() { }

	// RVA: 0x3B6FEF0 Offset: 0x3B6FEF0 VA: 0x3B6FEF0
	public void SetRoomSpeakerState() { }

	// RVA: 0x3B6F394 Offset: 0x3B6F394 VA: 0x3B6F394
	private void CloseMicPressed() { }

	// RVA: 0x3B70110 Offset: 0x3B70110 VA: 0x3B70110
	private void OnNoneTabClick_RoomSpeaker() { }

	// RVA: 0x3B70350 Offset: 0x3B70350 VA: 0x3B70350
	private void OnPreMatchTabClick_RoomSpeaker() { }

	// RVA: 0x3B707D4 Offset: 0x3B707D4 VA: 0x3B707D4
	private void OnAllTabClick_RoomSpeaker() { }

	// RVA: 0x3B70228 Offset: 0x3B70228 VA: 0x3B70228
	private void SetSpeakerMode(EGameVoiceListenMode mode) { }

	// RVA: 0x3B7067C Offset: 0x3B7067C VA: 0x3B7067C
	private void ChangeVoiceRoom(string roomID, string playerID, int mode) { }

	// RVA: 0x3B70984 Offset: 0x3B70984 VA: 0x3B70984
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x3B70B54 Offset: 0x3B70B54 VA: 0x3B70B54
	public void .ctor() { }

	// RVA: 0x3B70BDC Offset: 0x3B70BDC VA: 0x3B70BDC
	private static void .cctor() { }

	// RVA: 0x3B70C30 Offset: 0x3B70C30 VA: 0x3B70C30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B70C38 Offset: 0x3B70C38 VA: 0x3B70C38
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3B70C40 Offset: 0x3B70C40 VA: 0x3B70C40
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
