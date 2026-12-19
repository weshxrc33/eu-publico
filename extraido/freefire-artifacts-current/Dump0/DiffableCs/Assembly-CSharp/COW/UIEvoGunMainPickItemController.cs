// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEvoGunMainPickItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16647
{

	// Fields
	private static readonly Color32 NormalLevelColor; // 0x0
	private const float WeaponIconAngle = 10;
	private const float WeaponIconScale = 0.65;
	private const int WeaponIconDepth = 12;
	private EvoGunTabItemData m_ItemData; // 0xC8
	private SkinOwnAndOpenInfo m_Data; // 0xD0
	private SkinOwnAndOpenInfo m_RealNextLevelData; // 0xD8
	private UIEvoGunMainPickItemView m_View; // 0xE0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xE8
	private UIEvoGunMainController m_MainPageController; // 0xF0
	private ResourceID m_LastIconResourceID; // 0xF8
	private bool m_IsIconResourceReady; // 0xFC

	// Properties
	private UIEvoGunMainController MainPageController { get; }
	public SkinOwnAndOpenInfo WeaponData { get; }

	// Methods

	// RVA: 0x1E8487C Offset: 0x1E8487C VA: 0x1E8487C
	private UIEvoGunMainController get_MainPageController() { }

	// RVA: 0x1E84B08 Offset: 0x1E84B08 VA: 0x1E84B08
	public SkinOwnAndOpenInfo get_WeaponData() { }

	// RVA: 0x1E84B68 Offset: 0x1E84B68 VA: 0x1E84B68
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E84C14 Offset: 0x1E84C14 VA: 0x1E84C14 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E84CD8 Offset: 0x1E84CD8 VA: 0x1E84CD8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E85228 Offset: 0x1E85228 VA: 0x1E85228 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x1E85508 Offset: 0x1E85508 VA: 0x1E85508 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x1E85A44 Offset: 0x1E85A44 VA: 0x1E85A44 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x1E85AB4 Offset: 0x1E85AB4 VA: 0x1E85AB4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1E85EAC Offset: 0x1E85EAC VA: 0x1E85EAC
	private void OnBtnPickClick() { }

	// RVA: 0x1E85094 Offset: 0x1E85094 VA: 0x1E85094
	private void InitView() { }

	// RVA: 0x1E85DC0 Offset: 0x1E85DC0 VA: 0x1E85DC0
	private void RefreshView() { }

	// RVA: 0x1E85828 Offset: 0x1E85828 VA: 0x1E85828
	private void RefreshRedPoint() { }

	// RVA: 0x1E86CC4 Offset: 0x1E86CC4 VA: 0x1E86CC4
	private void RefreshSkinOwnAndOpenInfoCache(uint skinID) { }

	// RVA: 0x1E85448 Offset: 0x1E85448 VA: 0x1E85448
	private void NotifySelectedItem() { }

	// RVA: 0x1E860D4 Offset: 0x1E860D4 VA: 0x1E860D4
	private void RefreshItemWeaponNameAndLevel() { }

	// RVA: 0x1E86610 Offset: 0x1E86610 VA: 0x1E86610
	private void RefreshLockState() { }

	// RVA: 0x1E86740 Offset: 0x1E86740 VA: 0x1E86740
	private void RefreshIcon() { }

	// RVA: 0x1E87020 Offset: 0x1E87020 VA: 0x1E87020
	private uint GetDisplaySkinID() { }

	// RVA: 0x1E87108 Offset: 0x1E87108 VA: 0x1E87108
	private ResourceID ResolveIconResourceID(ResourceID skinIconResourceID, CHJDJHMPOJG weaponItemData) { }

	// RVA: 0x1E8741C Offset: 0x1E8741C VA: 0x1E8741C
	private static bool IsIconResourceUsable(ResourceID resourceID) { }

	// RVA: 0x1E8737C Offset: 0x1E8737C VA: 0x1E8737C
	private static void SetIconMirrored(UISprite weaponIcon, bool mirrored) { }

	// RVA: 0x1E8727C Offset: 0x1E8727C VA: 0x1E8727C
	private void SetNaviIconActive(bool state) { }

	// RVA: 0x1E85764 Offset: 0x1E85764 VA: 0x1E85764
	private void RefreshSelectedState(bool state) { }

	// RVA: 0x1E86B90 Offset: 0x1E86B90 VA: 0x1E86B90
	private void RefreshUpgradeHint() { }

	// RVA: 0x1E85F4C Offset: 0x1E85F4C VA: 0x1E85F4C
	private void RefreshTabTip() { }

	// RVA: 0x1E875CC Offset: 0x1E875CC VA: 0x1E875CC
	private void RefreshByPageState() { }

	// RVA: 0x1E8763C Offset: 0x1E8763C VA: 0x1E8763C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E877D0 Offset: 0x1E877D0 VA: 0x1E877D0 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E84AA4 Offset: 0x1E84AA4 VA: 0x1E84AA4
	private void DebugText(string para) { }

	// RVA: 0x1E8785C Offset: 0x1E8785C VA: 0x1E8785C
	public void .ctor() { }

	// RVA: 0x1E878D8 Offset: 0x1E878D8 VA: 0x1E878D8
	private static void .cctor() { }

	// RVA: 0x1E87938 Offset: 0x1E87938 VA: 0x1E87938
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1E87940 Offset: 0x1E87940 VA: 0x1E87940
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E87948 Offset: 0x1E87948 VA: 0x1E87948
	public void <>iFixBaseProxy_OnItemBtnClick2() { }

	// RVA: 0x1E87950 Offset: 0x1E87950 VA: 0x1E87950
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x1E87958 Offset: 0x1E87958 VA: 0x1E87958
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 16646
{

	// Fields
	public UISprite weaponIcon; // 0x10
	public bool keepIconOrientation; // 0x18

	// Methods

	// RVA: 0x1E87960 Offset: 0x1E87960 VA: 0x1E87960
	public void .ctor() { }

	// RVA: 0x1E87968 Offset: 0x1E87968 VA: 0x1E87968
	internal void <RefreshIcon>b__0() { }
}
