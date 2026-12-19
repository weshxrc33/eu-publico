// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WebTutorialDataManager : SingletonModule<WebTutorialDataManager> // TypeDefIndex: 27513
{

	// Fields
	private Dictionary<int, List<WebTutorialData>> m_webTutorialDataDic; // 0x18
	private bool m_CreditWebSwitchLoaded; // 0x20
	private bool m_CreditWebSwitch; // 0x21
	private string m_RegionName; // 0x28

	// Properties
	public bool CreditWebSwitch { get; }

	// Methods

	// RVA: 0x4E378C8 Offset: 0x4E378C8 VA: 0x4E378C8
	public bool get_CreditWebSwitch() { }

	// RVA: 0x4E37C08 Offset: 0x4E37C08 VA: 0x4E37C08 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E37CCC Offset: 0x4E37CCC VA: 0x4E37CCC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E37D94 Offset: 0x4E37D94 VA: 0x4E37D94
	public void LoadData() { }

	// RVA: 0x4E38334 Offset: 0x4E38334 VA: 0x4E38334
	public void OnRegionChangeRefreshTutorialData() { }

	// RVA: 0x4E3848C Offset: 0x4E3848C VA: 0x4E3848C Slot: 11
	protected override void OnReloadMemory() { }

	// RVA: 0x4E38520 Offset: 0x4E38520 VA: 0x4E38520 Slot: 10
	protected override void OnUnloadMemeory() { }

	// RVA: 0x4E37928 Offset: 0x4E37928 VA: 0x4E37928
	private bool GetCreditWebSwitch() { }

	[IDTag(2)]
	// RVA: 0x4E385DC Offset: 0x4E385DC VA: 0x4E385DC
	public string GetWebUrlByType(WebTutorialType type) { }

	[IDTag(0)]
	// RVA: 0x4E31D10 Offset: 0x4E31D10 VA: 0x4E31D10
	public string GetWebUrlByType(WebTutorialType type, int subType) { }

	[IDTag(1)]
	// RVA: 0x4E38A7C Offset: 0x4E38A7C VA: 0x4E38A7C
	public string GetWebUrlByType(WebTutorialType type, int subType, int matchType) { }

	// RVA: 0x4E38FA0 Offset: 0x4E38FA0 VA: 0x4E38FA0
	public string GetUGCMapWithTemplateTutorial(int modeWithTemplate) { }

	// RVA: 0x4E3903C Offset: 0x4E3903C VA: 0x4E3903C
	public string GetGameModeTutorial(int gameMode, int matchMode) { }

	// RVA: 0x4E39120 Offset: 0x4E39120 VA: 0x4E39120
	public string GetUGCTutorial(int id) { }

	// RVA: 0x4E395C0 Offset: 0x4E395C0 VA: 0x4E395C0
	public string GetUGCCreatorCenterURL(int id) { }

	// RVA: 0x4E397A4 Offset: 0x4E397A4 VA: 0x4E397A4
	public bool HasTutorialByType(int type) { }

	// RVA: 0x4E3984C Offset: 0x4E3984C VA: 0x4E3984C
	public void .ctor() { }

	// RVA: 0x4E398F4 Offset: 0x4E398F4 VA: 0x4E398F4
	public void <>iFixBaseProxy_OnReloadMemory() { }

	// RVA: 0x4E398F8 Offset: 0x4E398F8 VA: 0x4E398F8
	public void <>iFixBaseProxy_OnUnloadMemeory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27509
{

	// Fields
	public static readonly WebTutorialDataManager.<>c <>9; // 0x0
	public static Predicate<CreditWebSwitchData> <>9__12_0; // 0x8
	public static Predicate<WebTutorialData> <>9__18_2; // 0x10
	public static Predicate<WebTutorialData> <>9__18_3; // 0x18

	// Methods

	// RVA: 0x4E398FC Offset: 0x4E398FC VA: 0x4E398FC
	private static void .cctor() { }

	// RVA: 0x4E39960 Offset: 0x4E39960 VA: 0x4E39960
	public void .ctor() { }

	// RVA: 0x4E39968 Offset: 0x4E39968 VA: 0x4E39968
	internal bool <GetCreditWebSwitch>b__12_0(CreditWebSwitchData x) { }

	// RVA: 0x4E399DC Offset: 0x4E399DC VA: 0x4E399DC
	internal bool <GetUGCTutorial>b__18_2(WebTutorialData temp) { }

	// RVA: 0x4E39A34 Offset: 0x4E39A34 VA: 0x4E39A34
	internal bool <GetUGCTutorial>b__18_3(WebTutorialData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 27510
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x4E395B0 Offset: 0x4E395B0 VA: 0x4E395B0
	public void .ctor() { }

	// RVA: 0x4E39A8C Offset: 0x4E39A8C VA: 0x4E39A8C
	internal bool <GetUGCTutorial>b__0(WebTutorialData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_1 // TypeDefIndex: 27511
{

	// Fields
	public string regionServer; // 0x10

	// Methods

	// RVA: 0x4E395B8 Offset: 0x4E395B8 VA: 0x4E395B8
	public void .ctor() { }

	// RVA: 0x4E39AB0 Offset: 0x4E39AB0 VA: 0x4E39AB0
	internal bool <GetUGCTutorial>b__1(WebTutorialData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 27512
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x4E3979C Offset: 0x4E3979C VA: 0x4E3979C
	public void .ctor() { }

	// RVA: 0x4E39AD4 Offset: 0x4E39AD4 VA: 0x4E39AD4
	internal bool <GetUGCCreatorCenterURL>b__0(WebTutorialData a) { }
}
