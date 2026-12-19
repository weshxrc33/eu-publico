// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITrainingCenterTuturiolController : UIBaseController // TypeDefIndex: 23626
{

	// Fields
	public const uint RecentUpdatesTabId = 999;
	private UITrainingCenterTuturiolView m_View; // 0xB0
	private UITrainingCenterWikiCategoryTabController m_CategoryTabController; // 0xB8
	private UITrainingCenterWikiTabController m_TutorialItemTabController; // 0xC0
	private UITrainingCenterAdsController m_TutorialMediaController; // 0xC8
	private UIModelUser m_ModelUser; // 0xD0
	private List<UITrainingCenterTuturiolController.TutorialCategoryData> m_CategoryDataList; // 0xD8
	private UITrainingCenterTuturiolController.TutorialCategoryData m_CurrentCategoryData; // 0xE0
	private UITrainingCenterTuturiolController.TutorialItemData m_CurrentItemData; // 0xE8

	// Methods

	// RVA: 0x4060E68 Offset: 0x4060E68 VA: 0x4060E68
	public static ResourceID GetResourceID() { }

	// RVA: 0x4060F1C Offset: 0x4060F1C VA: 0x4060F1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40613B8 Offset: 0x40613B8 VA: 0x40613B8
	public void ShowMockData() { }

	// RVA: 0x405DBDC Offset: 0x405DBDC VA: 0x405DBDC
	public void ShowData(List<NewbieTrainingCenterWikiTabDesc> wikiTabs, List<NewbieTrainingCenterWikiDesc> wikis) { }

	// RVA: 0x4061898 Offset: 0x4061898 VA: 0x4061898
	private void RefreshTutorialData(List<UITrainingCenterTuturiolController.TutorialCategoryData> categoryDataList) { }

	// RVA: 0x4062FA8 Offset: 0x4062FA8 VA: 0x4062FA8
	private void OnCategoryTabSelected(int index) { }

	// RVA: 0x4062BF4 Offset: 0x4062BF4 VA: 0x4062BF4
	private void ShowCategory(int index) { }

	// RVA: 0x4063014 Offset: 0x4063014 VA: 0x4063014
	private void OnTutorialItemTabSelected(int index) { }

	// RVA: 0x40630DC Offset: 0x40630DC VA: 0x40630DC
	private void ShowTutorialItem(int index) { }

	// RVA: 0x40635A0 Offset: 0x40635A0 VA: 0x40635A0
	private void OnTutorialPageSelected(int index) { }

	// RVA: 0x4063708 Offset: 0x4063708 VA: 0x4063708 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x406376C Offset: 0x406376C VA: 0x406376C
	public void .ctor() { }

	// RVA: 0x40637F4 Offset: 0x40637F4 VA: 0x40637F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40637FC Offset: 0x40637FC VA: 0x40637FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class TutorialPageData // TypeDefIndex: 23620
{

	// Fields
	public string TitleLocKey; // 0x10
	public string Description; // 0x18
	public UIModelLobbyAds.AdInfo Media; // 0x20

	// Methods

	// RVA: 0x4063804 Offset: 0x4063804 VA: 0x4063804
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class TutorialItemData // TypeDefIndex: 23621
{

	// Fields
	public string TitleLocKey; // 0x10
	public List<UITrainingCenterTuturiolController.TutorialPageData> PageDataList; // 0x18
	public uint ReadRedPointId; // 0x20

	// Methods

	// RVA: 0x406380C Offset: 0x406380C VA: 0x406380C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class TutorialCategoryData // TypeDefIndex: 23622
{

	// Fields
	public string TitleLocKey; // 0x10
	public List<UITrainingCenterTuturiolController.TutorialItemData> ItemDataList; // 0x18

	// Methods

	// RVA: 0x4063814 Offset: 0x4063814 VA: 0x4063814
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class TutorialDataProcessor // TypeDefIndex: 23625
{

	// Fields
	private const uint MockReadRedPointIdStart = 50000000;
	private const int MockCategoryCount = 4;
	private const int MockItemCount = 12;
	private static readonly string[] MockCdnUrls; // 0x0
	private static readonly string[] MockTitleLocKeys; // 0x8

	// Methods

	// RVA: 0x4061484 Offset: 0x4061484 VA: 0x4061484
	public static List<UITrainingCenterTuturiolController.TutorialCategoryData> BuildMockData() { }

	// RVA: 0x4061D54 Offset: 0x4061D54 VA: 0x4061D54
	public static List<UITrainingCenterTuturiolController.TutorialCategoryData> BuildData(List<NewbieTrainingCenterWikiTabDesc> wikiTabs, List<NewbieTrainingCenterWikiDesc> wikis, bool prioritizeRecentUpdates) { }

	// RVA: 0x406381C Offset: 0x406381C VA: 0x406381C
	private static List<UITrainingCenterTuturiolController.TutorialPageData> BuildMockPages(int categoryIndex, int itemIndex) { }

	// RVA: 0x4063A7C Offset: 0x4063A7C VA: 0x4063A7C
	private static UITrainingCenterTuturiolController.TutorialPageData CreateMockPage(int categoryIndex, int itemIndex, int pageIndex) { }

	// RVA: 0x4063CD0 Offset: 0x4063CD0 VA: 0x4063CD0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23623
{

	// Fields
	public static readonly UITrainingCenterTuturiolController.TutorialDataProcessor.<>c <>9; // 0x0
	public static Predicate<NewbieTrainingCenterWikiTabDesc> <>9__6_0; // 0x8
	public static Comparison<NewbieTrainingCenterWikiDesc> <>9__6_3; // 0x10
	public static Comparison<List<NewbieTrainingCenterWikiDesc>> <>9__6_2; // 0x18

	// Methods

	// RVA: 0x4063EA8 Offset: 0x4063EA8 VA: 0x4063EA8
	private static void .cctor() { }

	// RVA: 0x4063F0C Offset: 0x4063F0C VA: 0x4063F0C
	public void .ctor() { }

	// RVA: 0x4063F14 Offset: 0x4063F14 VA: 0x4063F14
	internal bool <BuildData>b__6_0(NewbieTrainingCenterWikiTabDesc tab) { }

	// RVA: 0x4063F20 Offset: 0x4063F20 VA: 0x4063F20
	internal int <BuildData>b__6_3(NewbieTrainingCenterWikiDesc left, NewbieTrainingCenterWikiDesc right) { }

	// RVA: 0x4063F60 Offset: 0x4063F60 VA: 0x4063F60
	internal int <BuildData>b__6_2(List<NewbieTrainingCenterWikiDesc> left, List<NewbieTrainingCenterWikiDesc> right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 23624
{

	// Fields
	public bool prioritizeRecentUpdates; // 0x10

	// Methods

	// RVA: 0x4064078 Offset: 0x4064078 VA: 0x4064078
	public void .ctor() { }

	// RVA: 0x4064080 Offset: 0x4064080 VA: 0x4064080
	internal int <BuildData>b__1(NewbieTrainingCenterWikiTabDesc left, NewbieTrainingCenterWikiTabDesc right) { }
}
