// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudGameVoiceController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21417
{

	// Fields
	private UIHudGameVoiceView m_View; // 0xB0
	private HashSet<HMGPJFPFGNN> m_TeammateIDList; // 0xB8
	private Dictionary<int, TeammateVoiceView> m_TeammatesVoiceViewMap; // 0xC0
	private Dictionary<int, AllPlayerVoiceView> m_AllPlayerVoiceViewMap; // 0xC8
	private UIHudMicroPhoneMuteController m_microCtrl; // 0xD0
	private UIHudSpeakerMuteController m_speakCtrl; // 0xD8
	private bool m_ClosedShowed; // 0xE0
	private bool m_IsShowSingle; // 0xE1

	// Methods

	// RVA: 0x3572250 Offset: 0x3572250 VA: 0x3572250
	public static ResourceID GetResourceID() { }

	// RVA: 0x35722FC Offset: 0x35722FC VA: 0x35722FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3574054 Offset: 0x3574054 VA: 0x3574054
	private void RefreshSingleOrThreeModeUI(bool initPrivilegeTab = false) { }

	// RVA: 0x3574CCC Offset: 0x3574CCC VA: 0x3574CCC
	private void RefreshRoomMuteAllState() { }

	// RVA: 0x3574E5C Offset: 0x3574E5C VA: 0x3574E5C
	private void OnTeammateMuteStateChange() { }

	// RVA: 0x3575238 Offset: 0x3575238 VA: 0x3575238 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x35754F8 Offset: 0x35754F8 VA: 0x35754F8
	private void OnMuteStateChange(string text, bool flag1) { }

	// RVA: 0x35757DC Offset: 0x35757DC VA: 0x35757DC
	public void OnVoicePanelMaskClick() { }

	// RVA: 0x3575B28 Offset: 0x3575B28 VA: 0x3575B28
	public bool IsVoicePnaelMaskShow() { }

	// RVA: 0x3575B88 Offset: 0x3575B88 VA: 0x3575B88
	private void OnSpeakerMuteAllBtnClicked() { }

	// RVA: 0x35733A0 Offset: 0x35733A0 VA: 0x35733A0
	private bool IsOpenAreaTalk() { }

	// RVA: 0x3573440 Offset: 0x3573440 VA: 0x3573440
	public bool IsOpenPrivilegeRoomVoice() { }

	// RVA: 0x3576344 Offset: 0x3576344 VA: 0x3576344
	public void OnSpeakerchanged(object[] data) { }

	// RVA: 0x35734E0 Offset: 0x35734E0 VA: 0x35734E0
	public bool HasTeammate() { }

	// RVA: 0x35764F4 Offset: 0x35764F4 VA: 0x35764F4
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x3576670 Offset: 0x3576670 VA: 0x3576670
	public void SetMicroCtrl(UIHudMicroPhoneMuteController ctrl) { }

	// RVA: 0x35766D8 Offset: 0x35766D8 VA: 0x35766D8
	public void setspeakerCtrl(UIHudSpeakerMuteController ctrl) { }

	// RVA: 0x3576740 Offset: 0x3576740 VA: 0x3576740
	public UIHudMicroPhoneMuteController GetMicroCtrl() { }

	// RVA: 0x35767A0 Offset: 0x35767A0 VA: 0x35767A0
	public UIHudSpeakerMuteController GetspeakerCtrl() { }

	// RVA: 0x35741F8 Offset: 0x35741F8 VA: 0x35741F8
	private void RefreshToggleView() { }

	// RVA: 0x3575EFC Offset: 0x3575EFC VA: 0x3575EFC
	private void RefreshTeammateVoice(bool initOrAdd = false, bool skipBehaviorMuteChange = false) { }

	// RVA: 0x35767F8 Offset: 0x35767F8 VA: 0x35767F8
	private void OnJoinedRoom() { }

	// RVA: 0x3576A6C Offset: 0x3576A6C VA: 0x3576A6C
	private void OnLeavedRoom() { }

	// RVA: 0x3573568 Offset: 0x3573568 VA: 0x3573568
	private void RefreshVoiceViewPanel(bool initAdd = false) { }

	// RVA: 0x3577094 Offset: 0x3577094 VA: 0x3577094
	private void RefreshAllPlayerViewPanel() { }

	// RVA: 0x3573D6C Offset: 0x3573D6C VA: 0x3573D6C
	private void TryInitAllPlayerVoiceView() { }

	// RVA: 0x3576D20 Offset: 0x3576D20 VA: 0x3576D20
	private TeammateVoiceView TryCreateTeammate(ref int index, ref int size_height) { }

	// RVA: 0x35771DC Offset: 0x35771DC VA: 0x35771DC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x35774D8 Offset: 0x35774D8 VA: 0x35774D8
	private void OnPreMatchOtherTeammatesCountChange() { }

	// RVA: 0x3577544 Offset: 0x3577544 VA: 0x3577544 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x35775D0 Offset: 0x35775D0 VA: 0x35775D0
	public void OnUGCMute(bool mute) { }

	// RVA: 0x357771C Offset: 0x357771C VA: 0x357771C
	private void OnReportToggleClick() { }

	// RVA: 0x35758D8 Offset: 0x35758D8 VA: 0x35758D8
	private void OnReportCloseClick() { }

	// RVA: 0x357794C Offset: 0x357794C VA: 0x357794C
	private void OnNoneTabClick() { }

	// RVA: 0x3578038 Offset: 0x3578038 VA: 0x3578038
	private void OnPreMatchTabClick() { }

	// RVA: 0x3574A94 Offset: 0x3574A94 VA: 0x3574A94
	private void OnAllTabClick() { }

	// RVA: 0x3578AB8 Offset: 0x3578AB8 VA: 0x3578AB8
	private void ProcessPrivilegeRoomVoiceAll() { }

	// RVA: 0x3578D0C Offset: 0x3578D0C VA: 0x3578D0C
	public void ShowMicPermissionDenialTip() { }

	// RVA: 0x3578DDC Offset: 0x3578DDC VA: 0x3578DDC
	public Vector2 GetSelfSize() { }

	// RVA: 0x3578E7C Offset: 0x3578E7C VA: 0x3578E7C
	public void RefreshDisconnect(bool isDisconnected) { }

	// RVA: 0x35790E0 Offset: 0x35790E0 VA: 0x35790E0
	public void .ctor() { }

	// RVA: 0x357924C Offset: 0x357924C VA: 0x357924C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3579254 Offset: 0x3579254 VA: 0x3579254
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
