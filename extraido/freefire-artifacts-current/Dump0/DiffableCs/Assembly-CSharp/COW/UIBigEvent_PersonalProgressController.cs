// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_PersonalProgressController : UINavigationController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14773
{

	// Fields
	private UIBigEvent_PersonalProgressView m_View; // 0x128
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x130
	private UIModelBigEvent_PersonalProgress m_UIModel; // 0x138
	private List<UIBigEvent_PersonalProgress_BtnItemController> m_LeftBtnControllers; // 0x140
	private List<UIBigEvent_PersonalProgress_BarItemController> m_PersonalBarRewardItemControllers; // 0x148
	private UIStandardAdsController m_AdsCtrl; // 0x150
	private UIBigEvent_PersonalProgressHelpTipController m_HelpTipCtrl; // 0x158
	private UIBigEvent_PersonalProgress_TokenItemController m_TokenCtrl; // 0x160
	private const int m_AdsDotWidth = 33;
	private const int m_AdsDotHeight = 5;
	private const int m_AdsGridCellWidth = 38;
	private const int m_AdsContentColliderWidth = 400;
	private const int m_AdsContentColliderHeight = 570;
	private const int m_ContentWidth = 400;
	private const int m_ContentHeight = 520;
	private const int m_AdsTextureWidth = 392;
	private const int m_AdsTextureHeight = 512;
	private const int m_AdsContentColliderY = -25;
	private const int m_DotBelowCDNPosY = -325;
	private float m_WaitNextTipTime; // 0x168
	private float m_TopLeftOffsetY; // 0x16C
	private Coroutine m_WaitNextTipCoroutine; // 0x170
	private bool m_hasInitTemplateUI; // 0x178
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x17C

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1718D98 Offset: 0x1718D98 VA: 0x1718D98
	public static ResourceID GetResourceID() { }

	// RVA: 0x1718E3C Offset: 0x1718E3C VA: 0x1718E3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1719338 Offset: 0x1719338 VA: 0x1719338 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1719554 Offset: 0x1719554 VA: 0x1719554 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x171B450 Offset: 0x171B450 VA: 0x171B450 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x171B560 Offset: 0x171B560 VA: 0x171B560 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x171B858 Offset: 0x171B858 VA: 0x171B858 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x171B8C0 Offset: 0x171B8C0 VA: 0x171B8C0 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x171BD54 Offset: 0x171BD54 VA: 0x171BD54 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x171BA84 Offset: 0x171BA84 VA: 0x171BA84
	private void RefreshView() { }

	// RVA: 0x171A394 Offset: 0x171A394 VA: 0x171A394
	private void RefreshProgressBar() { }

	// RVA: 0x171ACB0 Offset: 0x171ACB0 VA: 0x171ACB0
	private void RefreshGridLeftBtns() { }

	// RVA: 0x171BB4C Offset: 0x171BB4C VA: 0x171BB4C
	private void RefreshShareBtnBubble() { }

	// RVA: 0x171BE38 Offset: 0x171BE38 VA: 0x171BE38
	private void RefreshTokenView() { }

	// RVA: 0x171BC4C Offset: 0x171BC4C VA: 0x171BC4C
	private void ShowHelpTipsByAssistanceInfos() { }

	[IteratorStateMachine]
	// RVA: 0x171C130 Offset: 0x171C130 VA: 0x171C130
	private IEnumerator WaitNextTip() { }

	// RVA: 0x171C204 Offset: 0x171C204 VA: 0x171C204
	private void OnClickBtnRule() { }

	// RVA: 0x171C368 Offset: 0x171C368 VA: 0x171C368
	private void OnClickBtnClose() { }

	// RVA: 0x171C420 Offset: 0x171C420 VA: 0x171C420
	private void OnClickStandardAds(UiStandardAdsClickContext ctx) { }

	// RVA: 0x171C628 Offset: 0x171C628 VA: 0x171C628
	private void OnClickBtnShare() { }

	// RVA: 0x171B660 Offset: 0x171B660 VA: 0x171B660
	private void SetShareBgView(bool show) { }

	// RVA: 0x171B25C Offset: 0x171B25C VA: 0x171B25C
	private void OnGotoNavigation(uint entranceType) { }

	// RVA: 0x171C954 Offset: 0x171C954 VA: 0x171C954 Slot: 82
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x171C9AC Offset: 0x171C9AC VA: 0x171C9AC Slot: 79
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x171C9B4 Offset: 0x171C9B4 VA: 0x171C9B4
	public void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17196D8 Offset: 0x17196D8 VA: 0x17196D8 Slot: 81
	public void OnTemplateUIInit() { }

	// RVA: 0x171C9BC Offset: 0x171C9BC VA: 0x171C9BC
	public void .ctor() { }

	// RVA: 0x171CA5C Offset: 0x171CA5C VA: 0x171CA5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x171CA64 Offset: 0x171CA64 VA: 0x171CA64
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x171CA6C Offset: 0x171CA6C VA: 0x171CA6C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x171CA74 Offset: 0x171CA74 VA: 0x171CA74
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x171CA7C Offset: 0x171CA7C VA: 0x171CA7C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x171CA84 Offset: 0x171CA84 VA: 0x171CA84
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitNextTip>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14772
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_PersonalProgressController <>4__this; // 0x20
	private string <assistantInfoKey>5__2; // 0x28
	private uint <assistantTokenAmount>5__3; // 0x30
	private int <i>5__4; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x171C1D8 Offset: 0x171C1D8 VA: 0x171C1D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x171CA8C Offset: 0x171CA8C VA: 0x171CA8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x171CA90 Offset: 0x171CA90 VA: 0x171CA90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x171CFCC Offset: 0x171CFCC VA: 0x171CFCC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x171CFD4 Offset: 0x171CFD4 VA: 0x171CFD4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x171D014 Offset: 0x171D014 VA: 0x171D014 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
