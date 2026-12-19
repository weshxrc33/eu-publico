// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityADFullContentController : UIPreviewBaseController, IUIActivityContent, IUIModelDataChangeObserver // TypeDefIndex: 15286
{

	// Fields
	private UIActivityADFullContentView m_View; // 0xC8
	private UIModelActivity m_ModelActivity; // 0xD0
	private ActivityGroupDesc m_Descs; // 0xD8
	private UIActivityContentController m_Content; // 0xE0
	private UIActivityTokenExchangeContentController m_ExchangeContentController; // 0xE8
	private UIActivityListContentController m_ListContentController; // 0xF0
	private Dictionary<uint, GameObject> m_ThirdTabTipsDict; // 0xF8
	private List<UIToggleButton> m_ThirdToggles; // 0x100
	private UIGrid m_ThirdTabsGrid; // 0x108
	private int m_LeftOffset; // 0x110
	private int m_RightOffset; // 0x114
	private bool m_ShowModel; // 0x118
	private uint m_AffiliateTab; // 0x11C
	private const int ADSafeWidth = 1608;
	private AwardDesc m_CurrentPreviewItem; // 0x120
	protected bool m_IsHideByPreviewPop; // 0x128

	// Properties
	public bool ShowModel { get; }
	public GameObject Root { get; }
	public UIActivityContentController CurrentContent { get; }

	// Methods

	// RVA: 0x191DD38 Offset: 0x191DD38 VA: 0x191DD38
	public bool get_ShowModel() { }

	// RVA: 0x191DD90 Offset: 0x191DD90 VA: 0x191DD90 Slot: 90
	public GameObject get_Root() { }

	// RVA: 0x191DDEC Offset: 0x191DDEC VA: 0x191DDEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x191DE90 Offset: 0x191DE90 VA: 0x191DE90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x191E61C Offset: 0x191E61C VA: 0x191E61C Slot: 92
	public void Reload() { }

	// RVA: 0x191E7A8 Offset: 0x191E7A8 VA: 0x191E7A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x191E900 Offset: 0x191E900 VA: 0x191E900 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x191E1CC Offset: 0x191E1CC VA: 0x191E1CC
	public void SetViwAdjust(int leftOffset = 0) { }

	// RVA: 0x191E95C Offset: 0x191E95C VA: 0x191E95C
	private void SetPreviewAdjust(int rightOffset = 0) { }

	// RVA: 0x191EAAC Offset: 0x191EAAC VA: 0x191EAAC
	public UIActivityContentController get_CurrentContent() { }

	// RVA: 0x191EB04 Offset: 0x191EB04 VA: 0x191EB04 Slot: 91
	public void SetData(object data) { }

	// RVA: 0x191F998 Offset: 0x191F998 VA: 0x191F998 Slot: 98
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x191FB74 Offset: 0x191FB74 VA: 0x191FB74 Slot: 99
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x191ED94 Offset: 0x191ED94 VA: 0x191ED94
	private void UpdateIntroData() { }

	// RVA: 0x191FBF8 Offset: 0x191FBF8 VA: 0x191FBF8
	private void RefreshCountDownState() { }

	// RVA: 0x191E750 Offset: 0x191E750 VA: 0x191E750
	private void UpdateActivityInfo() { }

	// RVA: 0x191EEF0 Offset: 0x191EEF0 VA: 0x191EEF0
	private bool CreateThirdTabs() { }

	// RVA: 0x1920134 Offset: 0x1920134 VA: 0x1920134
	private void UpdateThirdTabsTips() { }

	// RVA: 0x191F7F4 Offset: 0x191F7F4 VA: 0x191F7F4
	private void OnThirdTabSelected(int index) { }

	// RVA: 0x19203CC Offset: 0x19203CC VA: 0x19203CC
	private void CloseOldContent() { }

	// RVA: 0x1920524 Offset: 0x1920524 VA: 0x1920524
	private UIActivityContentController OpenThirdTabContent(uint affiliateTab, out object data) { }

	// RVA: 0x1920AE4 Offset: 0x1920AE4 VA: 0x1920AE4
	private void ShowPreview(UiTopupEventItemClickContext ctx) { }

	// RVA: 0x191EC9C Offset: 0x191EC9C VA: 0x191EC9C
	private void ShowPriveiwItem(AwardDesc awardDesc) { }

	// RVA: 0x1920BEC Offset: 0x1920BEC VA: 0x1920BEC
	private void RefreshPreviewItem() { }

	// RVA: 0x1920D74 Offset: 0x1920D74 VA: 0x1920D74 Slot: 73
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x1920B74 Offset: 0x1920B74 VA: 0x1920B74
	private void OpenPreviewInternal() { }

	// RVA: 0x1920DCC Offset: 0x1920DCC VA: 0x1920DCC Slot: 93
	public void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x1920E8C Offset: 0x1920E8C VA: 0x1920E8C Slot: 94
	public void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x1920FD8 Offset: 0x1920FD8 VA: 0x1920FD8 Slot: 95
	public void HideContent() { }

	// RVA: 0x1921044 Offset: 0x1921044 VA: 0x1921044 Slot: 96
	public void CloseContent() { }

	// RVA: 0x19210A0 Offset: 0x19210A0 VA: 0x19210A0 Slot: 97
	public void ShowContent() { }

	// RVA: 0x192110C Offset: 0x192110C VA: 0x192110C Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1921164 Offset: 0x1921164 VA: 0x1921164 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x19211C4 Offset: 0x19211C4 VA: 0x19211C4
	public void .ctor() { }

	// RVA: 0x19212A4 Offset: 0x19212A4 VA: 0x19212A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19212AC Offset: 0x19212AC VA: 0x19212AC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19212B4 Offset: 0x19212B4 VA: 0x19212B4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x19212BC Offset: 0x19212BC VA: 0x19212BC
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 15284
{

	// Fields
	public uint activityId; // 0x10

	// Methods

	// RVA: 0x191FB6C Offset: 0x191FB6C VA: 0x191FB6C
	public void .ctor() { }

	// RVA: 0x19212C4 Offset: 0x19212C4 VA: 0x19212C4
	internal bool <OnDataChanged>b__0(ClientActivityDesc temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 15285
{

	// Fields
	public int tempIndex; // 0x10
	public UIActivityADFullContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x19203C4 Offset: 0x19203C4 VA: 0x19203C4
	public void .ctor() { }

	// RVA: 0x19212E8 Offset: 0x19212E8 VA: 0x19212E8
	internal void <CreateThirdTabs>b__0() { }
}
