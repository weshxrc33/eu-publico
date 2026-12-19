// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomGameSettingItemController : UIBaseController // TypeDefIndex: 23306
{

	// Fields
	private UIRoomGameSettingItemView m_View; // 0xB0
	[CompilerGenerated]
	private UIModelCustomRoom.ECustomRoomGameSetting <SettingEnum>k__BackingField; // 0xB8

	// Properties
	public UIModelCustomRoom.ECustomRoomGameSetting SettingEnum { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3F06B40 Offset: 0x3F06B40 VA: 0x3F06B40
	public UIModelCustomRoom.ECustomRoomGameSetting get_SettingEnum() { }

	[CompilerGenerated]
	// RVA: 0x3F06B48 Offset: 0x3F06B48 VA: 0x3F06B48
	public void set_SettingEnum(UIModelCustomRoom.ECustomRoomGameSetting value) { }

	// RVA: 0x3F06B50 Offset: 0x3F06B50 VA: 0x3F06B50
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F06BFC Offset: 0x3F06BFC VA: 0x3F06BFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F06D98 Offset: 0x3F06D98 VA: 0x3F06D98
	public void SetData(string title, string text, int titleWidth, bool predictToolEnabel = false, bool predictToolDisable = false, bool trapEnable = false, bool trapDisable = false) { }

	// RVA: 0x3F06F20 Offset: 0x3F06F20 VA: 0x3F06F20
	public void UpdatePresetPos() { }

	// RVA: 0x3F06FA4 Offset: 0x3F06FA4 VA: 0x3F06FA4
	public void .ctor() { }

	// RVA: 0x3F0702C Offset: 0x3F0702C VA: 0x3F0702C
	public void <>iFixBaseProxy_OnUIInit() { }
}
