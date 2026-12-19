// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCRecommendationEditorController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23761
{

	// Fields
	private UIUGCRecommendationEditorView m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private bool m_HasEditorRec; // 0xC0
	private List<WorkshopEditorChoiceDesc> m_SideEditorChoiceDescList; // 0xC8
	private List<WorkshopEditorChoiceDesc> m_MainSideEditorChoiceDescList; // 0xD0
	private WorkshopEditorChoiceDesc m_SideDownChoiceDesc; // 0xD8
	private UIUGCRecommendationEditorController.SideRecItem m_SideDownRecItem; // 0xE0
	private int m_CurSideItemIndex; // 0xE8
	private List<UIUGCRecommendationEditorController.SideRecItem> m_CachedSideRecItemList; // 0xF0
	private List<UIUGCRecommendationEditorController.MainSideRecItem> m_CachedMainSideItemList; // 0xF8
	private int m_CurMainSideItemIndex; // 0x100
	private float m_MainTimeElapsed; // 0x104
	private const string SideEditorChoiceTopLogName = "SideEditorChoiceTop";
	private const string SideEditorChoiceBottomLogName = "SideEditorChoiceBottom";
	private bool m_IsInitialized; // 0x108

	// Methods

	// RVA: 0x40EEDC8 Offset: 0x40EEDC8 VA: 0x40EEDC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x40EEE7C Offset: 0x40EEE7C VA: 0x40EEE7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40EF1AC Offset: 0x40EF1AC VA: 0x40EF1AC
	private void OnCenterChild(GameObject centerGo) { }

	// RVA: 0x40EF528 Offset: 0x40EF528 VA: 0x40EF528
	private void OnMainCenterChild(GameObject centerGo) { }

	// RVA: 0x40EF35C Offset: 0x40EF35C VA: 0x40EF35C
	private void RefreshDot() { }

	// RVA: 0x40EF6D8 Offset: 0x40EF6D8 VA: 0x40EF6D8
	private void RefreshMainDot() { }

	// RVA: 0x40EF924 Offset: 0x40EF924 VA: 0x40EF924
	public void RefreshEditorChoiceInfo() { }

	// RVA: 0x40F0084 Offset: 0x40F0084 VA: 0x40F0084
	private void RefreshMainEditorChoiceInfo() { }

	// RVA: 0x40F07A8 Offset: 0x40F07A8 VA: 0x40F07A8
	private void RefreshSideEditorChoiceInfo() { }

	// RVA: 0x40F1634 Offset: 0x40F1634 VA: 0x40F1634
	private void ProcessSideRecItem(UIUGCRecommendationEditorController.SideRecItem item, WorkshopEditorChoiceDesc data) { }

	// RVA: 0x40F199C Offset: 0x40F199C VA: 0x40F199C
	private string GetSideEditorChoiceFromInfo(UIUGCRecommendationEditorController.SideRecItem item, WorkshopEditorChoiceDesc data) { }

	// RVA: 0x40F1BBC Offset: 0x40F1BBC VA: 0x40F1BBC
	private string GetSideEditorChoiceLogName(WorkshopEditorChoiceDesc data) { }

	// RVA: 0x40F1C90 Offset: 0x40F1C90 VA: 0x40F1C90
	private void ShowSideHot(UIUGCRecommendationEditorController.SideRecItem item, WorkshopBasicInfo res) { }

	// RVA: 0x40F10A4 Offset: 0x40F10A4 VA: 0x40F10A4
	private void RefreshSideDownEditorChoiceInfo() { }

	// RVA: 0x40F1AA4 Offset: 0x40F1AA4 VA: 0x40F1AA4
	private void RefreshSideItemExposureContext(UIUGCRecommendationEditorController.SideRecItem item) { }

	// RVA: 0x40F1E78 Offset: 0x40F1E78 VA: 0x40F1E78
	private void OnGoPosCallback(uint series_id) { }

	// RVA: 0x40F1FC0 Offset: 0x40F1FC0 VA: 0x40F1FC0
	private void Update() { }

	// RVA: 0x40F2020 Offset: 0x40F2020 VA: 0x40F2020
	private void UpdateMainSideItem() { }

	// RVA: 0x40F21F0 Offset: 0x40F21F0 VA: 0x40F21F0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x40F227C Offset: 0x40F227C VA: 0x40F227C Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x40F2314 Offset: 0x40F2314 VA: 0x40F2314 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x40F2384 Offset: 0x40F2384 VA: 0x40F2384
	public void .ctor() { }

	// RVA: 0x40F2508 Offset: 0x40F2508 VA: 0x40F2508
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SideRecItem // TypeDefIndex: 23755
{

	// Fields
	public int Index; // 0x10
	public GameObject CDNGo; // 0x18
	public UINetworkTexture CDN; // 0x20
	public UIButton Button; // 0x28
	public GameObject DotGo; // 0x30
	public UISprite DotSprite; // 0x38
	public GameObject HotGo; // 0x40
	public UIUGCHotIndicatorController hotCtrl; // 0x48
	public UGCPlatformMapsExposure Exposure; // 0x50
	public WorkshopBasicInfo WorkshopInfo; // 0x58
	public string FromInfo; // 0x60

	// Methods

	// RVA: 0x40F162C Offset: 0x40F162C VA: 0x40F162C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MainSideRecItem // TypeDefIndex: 23756
{

	// Fields
	public int Index; // 0x10
	public UIUGCMainSideRecItemController Controller; // 0x18
	public GameObject DotGo; // 0x20
	public UISprite DotSprite; // 0x28

	// Methods

	// RVA: 0x40F1624 Offset: 0x40F1624 VA: 0x40F1624
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23757
{

	// Fields
	public static readonly UIUGCRecommendationEditorController.<>c <>9; // 0x0
	public static Comparison<WorkshopEditorChoiceDesc> <>9__23_0; // 0x8
	public static Comparison<WorkshopEditorChoiceDesc> <>9__23_1; // 0x10

	// Methods

	// RVA: 0x40F2510 Offset: 0x40F2510 VA: 0x40F2510
	private static void .cctor() { }

	// RVA: 0x40F2574 Offset: 0x40F2574 VA: 0x40F2574
	public void .ctor() { }

	// RVA: 0x40F257C Offset: 0x40F257C VA: 0x40F257C
	internal int <RefreshEditorChoiceInfo>b__23_0(WorkshopEditorChoiceDesc a, WorkshopEditorChoiceDesc b) { }

	// RVA: 0x40F25A8 Offset: 0x40F25A8 VA: 0x40F25A8
	internal int <RefreshEditorChoiceInfo>b__23_1(WorkshopEditorChoiceDesc a, WorkshopEditorChoiceDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 23758
{

	// Fields
	public GameObject centerGo; // 0x10

	// Methods

	// RVA: 0x40EF354 Offset: 0x40EF354 VA: 0x40EF354
	public void .ctor() { }

	// RVA: 0x40F25D4 Offset: 0x40F25D4 VA: 0x40F25D4
	internal bool <OnCenterChild>b__0(UIUGCRecommendationEditorController.SideRecItem e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 23759
{

	// Fields
	public GameObject centerGo; // 0x10

	// Methods

	// RVA: 0x40EF6D0 Offset: 0x40EF6D0 VA: 0x40EF6D0
	public void .ctor() { }

	// RVA: 0x40F2650 Offset: 0x40F2650 VA: 0x40F2650
	internal bool <OnMainCenterChild>b__0(UIUGCRecommendationEditorController.MainSideRecItem e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 23760
{

	// Fields
	public UIUGCRecommendationEditorController.SideRecItem item; // 0x10
	public UIUGCRecommendationEditorController <>4__this; // 0x18
	public WorkshopEditorChoiceDesc data; // 0x20
	public string fromInfo; // 0x28
	public Action<SceneEditSlotInfo> <>9__3; // 0x30

	// Methods

	// RVA: 0x40F1994 Offset: 0x40F1994 VA: 0x40F1994
	public void .ctor() { }

	// RVA: 0x40F26F8 Offset: 0x40F26F8 VA: 0x40F26F8
	internal void <ProcessSideRecItem>b__0() { }

	// RVA: 0x40F27DC Offset: 0x40F27DC VA: 0x40F27DC
	internal void <ProcessSideRecItem>b__1(WorkshopBasicInfo res) { }

	// RVA: 0x40F2960 Offset: 0x40F2960 VA: 0x40F2960
	internal void <ProcessSideRecItem>b__2() { }

	// RVA: 0x40F2E7C Offset: 0x40F2E7C VA: 0x40F2E7C
	internal void <ProcessSideRecItem>b__3(SceneEditSlotInfo slotInfo) { }
}
