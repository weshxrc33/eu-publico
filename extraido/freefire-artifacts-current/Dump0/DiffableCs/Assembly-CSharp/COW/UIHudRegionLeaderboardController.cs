// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRegionLeaderboardController : UIBaseController // TypeDefIndex: 21874
{

	// Fields
	private UIHudRegionLeaderboardView m_View; // 0xB0
	private GameModeStatsConfigManager.GameModeStatsConfig m_Config; // 0xB8
	private bool m_DataGet; // 0xC0

	// Methods

	// RVA: 0x382D9B8 Offset: 0x382D9B8 VA: 0x382D9B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x382DA64 Offset: 0x382DA64 VA: 0x382DA64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x382E0F0 Offset: 0x382E0F0 VA: 0x382E0F0
	private void OnPersistentDataGet() { }

	// RVA: 0x382E260 Offset: 0x382E260 VA: 0x382E260
	private void OnToggle(UIToggleButton t) { }

	// RVA: 0x382E510 Offset: 0x382E510 VA: 0x382E510
	private void OnBtnCloseClick() { }

	// RVA: 0x382E574 Offset: 0x382E574 VA: 0x382E574
	public void .ctor() { }

	// RVA: 0x382E5FC Offset: 0x382E5FC VA: 0x382E5FC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CurMatchEasyList : IEasyList // TypeDefIndex: 21872
{

	// Fields
	private UIHudRegionLeaderboardController m_Owner; // 0x10

	// Methods

	// RVA: 0x382E088 Offset: 0x382E088 VA: 0x382E088
	public void .ctor(UIHudRegionLeaderboardController owner) { }

	// RVA: 0x382E604 Offset: 0x382E604 VA: 0x382E604 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x382E76C Offset: 0x382E76C VA: 0x382E76C Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RegionRankEasyList : IEasyList // TypeDefIndex: 21873
{

	// Fields
	private UIHudRegionLeaderboardController m_Owner; // 0x10

	// Methods

	// RVA: 0x382E0BC Offset: 0x382E0BC VA: 0x382E0BC
	public void .ctor(UIHudRegionLeaderboardController owner) { }

	// RVA: 0x382E7DC Offset: 0x382E7DC VA: 0x382E7DC Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x382E944 Offset: 0x382E944 VA: 0x382E944 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}
