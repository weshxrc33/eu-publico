// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCUserCenterSettingsController : UIPopupWindowController, IEasyList // TypeDefIndex: 18962
{

	// Fields
	private UIUGCUserCenterSettingsView m_View; // 0xF0
	private EventLogger.EventTypeUGCPlatformHomeSettingChange m_SettingLogger; // 0xF8
	private readonly List<UIUGCUserCenterSettingsItemData> m_SettingItemDataList; // 0x100
	private readonly Dictionary<int, int> m_SettingIndexMap; // 0x108

	// Methods

	// RVA: 0x2978EF4 Offset: 0x2978EF4 VA: 0x2978EF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2978FA8 Offset: 0x2978FA8 VA: 0x2978FA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29791E4 Offset: 0x29791E4 VA: 0x29791E4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2979648 Offset: 0x2979648 VA: 0x2979648 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2979250 Offset: 0x2979250 VA: 0x2979250
	private void RefreshSettingItems() { }

	// RVA: 0x297973C Offset: 0x297973C VA: 0x297973C
	private void AddSettingItem(UIUGCUserCenterSettingType settingType, string title, bool value) { }

	// RVA: 0x2979980 Offset: 0x2979980 VA: 0x2979980
	private bool TryGetSettingItemData(UIUGCUserCenterSettingType settingType, out int index, out UIUGCUserCenterSettingsItemData itemData) { }

	// RVA: 0x2979AE0 Offset: 0x2979AE0 VA: 0x2979AE0
	private bool TryGetSettingValue(UIUGCUserCenterSettingType settingType, out bool value) { }

	// RVA: 0x2979DE0 Offset: 0x2979DE0 VA: 0x2979DE0
	private void OnSettingHelpClick(UIUGCUserCenterSettingsItemData settingItemData) { }

	// RVA: 0x297A184 Offset: 0x297A184 VA: 0x297A184
	private void OnSettingChanged(UIUGCUserCenterSettingsItemData settingItemData) { }

	// RVA: 0x297A328 Offset: 0x297A328 VA: 0x297A328 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x297A408 Offset: 0x297A408 VA: 0x297A408 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x297A478 Offset: 0x297A478 VA: 0x297A478
	public void .ctor() { }

	// RVA: 0x297A558 Offset: 0x297A558 VA: 0x297A558
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x297A560 Offset: 0x297A560 VA: 0x297A560
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x297A568 Offset: 0x297A568 VA: 0x297A568
	public void <>iFixBaseProxy_OnUIClose() { }
}
