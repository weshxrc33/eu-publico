// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSEquipCategoryController : UIBaseController // TypeDefIndex: 16254
{

	// Fields
	protected UIHudInGameShopCategoryView m_View; // 0xB0
	protected UIHudCSEquipItemController m_FirstItem; // 0xB8
	protected uint m_Filter; // 0xC0
	protected string m_FilterKey; // 0xC8
	private List<CSShopItemData> m_MysteryBoxItemDataList; // 0xD0
	private List<UIHudCSEquipItemController> m_ChildMysteryBoxController; // 0xD8
	private List<UIToggleButton> m_ToggleList; // 0xE0
	private bool m_UIDirty; // 0xE8
	private uint m_TopQuality; // 0xEC
	protected Dictionary<uint, UIHudCSEquipItemController> m_itemMap; // 0xF0
	protected Dictionary<byte, UIHudCSEquipItemController> m_refreshShopSlotMap; // 0xF8
	protected Dictionary<uint, UIHudCSAbilityPointNodeController> m_csAbilityPointNodeMap; // 0x100
	private List<UIHudCSAbilityPointNodeController> m_csAbilityPointNodeList; // 0x108
	private uint m_CurSelectedAbilityPointLevel; // 0x110
	private List<CSShopItemData> m_CSAbilityPointSourceItemList; // 0x118
	private List<UIHudCSEquipItemController> m_CSAbilityPointRecycleItems; // 0x120
	private List<GameObject> m_ConnectLineList; // 0x128
	private bool m_ConnectLineActiveVFXMaskStartXInited; // 0x130
	private float m_ConnectLineActiveVFXMaskStartX; // 0x134
	private GameObject m_BgSkinObject; // 0x138
	private UISprite m_BgSkinSprite; // 0x140
	private Color m_CategoryIconColorDefault; // 0x148
	private int m_CategoryIconWidthDefault; // 0x158
	private string m_CategoryIconDefault; // 0x160
	private string m_CategoryBgDefault; // 0x168
	private string m_LineFinishDefault; // 0x170
	private ResourceID m_PowerUpAbilityBgFXDefault; // 0x178
	private bool m_AddCallback; // 0x17C
	private UIScrollView m_targetScrollView; // 0x180

	// Properties
	public UIHudCSEquipItemController FirstItem { get; }

	// Methods

	// RVA: 0x1CA2D98 Offset: 0x1CA2D98 VA: 0x1CA2D98
	public UIHudCSEquipItemController get_FirstItem() { }

	// RVA: 0x1CA2DF0 Offset: 0x1CA2DF0 VA: 0x1CA2DF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CA2E94 Offset: 0x1CA2E94 VA: 0x1CA2E94 Slot: 20
	public override bool IsSuspended() { }

	// RVA: 0x1CA2FC8 Offset: 0x1CA2FC8 VA: 0x1CA2FC8
	public static bool KillCamDontDestroy() { }

	// RVA: 0x1CA300C Offset: 0x1CA300C VA: 0x1CA300C Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x1CA3064 Offset: 0x1CA3064 VA: 0x1CA3064 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CA3340 Offset: 0x1CA3340 VA: 0x1CA3340 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1CA31E0 Offset: 0x1CA31E0 VA: 0x1CA31E0
	private void RecordDefaultSkin() { }

	// RVA: 0x1CA3D88 Offset: 0x1CA3D88 VA: 0x1CA3D88
	private static ResourceID GetVFXHelperDefaultResId(VFXCreateHelper vfxHelper) { }

	// RVA: 0x1CA3F3C Offset: 0x1CA3F3C VA: 0x1CA3F3C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1CA45A8 Offset: 0x1CA45A8 VA: 0x1CA45A8
	private void OnInitCSAbilityPointInfo() { }

	// RVA: 0x1CA4F54 Offset: 0x1CA4F54 VA: 0x1CA4F54
	private void OnCSAbilityPointCurChoosedLevelChanged() { }

	// RVA: 0x1CA4DAC Offset: 0x1CA4DAC VA: 0x1CA4DAC
	private void RefreshConnectLineActiveVFXMask() { }

	// RVA: 0x1CA517C Offset: 0x1CA517C VA: 0x1CA517C
	public void SetCurSelectedCSAbilityPointLevel(uint level) { }

	// RVA: 0x1CA60A8 Offset: 0x1CA60A8 VA: 0x1CA60A8
	private void OnRefreshClick() { }

	// RVA: 0x1CA6170 Offset: 0x1CA6170 VA: 0x1CA6170
	public bool IsQuickBuyItem(CSShopItemData item) { }

	// RVA: 0x1CA6280 Offset: 0x1CA6280 VA: 0x1CA6280
	public void SetRefreshShopUI(bool forceInit = false) { }

	// RVA: 0x1CA7264 Offset: 0x1CA7264 VA: 0x1CA7264
	public void RefreshShopOnRefresh(uint filter) { }

	// RVA: 0x1CA76A8 Offset: 0x1CA76A8 VA: 0x1CA76A8 Slot: 56
	public virtual void SetUIData(uint filter, List<CSShopItemData> itemList) { }

	// RVA: 0x1CA87C0 Offset: 0x1CA87C0 VA: 0x1CA87C0 Slot: 57
	public virtual void RefreshUIData(uint filter, List<CSShopItemData> itemList, bool isPurchaseRefresh = false) { }

	[IDTag(1)]
	// RVA: 0x1CA55CC Offset: 0x1CA55CC VA: 0x1CA55CC
	private bool UseCSAbilityPointItemRecycleOpt() { }

	[IDTag(0)]
	// RVA: 0x1CA7CB8 Offset: 0x1CA7CB8 VA: 0x1CA7CB8
	private bool UseCSAbilityPointItemRecycleOpt(uint filter) { }

	// RVA: 0x1CA5628 Offset: 0x1CA5628 VA: 0x1CA5628
	private List<CSShopItemData> GetCSAbilityPointSourceItemList() { }

	// RVA: 0x1CA573C Offset: 0x1CA573C VA: 0x1CA573C
	private int RefreshCSAbilityPointRecycleItems(List<CSShopItemData> itemList, bool isPurchaseRefresh = false) { }

	// RVA: 0x1CA8D30 Offset: 0x1CA8D30 VA: 0x1CA8D30
	private UIHudCSEquipItemController GetCSAbilityPointRecycleItem(int index) { }

	// RVA: 0x1CA8BD8 Offset: 0x1CA8BD8 VA: 0x1CA8BD8
	private void HideUnusedCSAbilityPointRecycleItems(int startIndex) { }

	// RVA: 0x1CA8528 Offset: 0x1CA8528 VA: 0x1CA8528
	private CSShopItemData GetRealShopItemData(CSShopItemData item, MPKABAPEAHG financialMgr) { }

	// RVA: 0x1CA9284 Offset: 0x1CA9284 VA: 0x1CA9284
	private uint GetRoundShopBuffId(uint itemId) { }

	// RVA: 0x1CA85BC Offset: 0x1CA85BC VA: 0x1CA85BC
	private void SetItemControllerData(UIHudCSEquipItemController itemCtrl, CSShopItemData item, MPKABAPEAHG financialMgr, bool isPurchaseRefresh = false, bool forceInit = false) { }

	// RVA: 0x1CA5D64 Offset: 0x1CA5D64 VA: 0x1CA5D64
	private void ResizeWidget(int activeItemCnt) { }

	// RVA: 0x1CA9604 Offset: 0x1CA9604 VA: 0x1CA9604 Slot: 58
	protected virtual UIHudCSEquipItemController CreateItem(Transform container) { }

	// RVA: 0x1CA96DC Offset: 0x1CA96DC VA: 0x1CA96DC
	public void SetFilterTitle(string itemTitle) { }

	// RVA: 0x1CA53F4 Offset: 0x1CA53F4 VA: 0x1CA53F4
	protected void SetFilterLabel(uint filter) { }

	// RVA: 0x1CA35E4 Offset: 0x1CA35E4 VA: 0x1CA35E4
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x1CA976C Offset: 0x1CA976C VA: 0x1CA976C
	private bool CreateBgSkinObject(ResourceID bgSkinResID) { }

	// RVA: 0x1CA43B8 Offset: 0x1CA43B8 VA: 0x1CA43B8
	private void ClearBgSkinObject() { }

	// RVA: 0x1CA9B48 Offset: 0x1CA9B48 VA: 0x1CA9B48
	public void SetBombUIData(uint filter, List<TDMLikeShopConfigData> dataList) { }

	// RVA: 0x1CA7D74 Offset: 0x1CA7D74 VA: 0x1CA7D74
	private bool SetMysteryBoxUI() { }

	// RVA: 0x1CA9FE0 Offset: 0x1CA9FE0 VA: 0x1CA9FE0
	public bool UpdateMysteryBoxUI() { }

	// RVA: 0x1CAA290 Offset: 0x1CAA290 VA: 0x1CAA290
	public Dictionary<uint, UIHudCSEquipItemController> GetItemCtrlMap() { }

	[IDTag(1)]
	// RVA: 0x1CA6780 Offset: 0x1CA6780 VA: 0x1CA6780
	public void SetRefreshCount() { }

	[IDTag(0)]
	// RVA: 0x1CAA2E8 Offset: 0x1CAA2E8 VA: 0x1CAA2E8
	public void SetRefreshCount(uint count) { }

	// RVA: 0x1CAA3D4 Offset: 0x1CAA3D4 VA: 0x1CAA3D4 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1CAA55C Offset: 0x1CAA55C VA: 0x1CAA55C
	public void SetDragCallback(UIScrollView scrollView) { }

	// RVA: 0x1CA68A8 Offset: 0x1CA68A8 VA: 0x1CA68A8
	private void CheckItemVisibleInScrollView() { }

	// RVA: 0x1CAA698 Offset: 0x1CAA698 VA: 0x1CAA698
	private bool IsItemVisibleInScrollView() { }

	// RVA: 0x1CAA8DC Offset: 0x1CAA8DC VA: 0x1CAA8DC
	public void .ctor() { }

	// RVA: 0x1CAAAD8 Offset: 0x1CAAAD8 VA: 0x1CAAAD8
	public bool <>iFixBaseProxy_IsSuspended() { }

	// RVA: 0x1CAAAE0 Offset: 0x1CAAAE0 VA: 0x1CAAAE0
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x1CAAAE8 Offset: 0x1CAAAE8 VA: 0x1CAAAE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CAAAF0 Offset: 0x1CAAAF0 VA: 0x1CAAAF0
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x1CAAAF8 Offset: 0x1CAAAF8 VA: 0x1CAAAF8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1CAAB00 Offset: 0x1CAAB00 VA: 0x1CAAB00
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16252
{

	// Fields
	public static readonly UIHudCSEquipCategoryController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__65_0; // 0x8

	// Methods

	// RVA: 0x1CAAB08 Offset: 0x1CAAB08 VA: 0x1CAAB08
	private static void .cctor() { }

	// RVA: 0x1CAAB6C Offset: 0x1CAAB6C VA: 0x1CAAB6C
	public void .ctor() { }

	// RVA: 0x1CAAB74 Offset: 0x1CAAB74 VA: 0x1CAAB74
	internal int <SetMysteryBoxUI>b__65_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 16253
{

	// Fields
	public List<uint> qualityList; // 0x10
	public int i; // 0x18
	public Predicate<CSShopItemData> <>9__1; // 0x20

	// Methods

	// RVA: 0x1CA9F78 Offset: 0x1CA9F78 VA: 0x1CA9F78
	public void .ctor() { }

	// RVA: 0x1CAABA4 Offset: 0x1CAABA4 VA: 0x1CAABA4
	internal bool <SetMysteryBoxUI>b__1(CSShopItemData item) { }
}
