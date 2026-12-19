// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInGameSettingTopTabController : UIBaseController // TypeDefIndex: 22392
{

	// Fields
	private UIInGameSettingTopTabView m_View; // 0xB0
	public UILabel SelectLabel; // 0xB8
	public UILabel UnselectLabel; // 0xC0
	public UIToggleButton ToggleBtn; // 0xC8
	public UISprite SelectedSprite; // 0xD0
	public Color SelectLabelDefaultColor; // 0xD8
	public Color UnSelectLabelDefaultColor; // 0xE8
	public UITipsNormalController m_tipsController; // 0xF8
	private SettingMainType SettingType; // 0x100

	// Methods

	// RVA: 0x3A9DC10 Offset: 0x3A9DC10 VA: 0x3A9DC10
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A9DCC4 Offset: 0x3A9DCC4 VA: 0x3A9DCC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A9DFD8 Offset: 0x3A9DFD8 VA: 0x3A9DFD8
	public void SetSettingType(SettingMainType settingType) { }

	// RVA: 0x3A9E0A4 Offset: 0x3A9E0A4 VA: 0x3A9E0A4
	public SettingMainType GetSettingType() { }

	// RVA: 0x3A9E0FC Offset: 0x3A9E0FC VA: 0x3A9E0FC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A9E160 Offset: 0x3A9E160 VA: 0x3A9E160
	public void .ctor() { }

	// RVA: 0x3A9E1E8 Offset: 0x3A9E1E8 VA: 0x3A9E1E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A9E1F0 Offset: 0x3A9E1F0 VA: 0x3A9E1F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
