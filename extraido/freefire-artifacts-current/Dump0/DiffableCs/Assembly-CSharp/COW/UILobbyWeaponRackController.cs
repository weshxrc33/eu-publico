// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyWeaponRackController : UINavigationController, IEasyList // TypeDefIndex: 22620
{

	// Fields
	private const string UILobbyWeaponRackNewGuideKey = "UILOBBYWEAPONRACKNEWGUIDEKEY";
	private UILobbyWeaponRackView m_View; // 0x128
	private UIModelWeaponRack m_ModelRack; // 0x130
	private UIPopMenuSmallControler m_PopMenuGun; // 0x138
	private UIPopMenuSmallControler m_PopMenuRare; // 0x140
	private uint m_CurrentSelectWeaponID; // 0x148
	private CollectionDataManager.ECollectionWeaponType m_CurrentFilterWeaponType; // 0x14C
	private UIModelCollection m_ModelCollection; // 0x150
	private List<PopMenuData> m_WeaponTypeFilterPopMenuList; // 0x158
	private List<PopMenuData> m_WeaponRareFilterPopMenuList; // 0x160
	private List<WeaponItemData> m_CurrentListBeforeQuality; // 0x168
	private Dictionary<uint, List<WeaponSkinBaseInfo>> WeaponSkinBaseInfoDic; // 0x170
	private Dictionary<uint, List<uint>> m_WeaponDataList; // 0x178
	private List<uint> m_WeaponTypeList; // 0x180
	private const string DEFAULTWEAPONTYPE = "T_15_Q_LIVE_ALL";
	private Dictionary<uint, string> m_DictWeaponType2Text; // 0x188

	// Methods

	// RVA: 0x3BC8764 Offset: 0x3BC8764 VA: 0x3BC8764
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BC8810 Offset: 0x3BC8810 VA: 0x3BC8810 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BC8CA0 Offset: 0x3BC8CA0 VA: 0x3BC8CA0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3BC8EFC Offset: 0x3BC8EFC VA: 0x3BC8EFC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3BCA6C4 Offset: 0x3BCA6C4 VA: 0x3BCA6C4 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3BCA7AC Offset: 0x3BCA7AC VA: 0x3BCA7AC Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x3BC9828 Offset: 0x3BC9828 VA: 0x3BC9828
	private void ProcessCollectionData() { }

	// RVA: 0x3BCA9F0 Offset: 0x3BCA9F0 VA: 0x3BCA9F0
	private void RefreshWeaponList(List<WeaponSkinBaseInfo> weaponList) { }

	// RVA: 0x3BCB104 Offset: 0x3BCB104 VA: 0x3BCB104 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3BCB200 Offset: 0x3BCB200 VA: 0x3BCB200 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3BCB270 Offset: 0x3BCB270 VA: 0x3BCB270
	private void GenerateWeaponTypeFilterData() { }

	// RVA: 0x3BCB7D4 Offset: 0x3BCB7D4 VA: 0x3BCB7D4
	private void OnWeaponTypeFilterItemClick(object data) { }

	// RVA: 0x3BCBA24 Offset: 0x3BCBA24 VA: 0x3BCBA24
	private void GenerateQualityPopData() { }

	// RVA: 0x3BCBFE4 Offset: 0x3BCBFE4 VA: 0x3BCBFE4
	private void OnQualityItemClick(object data) { }

	// RVA: 0x3BCA46C Offset: 0x3BCA46C VA: 0x3BCA46C
	private void RefreshAllWeapons() { }

	// RVA: 0x3BCC3E8 Offset: 0x3BCC3E8 VA: 0x3BCC3E8
	private void OnDragStart() { }

	// RVA: 0x3BCC45C Offset: 0x3BCC45C VA: 0x3BCC45C
	private void OnClickCloseButton() { }

	// RVA: 0x3BCC51C Offset: 0x3BCC51C VA: 0x3BCC51C
	private void OnGotoShopButtonClick() { }

	// RVA: 0x3BCC6C0 Offset: 0x3BCC6C0 VA: 0x3BCC6C0
	private void OnCameraMoveEnd(int data) { }

	// RVA: 0x3BCCA10 Offset: 0x3BCCA10 VA: 0x3BCCA10
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3BCCF70 Offset: 0x3BCCF70 VA: 0x3BCCF70
	private void <OnCameraMoveEnd>b__34_1() { }

	// RVA: 0x3BCD078 Offset: 0x3BCD078 VA: 0x3BCD078
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BCD080 Offset: 0x3BCD080 VA: 0x3BCD080
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3BCD088 Offset: 0x3BCD088 VA: 0x3BCD088
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3BCD090 Offset: 0x3BCD090 VA: 0x3BCD090
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3BCD098 Offset: 0x3BCD098 VA: 0x3BCD098
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22618
{

	// Fields
	public static readonly UILobbyWeaponRackController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__22_0; // 0x8
	public static Comparison<WeaponItemData> <>9__23_0; // 0x10

	// Methods

	// RVA: 0x3BCD0A0 Offset: 0x3BCD0A0 VA: 0x3BCD0A0
	private static void .cctor() { }

	// RVA: 0x3BCD104 Offset: 0x3BCD104 VA: 0x3BCD104
	public void .ctor() { }

	// RVA: 0x3BCD10C Offset: 0x3BCD10C VA: 0x3BCD10C
	internal int <ProcessCollectionData>b__22_0(uint a, uint b) { }

	// RVA: 0x3BCD198 Offset: 0x3BCD198 VA: 0x3BCD198
	internal int <RefreshWeaponList>b__23_0(WeaponItemData a, WeaponItemData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 22619
{

	// Fields
	public string key; // 0x10
	public UILobbyWeaponRackController <>4__this; // 0x18

	// Methods

	// RVA: 0x3BCCA08 Offset: 0x3BCCA08 VA: 0x3BCCA08
	public void .ctor() { }

	// RVA: 0x3BCD1B4 Offset: 0x3BCD1B4 VA: 0x3BCD1B4
	internal void <OnCameraMoveEnd>b__0() { }
}
