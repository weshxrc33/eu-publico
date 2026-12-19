// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAnniversary10CollectionContentController : UIActivityContentController, ITurntable // TypeDefIndex: 15873
{

	// Fields
	private const string ACTIVITY_TAB_IN_ANIMATION = "UIFX_UIActivityMaster_in";
	private const string TITLE_BAR_IN_ANIMATION = "UIFX_UIAnniversary10CollectionContent_titlebarin";
	private const float FLOW_SPEED_SMOOTHING = 0.05;
	private const int BACKGROUND_DESIGN_WIDTH = 1834;
	private const int BACKGROUND_DESIGN_HEIGHT = 1070;
	[Min(0)]
	[SerializeField]
	[Tooltip("Seconds after the entrance video starts or the static frame shows before the ring intro effect plays; an intro that ends earlier plays it at once.")]
	private float m_RingIntroStartDelay; // 0xAC
	[Tooltip("Seconds after the entrance video or static frame ends before the activity tabs play their show animation.")]
	[Min(0)]
	[SerializeField]
	private float m_TabInDelay; // 0xB0
	[Min(0)]
	[Tooltip("Seconds after the entrance video or static frame ends before the title bar plays its show animation.")]
	[SerializeField]
	private float m_TitleBarInDelay; // 0xB4
	[Tooltip("Seconds after the entrance video or static frame ends before the first card appears.")]
	[Min(0)]
	[SerializeField]
	private float m_FirstCardDelay; // 0xB8
	[Tooltip("Seconds between consecutive cards appearing after the entrance video or static frame.")]
	[SerializeField]
	[Min(0)]
	private float m_CardInterval; // 0xBC
	[SerializeField]
	[Min(0)]
	[Tooltip("Seconds after an entry without the fullscreen intro before the first card appears.")]
	private float m_InlineFirstCardDelay; // 0xC0
	[SerializeField]
	[Tooltip("Seconds between consecutive cards appearing in an entry without the fullscreen intro.")]
	[Min(0)]
	private float m_InlineCardInterval; // 0xC4
	[SerializeField]
	[Tooltip("Seconds after an entry without the fullscreen intro before the small burst plays.")]
	[Min(0)]
	private float m_InlineBurstDelay; // 0xC8
	[Tooltip("Seconds after an entry without the fullscreen intro before the title bar plays its show animation.")]
	[Min(0)]
	[SerializeField]
	private float m_InlineTitleBarInDelay; // 0xCC
	[Tooltip("Seconds the low-end static frame stays before handing over to the page; matches the entrance video length.")]
	[Min(0)]
	[SerializeField]
	private float m_StaticFrameDuration; // 0xD0
	[SerializeField]
	private UIAnniversary10CollectionRingProgressSettings m_RingProgressSettings; // 0xD8
	[SerializeField]
	private UIAnniversary10CollectionRingFlowSettings m_RingFlowSettings; // 0xE0
	private UIAnniversary10CollectionContentController.EntrancePhase m_EntrancePhase; // 0xE8
	private readonly UIAnniversary10CollectionEntranceHelper m_CardEntranceHelper; // 0xF0
	private readonly UIAnniversary10CollectionRingProgressHelper m_RingProgress; // 0xF8
	private int m_OpenedEventCount; // 0x100
	private readonly UIAnniversary10CollectionMonthHelper m_MonthHelper; // 0x108
	private readonly List<Anniversary10CollectionMonthMarker> m_MonthMarkers; // 0x110
	private readonly List<TenthActivitySysConfigDesc> m_DisplayEvents; // 0x118
	private readonly List<TenthActivitySysConfigDesc> m_RefreshEvents; // 0x120
	private UIAnniversary10CollectionContentView m_View; // 0x128
	private UIModelAnniversary10Collection m_Model; // 0x130
	private UIStandardTabArrowRemakeController m_LeftTab; // 0x138
	private UIStandardArrowTopTabController m_TopTab; // 0x140
	private bool m_AreTabsHidden; // 0x148
	private int m_LastSettledIndex; // 0x14C
	private bool m_IsHostVisible; // 0x150
	private bool m_IsPositionVisible; // 0x151
	private bool m_IsCoveredByPopup; // 0x152
	private bool m_IsTurntableReady; // 0x153
	private bool m_IsClosing; // 0x154
	private bool m_IsTurntableVisible; // 0x155
	private int m_EntranceVersion; // 0x158
	private float m_EntranceDeadline; // 0x15C
	private float m_PendingRingIntroTime; // 0x160
	private float m_PendingTabInTime; // 0x164
	private float m_PendingBurstTime; // 0x168
	private float m_PendingTitleBarInTime; // 0x16C
	private AnimatedAlpha m_TitleBarAlpha; // 0x170
	private UIFrontEndPreviewVideoPlayerController m_EntranceVideoController; // 0x178
	private bool m_IsEntranceVideoPlaying; // 0x180
	private bool m_IsEntranceStaticFrame; // 0x181
	private float m_ContentAlphaBeforeVideo; // 0x184
	private float m_ContentAlphaBeforeInlineEntrance; // 0x188
	private bool m_IsInlineEntrancePreparing; // 0x18C
	private bool m_IsEntryPending; // 0x18D
	private readonly List<UIAnniversary10CollectionCardsController> m_Cards; // 0x190
	private bool m_IsDetailState; // 0x198
	private int m_DetailVersion; // 0x19C
	private int m_DetailRestoreIndex; // 0x1A0
	private UIAnniversary10CollectionActivityInfoController m_ActivityInfo; // 0x1A8
	private UICountDownController m_TimeCtrl; // 0x1B0
	private bool m_IsBackgroundCDNReady; // 0x1B8
	private bool m_MainPageEffectsRequested; // 0x1B9
	private bool m_AreResidentEffectsShown; // 0x1BA
	private bool m_ShowRingIntro; // 0x1BB
	private bool m_ShowEntryBurst; // 0x1BC
	private UIPanel m_RingIntroLayer; // 0x1C0
	private float m_RingConnectStartTime; // 0x1C8
	private float m_RingConnectInterval; // 0x1CC
	private readonly List<int> m_RingAnchorCards; // 0x1D0
	private float m_LastFlowRingPosition; // 0x1D8
	private float m_LastFlowRingPeriod; // 0x1DC
	private float m_FlowSlotsPerSecond; // 0x1E0
	private bool m_HasFlowRingPosition; // 0x1E4
	private Coroutine m_EntranceTimeline; // 0x1E8
	private Coroutine m_InlineEntrancePreparation; // 0x1F0
	private Coroutine m_EntranceTimeout; // 0x1F8
	private Coroutine m_StaticFrameTimeout; // 0x200
	private Coroutine m_OpenedEventRefresh; // 0x208

	// Methods

	// RVA: 0x1B1F564 Offset: 0x1B1F564 VA: 0x1B1F564
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B1F608 Offset: 0x1B1F608 VA: 0x1B1F608 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B1FA60 Offset: 0x1B1FA60 VA: 0x1B1FA60 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1B1FB88 Offset: 0x1B1FB88 VA: 0x1B1FB88
	private void AnchorBackgroundsToActivityOrigin() { }

	// RVA: 0x1B1FD34 Offset: 0x1B1FD34 VA: 0x1B1FD34
	private UIActivityMasterController FindActivityMaster() { }

	// RVA: 0x1B1FEAC Offset: 0x1B1FEAC VA: 0x1B1FEAC
	private static void AnchorBackgroundToCenter(UITexture background, GameObject target) { }

	// RVA: 0x1B1FF38 Offset: 0x1B1FF38 VA: 0x1B1FF38 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1B20270 Offset: 0x1B20270 VA: 0x1B20270 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1B2046C Offset: 0x1B2046C VA: 0x1B2046C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x1B202DC Offset: 0x1B202DC VA: 0x1B202DC
	private void UnbindRingProgress() { }

	// RVA: 0x1B204D8 Offset: 0x1B204D8 VA: 0x1B204D8
	private void OnEnable() { }

	// RVA: 0x1B209E4 Offset: 0x1B209E4 VA: 0x1B209E4
	private void OnDisable() { }

	// RVA: 0x1B20EDC Offset: 0x1B20EDC VA: 0x1B20EDC
	private void OnTurntableLayoutRefreshed() { }

	// RVA: 0x1B21030 Offset: 0x1B21030 VA: 0x1B21030
	private void RefreshSettledCardSelection() { }

	// RVA: 0x1B2125C Offset: 0x1B2125C VA: 0x1B2125C
	private void AdvanceRingProgress() { }

	// RVA: 0x1B2155C Offset: 0x1B2155C VA: 0x1B2155C
	private void OnApplicationPauseEvent(bool isPaused) { }

	// RVA: 0x1B217A8 Offset: 0x1B217A8 VA: 0x1B217A8
	private void ScheduleOpenedEventRefresh() { }

	[IteratorStateMachine]
	// RVA: 0x1B21B34 Offset: 0x1B21B34 VA: 0x1B21B34
	private IEnumerator WaitForEventOpen(float delay) { }

	// RVA: 0x1B21698 Offset: 0x1B21698 VA: 0x1B21698
	private bool RefreshOpenedEventCount() { }

	// RVA: 0x1B20F64 Offset: 0x1B20F64 VA: 0x1B20F64
	private void RefreshRingProgress() { }

	// RVA: 0x1B21BF8 Offset: 0x1B21BF8 VA: 0x1B21BF8
	private float GetRingConnectProgress() { }

	// RVA: 0x1B214DC Offset: 0x1B214DC VA: 0x1B214DC
	private float GetRingConnectSlot() { }

	// RVA: 0x1B21D1C Offset: 0x1B21D1C VA: 0x1B21D1C
	private void FinishEntranceAnimation() { }

	// RVA: 0x1B22094 Offset: 0x1B22094 VA: 0x1B22094 Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x1B221A8 Offset: 0x1B221A8 VA: 0x1B221A8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1B2228C Offset: 0x1B2228C VA: 0x1B2228C Slot: 35
	protected override void OnVisibilityByPosChanged(bool visibility) { }

	// RVA: 0x1B22364 Offset: 0x1B22364 VA: 0x1B22364 Slot: 68
	public override void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x1B2243C Offset: 0x1B2243C VA: 0x1B2243C Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x1B207F0 Offset: 0x1B207F0 VA: 0x1B207F0
	private void TryPresentEntry() { }

	// RVA: 0x1B22F50 Offset: 0x1B22F50 VA: 0x1B22F50
	private static bool IsLowEndDevice() { }

	// RVA: 0x1B22D34 Offset: 0x1B22D34 VA: 0x1B22D34
	private void MarkEntryRead() { }

	// RVA: 0x1B23810 Offset: 0x1B23810 VA: 0x1B23810 Slot: 65
	public override void Reload() { }

	// RVA: 0x1B23C40 Offset: 0x1B23C40 VA: 0x1B23C40
	private int GetDefaultEventIndex() { }

	// RVA: 0x1B23D9C Offset: 0x1B23D9C VA: 0x1B23D9C Slot: 70
	public UITurntableItemController OpenItemController(Transform parent) { }

	// RVA: 0x1B213E8 Offset: 0x1B213E8 VA: 0x1B213E8
	private bool IsPageAvailable() { }

	// RVA: 0x1B22CB0 Offset: 0x1B22CB0 VA: 0x1B22CB0
	private bool CanInteract() { }

	// RVA: 0x1B22DD8 Offset: 0x1B22DD8 VA: 0x1B22DD8
	private void BeginInlineCardEntrance() { }

	[IteratorStateMachine]
	// RVA: 0x1B242A4 Offset: 0x1B242A4 VA: 0x1B242A4
	private IEnumerator PrepareInlineCardEntrance(int version) { }

	// RVA: 0x1B24368 Offset: 0x1B24368 VA: 0x1B24368
	private void ExtendEntranceDeadline() { }

	// RVA: 0x1B24464 Offset: 0x1B24464 VA: 0x1B24464
	private void ScheduleTitleBarIn(float time) { }

	// RVA: 0x1B2457C Offset: 0x1B2457C VA: 0x1B2457C
	private void PlayTitleBarIn() { }

	// RVA: 0x1B24628 Offset: 0x1B24628 VA: 0x1B24628
	private void ResetTitleBarIn() { }

	// RVA: 0x1B2471C Offset: 0x1B2471C VA: 0x1B2471C
	private void StartCardEntrance(float startDelay, float cardInterval) { }

	// RVA: 0x1B24D88 Offset: 0x1B24D88 VA: 0x1B24D88
	private void Update() { }

	// RVA: 0x1B24F50 Offset: 0x1B24F50 VA: 0x1B24F50
	private void LateUpdate() { }

	// RVA: 0x1B24FDC Offset: 0x1B24FDC VA: 0x1B24FDC
	private void AdvanceRingFlow() { }

	// RVA: 0x1B2163C Offset: 0x1B2163C VA: 0x1B2163C
	private void ResetRingFlowSample() { }

	// RVA: 0x1B21A6C Offset: 0x1B21A6C VA: 0x1B21A6C
	private void CancelCoroutine(ref Coroutine coroutine) { }

	// RVA: 0x1B25208 Offset: 0x1B25208 VA: 0x1B25208
	private void RefreshEntranceTimeline() { }

	[IteratorStateMachine]
	// RVA: 0x1B25518 Offset: 0x1B25518 VA: 0x1B25518
	private IEnumerator WaitForEntranceCue(float time, int version) { }

	// RVA: 0x1B24190 Offset: 0x1B24190 VA: 0x1B24190
	private void SetEntranceDeadline(float deadline) { }

	[IteratorStateMachine]
	// RVA: 0x1B255F4 Offset: 0x1B255F4 VA: 0x1B255F4
	private IEnumerator WaitForEntranceTimeout(float deadline, int version) { }

	[IteratorStateMachine]
	// RVA: 0x1B256D0 Offset: 0x1B256D0 VA: 0x1B256D0
	private IEnumerator WaitForStaticFrame(float duration, int version) { }

	// RVA: 0x1B253E8 Offset: 0x1B253E8 VA: 0x1B253E8
	private void UpdateEntranceTimeline() { }

	// RVA: 0x1B231E8 Offset: 0x1B231E8 VA: 0x1B231E8
	private void BeginEntranceVideo(bool canSkip) { }

	// RVA: 0x1B25F40 Offset: 0x1B25F40 VA: 0x1B25F40
	private Vector2 ShowFullscreenIntroRoot() { }

	// RVA: 0x1B23024 Offset: 0x1B23024 VA: 0x1B23024
	private void BeginEntranceStaticFrame() { }

	// RVA: 0x1B261EC Offset: 0x1B261EC VA: 0x1B261EC
	private static void FitTextureToCover(UITexture texture, Vector2 size) { }

	// RVA: 0x1B26444 Offset: 0x1B26444 VA: 0x1B26444
	private void OnStaticFrameClicked() { }

	// RVA: 0x1B264C0 Offset: 0x1B264C0 VA: 0x1B264C0
	private void FinishEntranceStaticFrame() { }

	// RVA: 0x1B26638 Offset: 0x1B26638 VA: 0x1B26638
	private void OnEntranceVideoClosed() { }

	// RVA: 0x1B26580 Offset: 0x1B26580 VA: 0x1B26580
	private void HandOverToMainPage() { }

	// RVA: 0x1B258FC Offset: 0x1B258FC VA: 0x1B258FC
	private void PlayActivityTabInAnimation() { }

	// RVA: 0x1B266BC Offset: 0x1B266BC VA: 0x1B266BC
	private static void RefreshTabWidgets(UIBaseController tab) { }

	[IDTag(1)]
	// RVA: 0x1B20C04 Offset: 0x1B20C04 VA: 0x1B20C04
	private void CancelEntranceAnimation() { }

	[IDTag(0)]
	// RVA: 0x1B21D78 Offset: 0x1B21D78 VA: 0x1B21D78
	private void CancelEntranceAnimation(float ringConnectStartTime) { }

	// RVA: 0x1B24B70 Offset: 0x1B24B70 VA: 0x1B24B70
	private void CloseEntranceVideo() { }

	// RVA: 0x1B25D50 Offset: 0x1B25D50 VA: 0x1B25D50
	private bool TryHideTabs() { }

	// RVA: -1 Offset: -1
	private static T FindTabController<T>(UIBaseController parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CC510 Offset: 0x79CC510 VA: 0x79CC510
	|-UIAnniversary10CollectionContentController.FindTabController<object>
	*/

	// RVA: 0x1B24D0C Offset: 0x1B24D0C VA: 0x1B24D0C
	private void ShowTabs() { }

	// RVA: 0x1B25B3C Offset: 0x1B25B3C VA: 0x1B25B3C
	private void RefreshTabVisibility() { }

	// RVA: 0x1B267FC Offset: 0x1B267FC VA: 0x1B267FC
	private void OnCardClicked(int index) { }

	// RVA: 0x1B26AE8 Offset: 0x1B26AE8 VA: 0x1B26AE8
	private bool IsCardInBlockedSlot(int index) { }

	// RVA: 0x1B26C94 Offset: 0x1B26C94 VA: 0x1B26C94
	private void EnterDetailState(int index) { }

	// RVA: 0x1B26E78 Offset: 0x1B26E78 VA: 0x1B26E78
	private void OnDetailCentered(ETurntableSelectResult result, int index, int version) { }

	// RVA: 0x1B26F6C Offset: 0x1B26F6C VA: 0x1B26F6C
	private void ApplyDetailPresentation(int index, int version) { }

	// RVA: 0x1B20A94 Offset: 0x1B20A94 VA: 0x1B20A94
	public void ExitDetailState() { }

	// RVA: 0x1B22750 Offset: 0x1B22750 VA: 0x1B22750
	private void RefreshCDN() { }

	// RVA: 0x1B2714C Offset: 0x1B2714C VA: 0x1B2714C
	private void LoadCDNTexture(UINetworkTexture texture, string url, Action onSuccess) { }

	// RVA: 0x1B27340 Offset: 0x1B27340 VA: 0x1B27340
	private void OnTitleCDNDownloadSuccess() { }

	// RVA: 0x1B273F0 Offset: 0x1B273F0 VA: 0x1B273F0
	private void OnBackgroundCDNDownloadSuccess() { }

	// RVA: 0x1B2725C Offset: 0x1B2725C VA: 0x1B2725C
	private void RefreshBackgroundPresentation() { }

	// RVA: 0x1B228F8 Offset: 0x1B228F8 VA: 0x1B228F8
	private void RefreshTime(ActivityGroupDesc group) { }

	// RVA: 0x1B210D0 Offset: 0x1B210D0 VA: 0x1B210D0
	private void RefreshCardSelection() { }

	// RVA: 0x1B22C30 Offset: 0x1B22C30 VA: 0x1B22C30
	public void ShowMainPageEffects() { }

	// RVA: 0x1B1FCD4 Offset: 0x1B1FCD4 VA: 0x1B1FCD4
	public void HideMainPageEffects() { }

	// RVA: 0x1B257AC Offset: 0x1B257AC VA: 0x1B257AC
	private void PlayRingIntro() { }

	// RVA: 0x1B25CB4 Offset: 0x1B25CB4 VA: 0x1B25CB4
	private void PlayEntryBurst() { }

	// RVA: 0x1B240A8 Offset: 0x1B240A8 VA: 0x1B240A8
	private static void PreloadEffect(VFXCreateHelper helper, bool sync) { }

	// RVA: 0x1B20C60 Offset: 0x1B20C60 VA: 0x1B20C60
	private void RefreshMainPageEffects(bool force = false) { }

	// RVA: 0x1B27488 Offset: 0x1B27488 VA: 0x1B27488
	private bool ShouldShowResidentEffects() { }

	// RVA: 0x1B27540 Offset: 0x1B27540 VA: 0x1B27540
	private static void SetMainPageEffectActive(VFXCreateHelper helper, bool show) { }

	// RVA: 0x1B20560 Offset: 0x1B20560 VA: 0x1B20560
	private void RefreshTurntableVisibility() { }

	// RVA: 0x1B225B0 Offset: 0x1B225B0 VA: 0x1B225B0
	private void RefreshCardEffectVisibility() { }

	// RVA: 0x1B275EC Offset: 0x1B275EC VA: 0x1B275EC
	private void SetTurntableVisible(bool hostVisible, bool inputEnabled) { }

	// RVA: 0x1B1FF9C Offset: 0x1B1FF9C VA: 0x1B1FF9C
	private void ClearContent() { }

	// RVA: 0x1B27694 Offset: 0x1B27694 VA: 0x1B27694
	public void .ctor() { }

	// RVA: 0x1B279A4 Offset: 0x1B279A4 VA: 0x1B279A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B279AC Offset: 0x1B279AC VA: 0x1B279AC
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1B279B4 Offset: 0x1B279B4 VA: 0x1B279B4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1B279BC Offset: 0x1B279BC VA: 0x1B279BC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1B279C4 Offset: 0x1B279C4 VA: 0x1B279C4
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x1B279CC Offset: 0x1B279CC VA: 0x1B279CC
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }

	// RVA: 0x1B279D4 Offset: 0x1B279D4 VA: 0x1B279D4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1B279DC Offset: 0x1B279DC VA: 0x1B279DC
	public void <>iFixBaseProxy_OnVisibilityByPosChanged(bool P0) { }

	// RVA: 0x1B279E4 Offset: 0x1B279E4 VA: 0x1B279E4
	public void <>iFixBaseProxy_OnPopUpWindowListChange(bool P0) { }

	// RVA: 0x1B279EC Offset: 0x1B279EC VA: 0x1B279EC
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x1B279F4 Offset: 0x1B279F4 VA: 0x1B279F4
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EntrancePhase // TypeDefIndex: 15861
{

	// Fields
	public int value__; // 0x0
	public const UIAnniversary10CollectionContentController.EntrancePhase Idle = 0;
	public const UIAnniversary10CollectionContentController.EntrancePhase Video = 1;
	public const UIAnniversary10CollectionContentController.EntrancePhase Cards = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15862
{

	// Fields
	public static readonly UIAnniversary10CollectionContentController.<>c <>9; // 0x0
	public static Func<int, float> <>9__118_0; // 0x8

	// Methods

	// RVA: 0x1B279FC Offset: 0x1B279FC VA: 0x1B279FC
	private static void .cctor() { }

	// RVA: 0x1B27A60 Offset: 0x1B27A60 VA: 0x1B27A60
	public void .ctor() { }

	// RVA: 0x1B27A68 Offset: 0x1B27A68 VA: 0x1B27A68
	internal float <StartCardEntrance>b__118_0(int index) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 15863
{

	// Fields
	public uint selectedId; // 0x10

	// Methods

	// RVA: 0x1B27A70 Offset: 0x1B27A70 VA: 0x1B27A70
	public void .ctor() { }

	// RVA: 0x1B27A78 Offset: 0x1B27A78 VA: 0x1B27A78
	internal bool <Reload>b__0(TenthActivitySysConfigDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 15864
{

	// Fields
	public int itemIndex; // 0x10
	public UIAnniversary10CollectionCardsController content; // 0x18
	public UIAnniversary10CollectionContentController <>4__this; // 0x20
	public Action <>9__2; // 0x28

	// Methods

	// RVA: 0x1B27A9C Offset: 0x1B27A9C VA: 0x1B27A9C
	public void .ctor() { }

	// RVA: 0x1B27AA4 Offset: 0x1B27AA4 VA: 0x1B27AA4
	internal void <OpenItemController>b__0(object data, int index) { }

	// RVA: 0x1B27BF0 Offset: 0x1B27BF0 VA: 0x1B27BF0
	internal void <OpenItemController>b__2() { }

	// RVA: 0x1B27C14 Offset: 0x1B27C14 VA: 0x1B27C14
	internal void <OpenItemController>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass130_0 // TypeDefIndex: 15865
{

	// Fields
	public UIAnniversary10CollectionContentController <>4__this; // 0x10
	public int version; // 0x18
	public Action recordStarted; // 0x20
	public VideoClip clip; // 0x28

	// Methods

	// RVA: 0x1B27C80 Offset: 0x1B27C80 VA: 0x1B27C80
	public void .ctor() { }

	// RVA: 0x1B27C88 Offset: 0x1B27C88 VA: 0x1B27C88
	internal void <BeginEntranceVideo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 15866
{

	// Fields
	public UIStandardTabArrowRemakeController leftTab; // 0x10
	public UIStandardArrowTopTabController topTab; // 0x18

	// Methods

	// RVA: 0x1B27DE8 Offset: 0x1B27DE8 VA: 0x1B27DE8
	public void .ctor() { }

	// RVA: 0x1B27DF0 Offset: 0x1B27DF0 VA: 0x1B27DF0
	internal void <PlayActivityTabInAnimation>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass149_0 // TypeDefIndex: 15867
{

	// Fields
	public UIAnniversary10CollectionContentController <>4__this; // 0x10
	public int index; // 0x18
	public int version; // 0x1C

	// Methods

	// RVA: 0x1B27E20 Offset: 0x1B27E20 VA: 0x1B27E20
	public void .ctor() { }

	// RVA: 0x1B27E28 Offset: 0x1B27E28 VA: 0x1B27E28
	internal void <EnterDetailState>b__0(ETurntableSelectResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PrepareInlineCardEntrance>d__113 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15868
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int version; // 0x20
	public UIAnniversary10CollectionContentController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B27E4C Offset: 0x1B27E4C VA: 0x1B27E4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B27E78 Offset: 0x1B27E78 VA: 0x1B27E78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B27E7C Offset: 0x1B27E7C VA: 0x1B27E7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B28018 Offset: 0x1B28018 VA: 0x1B28018 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B28020 Offset: 0x1B28020 VA: 0x1B28020 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B28060 Offset: 0x1B28060 VA: 0x1B28060 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForEntranceCue>d__125 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15869
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float time; // 0x20
	public int version; // 0x24
	public UIAnniversary10CollectionContentController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B28068 Offset: 0x1B28068 VA: 0x1B28068
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B28094 Offset: 0x1B28094 VA: 0x1B28094 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B28098 Offset: 0x1B28098 VA: 0x1B28098 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B2819C Offset: 0x1B2819C VA: 0x1B2819C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B281A4 Offset: 0x1B281A4 VA: 0x1B281A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B281E4 Offset: 0x1B281E4 VA: 0x1B281E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForEntranceTimeout>d__127 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15870
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float deadline; // 0x20
	public int version; // 0x24
	public UIAnniversary10CollectionContentController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B281EC Offset: 0x1B281EC VA: 0x1B281EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B28218 Offset: 0x1B28218 VA: 0x1B28218 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B2821C Offset: 0x1B2821C VA: 0x1B2821C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B28320 Offset: 0x1B28320 VA: 0x1B28320 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B28328 Offset: 0x1B28328 VA: 0x1B28328 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B28368 Offset: 0x1B28368 VA: 0x1B28368 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForEventOpen>d__93 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15871
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public UIAnniversary10CollectionContentController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B28370 Offset: 0x1B28370 VA: 0x1B28370
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B2839C Offset: 0x1B2839C VA: 0x1B2839C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B283A0 Offset: 0x1B283A0 VA: 0x1B283A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B28498 Offset: 0x1B28498 VA: 0x1B28498 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B284A0 Offset: 0x1B284A0 VA: 0x1B284A0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B284E0 Offset: 0x1B284E0 VA: 0x1B284E0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForStaticFrame>d__128 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15872
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float duration; // 0x20
	public int version; // 0x24
	public UIAnniversary10CollectionContentController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B284E8 Offset: 0x1B284E8 VA: 0x1B284E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B28514 Offset: 0x1B28514 VA: 0x1B28514 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B28518 Offset: 0x1B28518 VA: 0x1B28518 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B28610 Offset: 0x1B28610 VA: 0x1B28610 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B28618 Offset: 0x1B28618 VA: 0x1B28618 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B28658 Offset: 0x1B28658 VA: 0x1B28658 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
