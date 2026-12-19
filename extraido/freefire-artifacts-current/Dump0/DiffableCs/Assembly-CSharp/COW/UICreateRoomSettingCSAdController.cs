// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICreateRoomSettingCSAdController : UIBaseController, IEasyList // TypeDefIndex: 20310
{

	// Fields
	protected UICreateRoomSettingCSAdView m_View; // 0xB0
	protected RoomCreateRuleDataManager m_DataManager; // 0xB8
	protected UIModelCustomRoom m_CustomRoomModel; // 0xC0
	protected UIRoomDropListTemplateController m_RoundDropCtrl; // 0xC8
	protected UIRoomDropListTemplateController m_MapRoundDropCtrl; // 0xD0
	protected UIRoomDropListTemplateController m_MapListDropCtrl; // 0xD8
	private uint m_WeaponTypeTab; // 0xE0
	protected int m_RoundCnt; // 0xE4
	private int m_CSShopMaxCost; // 0xE8
	private int m_CSShopCostInterval; // 0xEC
	public bool IsFirstTimeOpenADCS; // 0xF0
	public bool IsFirstTimeOpenADCSMap; // 0xF1
	private string m_ItemName; // 0xF8
	private UICreateRoomSettingCSAdController.CSRoomSettingType m_CurrentSettingType; // 0x100
	private const string GUIDE_KEY = "KEY_CUSTOMROOM_ADCS_TOGGLE";
	private UIRoomDropListTemplateController m_WeaponDropCtrl; // 0x108
	private List<UIRoomCheckSliderTemplateController> m_CachedWeaponControllers; // 0x110
	private List<UIRoomCheckSliderTemplateController> m_CachedItemControllers; // 0x118
	protected List<UIRoomCheckSliderTemplateController> m_CachedRoundControllers; // 0x120
	protected List<UIRoomCheckSliderTemplateController> m_CachedEcoControllers; // 0x128
	protected const float CREATE_ROOM_SETTING_CSAD_POPMENU_OFFSET = 191;
	protected uint m_CurrentCacheMapConfigID; // 0x130
	protected int m_CurrentSelectedMapPickIndex; // 0x134
	protected List<UICSMapPickItemController> m_CachedMapPickItemControllers; // 0x138
	protected bool m_InitMapSettingsData; // 0x140
	private Color m_CheckBtnDisableColor; // 0x144
	private Color m_CheckBtnEnableColor; // 0x154
	private Dictionary<uint, string> TAB_TYPE_NAME; // 0x168
	public Action OnUserEdited; // 0x170

	// Methods

	// RVA: 0x2FFFE48 Offset: 0x2FFFE48 VA: 0x2FFFE48
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FFFEF4 Offset: 0x2FFFEF4 VA: 0x2FFFEF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30005A4 Offset: 0x30005A4 VA: 0x30005A4
	private void InitDefaultSettings() { }

	// RVA: 0x3001400 Offset: 0x3001400 VA: 0x3001400
	private void OnToggleADCSClick() { }

	// RVA: 0x3000FE8 Offset: 0x3000FE8 VA: 0x3000FE8
	private void ToggleADCSClick(bool init = false) { }

	// RVA: 0x3001A3C Offset: 0x3001A3C VA: 0x3001A3C
	public void ResetOpen(UICreateRoomSettingCSAdController.CSRoomSettingType type) { }

	// RVA: 0x3001BF0 Offset: 0x3001BF0 VA: 0x3001BF0
	public UICreateRoomSettingCSAdController.CSRoomSettingType GetCurrentSettingType() { }

	// RVA: 0x3001C48 Offset: 0x3001C48 VA: 0x3001C48
	private void OnBtnTipsClick() { }

	// RVA: 0x3001F78 Offset: 0x3001F78 VA: 0x3001F78
	private void OnMaskClick() { }

	// RVA: 0x30022A0 Offset: 0x30022A0 VA: 0x30022A0
	public void SetIsCSMode(bool isCS, uint roomType) { }

	// RVA: 0x30006B8 Offset: 0x30006B8 VA: 0x30006B8
	private void InitStoreSettings() { }

	// RVA: 0x3002DF8 Offset: 0x3002DF8 VA: 0x3002DF8
	private List<PopMenuData> GenerateWeaponDropList() { }

	// RVA: 0x3003190 Offset: 0x3003190 VA: 0x3003190
	private void RefreshWeaponGrid(uint typeTab) { }

	// RVA: 0x30029F4 Offset: 0x30029F4 VA: 0x30029F4
	private void InitShopControllers(UIRoomCheckSliderTemplateController ctrl, RoomCreateCSShopData shopData) { }

	// RVA: 0x3003374 Offset: 0x3003374 VA: 0x3003374 Slot: 58
	protected virtual void InitEcoSettings() { }

	// RVA: 0x3003FB8 Offset: 0x3003FB8 VA: 0x3003FB8 Slot: 59
	protected virtual List<PopMenuData> GenerateRoundDropList() { }

	// RVA: 0x30014E4 Offset: 0x30014E4 VA: 0x30014E4
	private void TrySyncCSMapInNormalSetting() { }

	// RVA: 0x3001768 Offset: 0x3001768 VA: 0x3001768
	private void TrySyncCSRoundInNormalSetting() { }

	// RVA: 0x3004838 Offset: 0x3004838 VA: 0x3004838
	public void RefreshRoundGrid(int round) { }

	// RVA: 0x3003BAC Offset: 0x3003BAC VA: 0x3003BAC
	protected void InitRoundController(UIRoomCheckSliderTemplateController ctrl, int index) { }

	// RVA: 0x3003E20 Offset: 0x3003E20 VA: 0x3003E20
	protected void InitEcoController(UIRoomCheckSliderTemplateController ctrl, RoomCreateCSEcoData data) { }

	// RVA: 0x3004B0C Offset: 0x3004B0C VA: 0x3004B0C Slot: 60
	protected virtual void InitMapSettingsUI() { }

	// RVA: 0x3005094 Offset: 0x3005094 VA: 0x3005094 Slot: 61
	protected virtual void InitMapSettingsData() { }

	// RVA: 0x300537C Offset: 0x300537C VA: 0x300537C Slot: 62
	protected virtual List<PopMenuData> GenerateRoundListInMapDropList() { }

	// RVA: 0x3005624 Offset: 0x3005624 VA: 0x3005624 Slot: 63
	protected virtual List<PopMenuData> GenerateMapListDropList() { }

	// RVA: 0x3005260 Offset: 0x3005260 VA: 0x3005260
	private void InitMapItemList(uint mapId) { }

	// RVA: 0x3004260 Offset: 0x3004260 VA: 0x3004260
	private void InitMapPickItemList(uint mapId, int roundCount, bool mapsChanged = false) { }

	// RVA: 0x3005BB0 Offset: 0x3005BB0 VA: 0x3005BB0
	private void RefreshMapPickItem(List<ADCSMapData> datas, int index) { }

	// RVA: 0x3005E30 Offset: 0x3005E30 VA: 0x3005E30
	public void OnMapPickItemSelect(int index, uint poiId) { }

	// RVA: 0x3005F70 Offset: 0x3005F70 VA: 0x3005F70
	public int GetCurrentSelectedMapPickIndex() { }

	// RVA: 0x3005FD0 Offset: 0x3005FD0 VA: 0x3005FD0
	public void OnMapItemSelect(ADCSMapData data) { }

	// RVA: 0x3006148 Offset: 0x3006148 VA: 0x3006148 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3006228 Offset: 0x3006228 VA: 0x3006228 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3006298 Offset: 0x3006298 VA: 0x3006298
	private void OnToggleSettingClick() { }

	// RVA: 0x3006490 Offset: 0x3006490 VA: 0x3006490
	public void SelectSettingTab(UICreateRoomSettingCSAdController.CSRoomSettingType settingType) { }

	// RVA: 0x30026C0 Offset: 0x30026C0 VA: 0x30026C0
	public void RefreshCheckBtn() { }

	// RVA: 0x3006844 Offset: 0x3006844 VA: 0x3006844
	public void ResetADCSToggle() { }

	// RVA: 0x30068C4 Offset: 0x30068C4 VA: 0x30068C4
	public void RefreshPresetSettings() { }

	// RVA: 0x3000F3C Offset: 0x3000F3C VA: 0x3000F3C
	private void RefreshSelectedShopItemCnt() { }

	// RVA: 0x3006DF8 Offset: 0x3006DF8 VA: 0x3006DF8
	private void RefreshWeaponToggle() { }

	// RVA: 0x3002C48 Offset: 0x3002C48 VA: 0x3002C48
	public void RepositionAllSettings(bool delayTableReposition = false) { }

	[IteratorStateMachine]
	// RVA: 0x3006F10 Offset: 0x3006F10 VA: 0x3006F10
	private IEnumerator TableReposition() { }

	// RVA: 0x3006FE4 Offset: 0x3006FE4 VA: 0x3006FE4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x300741C Offset: 0x300741C VA: 0x300741C
	private void <GenerateWeaponDropList>b__42_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x30074A4 Offset: 0x30074A4 VA: 0x30074A4
	private void <GenerateRoundDropList>b__46_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x300757C Offset: 0x300757C VA: 0x300757C
	private void <GenerateRoundListInMapDropList>b__54_0(object obj) { }

	// RVA: 0x3007670 Offset: 0x3007670 VA: 0x3007670
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CSRoomSettingType // TypeDefIndex: 20301
{

	// Fields
	public int value__; // 0x0
	public const UICreateRoomSettingCSAdController.CSRoomSettingType None = 0;
	public const UICreateRoomSettingCSAdController.CSRoomSettingType Store = 1;
	public const UICreateRoomSettingCSAdController.CSRoomSettingType Eco = 2;
	public const UICreateRoomSettingCSAdController.CSRoomSettingType Map = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal enum TabType // TypeDefIndex: 20302
{

	// Fields
	public int value__; // 0x0
	public const UICreateRoomSettingCSAdController.TabType ALL = 0;
	public const UICreateRoomSettingCSAdController.TabType RIFLE = 1;
	public const UICreateRoomSettingCSAdController.TabType SNIPER = 2;
	public const UICreateRoomSettingCSAdController.TabType PISTOL = 3;
	public const UICreateRoomSettingCSAdController.TabType SUBMACHINE = 4;
	public const UICreateRoomSettingCSAdController.TabType SHOTGUN = 5;
	public const UICreateRoomSettingCSAdController.TabType MELEE = 6;
	public const UICreateRoomSettingCSAdController.TabType THROWING = 7;
	public const UICreateRoomSettingCSAdController.TabType SPECIAL = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 20303
{

	// Fields
	public UICreateRoomSettingCSAdController <>4__this; // 0x10
	public RoomCreateCSShopData shopData; // 0x18

	// Methods

	// RVA: 0x300336C Offset: 0x300336C VA: 0x300336C
	public void .ctor() { }

	// RVA: 0x3007678 Offset: 0x3007678 VA: 0x3007678
	internal void <InitShopControllers>b__0(int val) { }

	// RVA: 0x30076E4 Offset: 0x30076E4 VA: 0x30076E4
	internal void <InitShopControllers>b__1(bool val) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 20304
{

	// Fields
	public UICreateRoomSettingCSAdController <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x3004AFC Offset: 0x3004AFC VA: 0x3004AFC
	public void .ctor() { }

	// RVA: 0x3007764 Offset: 0x3007764 VA: 0x3007764
	internal void <InitRoundController>b__0(int val) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 20305
{

	// Fields
	public UICreateRoomSettingCSAdController <>4__this; // 0x10
	public RoomCreateCSEcoData data; // 0x18

	// Methods

	// RVA: 0x3004B04 Offset: 0x3004B04 VA: 0x3004B04
	public void .ctor() { }

	// RVA: 0x30077C8 Offset: 0x30077C8 VA: 0x30077C8
	internal void <InitEcoController>b__0(int val) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 20306
{

	// Fields
	public UICreateRoomSettingCSAdController <>4__this; // 0x10
	public UICreateRoomController parent; // 0x18
	public uint mapConfigId; // 0x20

	// Methods

	// RVA: 0x3005BA0 Offset: 0x3005BA0 VA: 0x3005BA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_1 // TypeDefIndex: 20307
{

	// Fields
	public uint mapId; // 0x10
	public UICreateRoomSettingCSAdController.<>c__DisplayClass55_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x3005BA8 Offset: 0x3005BA8 VA: 0x3005BA8
	public void .ctor() { }

	// RVA: 0x300783C Offset: 0x300783C VA: 0x300783C
	internal void <GenerateMapListDropList>b__0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 20308
{

	// Fields
	public uint poiId; // 0x10

	// Methods

	// RVA: 0x3005E28 Offset: 0x3005E28 VA: 0x3005E28
	public void .ctor() { }

	// RVA: 0x300798C Offset: 0x300798C VA: 0x300798C
	internal bool <RefreshMapPickItem>b__0(ADCSMapData d) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TableReposition>d__72 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20309
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICreateRoomSettingCSAdController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3006FB8 Offset: 0x3006FB8 VA: 0x3006FB8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x30079B0 Offset: 0x30079B0 VA: 0x30079B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x30079B4 Offset: 0x30079B4 VA: 0x30079B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3007A9C Offset: 0x3007A9C VA: 0x3007A9C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3007AA4 Offset: 0x3007AA4 VA: 0x3007AA4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3007AE4 Offset: 0x3007AE4 VA: 0x3007AE4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
