// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCUserCenterCollectionController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18949
{

	// Fields
	private const string LocKeySortBySubscribeTime = "T_44_HJ_WS_BUTTON_SUBTIME";
	private const string LocKeySortByPlayCount = "T_44_HJ_WS_BUTTON_PLAYED";
	private UIModelSceneEdit m_ModelSceneEdit; // 0xB0
	private UIUGCUserCenterCollectionView m_View; // 0xB8
	private List<UIUGCUnifiedMapSlot1Controller> m_CachedCollectionItemList; // 0xC0
	private List<PopMenuData> m_SortMenuDataList; // 0xC8
	private UIPopMenuSmallControler m_SortPopMenuCtrl; // 0xD0
	private UIUGCUserCenterCollectionController.SortType m_CurrentSortType; // 0xD8
	public Action<string, string> OnSortChange; // 0xE0

	// Methods

	// RVA: 0x296D998 Offset: 0x296D998 VA: 0x296D998
	public UIUGCUserCenterCollectionController.SortType GetCurrentSortType() { }

	// RVA: 0x296D9F8 Offset: 0x296D9F8 VA: 0x296D9F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x296DAAC Offset: 0x296DAAC VA: 0x296DAAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x296E25C Offset: 0x296E25C VA: 0x296E25C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x296E318 Offset: 0x296E318 VA: 0x296E318 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x296E8EC Offset: 0x296E8EC VA: 0x296E8EC
	private void OnCollectionEmptyBtnClick() { }

	// RVA: 0x296E9E8 Offset: 0x296E9E8 VA: 0x296E9E8
	public void GetCollectionCount(ref int curCount, ref int maxCount) { }

	// RVA: 0x296E3C0 Offset: 0x296E3C0 VA: 0x296E3C0
	private void RefreshUIGrid() { }

	// RVA: 0x296ECDC Offset: 0x296ECDC VA: 0x296ECDC
	private void SetMapSlotEventLog() { }

	// RVA: 0x296DE00 Offset: 0x296DE00 VA: 0x296DE00
	private void InitSortPopMenu() { }

	// RVA: 0x296EE84 Offset: 0x296EE84 VA: 0x296EE84
	private PopMenuData CreateSortMenuData(UIUGCUserCenterCollectionController.SortType sortType, string locKey) { }

	// RVA: 0x296F030 Offset: 0x296F030 VA: 0x296F030
	private void GenerateSortMenuData() { }

	// RVA: 0x296F0B4 Offset: 0x296F0B4 VA: 0x296F0B4
	private void OnSortSelected(object value) { }

	// RVA: 0x296EBA0 Offset: 0x296EBA0 VA: 0x296EBA0
	private void SortSubscriptionList(List<UISceneEditTemplateMapInfo> subscriptionList) { }

	// RVA: 0x296F2D0 Offset: 0x296F2D0 VA: 0x296F2D0
	private int OnSortBySubscribedTime(UISceneEditTemplateMapInfo a, UISceneEditTemplateMapInfo b) { }

	// RVA: 0x296F3A0 Offset: 0x296F3A0 VA: 0x296F3A0
	private int OnSortByPlayCount(UISceneEditTemplateMapInfo a, UISceneEditTemplateMapInfo b) { }

	// RVA: 0x296F470 Offset: 0x296F470 VA: 0x296F470 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x296F4FC Offset: 0x296F4FC VA: 0x296F4FC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x296F5F0 Offset: 0x296F5F0 VA: 0x296F5F0
	public void .ctor() { }

	// RVA: 0x296F6FC Offset: 0x296F6FC VA: 0x296F6FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x296F704 Offset: 0x296F704 VA: 0x296F704
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x296F70C Offset: 0x296F70C VA: 0x296F70C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SortType // TypeDefIndex: 18946
{

	// Fields
	public int value__; // 0x0
	public const UIUGCUserCenterCollectionController.SortType SubscriptionTime = 0;
	public const UIUGCUserCenterCollectionController.SortType TimesPlayed = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18947
{

	// Fields
	public static readonly UIUGCUserCenterCollectionController.<>c <>9; // 0x0
	public static Predicate<SceneEditSlotInfo> <>9__16_0; // 0x8
	public static Predicate<SceneEditSlotInfo> <>9__17_0; // 0x10

	// Methods

	// RVA: 0x296F714 Offset: 0x296F714 VA: 0x296F714
	private static void .cctor() { }

	// RVA: 0x296F778 Offset: 0x296F778 VA: 0x296F778
	public void .ctor() { }

	// RVA: 0x296F780 Offset: 0x296F780 VA: 0x296F780
	internal bool <GetCollectionCount>b__16_0(SceneEditSlotInfo e) { }

	// RVA: 0x296F7B0 Offset: 0x296F7B0 VA: 0x296F7B0
	internal bool <RefreshUIGrid>b__17_0(SceneEditSlotInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 18948
{

	// Fields
	public List<WorkshopHistoryInfo> historyInfo; // 0x10

	// Methods

	// RVA: 0x296EB98 Offset: 0x296EB98 VA: 0x296EB98
	public void .ctor() { }

	// RVA: 0x296F7E0 Offset: 0x296F7E0 VA: 0x296F7E0
	internal UISceneEditTemplateMapInfo <RefreshUIGrid>b__1(SceneEditSlotInfo temp) { }
}
