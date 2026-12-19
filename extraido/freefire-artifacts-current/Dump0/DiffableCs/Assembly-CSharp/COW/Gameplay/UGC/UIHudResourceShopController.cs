// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[AddComponentMenu("")]
public class UIHudResourceShopController : UIPopupWindowController, IEasyList // TypeDefIndex: 33512
{

	// Fields
	private UIHudResourceShopView m_View; // 0xF0
	private BNOIPMIBMLF m_Game; // 0xF8
	private SceneEditResourceShopManager m_Manager; // 0x100
	private UIModelSceneEdit m_Model; // 0x108
	public EUGCResourceShopTab MainTab; // 0x110
	public int MainCategory; // 0x114
	public int SubCategory; // 0x118
	public int SortId; // 0x11C
	public string SearchValue; // 0x120
	private List<UGCResourceShopItem> m_DataList; // 0x128
	private UIHudResourceShopSubCategoryController m_SubCategoryController; // 0x130
	private UIStandardDrawerTabRemakeController m_TabCtrl; // 0x138
	private Dictionary<int, List<ResourceShopSubCategoryItem>> CategoryDictionary; // 0x140
	private List<string> m_TipsData; // 0x148
	private float m_ScrollViewOriginalY; // 0x150
	private List<PopMenuData> m_SortPopMenuList; // 0x158
	private UIPopMenuSmallControler m_SortPopMenu; // 0x160
	private Dictionary<int, ResourceShopSort> m_ShopSortConfig; // 0x168
	private Dictionary<int, ResourceShopTypeItem> m_ShopTabConfig; // 0x170
	private static readonly Vector2 RecommendBannerSize; // 0x0
	private static readonly Vector2 RecommendItemSize; // 0x8
	private static readonly string BGURL; // 0x10
	private bool m_IsExcessBounds; // 0x178

	// Methods

	// RVA: 0x59A0328 Offset: 0x59A0328 VA: 0x59A0328
	private int GetSortTypeByValue(string value) { }

	// RVA: 0x59A0540 Offset: 0x59A0540 VA: 0x59A0540
	public static ResourceID GetResourceID() { }

	// RVA: 0x59A05EC Offset: 0x59A05EC VA: 0x59A05EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x59A2EE8 Offset: 0x59A2EE8 VA: 0x59A2EE8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x59A1E1C Offset: 0x59A1E1C VA: 0x59A1E1C
	private void LoadResourceShopConfig() { }

	// RVA: 0x59A2564 Offset: 0x59A2564 VA: 0x59A2564
	private void CreateTabCtrl() { }

	// RVA: 0x59A3200 Offset: 0x59A3200 VA: 0x59A3200
	public void GotoStore(int tab, int mainCategory) { }

	// RVA: 0x59A3348 Offset: 0x59A3348 VA: 0x59A3348
	private void OnMainTabSelected(EUGCResourceShopTab mainTab) { }

	// RVA: 0x59A3744 Offset: 0x59A3744 VA: 0x59A3744
	private void OnMainCategorySelected(int mainCategory) { }

	// RVA: 0x59A39B8 Offset: 0x59A39B8 VA: 0x59A39B8
	private void OnSubCategorySelected(int subCategory) { }

	// RVA: 0x59A3C8C Offset: 0x59A3C8C VA: 0x59A3C8C
	public void RefreshShopItemView(bool resetScroll = true) { }

	// RVA: 0x59A405C Offset: 0x59A405C VA: 0x59A405C
	private void OnUploadBtnClicked() { }

	// RVA: 0x59A40FC Offset: 0x59A40FC VA: 0x59A40FC
	private void OnCloseBtnClicked() { }

	// RVA: 0x59A41CC Offset: 0x59A41CC VA: 0x59A41CC
	private void OnTips() { }

	// RVA: 0x59A42F8 Offset: 0x59A42F8 VA: 0x59A42F8
	private void OnBtnStore() { }

	// RVA: 0x59A33D8 Offset: 0x59A33D8 VA: 0x59A33D8
	private void ResetState() { }

	// RVA: 0x59A35B8 Offset: 0x59A35B8 VA: 0x59A35B8
	private void UpdateLibrary() { }

	// RVA: 0x59A47F8 Offset: 0x59A47F8 VA: 0x59A47F8
	private void UpdateLabelNum() { }

	// RVA: 0x59A4BC4 Offset: 0x59A4BC4 VA: 0x59A4BC4
	private void UpdateUpload() { }

	// RVA: 0x59A4C44 Offset: 0x59A4C44 VA: 0x59A4C44
	private void UpdateOwned() { }

	// RVA: 0x59A3AA0 Offset: 0x59A3AA0 VA: 0x59A3AA0
	private void UpdateShopItemData() { }

	// RVA: 0x59A2430 Offset: 0x59A2430 VA: 0x59A2430
	private void InitRecommendTable2Templates() { }

	// RVA: 0x59A438C Offset: 0x59A438C VA: 0x59A438C
	private void RefreshRecommendTable2Data(bool resetScroll = false) { }

	// RVA: 0x59A5764 Offset: 0x59A5764 VA: 0x59A5764
	private void OnRecommendationDataChanged(UiHudSceneeditStoreRecommendationRefreshContext ctx) { }

	// RVA: 0x59A4E80 Offset: 0x59A4E80 VA: 0x59A4E80
	public void GetUploadItems(int mainCategory, int subCategory, ref List<UGCResourceShopItem> dataList) { }

	// RVA: 0x59A519C Offset: 0x59A519C VA: 0x59A519C
	public void GetOwnedItems(int mainCategory, int subCategory, ref List<UGCResourceShopItem> dataList) { }

	// RVA: 0x59A5804 Offset: 0x59A5804 VA: 0x59A5804 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x59A58E4 Offset: 0x59A58E4 VA: 0x59A58E4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x59A5954 Offset: 0x59A5954 VA: 0x59A5954
	private void OnStoppedMoving() { }

	// RVA: 0x59A5558 Offset: 0x59A5558 VA: 0x59A5558
	private void CheckRecommendationExposure() { }

	// RVA: 0x59A5B20 Offset: 0x59A5B20 VA: 0x59A5B20
	private void OnDragExcessBounds() { }

	// RVA: 0x59A4CC4 Offset: 0x59A4CC4 VA: 0x59A4CC4
	private UGCResourceShopDisplayData GetDisplayData(string searchValue, int mainCategory, int subCategory, int sortId) { }

	// RVA: 0x59A5DB8 Offset: 0x59A5DB8 VA: 0x59A5DB8
	private void OnPageDataRequested(UiHudSceneeditStoreListContext ctx) { }

	// RVA: 0x59A617C Offset: 0x59A617C VA: 0x59A617C
	private void ClearSearch() { }

	// RVA: 0x59A63D8 Offset: 0x59A63D8 VA: 0x59A63D8
	private void OnSearchClear() { }

	// RVA: 0x59A6438 Offset: 0x59A6438 VA: 0x59A6438
	private void OnSearchSubmit() { }

	// RVA: 0x59A6754 Offset: 0x59A6754 VA: 0x59A6754
	private void GenerateSortPopList() { }

	// RVA: 0x59A6B40 Offset: 0x59A6B40 VA: 0x59A6B40
	private void OnSortSelected(object data) { }

	// RVA: 0x59A4B2C Offset: 0x59A4B2C VA: 0x59A4B2C
	private void SetSearchRelevantActive(bool isShow) { }

	// RVA: 0x59A6C70 Offset: 0x59A6C70 VA: 0x59A6C70
	public void .ctor() { }

	// RVA: 0x59A6D84 Offset: 0x59A6D84 VA: 0x59A6D84
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x59A6E14 Offset: 0x59A6E14 VA: 0x59A6E14
	private UITable2.IUITable2Item <InitRecommendTable2Templates>b__44_0() { }

	[CompilerGenerated]
	// RVA: 0x59A6EC8 Offset: 0x59A6EC8 VA: 0x59A6EC8
	private UITable2.IUITable2Item <InitRecommendTable2Templates>b__44_1() { }

	// RVA: 0x59A6F7C Offset: 0x59A6F7C VA: 0x59A6F7C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x59A6F84 Offset: 0x59A6F84 VA: 0x59A6F84
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum RecommendTemplateType // TypeDefIndex: 33509
{

	// Fields
	public int value__; // 0x0
	public const UIHudResourceShopController.RecommendTemplateType Banner = 0;
	public const UIHudResourceShopController.RecommendTemplateType Item = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 33510
{

	// Fields
	public EUGCResourceShopTab mainTab; // 0x10
	public UIHudResourceShopController <>4__this; // 0x18

	// Methods

	// RVA: 0x59A31F0 Offset: 0x59A31F0 VA: 0x59A31F0
	public void .ctor() { }

	// RVA: 0x59A6F8C Offset: 0x59A6F8C VA: 0x59A6F8C
	internal void <CreateTabCtrl>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_1 // TypeDefIndex: 33511
{

	// Fields
	public int mainCategory; // 0x10
	public UIHudResourceShopController.<>c__DisplayClass28_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x59A31F8 Offset: 0x59A31F8 VA: 0x59A31F8
	public void .ctor() { }

	// RVA: 0x59A7020 Offset: 0x59A7020 VA: 0x59A7020
	internal void <CreateTabCtrl>b__1() { }
}
