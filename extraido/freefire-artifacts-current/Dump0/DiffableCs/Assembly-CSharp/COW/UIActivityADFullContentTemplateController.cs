// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityADFullContentTemplateController : UIPreviewBaseController, IUIActivityContent, IUIModelDataChangeObserver // TypeDefIndex: 15290
{

	// Fields
	private UIActivityADFullContentTemplateView m_View; // 0xC8
	private UIModelActivity m_ModelActivity; // 0xD0
	private ActivityGroupDesc m_Descs; // 0xD8
	private IUIActivityContent m_BodyController; // 0xE0
	private Dictionary<uint, GameObject> m_ThirdTabTipsDict; // 0xE8
	private List<UIToggleButton> m_ThirdToggles; // 0xF0
	private List<uint> m_ThirdAffiliateKeys; // 0xF8
	private UIGrid m_ThirdTabsGrid; // 0x100
	private uint m_AffiliateTab; // 0x108
	private int m_LeftOffset; // 0x10C
	private int m_RightOffset; // 0x110
	private bool m_ShowModel; // 0x114
	private AwardDesc m_CurrentPreviewItem; // 0x118
	protected bool m_IsHideByPreviewPop; // 0x120
	private const int ADSafeWidth = 1608;
	private const float TimeRootHelpOffsetX = 28;
	private float m_TimeRootBaseLocalX; // 0x124

	// Properties
	public bool ShowModel { get; }
	public GameObject Root { get; }

	// Methods

	// RVA: 0x1921308 Offset: 0x1921308 VA: 0x1921308
	public bool get_ShowModel() { }

	// RVA: 0x1921360 Offset: 0x1921360 VA: 0x1921360 Slot: 90
	public GameObject get_Root() { }

	// RVA: 0x19213BC Offset: 0x19213BC VA: 0x19213BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1921468 Offset: 0x1921468 VA: 0x1921468 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1921D5C Offset: 0x1921D5C VA: 0x1921D5C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1921EB4 Offset: 0x1921EB4 VA: 0x1921EB4 Slot: 91
	public void SetData(object data) { }

	// RVA: 0x1922DB4 Offset: 0x1922DB4 VA: 0x1922DB4 Slot: 92
	public void Reload() { }

	// RVA: 0x192312C Offset: 0x192312C VA: 0x192312C Slot: 99
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19231B0 Offset: 0x19231B0 VA: 0x19231B0 Slot: 98
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1923388 Offset: 0x1923388 VA: 0x1923388 Slot: 93
	public void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x19234F0 Offset: 0x19234F0 VA: 0x19234F0 Slot: 94
	public void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x19237C8 Offset: 0x19237C8 VA: 0x19237C8 Slot: 95
	public void HideContent() { }

	// RVA: 0x1923834 Offset: 0x1923834 VA: 0x1923834 Slot: 96
	public void CloseContent() { }

	// RVA: 0x1923890 Offset: 0x1923890 VA: 0x1923890 Slot: 97
	public void ShowContent() { }

	// RVA: 0x192190C Offset: 0x192190C VA: 0x192190C
	public void SetViwAdjust(int leftOffset = 0) { }

	// RVA: 0x19238FC Offset: 0x19238FC VA: 0x19238FC
	private void SetPreviewAdjust(int rightOffset = 0) { }

	// RVA: 0x1923A4C Offset: 0x1923A4C VA: 0x1923A4C
	private void ShowPreview(UiTopupEventItemClickContext ctx) { }

	// RVA: 0x192204C Offset: 0x192204C VA: 0x192204C
	private void ShowPriveiwItem(AwardDesc awardDesc) { }

	// RVA: 0x1923640 Offset: 0x1923640 VA: 0x1923640
	private void RefreshPreviewItem() { }

	// RVA: 0x1923ADC Offset: 0x1923ADC VA: 0x1923ADC
	private void OpenPreviewInternal() { }

	// RVA: 0x1923B54 Offset: 0x1923B54 VA: 0x1923B54 Slot: 73
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x1923BAC Offset: 0x1923BAC VA: 0x1923BAC Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x1923C04 Offset: 0x1923C04 VA: 0x1923C04 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x1922144 Offset: 0x1922144 VA: 0x1922144
	private void SetupShell() { }

	// RVA: 0x1924100 Offset: 0x1924100 VA: 0x1924100
	private void ApplyThirdTabBgCdn() { }

	// RVA: 0x1924440 Offset: 0x1924440 VA: 0x1924440
	private void ApplyThirdToggleSelectBgCdn(UIToggleButton toggle, string url) { }

	// RVA: 0x19242D8 Offset: 0x19242D8 VA: 0x19242D8
	private static void SetCdnWithFallback(GameObject fallback, UINetworkTexture target, string url) { }

	// RVA: 0x19246A4 Offset: 0x19246A4 VA: 0x19246A4
	private static void SetCdn(UINetworkTexture target, string url) { }

	// RVA: 0x1923C64 Offset: 0x1923C64 VA: 0x1923C64
	private void SetupTitle() { }

	[IDTag(1)]
	// RVA: 0x1923E44 Offset: 0x1923E44 VA: 0x1923E44
	private void RefreshCountDownState() { }

	[IDTag(0)]
	// RVA: 0x19247F8 Offset: 0x19247F8 VA: 0x19247F8
	private void RefreshCountDownState(uint groupId) { }

	// RVA: 0x1925168 Offset: 0x1925168 VA: 0x1925168
	private void SetupPreviewTimeLockLabel() { }

	// RVA: 0x1923EB4 Offset: 0x1923EB4 VA: 0x1923EB4
	private void SetupHelpBtn() { }

	// RVA: 0x19254BC Offset: 0x19254BC VA: 0x19254BC
	private void AdjustTimeRootPosition(bool showHelp) { }

	// RVA: 0x19255E4 Offset: 0x19255E4 VA: 0x19255E4
	private EActivityADFullTemplateStyle ResolveTemplateStyle(List<ClientActivityDesc> list) { }

	// RVA: 0x19256E8 Offset: 0x19256E8 VA: 0x19256E8
	private IUIActivityContent CreateTemplateBody(EActivityADFullTemplateStyle style) { }

	// RVA: 0x1922AD0 Offset: 0x1922AD0 VA: 0x1922AD0
	private void OpenTemplateBody(object bodyData) { }

	// RVA: 0x19259C8 Offset: 0x19259C8 VA: 0x19259C8
	private int GetTemplatePreviewOffset(EActivityADFullTemplateStyle style) { }

	// RVA: 0x19258B4 Offset: 0x19258B4 VA: 0x19258B4
	private void CloseTemplateBody() { }

	// RVA: 0x1922218 Offset: 0x1922218 VA: 0x1922218
	private bool CreateThirdTabs() { }

	// RVA: 0x1922EDC Offset: 0x1922EDC VA: 0x1922EDC
	private void UpdateThirdTabsTips() { }

	// RVA: 0x1925A2C Offset: 0x1925A2C VA: 0x1925A2C
	private void OnThirdTabSelected(int index) { }

	// RVA: 0x1925B70 Offset: 0x1925B70 VA: 0x1925B70
	private void OnHelpBtnClicked() { }

	// RVA: 0x1925DC8 Offset: 0x1925DC8 VA: 0x1925DC8
	public void .ctor() { }

	// RVA: 0x1925EFC Offset: 0x1925EFC VA: 0x1925EFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1925F04 Offset: 0x1925F04 VA: 0x1925F04
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1925F0C Offset: 0x1925F0C VA: 0x1925F0C
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 15288
{

	// Fields
	public uint activityId; // 0x10

	// Methods

	// RVA: 0x1923380 Offset: 0x1923380 VA: 0x1923380
	public void .ctor() { }

	// RVA: 0x1925F14 Offset: 0x1925F14 VA: 0x1925F14
	internal bool <OnDataChanged>b__0(ClientActivityDesc d) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 15289
{

	// Fields
	public int tempIndex; // 0x10
	public UIActivityADFullContentTemplateController <>4__this; // 0x18

	// Methods

	// RVA: 0x1925A24 Offset: 0x1925A24 VA: 0x1925A24
	public void .ctor() { }

	// RVA: 0x1925F38 Offset: 0x1925F38 VA: 0x1925F38
	internal void <CreateThirdTabs>b__0() { }
}
