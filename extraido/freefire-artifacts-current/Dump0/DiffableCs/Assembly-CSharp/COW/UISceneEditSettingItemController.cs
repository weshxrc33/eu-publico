// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditSettingItemController : UIBaseController // TypeDefIndex: 23399
{

	// Fields
	private UISceneEditSettingItemView m_View; // 0xB0
	private Action m_HelpAction; // 0xB8
	private Action m_ChangedAction; // 0xC0

	// Properties
	public UIWidget BG { get; }
	public UIToggle ToggleButton { get; }

	// Methods

	// RVA: 0x3F5E3D4 Offset: 0x3F5E3D4 VA: 0x3F5E3D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F5DB6C Offset: 0x3F5DB6C VA: 0x3F5DB6C
	public UIWidget get_BG() { }

	// RVA: 0x3F5D9B0 Offset: 0x3F5D9B0 VA: 0x3F5D9B0
	public UIToggle get_ToggleButton() { }

	// RVA: 0x3F5E480 Offset: 0x3F5E480 VA: 0x3F5E480 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F5DA18 Offset: 0x3F5DA18 VA: 0x3F5DA18
	public void SetViewData(string title, bool value, string picUrl, Action helpAction, Action changedAction) { }

	// RVA: 0x3F5E714 Offset: 0x3F5E714 VA: 0x3F5E714
	private void OnClickHelp() { }

	// RVA: 0x3F5E790 Offset: 0x3F5E790 VA: 0x3F5E790
	private void OnSwitchChanged() { }

	// RVA: 0x3F5E80C Offset: 0x3F5E80C VA: 0x3F5E80C
	public void .ctor() { }

	// RVA: 0x3F5E894 Offset: 0x3F5E894 VA: 0x3F5E894
	public void <>iFixBaseProxy_OnUIInit() { }
}
