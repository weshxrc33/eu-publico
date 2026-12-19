// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomListSettingPreviewItemController : UIBaseController // TypeDefIndex: 23323
{

	// Fields
	private UIRoomListSettingPreviewItemView m_View; // 0xB0
	private Color m_DefaultColor; // 0xB8
	private Color m_HighlightColor; // 0xC8
	[CompilerGenerated]
	private UIModelCustomRoom.ECustomRoomGameSetting <SettingEnum>k__BackingField; // 0xD8

	// Properties
	public UIModelCustomRoom.ECustomRoomGameSetting SettingEnum { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3F1D820 Offset: 0x3F1D820 VA: 0x3F1D820
	public UIModelCustomRoom.ECustomRoomGameSetting get_SettingEnum() { }

	[CompilerGenerated]
	// RVA: 0x3F1D828 Offset: 0x3F1D828 VA: 0x3F1D828
	private void set_SettingEnum(UIModelCustomRoom.ECustomRoomGameSetting value) { }

	// RVA: 0x3F1D830 Offset: 0x3F1D830 VA: 0x3F1D830
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F1D8E4 Offset: 0x3F1D8E4 VA: 0x3F1D8E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F1DA80 Offset: 0x3F1DA80 VA: 0x3F1DA80
	public void SetViewData(string settingName, string settingContent, bool isDefault, UIModelCustomRoom.ECustomRoomGameSetting settingEnum) { }

	// RVA: 0x3F1DBA8 Offset: 0x3F1DBA8 VA: 0x3F1DBA8
	public void .ctor() { }

	// RVA: 0x3F1DC38 Offset: 0x3F1DC38 VA: 0x3F1DC38
	public void <>iFixBaseProxy_OnUIInit() { }
}
