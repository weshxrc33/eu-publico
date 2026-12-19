// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditSearchMapController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18859
{

	// Fields
	private UISceneEditSearchMapView m_View; // 0x128
	private UIModelSceneEdit m_ModelSceneEdit; // 0x130
	private UIModelQRCode m_ModelQRCode; // 0x138
	private List<UISceneEditSearchMapSearchHistoryItemController> m_SearchHistoryItemControllers; // 0x140
	private List<UISceneEditSearchMapHotSearchItemController> m_HotSearchItemControllers; // 0x148
	private List<UIUGCUnifiedMapSlot1Controller> m_HotMapItemControllers; // 0x150
	private List<UIUGCUnifiedMapSlot1Controller> m_SearchedItemsItemControllers; // 0x158
	private UISceneEditSearchMapController.EState m_CurState; // 0x160
	private UISceneEditSearchMapController.ESearchMode m_SearchMode; // 0x164
	private string m_SearchContent; // 0x168
	private int m_HotSearchLimit; // 0x170
	private int m_HotMapLimit; // 0x174
	private bool m_InputFocused; // 0x178
	private uint m_HelpDelayCallId; // 0x17C

	// Methods

	// RVA: 0x291CC98 Offset: 0x291CC98 VA: 0x291CC98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x291DE18 Offset: 0x291DE18 VA: 0x291DE18 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x291E3D4 Offset: 0x291E3D4 VA: 0x291E3D4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x291E48C Offset: 0x291E48C VA: 0x291E48C
	public static ResourceID GetResourceID() { }

	// RVA: 0x291E538 Offset: 0x291E538 VA: 0x291E538
	private void OnBtnLeaveClick() { }

	// RVA: 0x291E634 Offset: 0x291E634 VA: 0x291E634
	private void OnBtnSearchClick() { }

	// RVA: 0x291E77C Offset: 0x291E77C VA: 0x291E77C
	private void OnBtnResetSearchHistoryClick() { }

	// RVA: 0x291E7EC Offset: 0x291E7EC VA: 0x291E7EC
	private void OnBtnRefreshHotSearchClick() { }

	// RVA: 0x291E84C Offset: 0x291E84C VA: 0x291E84C
	private void OnBtnHelpClick() { }

	// RVA: 0x291EA78 Offset: 0x291EA78 VA: 0x291EA78
	private void OnBtnClearSearchClick() { }

	// RVA: 0x291EB2C Offset: 0x291EB2C VA: 0x291EB2C
	private void OnBtnQRCodeScanClick() { }

	// RVA: 0x291EC64 Offset: 0x291EC64 VA: 0x291EC64 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x291FB9C Offset: 0x291FB9C VA: 0x291FB9C Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x291DFD0 Offset: 0x291DFD0 VA: 0x291DFD0
	private void TurnToState(UISceneEditSearchMapController.EState state, bool searchFailed = false) { }

	// RVA: 0x291D4B0 Offset: 0x291D4B0 VA: 0x291D4B0
	private void RefreshSearchHistory() { }

	// RVA: 0x291D994 Offset: 0x291D994 VA: 0x291D994
	private void RefreshHotSearch() { }

	// RVA: 0x291F5BC Offset: 0x291F5BC VA: 0x291F5BC
	private void RefreshHotMap() { }

	[IDTag(1)]
	// RVA: 0x291FA74 Offset: 0x291FA74 VA: 0x291FA74
	private string GenerateFromInfo(string searchContent, UISceneEditSearchMapController.ESearchMode searchMode, bool isRecommendation) { }

	[IDTag(0)]
	// RVA: 0x291FC2C Offset: 0x291FC2C VA: 0x291FC2C
	private string GenerateFromInfo(bool isRecommendation) { }

	// RVA: 0x291D3A0 Offset: 0x291D3A0 VA: 0x291D3A0
	private void RefreshClearSearchBtn() { }

	// RVA: 0x291FCFC Offset: 0x291FCFC VA: 0x291FCFC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x291FE8C Offset: 0x291FE8C VA: 0x291FE8C
	private void <OnUIInit>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x291FE98 Offset: 0x291FE98 VA: 0x291FE98
	private void <OnUIInit>b__16_1() { }

	[CompilerGenerated]
	// RVA: 0x291FEA0 Offset: 0x291FEA0 VA: 0x291FEA0
	private void <OnUIOpen>b__17_0() { }

	// RVA: 0x2920178 Offset: 0x2920178 VA: 0x2920178
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2920180 Offset: 0x2920180 VA: 0x2920180
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2920188 Offset: 0x2920188 VA: 0x2920188
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 18855
{

	// Fields
	public int value__; // 0x0
	public const UISceneEditSearchMapController.EState WaitForSearch = 0;
	public const UISceneEditSearchMapController.EState Searching = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESearchMode // TypeDefIndex: 18856
{

	// Fields
	public int value__; // 0x0
	public const UISceneEditSearchMapController.ESearchMode Code = 0;
	public const UISceneEditSearchMapController.ESearchMode Word = 1;
	public const UISceneEditSearchMapController.ESearchMode HotWord = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 18857
{

	// Fields
	public UISceneEditSearchMapSearchHistoryItemController controller; // 0x10
	public UISceneEditSearchMapController <>4__this; // 0x18

	// Methods

	// RVA: 0x2920190 Offset: 0x2920190 VA: 0x2920190
	public void .ctor() { }

	// RVA: 0x2920198 Offset: 0x2920198 VA: 0x2920198
	internal void <RefreshSearchHistory>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 18858
{

	// Fields
	public UISceneEditSearchMapHotSearchItemController controller; // 0x10
	public UISceneEditSearchMapController <>4__this; // 0x18

	// Methods

	// RVA: 0x2920434 Offset: 0x2920434 VA: 0x2920434
	public void .ctor() { }

	// RVA: 0x292043C Offset: 0x292043C VA: 0x292043C
	internal void <RefreshHotSearch>b__0() { }
}
