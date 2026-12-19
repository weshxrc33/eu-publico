// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCardController : UINavigationController, IUIModelDataChangeObserver, IGuideQueueContainer, IBigEventTemplateIdentifier // TypeDefIndex: 14845
{

	// Fields
	private UIBigEvent_CustomCardView m_View; // 0x128
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x130
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0x138
	private List<UIBaseController> m_LeftBtnControllers; // 0x140
	private UIBigEvent_CustomCardGive_BtnItemController m_GiveItemController; // 0x148
	private UIBigEvent_CardProgressController m_CardProgressController; // 0x150
	private UICustomCardMainBaseController m_CardMainController; // 0x158
	private ResourceID m_StageLightEffectVFXResID; // 0x160
	private GameObject m_StageLightEffectVFXGO; // 0x168
	private GuideQueue m_GuideQueue; // 0x170
	private Coroutine m_DelayRunGuideQueueCoroutine; // 0x178
	private string m_strDrawKey; // 0x180
	private string m_strWishKey1; // 0x188
	private string m_strWishKey2; // 0x190
	private int audio_track; // 0x198
	private bool isPlayDrawCardAnim; // 0x19C
	private UIBigEvent_CustomCard_TokenItemController m_DrawTokenCtrl; // 0x1A0
	private UIBigEvent_CustomCard_TokenItemController m_WishTokenCtrl; // 0x1A8
	private bool m_hasInitTemplateUI; // 0x1B0
	private List<BaseItemInfo> mlistCacheDrawAwards; // 0x1B8
	private GameObject m_DrawAnimation; // 0x1C0
	private AutoOpenIntegrationData m_AutoOpenIntegrationData; // 0x1C8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x1D0

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17638BC Offset: 0x17638BC VA: 0x17638BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1763968 Offset: 0x1763968 VA: 0x1763968
	public Vector3 GetProgressThumbPosition() { }

	// RVA: 0x17639C4 Offset: 0x17639C4 VA: 0x17639C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1763EBC Offset: 0x1763EBC VA: 0x1763EBC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x176417C Offset: 0x176417C VA: 0x176417C
	private void ShowPeakDayPopWnd() { }

	// RVA: 0x17642E0 Offset: 0x17642E0 VA: 0x17642E0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1764394 Offset: 0x1764394 VA: 0x1764394 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1765420 Offset: 0x1765420 VA: 0x1765420 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x17655CC Offset: 0x17655CC VA: 0x17655CC Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1765C00 Offset: 0x1765C00 VA: 0x1765C00 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1765C84 Offset: 0x1765C84 VA: 0x1765C84
	private void OnRuleBtnClick() { }

	// RVA: 0x1765DE8 Offset: 0x1765DE8 VA: 0x1765DE8
	private void OnCloseBtnClick() { }

	// RVA: 0x1765EA0 Offset: 0x1765EA0 VA: 0x1765EA0
	private void OnSkipBtnClick() { }

	// RVA: 0x1766124 Offset: 0x1766124 VA: 0x1766124
	private void InitEffect() { }

	// RVA: 0x176581C Offset: 0x176581C VA: 0x176581C
	private void InitTokenOwnedShowState() { }

	// RVA: 0x1766450 Offset: 0x1766450 VA: 0x1766450
	private void InitCloseBtnShowState() { }

	// RVA: 0x1766654 Offset: 0x1766654 VA: 0x1766654
	private void GetUseTypeFromProvider() { }

	// RVA: 0x17666A8 Offset: 0x17666A8 VA: 0x17666A8
	private void InitLeftTopTitleCDNAndOpenTime() { }

	// RVA: 0x176488C Offset: 0x176488C VA: 0x176488C
	private void RefreshGridLeftBtns() { }

	// RVA: 0x1766908 Offset: 0x1766908 VA: 0x1766908
	private void OnCardDrawScuess(UiCustomcardDrawScuessContext ctx) { }

	// RVA: 0x1766BD8 Offset: 0x1766BD8 VA: 0x1766BD8
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x176407C Offset: 0x176407C VA: 0x176407C
	private void ClearCache() { }

	// RVA: 0x1766AA4 Offset: 0x1766AA4 VA: 0x1766AA4
	private void BeginPlayDrawAnim() { }

	// RVA: 0x1765EF8 Offset: 0x1765EF8 VA: 0x1765EF8
	public void ShowDrawResult() { }

	// RVA: 0x1766D6C Offset: 0x1766D6C VA: 0x1766D6C
	private void PlayDropBoxAnim() { }

	// RVA: 0x17671DC Offset: 0x17671DC VA: 0x17671DC
	private void EndPlayDrawAnim() { }

	[IteratorStateMachine]
	// RVA: 0x17673C4 Offset: 0x17673C4 VA: 0x17673C4
	private IEnumerator IEDestroyAnimation() { }

	// RVA: 0x1766C64 Offset: 0x1766C64 VA: 0x1766C64
	private void TryStopAnimation(string evt) { }

	// RVA: 0x1767470 Offset: 0x1767470 VA: 0x1767470
	private void AddGuideQueueSteps() { }

	// RVA: 0x17654C8 Offset: 0x17654C8 VA: 0x17654C8
	private void StartDelayRunGuideQueueCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x1767874 Offset: 0x1767874 VA: 0x1767874
	private IEnumerator DelayRunGuideQueueCoroutine() { }

	// RVA: 0x1767920 Offset: 0x1767920 VA: 0x1767920 Slot: 79
	public bool IsAvailable() { }

	// RVA: 0x17679F4 Offset: 0x17679F4 VA: 0x17679F4 Slot: 80
	public bool IsStepAvailable(string stepKey, out UIWidget targetWidget, out UIButton finishButton) { }

	// RVA: 0x1767C88 Offset: 0x1767C88 VA: 0x1767C88 Slot: 81
	public GameObject GetGuideMask() { }

	// RVA: 0x1767CE0 Offset: 0x1767CE0 VA: 0x1767CE0 Slot: 82
	public UICommonGuideController OpenGuideController(string stepKey) { }

	// RVA: 0x1767DD4 Offset: 0x1767DD4 VA: 0x1767DD4
	public UIPopupWindowController GetOrShowPopupWindow(Type type) { }

	// RVA: 0x17650F8 Offset: 0x17650F8 VA: 0x17650F8
	private void OnGotoNavigation(uint entranceType, int tabIndex = 0) { }

	// RVA: 0x1768078 Offset: 0x1768078 VA: 0x1768078 Slot: 86
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17680D0 Offset: 0x17680D0 VA: 0x17680D0 Slot: 83
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17680D8 Offset: 0x17680D8 VA: 0x17680D8
	public void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17645F0 Offset: 0x17645F0 VA: 0x17645F0 Slot: 85
	public void OnTemplateUIInit() { }

	// RVA: 0x17680E0 Offset: 0x17680E0 VA: 0x17680E0
	public void .ctor() { }

	// RVA: 0x1768198 Offset: 0x1768198 VA: 0x1768198
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17681A0 Offset: 0x17681A0 VA: 0x17681A0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x17681A8 Offset: 0x17681A8 VA: 0x17681A8
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x17681B0 Offset: 0x17681B0 VA: 0x17681B0
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x17681B8 Offset: 0x17681B8 VA: 0x17681B8
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14842
{

	// Fields
	public static readonly UIBigEvent_CustomCardController.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__41_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__45_0; // 0x10

	// Methods

	// RVA: 0x17681C0 Offset: 0x17681C0 VA: 0x17681C0
	private static void .cctor() { }

	// RVA: 0x1768224 Offset: 0x1768224 VA: 0x1768224
	public void .ctor() { }

	// RVA: 0x176822C Offset: 0x176822C VA: 0x176822C
	internal BaseItemInfo <OnCardDrawScuess>b__41_0(AwardDesc item) { }

	// RVA: 0x17682B4 Offset: 0x17682B4 VA: 0x17682B4
	internal CommonRewardItemInfo <ShowDrawResult>b__45_0(BaseItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRunGuideQueueCoroutine>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14843
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomCardController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17682C0 Offset: 0x17682C0 VA: 0x17682C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17682EC Offset: 0x17682EC VA: 0x17682EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17682F0 Offset: 0x17682F0 VA: 0x17682F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17683CC Offset: 0x17683CC VA: 0x17683CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17683D4 Offset: 0x17683D4 VA: 0x17683D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1768414 Offset: 0x1768414 VA: 0x1768414 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEDestroyAnimation>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14844
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomCardController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x176841C Offset: 0x176841C VA: 0x176841C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1768448 Offset: 0x1768448 VA: 0x1768448 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x176844C Offset: 0x176844C VA: 0x176844C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17684D0 Offset: 0x17684D0 VA: 0x17684D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17684D8 Offset: 0x17684D8 VA: 0x17684D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1768518 Offset: 0x1768518 VA: 0x1768518 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
