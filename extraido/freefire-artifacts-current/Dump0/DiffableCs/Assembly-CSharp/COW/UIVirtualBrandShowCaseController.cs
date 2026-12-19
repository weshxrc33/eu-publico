// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVirtualBrandShowCaseController : UIPreviewNavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 24002
{

	// Fields
	private UIVirtualBrandShowCaseView m_View; // 0x150
	private UIModelVirtualBrand m_ModelVirtualBrand; // 0x158
	private UIModelInventory m_ModelInventory; // 0x160
	private UIVirtualBrandShowCaseObtainSetController m_ObtainSetCtrl; // 0x168
	private uint m_CurSetId; // 0x170
	private uint m_CurBrandId; // 0x174
	private uint m_LastBrandId; // 0x178
	private const string LOCAL_SAVE_OWNED_SET_KEY = "VirtualBrandOwnedSet";
	private const string LOCAL_SAVE_CAN_SKIP_ANIM = "VirtualBrandShowCaseCanSkipAnim";
	private const string OWN_KEY = "T_36_DY_VB_OWNED";
	private const string TAKEN_DOWN_KEY = "T_36_DY_VB_TAKENDOWN";
	private const string WARM_UP_TIPS_KEY = "T_37_DY_COMINGSOON";
	private const string COLLECTION_VALUE_TIPS_KEY = "T_36_DY_VB_ REGULATION";
	private bool m_IsPlayEntranceEffect; // 0x17C
	private bool m_WaitForInfo; // 0x17D
	private bool m_GetItemChannelHttpReady; // 0x17E
	private const float ENTRANCE_EFFECT_TIME = 3.5;
	private const float SET_ITEM_ANIM_TIME = 0.1;
	private GameObject m_EntranceEffect; // 0x180
	private Coroutine m_EntranceAnimCor; // 0x188
	private Coroutine m_SetItemAnimCor; // 0x190
	private GameObject m_frontEffectGo; // 0x198
	private BrandShowCaseTabType m_CurSelectedTab; // 0x1A0
	private List<UIVirtualBrandShowCaseTabBtnController> m_TabControllers; // 0x1A8
	private UIVirtualBrandSwitchController m_SwitchCtrl; // 0x1B0
	private UIVirtualBrandCollectionValueBtnController m_ValueBtn; // 0x1B8
	private bool m_IsBrandChanged; // 0x1C0
	private bool m_NeedAnim; // 0x1C1
	private bool m_HasSetNaviBar; // 0x1C2
	private uint m_GuideDelayCallTid; // 0x1C4
	public const string VIRTUAL_BRAND_PREVIEW_GUIDE = "VIRTUAL_BRAND_PREVIEW_GUIDE_{0}";
	private readonly Queue<UICommonGuideData> m_GuideDataQueue; // 0x1C8

	// Methods

	// RVA: 0x4222F28 Offset: 0x4222F28 VA: 0x4222F28
	public static ResourceID GetResourceID() { }

	// RVA: 0x4222FD4 Offset: 0x4222FD4 VA: 0x4222FD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42236F4 Offset: 0x42236F4 VA: 0x42236F4 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x4223758 Offset: 0x4223758 VA: 0x4223758 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x42238C0 Offset: 0x42238C0 VA: 0x42238C0 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x4223920 Offset: 0x4223920 VA: 0x4223920
	private void SetCurBrand(uint brandID) { }

	// RVA: 0x4223A44 Offset: 0x4223A44 VA: 0x4223A44 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x4223EF4 Offset: 0x4223EF4 VA: 0x4223EF4 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x4222990 Offset: 0x4222990 VA: 0x4222990
	public uint GetCurSetId() { }

	// RVA: 0x4223FF4 Offset: 0x4223FF4 VA: 0x4223FF4
	private void OnAbReady() { }

	// RVA: 0x4223D00 Offset: 0x4223D00 VA: 0x4223D00
	private void ShowCurrentBrand() { }

	// RVA: 0x42242BC Offset: 0x42242BC VA: 0x42242BC
	private void ShowFrontEffect(ResourceID resID, Vector3 offset, Vector3 scale) { }

	// RVA: 0x4223BD0 Offset: 0x4223BD0 VA: 0x4223BD0
	private void SetNaviBar() { }

	// RVA: 0x42245FC Offset: 0x42245FC VA: 0x42245FC
	public void SetViewData() { }

	// RVA: 0x4224148 Offset: 0x4224148 VA: 0x4224148
	private void ClearUI() { }

	// RVA: 0x42260E8 Offset: 0x42260E8 VA: 0x42260E8
	private void ShowItems() { }

	// RVA: 0x4224934 Offset: 0x4224934 VA: 0x4224934
	private void ShowObtainNewSet() { }

	// RVA: 0x42250EC Offset: 0x42250EC VA: 0x42250EC
	private void ShowTabAndItem() { }

	// RVA: 0x4226938 Offset: 0x4226938 VA: 0x4226938
	private void OnClickTab(BrandShowCaseTabType tab) { }

	// RVA: 0x4226B58 Offset: 0x4226B58 VA: 0x4226B58
	private void RefreshTabView() { }

	// RVA: 0x42239B8 Offset: 0x42239B8 VA: 0x42239B8
	private void RequestChannelinfo(uint brandId) { }

	// RVA: 0x4225F84 Offset: 0x4225F84 VA: 0x4225F84
	private void SetCollectionValueView() { }

	// RVA: 0x4225D20 Offset: 0x4225D20 VA: 0x4225D20
	private void SetBrandSwitch() { }

	// RVA: 0x4227230 Offset: 0x4227230 VA: 0x4227230 Slot: 96
	protected override bool NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x422728C Offset: 0x422728C VA: 0x422728C Slot: 94
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x42272EC Offset: 0x42272EC VA: 0x42272EC Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x42275F8 Offset: 0x42275F8 VA: 0x42275F8
	private void OnBtnStoryClick() { }

	// RVA: 0x42277A4 Offset: 0x42277A4 VA: 0x42277A4
	private void OnBtnSkipClick() { }

	// RVA: 0x422791C Offset: 0x422791C VA: 0x422791C
	private void OnBtnObtainClick() { }

	// RVA: 0x4227C64 Offset: 0x4227C64 VA: 0x4227C64
	private void OnBtnBackClick() { }

	// RVA: 0x4227FBC Offset: 0x4227FBC VA: 0x4227FBC
	private void OnBrandSwitchClick(uint targetBrand) { }

	// RVA: 0x42234F0 Offset: 0x42234F0 VA: 0x42234F0
	private void ShowPreviewUI(bool isShow) { }

	// RVA: 0x4227D94 Offset: 0x4227D94 VA: 0x4227D94
	private void ShowItemSelected(uint setId, bool isSelected) { }

	// RVA: 0x422809C Offset: 0x422809C VA: 0x422809C
	private void OnSetItemSelected(uint selectedSetId) { }

	[IteratorStateMachine]
	// RVA: 0x4226180 Offset: 0x4226180 VA: 0x4226180
	private IEnumerator PlaySetItemAnim(bool play) { }

	[IteratorStateMachine]
	// RVA: 0x4224098 Offset: 0x4224098 VA: 0x4224098
	private IEnumerator PlayEntranceAnim() { }

	// RVA: 0x4228558 Offset: 0x4228558 VA: 0x4228558 Slot: 119
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x422865C Offset: 0x422865C VA: 0x422865C Slot: 120
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x42286CC Offset: 0x42286CC VA: 0x42286CC Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x4228734 Offset: 0x4228734 VA: 0x4228734 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x4228794 Offset: 0x4228794 VA: 0x4228794
	private void OnConfirmWndClose() { }

	// RVA: 0x4228834 Offset: 0x4228834 VA: 0x4228834
	private void BackToBrandLogos() { }

	// RVA: 0x4228944 Offset: 0x4228944 VA: 0x4228944 Slot: 121
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4228BD0 Offset: 0x4228BD0 VA: 0x4228BD0 Slot: 122
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4228C8C Offset: 0x4228C8C VA: 0x4228C8C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4228D74 Offset: 0x4228D74 VA: 0x4228D74
	private bool <OnClickTab>b__50_0(UIVirtualBrandShowCaseTabBtnController x) { }

	[CompilerGenerated]
	// RVA: 0x4228DF8 Offset: 0x4228DF8 VA: 0x4228DF8
	private bool <RefreshTabView>b__51_0(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4228E08 Offset: 0x4228E08 VA: 0x4228E08
	private bool <OnBtnBackClick>b__61_0(uint value) { }

	// RVA: 0x4228E18 Offset: 0x4228E18 VA: 0x4228E18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4228E20 Offset: 0x4228E20 VA: 0x4228E20
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x4228E28 Offset: 0x4228E28 VA: 0x4228E28
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x4228E30 Offset: 0x4228E30 VA: 0x4228E30
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x4228E38 Offset: 0x4228E38 VA: 0x4228E38
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x4228E40 Offset: 0x4228E40 VA: 0x4228E40
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x4228E48 Offset: 0x4228E48 VA: 0x4228E48
	public bool <>iFixBaseProxy_NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x4228E50 Offset: 0x4228E50 VA: 0x4228E50
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x4228E58 Offset: 0x4228E58 VA: 0x4228E58
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 23999
{

	// Fields
	public uint setId; // 0x10

	// Methods

	// RVA: 0x4228094 Offset: 0x4228094 VA: 0x4228094
	public void .ctor() { }

	// RVA: 0x4228E60 Offset: 0x4228E60 VA: 0x4228E60
	internal bool <ShowItemSelected>b__0(uint value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayEntranceAnim>d__67 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24000
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVirtualBrandShowCaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x422852C Offset: 0x422852C VA: 0x422852C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4228E70 Offset: 0x4228E70 VA: 0x4228E70 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4228E74 Offset: 0x4228E74 VA: 0x4228E74 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x42292A8 Offset: 0x42292A8 VA: 0x42292A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x42292B0 Offset: 0x42292B0 VA: 0x42292B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x42292F0 Offset: 0x42292F0 VA: 0x42292F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlaySetItemAnim>d__66 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24001
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVirtualBrandShowCaseController <>4__this; // 0x20
	public bool play; // 0x28
	private WaitForSeconds <waitTime>5__2; // 0x30
	private UIEasyListItemController[] <>7__wrap2; // 0x38
	private int <>7__wrap3; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4228500 Offset: 0x4228500 VA: 0x4228500
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x42292F8 Offset: 0x42292F8 VA: 0x42292F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x42292FC Offset: 0x42292FC VA: 0x42292FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4229544 Offset: 0x4229544 VA: 0x4229544 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x422954C Offset: 0x422954C VA: 0x422954C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x422958C Offset: 0x422958C VA: 0x422958C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
