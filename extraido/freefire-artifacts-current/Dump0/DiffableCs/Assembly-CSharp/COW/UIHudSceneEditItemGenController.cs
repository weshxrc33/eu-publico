// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditItemGenController : UIBaseController // TypeDefIndex: 18736
{

	// Fields
	private UIHudSceneEditItemGenView m_View; // 0xB0
	private BNOIPMIBMLF m_Game; // 0xB8
	private SceneEditResourceShopManager m_Manager; // 0xC0
	private UIModelSceneEdit m_ModelSceneEdit; // 0xC8
	private UIHudSceneEditItemGenController.EState m_State; // 0xD0
	private string m_SearchContent; // 0xD8
	private const int InputLimit = 30;
	private const int GuessLimit = 6;
	private const int GuessLimitAtHistory = 2;
	private const int TotalRequestSize = 30;
	private const int PageSize = 6;
	private const string OnSearchResultEmptyKey = "T_50_SD_ITEMCREATE_ERROR_NIL";
	private const string OnSearchResultWebErrorKey = "T_50_SD_ITEMCREATE_ERROR_NETWORK";
	private string m_SearchFailureKey; // 0xE0
	private int m_CurrentPage; // 0xE8
	private int m_SelectedIndex; // 0xEC
	private List<ulong> m_ResultResourceIDList; // 0xF0
	private Dictionary<ulong, IGADFDKGMEI> m_TemplateDataDictionary; // 0xF8
	private List<UIHudSceneEditItemGenTagController> m_SearchGuessItemControllers; // 0x100
	private List<UIHudSceneEditItemGenTagController> m_SearchHistoryItemControllers; // 0x108
	private List<UIHudSceneEditItemGenResultController> m_SearchResultItemControllers; // 0x110
	private SceneEditAgent m_Agent; // 0x118

	// Properties
	private int TotalPage { get; }
	public SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x28B4B98 Offset: 0x28B4B98 VA: 0x28B4B98
	private int get_TotalPage() { }

	// RVA: 0x28B4C3C Offset: 0x28B4C3C VA: 0x28B4C3C
	public SceneEditAgent get_Agent() { }

	// RVA: 0x28B4D4C Offset: 0x28B4D4C VA: 0x28B4D4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28B5CE0 Offset: 0x28B5CE0 VA: 0x28B5CE0 Slot: 39
	public override void Show() { }

	// RVA: 0x28B5D94 Offset: 0x28B5D94 VA: 0x28B5D94 Slot: 40
	public override void Hide() { }

	// RVA: 0x28B5E64 Offset: 0x28B5E64 VA: 0x28B5E64 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x28B5EC8 Offset: 0x28B5EC8 VA: 0x28B5EC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x28B5F7C Offset: 0x28B5F7C VA: 0x28B5F7C
	private void OnSearchHelpBtnClicked() { }

	// RVA: 0x28B61BC Offset: 0x28B61BC VA: 0x28B61BC
	private void OnResHelpBtnClicked() { }

	// RVA: 0x28B63FC Offset: 0x28B63FC VA: 0x28B63FC
	private void OnSearchBtnClicked() { }

	// RVA: 0x28B6AE8 Offset: 0x28B6AE8 VA: 0x28B6AE8
	private void OnRefreshBtnClicked() { }

	// RVA: 0x28B7030 Offset: 0x28B7030 VA: 0x28B7030
	private void OnDelBtnClicked() { }

	// RVA: 0x28B70A8 Offset: 0x28B70A8 VA: 0x28B70A8
	private void OnSearchInputChanged() { }

	// RVA: 0x28B72A0 Offset: 0x28B72A0 VA: 0x28B72A0
	private void OnBackBtnClicked() { }

	// RVA: 0x28B7304 Offset: 0x28B7304 VA: 0x28B7304
	private void OnCloseBtnClicked() { }

	// RVA: 0x28B7384 Offset: 0x28B7384 VA: 0x28B7384
	private void OnPreviousBtnClicked() { }

	// RVA: 0x28B7998 Offset: 0x28B7998 VA: 0x28B7998
	private void OnNextBtnClicked() { }

	// RVA: 0x28B7C54 Offset: 0x28B7C54 VA: 0x28B7C54
	private void OnClickToHide(List<GameObject> hits) { }

	// RVA: 0x28B57EC Offset: 0x28B57EC VA: 0x28B57EC
	private void SetViewState(UIHudSceneEditItemGenController.EState state) { }

	// RVA: 0x28B6B48 Offset: 0x28B6B48 VA: 0x28B6B48
	private void RefreshSearchGuess() { }

	// RVA: 0x28B65F8 Offset: 0x28B65F8 VA: 0x28B65F8
	private void RefreshSearchHistory() { }

	// RVA: 0x28B7EAC Offset: 0x28B7EAC VA: 0x28B7EAC
	private void RefreshFailedReasonLabel() { }

	// RVA: 0x28B7534 Offset: 0x28B7534 VA: 0x28B7534
	private void RequestDownloadResource(Action onAllComplete) { }

	// RVA: 0x28B80E4 Offset: 0x28B80E4 VA: 0x28B80E4
	private void RefreshSearchResult(int selectedIndex = -1) { }

	// RVA: 0x28B8B80 Offset: 0x28B8B80 VA: 0x28B8B80
	private void RefreshSearchResultUI(List<ulong> currentPageResultResourceIdList) { }

	// RVA: 0x28B91C4 Offset: 0x28B91C4 VA: 0x28B91C4
	private void OnCancelPutDownObj() { }

	// RVA: 0x28B8204 Offset: 0x28B8204 VA: 0x28B8204
	private void RefreshPageLabel() { }

	// RVA: 0x28B8374 Offset: 0x28B8374 VA: 0x28B8374
	private void RefreshPreviousBtn() { }

	// RVA: 0x28B8538 Offset: 0x28B8538 VA: 0x28B8538
	private void RefreshNextBtn() { }

	// RVA: 0x28B6A70 Offset: 0x28B6A70 VA: 0x28B6A70
	private void ResetToFirstPage() { }

	// RVA: 0x28B56E8 Offset: 0x28B56E8 VA: 0x28B56E8
	private void RefreshCountLabel() { }

	// RVA: 0x28B7190 Offset: 0x28B7190 VA: 0x28B7190
	private void RefreshSearchBtn() { }

	// RVA: 0x28B8794 Offset: 0x28B8794 VA: 0x28B8794
	private void RefreshDragPrompt() { }

	// RVA: 0x28B9228 Offset: 0x28B9228 VA: 0x28B9228
	private void OnPageDataRequested(UiHudSceneeditSearch3dContext data) { }

	// RVA: 0x28B9818 Offset: 0x28B9818 VA: 0x28B9818
	private void OnPageRequestSuccess() { }

	// RVA: 0x28B975C Offset: 0x28B975C VA: 0x28B975C
	private void OnPageRequestFail(string failureKey) { }

	// RVA: 0x28B7F9C Offset: 0x28B7F9C VA: 0x28B7F9C
	private void ShowTutorial() { }

	// RVA: 0x28B98E0 Offset: 0x28B98E0 VA: 0x28B98E0
	private void ShowTutorialDragOut() { }

	// RVA: 0x28B99CC Offset: 0x28B99CC VA: 0x28B99CC
	private void ShowTutorialDragObj() { }

	// RVA: 0x28B9B98 Offset: 0x28B9B98 VA: 0x28B9B98
	private void OnTutorialAutoStop(uint guideType) { }

	// RVA: 0x28B8A30 Offset: 0x28B8A30 VA: 0x28B8A30
	private List<ulong> GetSearch3DResourceIDByPage(List<ulong> searchList, int page, int size) { }

	// RVA: 0x28B9C2C Offset: 0x28B9C2C VA: 0x28B9C2C
	private void OnAddTemplate(UiHudSceneeditAddtemplateContext ctx) { }

	[IDTag(0)]
	// RVA: 0x28B9E50 Offset: 0x28B9E50 VA: 0x28B9E50
	private void OnOtherPanelShow(bool showToggle) { }

	[IDTag(1)]
	// RVA: 0x28B9F00 Offset: 0x28B9F00 VA: 0x28B9F00
	private void OnOtherPanelShow() { }

	// RVA: 0x28B9FA0 Offset: 0x28B9FA0 VA: 0x28B9FA0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28BA180 Offset: 0x28BA180 VA: 0x28BA180
	private void <OnPreviousBtnClicked>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x28BA188 Offset: 0x28BA188 VA: 0x28BA188
	private void <OnNextBtnClicked>b__41_0() { }

	[CompilerGenerated]
	// RVA: 0x28BA190 Offset: 0x28BA190 VA: 0x28BA190
	private void <OnPageRequestSuccess>b__59_0() { }

	[CompilerGenerated]
	// RVA: 0x28BA198 Offset: 0x28BA198 VA: 0x28BA198
	private void <ShowTutorialDragObj>b__63_0() { }

	// RVA: 0x28BA238 Offset: 0x28BA238 VA: 0x28BA238
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28BA240 Offset: 0x28BA240 VA: 0x28BA240
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x28BA248 Offset: 0x28BA248 VA: 0x28BA248
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x28BA250 Offset: 0x28BA250 VA: 0x28BA250
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 18731
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditItemGenController.EState WaitForSearch = 0;
	public const UIHudSceneEditItemGenController.EState SearchingFirstTime = 1;
	public const UIHudSceneEditItemGenController.EState SearchingSwitchPages = 2;
	public const UIHudSceneEditItemGenController.EState SearchFailed = 3;
	public const UIHudSceneEditItemGenController.EState Result = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 18732
{

	// Fields
	public UIHudSceneEditItemGenTagController controller; // 0x10
	public UIHudSceneEditItemGenController <>4__this; // 0x18

	// Methods

	// RVA: 0x28B88C4 Offset: 0x28B88C4 VA: 0x28B88C4
	public void .ctor() { }

	// RVA: 0x28BA258 Offset: 0x28BA258 VA: 0x28BA258
	internal void <RefreshSearchGuess>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 18733
{

	// Fields
	public UIHudSceneEditItemGenTagController controller; // 0x10
	public UIHudSceneEditItemGenController <>4__this; // 0x18

	// Methods

	// RVA: 0x28B8A20 Offset: 0x28B8A20 VA: 0x28B8A20
	public void .ctor() { }

	// RVA: 0x28BA3AC Offset: 0x28BA3AC VA: 0x28BA3AC
	internal void <RefreshSearchHistory>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 18734
{

	// Fields
	public int completed; // 0x10
	public int total; // 0x14
	public Action onAllComplete; // 0x18
	public UIHudSceneEditItemGenController <>4__this; // 0x20
	public Action checkAllDone; // 0x28
	public Action <>9__2; // 0x30

	// Methods

	// RVA: 0x28B8A28 Offset: 0x28B8A28 VA: 0x28B8A28
	public void .ctor() { }

	// RVA: 0x28BA46C Offset: 0x28BA46C VA: 0x28BA46C
	internal void <RequestDownloadResource>b__0() { }

	// RVA: 0x28BA49C Offset: 0x28BA49C VA: 0x28BA49C
	internal void <RequestDownloadResource>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_1 // TypeDefIndex: 18735
{

	// Fields
	public UGCResourceShopMetaData metaData; // 0x10
	public UIHudSceneEditItemGenController.<>c__DisplayClass47_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x28B8B78 Offset: 0x28B8B78 VA: 0x28B8B78
	public void .ctor() { }

	// RVA: 0x28BA558 Offset: 0x28BA558 VA: 0x28BA558
	internal void <RequestDownloadResource>b__1() { }
}
