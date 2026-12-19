// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIActivityGamePlayWndController : UIPopupWindowController, IActivityGamePlayContext // TypeDefIndex: 15349
{

	// Fields
	public const uint TEMPLATE_CONTENT = 1;
	public const uint TEMPLATE_LIST = 2;
	protected UIButton m_BtnClose; // 0xF0
	protected UIButton m_LeftBtn; // 0xF8
	protected UIButton m_RightBtn; // 0x100
	protected UIGrid m_MainTabGrid; // 0x108
	protected UIGrid m_SubTabGrid; // 0x110
	protected Transform m_ContentContainer; // 0x118
	protected UIModelBigEvent m_ModelBigEvent; // 0x120
	protected ELimitedEvent.EventID m_EventId; // 0x128
	protected List<UIActivityGamePlayWndController.TabGroup> m_TabGroups; // 0x130
	protected List<UIActivityGamePlayTabItemController> m_MainTabItems; // 0x138
	protected List<UIActivityGamePlaySubTabItemController> m_SubTabItems; // 0x140
	protected UIActivityGamePlayContentController m_ContentCtrl; // 0x148
	protected UIActivityGamePlayListController m_ListCtrl; // 0x150
	protected UIActivityGamePlayWndController.TabGroup m_CurrentGroup; // 0x158
	protected bool m_IsOpenWebView; // 0x160
	protected string m_WebViewPageName; // 0x168
	protected ulong m_ShowTime; // 0x170
	protected Dictionary<string, int> m_TabDetentionTimes; // 0x178
	[CompilerGenerated]
	private uint <TabId>k__BackingField; // 0x180
	[CompilerGenerated]
	private uint <SubTabId>k__BackingField; // 0x184

	// Properties
	public ELimitedEvent.EventID EventId { get; }
	public uint TabId { get; set; }
	public uint SubTabId { get; set; }

	// Methods

	// RVA: 0x194D42C Offset: 0x194D42C VA: 0x194D42C Slot: 78
	public ELimitedEvent.EventID get_EventId() { }

	[CompilerGenerated]
	// RVA: 0x194D484 Offset: 0x194D484 VA: 0x194D484 Slot: 79
	public uint get_TabId() { }

	[CompilerGenerated]
	// RVA: 0x194D48C Offset: 0x194D48C VA: 0x194D48C
	private void set_TabId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x194D494 Offset: 0x194D494 VA: 0x194D494 Slot: 80
	public uint get_SubTabId() { }

	[CompilerGenerated]
	// RVA: 0x194D49C Offset: 0x194D49C VA: 0x194D49C
	private void set_SubTabId(uint value) { }

	// RVA: 0x194D4A4 Offset: 0x194D4A4 VA: 0x194D4A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x194D548 Offset: 0x194D548 VA: 0x194D548 Slot: 87
	public virtual ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x194D59C Offset: 0x194D59C VA: 0x194D59C Slot: 88
	protected virtual string GetWebViewPageName(uint tabId, uint subTabId) { }

	// RVA: 0x194D6EC Offset: 0x194D6EC VA: 0x194D6EC Slot: 89
	protected virtual string GetWndPageName() { }

	// RVA: 0x194D964 Offset: 0x194D964 VA: 0x194D964
	protected void AccrueCurrentDetentionTime() { }

	// RVA: 0x194DAE4 Offset: 0x194DAE4 VA: 0x194DAE4
	protected void FlushDetentionTimeLogs() { }

	//  Slot: 90
	protected abstract UIActivityGamePlayTabItemController OpenMainTabItem(Transform parent);

	//  Slot: 91
	protected abstract UIActivityGamePlaySubTabItemController OpenSubTabItem(Transform parent);

	//  Slot: 92
	protected abstract UIActivityGamePlayContentController OpenContent(Transform parent);

	//  Slot: 93
	protected abstract UIActivityGamePlayListController OpenList(Transform parent);

	//  Slot: 94
	protected abstract UIActivityGamePlayListItemController OpenListItem(Transform parent);

	//  Slot: 95
	protected abstract UIActivityGamePlayDetailTipsController OpenDetailTips();

	//  Slot: 96
	protected abstract void InitComponents();

	// RVA: 0x194DD44 Offset: 0x194DD44 VA: 0x194DD44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x194E0FC Offset: 0x194E0FC VA: 0x194E0FC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x194E25C Offset: 0x194E25C VA: 0x194E25C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x194E2C0 Offset: 0x194E2C0 VA: 0x194E2C0 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x194E1E4 Offset: 0x194E1E4 VA: 0x194E1E4
	public void SetData(ELimitedEvent.EventID eventId) { }

	// RVA: 0x194E318 Offset: 0x194E318 VA: 0x194E318 Slot: 97
	protected virtual void LoadAndBuild() { }

	// RVA: 0x194E468 Offset: 0x194E468 VA: 0x194E468
	protected List<UIActivityGamePlayWndController.TabGroup> BuildTabGroups(List<BigEventGameplayTipsSettingDesc> list) { }

	// RVA: 0x194EB58 Offset: 0x194EB58 VA: 0x194EB58
	protected void InitMainTabs() { }

	// RVA: 0x194F884 Offset: 0x194F884 VA: 0x194F884
	protected void ClearMainTabs() { }

	// RVA: 0x194EE28 Offset: 0x194EE28 VA: 0x194EE28
	protected void EnsureContentAndList() { }

	// RVA: 0x194F598 Offset: 0x194F598 VA: 0x194F598
	protected void ShowEmptyState() { }

	// RVA: 0x194F1E8 Offset: 0x194F1E8 VA: 0x194F1E8
	public void SelectTab(uint tabId) { }

	// RVA: 0x194FC64 Offset: 0x194FC64 VA: 0x194FC64
	protected UIActivityGamePlayWndController.TabGroup FindGroup(uint tabId) { }

	// RVA: 0x194FD64 Offset: 0x194FD64 VA: 0x194FD64
	protected void RefreshMainTabSelect() { }

	// RVA: 0x194FEAC Offset: 0x194FEAC VA: 0x194FEAC
	protected void InitSubTabs(UIActivityGamePlayWndController.TabGroup group) { }

	// RVA: 0x1950358 Offset: 0x1950358 VA: 0x1950358
	protected void ClearSubTabs() { }

	// RVA: 0x194FA10 Offset: 0x194FA10 VA: 0x194FA10
	protected void SetSubTabVisible(bool visible) { }

	// RVA: 0x1950190 Offset: 0x1950190 VA: 0x1950190
	public void SelectSubTab(uint subTabId) { }

	// RVA: 0x19504E4 Offset: 0x19504E4 VA: 0x19504E4
	protected BigEventGameplayTipsSettingDesc FindItem(UIActivityGamePlayWndController.TabGroup group, uint subTabId) { }

	// RVA: 0x19505F0 Offset: 0x19505F0 VA: 0x19505F0 Slot: 81
	public void OnClickMainTabItem(uint tabId) { }

	// RVA: 0x1950A74 Offset: 0x1950A74 VA: 0x1950A74 Slot: 82
	public void OnClickSubTabItem(BigEventGameplayTipsSettingDesc desc) { }

	// RVA: 0x1950CEC Offset: 0x1950CEC VA: 0x1950CEC Slot: 83
	public void OnClickListItem(BigEventGameplayTipsSettingDesc desc, Vector3 itemPos) { }

	// RVA: 0x1950ED4 Offset: 0x1950ED4 VA: 0x1950ED4 Slot: 84
	public void OnClickVideoBtn(BigEventGameplayTipsSettingDesc desc) { }

	// RVA: 0x1948F78 Offset: 0x1948F78 VA: 0x1948F78
	public static bool HasValidGopos(BigEventGameplayTipsSettingDesc desc) { }

	// RVA: 0x1948DE0 Offset: 0x1948DE0 VA: 0x1948DE0
	public static UIActivityGamePlayWndController.EGamePlayGoposMatchType GetGoposMatchType(BigEventGameplayTipsSettingDesc desc) { }

	// RVA: 0x1951254 Offset: 0x1951254 VA: 0x1951254
	public static bool TryParseGoposV2MatchAndGame(string subGoPos, out uint matchMode, out uint gameMode) { }

	// RVA: 0x195152C Offset: 0x195152C VA: 0x195152C
	private static UIActivityGamePlayWndController.EGamePlayGoposMatchType ClassifyGoposMatchType(uint matchMode, uint gameMode) { }

	// RVA: 0x195162C Offset: 0x195162C VA: 0x195162C Slot: 85
	public void OnClickGoposBtn(BigEventGameplayTipsSettingDesc desc) { }

	// RVA: 0x1951F68 Offset: 0x1951F68 VA: 0x1951F68 Slot: 86
	public bool IsLastSubTabItem(uint subTabId) { }

	// RVA: 0x195204C Offset: 0x195204C VA: 0x195204C
	private void OnClickClose() { }

	// RVA: 0x19520A8 Offset: 0x19520A8 VA: 0x19520A8
	private void OnClickLeftBtn() { }

	// RVA: 0x19522C0 Offset: 0x19522C0 VA: 0x19522C0
	private void OnClickRightBtn() { }

	// RVA: 0x19521CC Offset: 0x19521CC VA: 0x19521CC
	private int FindSubIndex(uint subTabId) { }

	// RVA: 0x19511EC Offset: 0x19511EC VA: 0x19511EC
	protected void OnWebViewOpen() { }

	// RVA: 0x19523E0 Offset: 0x19523E0 VA: 0x19523E0 Slot: 98
	protected virtual void OnWebViewClose(int iShowTime) { }

	// RVA: 0x1951974 Offset: 0x1951974 VA: 0x1951974
	protected string GetBigEventParamStrByLangeFormat(string paramStr) { }

	// RVA: 0x195111C Offset: 0x195111C VA: 0x195111C
	private static string GetBigEventParamStrByLanguageFormat(string paramStr) { }

	// RVA: 0x19519D4 Offset: 0x19519D4 VA: 0x19519D4
	protected void TryGotoNavigation(UINavigationUtil.UINavigationFrom from, uint gotoPos, string sub_gopos, string backup_sub_gopos) { }

	// RVA: 0x1950920 Offset: 0x1950920 VA: 0x1950920
	protected void LogClick(string pos) { }

	// RVA: 0x1952570 Offset: 0x1952570 VA: 0x1952570
	protected void .ctor() { }

	// RVA: 0x19526F8 Offset: 0x19526F8 VA: 0x19526F8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1952700 Offset: 0x1952700 VA: 0x1952700
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1952708 Offset: 0x1952708 VA: 0x1952708
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1952710 Offset: 0x1952710 VA: 0x1952710
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGamePlayGoposMatchType // TypeDefIndex: 15346
{

	// Fields
	public int value__; // 0x0
	public const UIActivityGamePlayWndController.EGamePlayGoposMatchType Unknown = 0;
	public const UIActivityGamePlayWndController.EGamePlayGoposMatchType BR = 1;
	public const UIActivityGamePlayWndController.EGamePlayGoposMatchType CS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabGroup // TypeDefIndex: 15347
{

	// Fields
	public uint TabId; // 0x10
	public string TabKey; // 0x18
	public uint TemplateType; // 0x20
	public List<BigEventGameplayTipsSettingDesc> Items; // 0x28

	// Methods

	// RVA: 0x194F7F8 Offset: 0x194F7F8 VA: 0x194F7F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15348
{

	// Fields
	public static readonly UIActivityGamePlayWndController.<>c <>9; // 0x0
	public static Comparison<UIActivityGamePlayWndController.TabGroup> <>9__51_0; // 0x8
	public static Comparison<BigEventGameplayTipsSettingDesc> <>9__51_1; // 0x10

	// Methods

	// RVA: 0x1952718 Offset: 0x1952718 VA: 0x1952718
	private static void .cctor() { }

	// RVA: 0x195277C Offset: 0x195277C VA: 0x195277C
	public void .ctor() { }

	// RVA: 0x1952784 Offset: 0x1952784 VA: 0x1952784
	internal int <BuildTabGroups>b__51_0(UIActivityGamePlayWndController.TabGroup a, UIActivityGamePlayWndController.TabGroup b) { }

	// RVA: 0x19527B0 Offset: 0x19527B0 VA: 0x19527B0
	internal int <BuildTabGroups>b__51_1(BigEventGameplayTipsSettingDesc a, BigEventGameplayTipsSettingDesc b) { }
}
