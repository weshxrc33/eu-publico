// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomGameVoiceController : UIPopupWindowController // TypeDefIndex: 23307
{

	// Fields
	private UIRoomGameVoiceView m_View; // 0xF0
	private List<TeammateVoiceView> m_TeammateVoiceViewList; // 0xF8
	private Dictionary<int, TeammateVoiceView> m_TeammatesVoiceViewMap; // 0x100
	protected UIModelCustomRoom m_Model; // 0x108
	private EGameVoiceListenMode m_CurrentMode; // 0x110

	// Methods

	// RVA: 0x3F07034 Offset: 0x3F07034 VA: 0x3F07034
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F070E0 Offset: 0x3F070E0 VA: 0x3F070E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F0769C Offset: 0x3F0769C VA: 0x3F0769C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3F076FC Offset: 0x3F076FC VA: 0x3F076FC
	private void OnTeammateMuteStateChange() { }

	// RVA: 0x3F07D28 Offset: 0x3F07D28 VA: 0x3F07D28 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F07EC0 Offset: 0x3F07EC0 VA: 0x3F07EC0
	private void OnMuteStateChange(string text, bool flag1) { }

	// RVA: 0x3F08190 Offset: 0x3F08190 VA: 0x3F08190
	public void OpenGameVoice(Vector3 pos) { }

	// RVA: 0x3F07970 Offset: 0x3F07970 VA: 0x3F07970
	private void RefreshToggleView() { }

	// RVA: 0x3F08860 Offset: 0x3F08860 VA: 0x3F08860
	private void RefreshTeammateVoice() { }

	// RVA: 0x3F089F0 Offset: 0x3F089F0 VA: 0x3F089F0
	private void OnLeavedRoom() { }

	// RVA: 0x3F082B8 Offset: 0x3F082B8 VA: 0x3F082B8
	private void RefreshVoiceViewPanel() { }

	// RVA: 0x3F08AF4 Offset: 0x3F08AF4 VA: 0x3F08AF4
	private TeammateVoiceView TryCreateTeammate(ref int index) { }

	// RVA: 0x3F08C88 Offset: 0x3F08C88 VA: 0x3F08C88
	private void OnNoneTabClick() { }

	// RVA: 0x3F08EF0 Offset: 0x3F08EF0 VA: 0x3F08EF0
	private void OnPreMatchTabClick() { }

	// RVA: 0x3F09384 Offset: 0x3F09384 VA: 0x3F09384
	private void OnAllTabClick() { }

	// RVA: 0x3F08DC4 Offset: 0x3F08DC4 VA: 0x3F08DC4
	private void SetSpeakerMode(EGameVoiceListenMode mode) { }

	// RVA: 0x3F0953C Offset: 0x3F0953C VA: 0x3F0953C
	private void OnVoicePanelMaskClick() { }

	// RVA: 0x3F0922C Offset: 0x3F0922C VA: 0x3F0922C
	private void ChangeVoiceRoom(string roomID, string playerID, int mode) { }

	// RVA: 0x3F095A0 Offset: 0x3F095A0 VA: 0x3F095A0
	public void .ctor() { }

	// RVA: 0x3F095B0 Offset: 0x3F095B0 VA: 0x3F095B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F095B8 Offset: 0x3F095B8 VA: 0x3F095B8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3F095C0 Offset: 0x3F095C0 VA: 0x3F095C0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
