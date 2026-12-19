// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCUserCenterFollowController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 18957
{

	// Fields
	private const string LocKeySortByUpdateTime = "T_43_SJ_WS_SORT_BY_UPDATE";
	private const string LocKeySortByPlayCount = "T_44_HJ_WS_BUTTON_PLAYED";
	private const string LocKeyNoMap = "T_54_SQF_WS_NO_MAP";
	private const string LocKeyHomepageNotPublic = "T_54_SQF_WS_HOMEPAGE_NOT_PUBLIC";
	private UIModelSceneEdit m_ModelSceneEdit; // 0xB0
	private UIModelCraftlandProfile m_ModelCraftlandProfile; // 0xB8
	private UIUGCUserCenterFollowView m_View; // 0xC0
	private int m_followAuthorListSelectedIndex; // 0xC8
	private UIPopMenuSmallControler m_SortPopMenuCtrl; // 0xD0
	private List<PopMenuData> m_SortMenuDataList; // 0xD8
	private UIUGCUserCenterFollowController.SortType m_CurrentSortType; // 0xE0
	public Action<string, string> OnSortChange; // 0xE8
	private List<UIUGCProfileCraftlandMapController> m_CachedMapSlotItemList; // 0xF0

	// Methods

	// RVA: 0x29712BC Offset: 0x29712BC VA: 0x29712BC
	public UIUGCUserCenterFollowController.SortType GetCurrentSortType() { }

	// RVA: 0x2973270 Offset: 0x2973270 VA: 0x2973270
	public static ResourceID GetResourceID() { }

	// RVA: 0x2973324 Offset: 0x2973324 VA: 0x2973324 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2973D9C Offset: 0x2973D9C VA: 0x2973D9C
	private void OnEmptyLableBtnClick() { }

	// RVA: 0x2973E98 Offset: 0x2973E98 VA: 0x2973E98 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2973F48 Offset: 0x2973F48 VA: 0x2973F48 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x29740EC Offset: 0x29740EC VA: 0x29740EC Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2971EB0 Offset: 0x2971EB0 VA: 0x2971EB0
	public void GetFollowCount(ref int curCount, ref int maxCount) { }

	// RVA: 0x297415C Offset: 0x297415C VA: 0x297415C
	private void RefreshFollowAuthorList() { }

	// RVA: 0x29747A0 Offset: 0x29747A0 VA: 0x29747A0
	private int CompareFollowAuthor(UIUGCUserCenterFollowAuthorItemData a, UIUGCUserCenterFollowAuthorItemData b) { }

	// RVA: 0x2974918 Offset: 0x2974918 VA: 0x2974918
	private void RefreshFollowAuthorListBy(ulong account_id) { }

	// RVA: 0x2974B08 Offset: 0x2974B08 VA: 0x2974B08
	private void OnClickFollowAuthorSettingBtn(UIButton setBtn) { }

	// RVA: 0x2974E78 Offset: 0x2974E78 VA: 0x2974E78
	private void OnClickOperateCancelFollowBtn() { }

	// RVA: 0x2974FB8 Offset: 0x2974FB8 VA: 0x2974FB8
	private void OnClickPinFollowBtnBtn() { }

	// RVA: 0x29750DC Offset: 0x29750DC VA: 0x29750DC
	private void OnClickCancelOperationBtn() { }

	// RVA: 0x2973CFC Offset: 0x2973CFC VA: 0x2973CFC
	private void RefreshOperateBtnPanel(bool isShow) { }

	// RVA: 0x2975140 Offset: 0x2975140 VA: 0x2975140
	private void RefreshOperateBtnLabel() { }

	// RVA: 0x2974B80 Offset: 0x2974B80 VA: 0x2974B80
	private void UpdateOperateBtnPanelPos(UIButton setBtn) { }

	// RVA: 0x29753BC Offset: 0x29753BC VA: 0x29753BC
	private void OnFollowAuthorItemSelected(int dataIndex) { }

	// RVA: 0x297551C Offset: 0x297551C VA: 0x297551C
	private void RefreshUIGrid(WorkshopAuthorInfo authorInfo) { }

	// RVA: 0x2975D24 Offset: 0x2975D24 VA: 0x2975D24
	private void SetMapSlotEventLog() { }

	// RVA: 0x29738A0 Offset: 0x29738A0 VA: 0x29738A0
	private void InitSortPopMenu() { }

	// RVA: 0x2975EB4 Offset: 0x2975EB4 VA: 0x2975EB4
	private PopMenuData CreateSortMenuData(UIUGCUserCenterFollowController.SortType sortType, string locKey) { }

	// RVA: 0x2976060 Offset: 0x2976060 VA: 0x2976060
	private void GenerateSortMenuData() { }

	// RVA: 0x29760E4 Offset: 0x29760E4 VA: 0x29760E4
	private void OnSortSelected(object value) { }

	// RVA: 0x2975A34 Offset: 0x2975A34 VA: 0x2975A34
	private List<UISceneEditRecommendationItemInfo> BuildSortedMapList(WorkshopAuthorInfo authorInfo, List<string> pinnedMaps) { }

	// RVA: 0x297630C Offset: 0x297630C VA: 0x297630C
	private int CompareMapByUpdateTime(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b, List<string> pinnedMaps) { }

	// RVA: 0x2976618 Offset: 0x2976618 VA: 0x2976618
	private int CompareMapByPlayCount(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b, List<string> pinnedMaps) { }

	// RVA: 0x2976484 Offset: 0x2976484 VA: 0x2976484
	private int CompareMapByPinOrder(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b, List<string> pinnedMaps) { }

	// RVA: 0x2976790 Offset: 0x2976790 VA: 0x2976790 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x297684C Offset: 0x297684C VA: 0x297684C Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2976B04 Offset: 0x2976B04 VA: 0x2976B04
	public void .ctor() { }

	// RVA: 0x2976C18 Offset: 0x2976C18 VA: 0x2976C18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2976C20 Offset: 0x2976C20 VA: 0x2976C20
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SortType // TypeDefIndex: 18955
{

	// Fields
	public int value__; // 0x0
	public const UIUGCUserCenterFollowController.SortType UpdateTime = 0;
	public const UIUGCUserCenterFollowController.SortType TimesPlayed = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 18956
{

	// Fields
	public UIUGCUserCenterFollowController <>4__this; // 0x10
	public List<string> pinnedMaps; // 0x18

	// Methods

	// RVA: 0x2976304 Offset: 0x2976304 VA: 0x2976304
	public void .ctor() { }

	// RVA: 0x2976C28 Offset: 0x2976C28 VA: 0x2976C28
	internal int <BuildSortedMapList>b__0(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b) { }

	// RVA: 0x2976C48 Offset: 0x2976C48 VA: 0x2976C48
	internal int <BuildSortedMapList>b__1(UISceneEditRecommendationItemInfo a, UISceneEditRecommendationItemInfo b) { }
}
