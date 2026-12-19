// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGroupMemberVoiceInfoController : UIBaseController // TypeDefIndex: 21022
{

	// Fields
	private const string m_NoneMicIcon = "UI_Icon_speaker02";
	private const string m_AllMicIcon = "UI_Icon_speaker";
	private const string m_TeamMicIcon = "UI_Icon_speaker_team";
	private const string m_NoneVoiceIcon = "UI_icon_Roomvoice01";
	private const string m_AllVoiceIcon = "UI_icon_Roomvoice";
	private const string m_TeamVoiceIcon = "UI_icon_Roomvoice_team";
	private UIGroupMemberVoiceInfoView m_View; // 0xB0
	private bool m_IsSpeaker; // 0xB8

	// Methods

	// RVA: 0x337FE0C Offset: 0x337FE0C VA: 0x337FE0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x337FEB8 Offset: 0x337FEB8 VA: 0x337FEB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33801F4 Offset: 0x33801F4 VA: 0x33801F4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3380258 Offset: 0x3380258 VA: 0x3380258
	public void SetViewData(bool isSpeaker) { }

	// RVA: 0x3380444 Offset: 0x3380444 VA: 0x3380444
	private void RefreshUI() { }

	// RVA: 0x3380860 Offset: 0x3380860 VA: 0x3380860
	private void OnClickMaskClick() { }

	// RVA: 0x33808C4 Offset: 0x33808C4 VA: 0x33808C4
	private void OnNoneTabClick() { }

	// RVA: 0x3380A28 Offset: 0x3380A28 VA: 0x3380A28
	private void OnPreMatchTabClick() { }

	// RVA: 0x3380B8C Offset: 0x3380B8C VA: 0x3380B8C
	private void OnAllTabClick() { }

	// RVA: 0x3380CF0 Offset: 0x3380CF0 VA: 0x3380CF0
	public void .ctor() { }

	// RVA: 0x3380D88 Offset: 0x3380D88 VA: 0x3380D88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3380D90 Offset: 0x3380D90 VA: 0x3380D90
	public void <>iFixBaseProxy_OnUIOpen() { }
}
