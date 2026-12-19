// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomToggleBtnTemplateController : UIBaseController // TypeDefIndex: 23382
{

	// Fields
	private UIRoomToggleBtnTemplateView m_View; // 0xB0
	public Action OnUserEdited; // 0xB8
	private Action m_EnableClickCallback; // 0xC0
	private Action m_DisableClickCallback; // 0xC8
	private Action m_SpecialClickCallback; // 0xD0
	private string m_HelpKey; // 0xD8
	private bool m_HasSpecialToggle; // 0xE0
	[CompilerGenerated]
	private UIModelCustomRoom.ECustomRoomGameSetting <SettingEnum>k__BackingField; // 0xE4

	// Properties
	public UIModelCustomRoom.ECustomRoomGameSetting SettingEnum { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3F5102C Offset: 0x3F5102C VA: 0x3F5102C
	public UIModelCustomRoom.ECustomRoomGameSetting get_SettingEnum() { }

	[CompilerGenerated]
	// RVA: 0x3F51034 Offset: 0x3F51034 VA: 0x3F51034
	private void set_SettingEnum(UIModelCustomRoom.ECustomRoomGameSetting value) { }

	// RVA: 0x3F5103C Offset: 0x3F5103C VA: 0x3F5103C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F510E8 Offset: 0x3F510E8 VA: 0x3F510E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F514D4 Offset: 0x3F514D4 VA: 0x3F514D4 Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(2)]
	// RVA: 0x3F515A8 Offset: 0x3F515A8 VA: 0x3F515A8
	public void SetToggleBtnInfo(bool initEnabled, RoomSettingField field) { }

	[IDTag(1)]
	// RVA: 0x3F51674 Offset: 0x3F51674 VA: 0x3F51674
	public void SetToggleBtnInfo(bool initEnabled, RoomSettingField field, string helpKey, string specialTxt) { }

	[IDTag(0)]
	// RVA: 0x3F517B4 Offset: 0x3F517B4 VA: 0x3F517B4
	public void SetToggleBtnInfo(bool initEnabled, string labelTxt, string enabledTxt = "TXT_OB9_ZJS_ROOM_WATCH_SWITCH_YES", string disabledTxt = "TXT_OB9_ZJS_ROOM_WATCH_SWITCH_NO", string helpKey = "", UIModelCustomRoom.ECustomRoomGameSetting setting = 0, string specialTxt) { }

	// RVA: 0x3F51DF0 Offset: 0x3F51DF0 VA: 0x3F51DF0
	public void RegisterCallBack(Action enableCB, Action disableCB, Action specialCB) { }

	// RVA: 0x3F51E9C Offset: 0x3F51E9C VA: 0x3F51E9C
	public void UpdateHelpKey(string helpKey) { }

	// RVA: 0x3F51F48 Offset: 0x3F51F48 VA: 0x3F51F48
	private void OnEnabledClick() { }

	// RVA: 0x3F51FDC Offset: 0x3F51FDC VA: 0x3F51FDC
	private void OnDisabledClick() { }

	// RVA: 0x3F52070 Offset: 0x3F52070 VA: 0x3F52070
	private void OnSpecialClick() { }

	[IDTag(0)]
	// RVA: 0x3F520EC Offset: 0x3F520EC VA: 0x3F520EC
	public void SetSelectedState(ERoomCharacterSkillOption option) { }

	// RVA: 0x3F52198 Offset: 0x3F52198 VA: 0x3F52198
	public void ChooseOption(ERoomCharacterSkillOption option) { }

	// RVA: 0x3F52244 Offset: 0x3F52244 VA: 0x3F52244
	private void OnHelpClick() { }

	// RVA: 0x3F52368 Offset: 0x3F52368 VA: 0x3F52368
	public void ChooseFirst(bool first) { }

	[IDTag(1)]
	// RVA: 0x3F52448 Offset: 0x3F52448 VA: 0x3F52448
	public void SetSelectedState(bool enabled) { }

	// RVA: 0x3F524E8 Offset: 0x3F524E8 VA: 0x3F524E8
	public void SetEnabled(bool enabled) { }

	// RVA: 0x3F52638 Offset: 0x3F52638 VA: 0x3F52638
	public void SetStates(ERoom.DropPresetState state) { }

	// RVA: 0x3F52740 Offset: 0x3F52740 VA: 0x3F52740
	public void .ctor() { }

	// RVA: 0x3F527E8 Offset: 0x3F527E8 VA: 0x3F527E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F527F0 Offset: 0x3F527F0 VA: 0x3F527F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
