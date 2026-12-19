// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISceneEditSubscriptionV2Controller : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18871
{

	// Fields
	private UISceneEditSubscriptionV2View m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	private List<UISceneEditSubscriptionV2ItemController> m_CachedSubscriptionList; // 0x100
	private string m_Code; // 0x108
	private Action m_OnCloseCB; // 0x110
	private EUGCScene m_Source; // 0x118
	private int m_IsDescendOrder; // 0x11C
	private UISceneEditSubscriptionV2Controller.SortFilterType m_SortFilterType; // 0x120
	private uint m_SelectedSlotID; // 0x124

	// Methods

	// RVA: 0x2926A28 Offset: 0x2926A28 VA: 0x2926A28
	public static ResourceID GetResourceID() { }

	// RVA: 0x2926AD4 Offset: 0x2926AD4 VA: 0x2926AD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2926FB8 Offset: 0x2926FB8 VA: 0x2926FB8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x292711C Offset: 0x292711C VA: 0x292711C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x292727C Offset: 0x292727C VA: 0x292727C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2927314 Offset: 0x2927314 VA: 0x2927314
	public void SetCode(string code, EUGCScene source, Action onCloseCB) { }

	// RVA: 0x292704C Offset: 0x292704C VA: 0x292704C
	private void SetOverWirteState(bool state) { }

	// RVA: 0x29273B4 Offset: 0x29273B4 VA: 0x29273B4
	private void OnSortTypeFilterBtnClick(UIToggleButton selectButton) { }

	// RVA: 0x2927C44 Offset: 0x2927C44 VA: 0x2927C44
	private void OnSortDireFilterBtnClick() { }

	// RVA: 0x2927D00 Offset: 0x2927D00 VA: 0x2927D00
	private void OnItemSelected(UiHudSceneeditSlotitemSelectedContext data) { }

	// RVA: 0x2927DF8 Offset: 0x2927DF8 VA: 0x2927DF8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2927E84 Offset: 0x2927E84 VA: 0x2927E84 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2927F50 Offset: 0x2927F50 VA: 0x2927F50
	private uint GetRecentlyPlayTimes(List<WorkshopHistoryInfo> historyInfo, UISceneEditSubscriptionV2Item itemInfo) { }

	// RVA: 0x292750C Offset: 0x292750C VA: 0x292750C
	private void RefreshUI() { }

	// RVA: 0x2928538 Offset: 0x2928538 VA: 0x2928538
	private void OnOverwriteBtnClick() { }

	// RVA: 0x29287B4 Offset: 0x29287B4 VA: 0x29287B4
	private void OnSelectedClick() { }

	// RVA: 0x2928930 Offset: 0x2928930 VA: 0x2928930
	private void OnCannelClick() { }

	// RVA: 0x2928994 Offset: 0x2928994 VA: 0x2928994
	private int OnSortByNumberOfPlays(UISceneEditSubscriptionV2Item a, UISceneEditSubscriptionV2Item b) { }

	// RVA: 0x2928A8C Offset: 0x2928A8C VA: 0x2928A8C
	private int OnSortBySubscribeTime(UISceneEditSubscriptionV2Item a, UISceneEditSubscriptionV2Item b) { }

	// RVA: 0x2928B84 Offset: 0x2928B84 VA: 0x2928B84
	private int OnSortByUpdateTime(UISceneEditSubscriptionV2Item a, UISceneEditSubscriptionV2Item b) { }

	// RVA: 0x2928C7C Offset: 0x2928C7C VA: 0x2928C7C
	public string GetTimeAgo(ulong timestamp, ulong currentTime) { }

	// RVA: 0x292936C Offset: 0x292936C VA: 0x292936C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2929400 Offset: 0x2929400 VA: 0x2929400
	private UISceneEditSubscriptionV2Item <RefreshUI>b__23_0(SceneEditSlotInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x292955C Offset: 0x292955C VA: 0x292955C
	private bool <OnSelectedClick>b__25_0(SceneEditSlotInfo temp) { }

	// RVA: 0x2929580 Offset: 0x2929580 VA: 0x2929580
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2929588 Offset: 0x2929588 VA: 0x2929588
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2929590 Offset: 0x2929590 VA: 0x2929590
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2929598 Offset: 0x2929598 VA: 0x2929598
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SortFilterType // TypeDefIndex: 18868
{

	// Fields
	public int value__; // 0x0
	public const UISceneEditSubscriptionV2Controller.SortFilterType NumberOfPlays = 0;
	public const UISceneEditSubscriptionV2Controller.SortFilterType SubscribeTime = 1;
	public const UISceneEditSubscriptionV2Controller.SortFilterType UpdateTime = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18869
{

	// Fields
	public static readonly UISceneEditSubscriptionV2Controller.<>c <>9; // 0x0
	public static Converter<SceneEditSlotInfo, UISceneEditSubscriptionV2Item> <>9__23_1; // 0x8

	// Methods

	// RVA: 0x29295A0 Offset: 0x29295A0 VA: 0x29295A0
	private static void .cctor() { }

	// RVA: 0x2929604 Offset: 0x2929604 VA: 0x2929604
	public void .ctor() { }

	// RVA: 0x292960C Offset: 0x292960C VA: 0x292960C
	internal UISceneEditSubscriptionV2Item <RefreshUI>b__23_1(SceneEditSlotInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 18870
{

	// Fields
	public List<WorkshopHistoryInfo> historyInfo; // 0x10
	public UISceneEditSubscriptionV2Controller <>4__this; // 0x18

	// Methods

	// RVA: 0x2928098 Offset: 0x2928098 VA: 0x2928098
	public void .ctor() { }

	// RVA: 0x2929774 Offset: 0x2929774 VA: 0x2929774
	internal UISceneEditSubscriptionV2Item <RefreshUI>b__2(SceneEditSlotInfo temp) { }
}
