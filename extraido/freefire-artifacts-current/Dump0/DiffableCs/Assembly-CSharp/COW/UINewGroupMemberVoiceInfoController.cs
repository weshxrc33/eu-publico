// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINewGroupMemberVoiceInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22824
{

	// Fields
	public int DefaultMicBgWidth; // 0xAC
	public int DefaultMicBgHeight; // 0xB0
	private Dictionary<int, UINewGroupMemberVoiceInfoPlayerItemController> m_TeammatesVoiceViewMap; // 0xB8
	private List<UINewGroupMemberVoiceInfoPlayerItemController> m_TeammateVoiceViewList; // 0xC0
	public static int WIDGET_WIDTH; // 0x0
	public static int WIDGET_HEIGHT; // 0x4
	private const float MicOffAlpha = 0.5;
	private bool IsSpeaker; // 0xC8
	private bool IsCustomRoomMic; // 0xC9
	private Action CustomRoomMicClick; // 0xD0
	private bool IsCustomRoomSpeaker; // 0xD8
	private UINewGroupMemberVoiceInfoView m_View; // 0xE0
	private UIModelVoice m_modelVoice; // 0xE8
	private UIModelCustomRoom m_ModelRoom; // 0xF0
	private Color SelectCol; // 0xF8
	private Color UnSelectCol; // 0x108

	// Methods

	// RVA: 0x3CB4E88 Offset: 0x3CB4E88 VA: 0x3CB4E88
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CB4F34 Offset: 0x3CB4F34 VA: 0x3CB4F34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CB56F4 Offset: 0x3CB56F4 VA: 0x3CB56F4
	private bool IsSingleMicChannel() { }

	// RVA: 0x3CB599C Offset: 0x3CB599C VA: 0x3CB599C
	private EGameVoiceListenMode GetSelectedMicChannel() { }

	// RVA: 0x3CB5ACC Offset: 0x3CB5ACC VA: 0x3CB5ACC
	private void OnPressToggleBtn() { }

	// RVA: 0x3CB5EE4 Offset: 0x3CB5EE4 VA: 0x3CB5EE4
	private void OpenMicPressed(bool isAll) { }

	// RVA: 0x3CB5D50 Offset: 0x3CB5D50 VA: 0x3CB5D50
	private void ResumeNormalTalk(EGameVoiceListenMode channel) { }

	// RVA: 0x3CB6D24 Offset: 0x3CB6D24 VA: 0x3CB6D24
	private bool TrySwitchPressedChannel(bool isAll) { }

	// RVA: 0x3CB6EF4 Offset: 0x3CB6EF4 VA: 0x3CB6EF4
	private void OnGoSettingBtn() { }

	// RVA: 0x3CB70A0 Offset: 0x3CB70A0 VA: 0x3CB70A0
	private void CloseOrHide() { }

	// RVA: 0x3CB7134 Offset: 0x3CB7134 VA: 0x3CB7134
	private void OnToggleBtn() { }

	// RVA: 0x3CB743C Offset: 0x3CB743C VA: 0x3CB743C
	public void SetSpeaker(bool isSpeaker) { }

	// RVA: 0x3CB5878 Offset: 0x3CB5878 VA: 0x3CB5878
	private bool IsLobbyVoiceScene() { }

	// RVA: 0x3CB75D8 Offset: 0x3CB75D8 VA: 0x3CB75D8
	public void RefreshSingleBtn() { }

	// RVA: 0x3CB77F8 Offset: 0x3CB77F8 VA: 0x3CB77F8
	public void SetRoomMicState(Action action) { }

	// RVA: 0x3CB5FE0 Offset: 0x3CB5FE0 VA: 0x3CB5FE0
	private void RefreshUI(EGameVoiceListenMode targetMode) { }

	// RVA: 0x3CB7AC8 Offset: 0x3CB7AC8 VA: 0x3CB7AC8
	private void RefreshPressToggle() { }

	// RVA: 0x3CB7BFC Offset: 0x3CB7BFC VA: 0x3CB7BFC Slot: 39
	public override void Show() { }

	// RVA: 0x3CB7958 Offset: 0x3CB7958 VA: 0x3CB7958
	private void RefreshVoiceEffectName() { }

	// RVA: 0x3CB72F0 Offset: 0x3CB72F0 VA: 0x3CB72F0
	private void RefreshMagicSelected() { }

	// RVA: 0x3CB7C68 Offset: 0x3CB7C68 VA: 0x3CB7C68
	private void OnNoneTabClick() { }

	// RVA: 0x3CB81B8 Offset: 0x3CB81B8 VA: 0x3CB81B8
	private void OnPreMatchTabClick() { }

	// RVA: 0x3CB8450 Offset: 0x3CB8450 VA: 0x3CB8450
	private void OnAllTabClick() { }

	// RVA: 0x3CB8828 Offset: 0x3CB8828 VA: 0x3CB8828
	public void SetRoomSpeakerState() { }

	// RVA: 0x3CB80C8 Offset: 0x3CB80C8 VA: 0x3CB80C8
	private void CloseMicPressed() { }

	// RVA: 0x3CB90E8 Offset: 0x3CB90E8 VA: 0x3CB90E8
	private void OnNoneTabClick_RoomSpeaker() { }

	// RVA: 0x3CB9328 Offset: 0x3CB9328 VA: 0x3CB9328
	private void OnPreMatchTabClick_RoomSpeaker() { }

	// RVA: 0x3CB97DC Offset: 0x3CB97DC VA: 0x3CB97DC
	private void OnAllTabClick_RoomSpeaker() { }

	// RVA: 0x3CB9200 Offset: 0x3CB9200 VA: 0x3CB9200
	private void SetSpeakerMode(EGameVoiceListenMode mode) { }

	// RVA: 0x3CB9684 Offset: 0x3CB9684 VA: 0x3CB9684
	private void ChangeVoiceRoom(string roomID, string playerID, int mode) { }

	// RVA: 0x3CB99B4 Offset: 0x3CB99B4 VA: 0x3CB99B4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3CB9A28 Offset: 0x3CB9A28 VA: 0x3CB9A28 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3CB8A98 Offset: 0x3CB8A98 VA: 0x3CB8A98
	private void RefreshVoiceViewPanel() { }

	// RVA: 0x3CB9B90 Offset: 0x3CB9B90 VA: 0x3CB9B90
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x3CB9CC4 Offset: 0x3CB9CC4 VA: 0x3CB9CC4
	public void .ctor() { }

	// RVA: 0x3CB9DD0 Offset: 0x3CB9DD0 VA: 0x3CB9DD0
	private static void .cctor() { }

	// RVA: 0x3CB9E24 Offset: 0x3CB9E24 VA: 0x3CB9E24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CB9E2C Offset: 0x3CB9E2C VA: 0x3CB9E2C
	public void <>iFixBaseProxy_Show() { }
}
