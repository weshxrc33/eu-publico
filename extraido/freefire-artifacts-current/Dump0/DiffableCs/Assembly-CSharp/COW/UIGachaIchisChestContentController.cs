// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisChestContentController : UIGachaContentBase // TypeDefIndex: 17115
{

	// Fields
	private UIGachaIchisChestContentView m_View; // 0x138
	private UIModelIchis m_ModelIchis; // 0x140
	private UIModelBarrage m_ModelBarrage; // 0x148
	private bool m_StickerContentVisible; // 0x150
	private uint m_StickerSession; // 0x154
	private bool m_StickerWasVisible; // 0x158
	private ulong m_StickerPoolId; // 0x160
	private readonly Dictionary<uint, IchisStickerQueue> m_DeferredSelfStickers; // 0x168
	private UIGachaIchisBuyBtnController m_IchisBuyBtnCtrl; // 0x170
	private UIGachaIchisNormalTableController m_TableCtrl; // 0x178
	private UIBarragePanelComponent m_BarragePanelComponent; // 0x180
	private HashSet<int> m_BarrageTypes; // 0x188
	private bool m_BarrageInitialized; // 0x190
	private uint m_CurrentJackPot; // 0x194
	private bool m_HasPoolData; // 0x198
	private bool m_IsPoolDataReady; // 0x199
	private bool m_IsPrimeBlocked; // 0x19A
	private bool m_SwitchPoolAvailable; // 0x19B
	private bool m_TcpEmptyPoolSwitchEntry; // 0x19C
	private uint m_PendingChestId; // 0x1A0
	private uint m_PendingChestSubId; // 0x1A4
	private Coroutine m_OnlineCountCoroutine; // 0x1A8
	private const int SWITCH_FAKE_POOL_COUNT = 3;
	private const int SWITCH_ANIM_SEGMENT_COUNT = 4;
	private const float SWITCH_FAKE_SEGMENT_DURATION = 0.17;
	private const float SWITCH_FINAL_LINEAR_DURATION = 0.085;
	private const float SWITCH_FINAL_DECEL_DURATION = 0.5;
	private const float SWITCH_SLIDE_DISTANCE = 670;
	private const string SWITCH_POOL_SOUND_RES_NAME = "SOUND_UI_GACHA_ICHIS_SWITCHBOARD";
	private UIGachaIchisNormalTableController m_PendingTableCtrl; // 0x1B0
	private bool m_IsSwitchAnimating; // 0x1B8
	private Vector3 m_SwitchAnimAnchorPos; // 0x1BC
	private uint m_SwitchAnimDelayCallID; // 0x1C8
	private int m_SwitchAnimSegmentIndex; // 0x1CC
	private IchisTransitionPoolDisplayData m_SwitchFakePoolDisplayData; // 0x1D0
	private bool m_TableCtrlDisplaysFakePool; // 0x1D8
	private bool m_PendingTableCtrlDisplaysFakePool; // 0x1D9
	private bool m_SwitchAnimFinalPhaseBPending; // 0x1DA
	private uint m_TableBoundChestId; // 0x1DC
	private uint m_TableBoundChestSubId; // 0x1E0
	private static readonly bool USE_CAROUSEL_SWITCH_ANIMATION; // 0x0
	private const float CAROUSEL_SWITCH_SCALE = 0.8;
	private const float CAROUSEL_BOARD_VISUAL_WIDTH = 562;
	private const float CAROUSEL_BOARD_VISUAL_CENTER_X = 116;
	private const float CAROUSEL_BOARD_VISUAL_CENTER_Y = -45;
	private const float CAROUSEL_SLOT_SPACING = 449.6;
	private const float CAROUSEL_SHRINK_DURATION = 0.4;
	private const float CAROUSEL_SEGMENT_DURATION = 0.25;
	private const float CAROUSEL_FINAL_LINEAR_DURATION = 0.1;
	private const float CAROUSEL_FINAL_DECEL_DURATION = 0.35;
	private const float CAROUSEL_HIGHLIGHT_HOLD_DURATION = 0.6;
	private const float CAROUSEL_SIDE_FADE_DURATION = 0.3;
	private const float CAROUSEL_RESTORE_DURATION = 0.4;
	private const int CAROUSEL_BOARD_COUNT = 4;
	private const int CAROUSEL_CENTER_LIST_INDEX = 1;
	private List<UIGachaIchisNormalTableController> m_CarouselBoards; // 0x1E8
	private bool m_IsCarouselAnimating; // 0x1F0
	private int m_CarouselSegmentIndex; // 0x1F4
	private bool m_CarouselFinalPhaseBPending; // 0x1F8
	private Vector3 m_CarouselAnchorPos; // 0x1FC
	private uint m_CarouselDelayCallID; // 0x208
	private uint m_CarouselSlideTickID; // 0x20C
	private float m_CarouselSlideStartTime; // 0x210
	private float m_CarouselSlideDuration; // 0x214
	private bool m_CarouselSlideEaseOut; // 0x218
	private Vector3[] m_CarouselSlideFrom; // 0x220
	private Vector3[] m_CarouselSlideTo; // 0x228
	private UIPanel m_CarouselContainerPanel; // 0x230
	private UIDrawCall.Clipping m_CarouselContainerClipping; // 0x238
	private Vector4 m_CarouselContainerClipRegion; // 0x23C
	private Vector2 m_CarouselContainerClipSoftness; // 0x24C
	private bool m_SwitchPoolRequestInFlight; // 0x254
	private bool m_NextSwitchPoolShouldAnimate; // 0x255
	private bool m_PendingEnterPoolForceCheck; // 0x256
	private static readonly bool USE_FLY_OUT_V3_ANIMATION; // 0x1
	private const int FLY_OUT_V3_PANEL_DEPTH_SPAN = 4;
	private const int FLY_OUT_V3_MIN_DECK_SIZE = 1;
	private const string FLY_OUT_V3_END_ANIM_EVENT = "IchisPoolSwitchEnd";
	private List<UIGachaIchisChestContentController.FlyOutV3Card> m_FlyOutV3Deck; // 0x258
	private List<UIGachaIchisChestContentController.FlyOutV3Card> m_FlyOutV3Recyclable; // 0x260
	private int m_FlyOutV3FlyCount; // 0x268
	private Vector3 m_FlyOutV3AnchorPos; // 0x26C
	private bool m_IsFlyingOutV3; // 0x278
	private IchisPoolSwitchAnimConfig m_FlyOutV3ActiveConfig; // 0x280
	private List<uint> m_FlyOutV3BeatDelayCallIDs; // 0x288
	private List<uint> m_FlyOutV3HideDelayCallIDs; // 0x290
	private uint m_FlyOutV3FinalizeDelayCallID; // 0x298
	private UIGachaIchisNormalTableController m_CarouselRealBoard; // 0x2A0

	// Methods

	// RVA: 0x20A3AF8 Offset: 0x20A3AF8 VA: 0x20A3AF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x20A3BAC Offset: 0x20A3BAC VA: 0x20A3BAC Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x20A3C1C Offset: 0x20A3C1C VA: 0x20A3C1C Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x20A3C84 Offset: 0x20A3C84 VA: 0x20A3C84 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x20A3CF4 Offset: 0x20A3CF4 VA: 0x20A3CF4 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x20A3D5C Offset: 0x20A3D5C VA: 0x20A3D5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20A41B4 Offset: 0x20A41B4 VA: 0x20A41B4
	private void OnTitleBtnClick() { }

	// RVA: 0x20A4274 Offset: 0x20A4274 VA: 0x20A4274 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20A4698 Offset: 0x20A4698 VA: 0x20A4698 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x20A4800 Offset: 0x20A4800 VA: 0x20A4800
	private void InitTableController() { }

	// RVA: 0x20A4A4C Offset: 0x20A4A4C VA: 0x20A4A4C Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x20A4EF0 Offset: 0x20A4EF0 VA: 0x20A4EF0 Slot: 67
	public override void OnHideContent() { }

	// RVA: 0x20A4C00 Offset: 0x20A4C00 VA: 0x20A4C00
	private void StartBarrage() { }

	[IteratorStateMachine]
	// RVA: 0x20A501C Offset: 0x20A501C VA: 0x20A501C
	private IEnumerator InitBarrageLaunchers() { }

	// RVA: 0x20A459C Offset: 0x20A459C VA: 0x20A459C
	private void StopBarrage() { }

	// RVA: 0x20A50F8 Offset: 0x20A50F8 VA: 0x20A50F8
	private BarrageData GetBarrageData(uint rowId) { }

	// RVA: 0x20A5240 Offset: 0x20A5240 VA: 0x20A5240 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x20A6DCC Offset: 0x20A6DCC VA: 0x20A6DCC Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x20A8928 Offset: 0x20A8928 VA: 0x20A8928 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x20A43BC Offset: 0x20A43BC VA: 0x20A43BC
	private void ClearStickers() { }

	// RVA: 0x20A8A0C Offset: 0x20A8A0C VA: 0x20A8A0C
	private void OnDisable() { }

	// RVA: 0x20A7E50 Offset: 0x20A7E50 VA: 0x20A7E50
	private bool CanShowStickers() { }

	// RVA: 0x20A8AB0 Offset: 0x20A8AB0 VA: 0x20A8AB0
	private void Update() { }

	// RVA: 0x20A8EC4 Offset: 0x20A8EC4 VA: 0x20A8EC4
	private Action BuildSelfStickerRewardCloseAction() { }

	// RVA: 0x20A80A4 Offset: 0x20A80A4 VA: 0x20A80A4
	private bool IsBarragePropForCurrentPool(object[] param) { }

	// RVA: 0x20A739C Offset: 0x20A739C VA: 0x20A739C
	private bool IsParamForCurrentPool(object[] param) { }

	// RVA: 0x20A7D08 Offset: 0x20A7D08 VA: 0x20A7D08
	private bool IsAccountParamForCurrentPool(object[] param) { }

	// RVA: 0x20A85B4 Offset: 0x20A85B4 VA: 0x20A85B4
	private bool IsDrawResultParamForCurrentPool(object[] param) { }

	// RVA: 0x20A5B48 Offset: 0x20A5B48 VA: 0x20A5B48
	private void RefreshCDNTitle() { }

	// RVA: 0x20A5D98 Offset: 0x20A5D98 VA: 0x20A5D98
	private void RefreshCountDownLabel() { }

	// RVA: 0x20A602C Offset: 0x20A602C VA: 0x20A602C
	private void RefreshPrimeShowState() { }

	// RVA: 0x20A8FF4 Offset: 0x20A8FF4 VA: 0x20A8FF4
	private void OnPrimeStateChanged() { }

	// RVA: 0x20A6C50 Offset: 0x20A6C50 VA: 0x20A6C50
	private bool CanShowBuyButton() { }

	// RVA: 0x20A63D4 Offset: 0x20A63D4 VA: 0x20A63D4
	private void CheckPrimeEarlyPurchase(uint chestId, uint chestSubId) { }

	// RVA: 0x20A6964 Offset: 0x20A6964 VA: 0x20A6964
	private void RefreshGuaranteedDisplay(uint chestId, uint chestSubId) { }

	// RVA: 0x20A910C Offset: 0x20A910C VA: 0x20A910C
	private Action BuildForceSwitchAction(CSSwitchSharedGachaPoolReq.SwitchType switchType, bool recheckForceReasonOnClose) { }

	// RVA: 0x20A6CF8 Offset: 0x20A6CF8 VA: 0x20A6CF8
	private void TryShowEnterPoolForceSwitch(uint chestId, uint chestSubId) { }

	// RVA: 0x20A9234 Offset: 0x20A9234 VA: 0x20A9234
	private void ShowForceSwitchPopup(Action onClose) { }

	// RVA: 0x20A4C90 Offset: 0x20A4C90 VA: 0x20A4C90
	private void RefreshSwitchPoolState() { }

	// RVA: 0x20A7950 Offset: 0x20A7950 VA: 0x20A7950
	private void RefreshTcpEmptyPoolSwitchEntry(UIModelIchis.PoolDataUpdateSource source) { }

	// RVA: 0x20A56FC Offset: 0x20A56FC VA: 0x20A56FC
	private void SetTcpEmptyPoolSwitchEntry(bool active) { }

	// RVA: 0x20A9444 Offset: 0x20A9444 VA: 0x20A9444
	private void RefreshSwitchPoolButtonVisibility() { }

	// RVA: 0x20A688C Offset: 0x20A688C VA: 0x20A688C
	private void HideSwitchPoolUI() { }

	// RVA: 0x20A951C Offset: 0x20A951C VA: 0x20A951C
	public void OnSwitchPoolBtnClick() { }

	// RVA: 0x20A9E88 Offset: 0x20A9E88 VA: 0x20A9E88
	private void OnSwitchPoolComplete(bool showSwitchCooldownCountdown = false) { }

	// RVA: 0x20A9FE0 Offset: 0x20A9FE0 VA: 0x20A9FE0
	private void ResetPreviewToConfiguredChestModel() { }

	// RVA: 0x20AA2B8 Offset: 0x20AA2B8 VA: 0x20AA2B8
	private void BeginPoolFlyOutAnimationV3() { }

	// RVA: 0x20AAEDC Offset: 0x20AAEDC VA: 0x20AAEDC
	private IchisPoolSwitchAnimConfig GetFlyOutV3Config() { }

	// RVA: 0x20AA338 Offset: 0x20AA338 VA: 0x20AA338
	private bool TryBeginPoolFlyOutAnimationV3() { }

	// RVA: 0x20AB330 Offset: 0x20AB330 VA: 0x20AB330
	private UIGachaIchisChestContentController.FlyOutV3Card WrapExistingTableAsFlyOutV3Card() { }

	// RVA: 0x20AB928 Offset: 0x20AB928 VA: 0x20AB928
	private UIGachaIchisChestContentController.FlyOutV3Card CreateFlyOutV3Card() { }

	// RVA: 0x20ABAE8 Offset: 0x20ABAE8 VA: 0x20ABAE8
	private UIGachaIchisChestContentController.FlyOutV3Card TakeRecyclableOrCreateFlyOutV3Card() { }

	// RVA: 0x20AB738 Offset: 0x20AB738 VA: 0x20AB738
	private void SetupFlyOutV3Card(UIGachaIchisChestContentController.FlyOutV3Card card, int logicalIndex, bool keepCurrentData, bool useRealPool) { }

	// RVA: 0x20ABE98 Offset: 0x20ABE98 VA: 0x20ABE98
	private void RefreshFlyOutV3DeckDepth() { }

	// RVA: 0x20AB450 Offset: 0x20AB450 VA: 0x20AB450
	private void AbortFlyOutV3Setup() { }

	// RVA: 0x20AA7EC Offset: 0x20AA7EC VA: 0x20AA7EC
	private void ScheduleFlyOutV3Beats() { }

	// RVA: 0x20AC008 Offset: 0x20AC008 VA: 0x20AC008
	private void OnFlyOutV3Beat(int beatIndex) { }

	// RVA: 0x20AC4F8 Offset: 0x20AC4F8 VA: 0x20AC4F8
	private void OnFlyOutV3AnimEvent(string data) { }

	// RVA: 0x20AC620 Offset: 0x20AC620 VA: 0x20AC620
	private void RecycleFlyOutV3OthersExceptRealPool() { }

	// RVA: 0x20AC2C0 Offset: 0x20AC2C0 VA: 0x20AC2C0
	private void ScheduleFlyOutV3BottomRecycle(float delay) { }

	// RVA: 0x20ACBB8 Offset: 0x20ACBB8 VA: 0x20ACBB8
	private void RecycleFlyOutV3Bottom() { }

	// RVA: 0x20AC990 Offset: 0x20AC990 VA: 0x20AC990
	private void RecycleFlyOutV3Card(UIGachaIchisChestContentController.FlyOutV3Card card) { }

	// RVA: 0x20ACCD0 Offset: 0x20ACCD0 VA: 0x20ACCD0
	private void OnFlyOutV3FinishTimeReached() { }

	// RVA: 0x20ACD50 Offset: 0x20ACD50 VA: 0x20ACD50
	private void EnsureFlyOutV3AnimationFinalized() { }

	// RVA: 0x20AAFA0 Offset: 0x20AAFA0 VA: 0x20AAFA0
	private void FinalizeFlyOutV3Animation(bool interrupted) { }

	// RVA: 0x20AC784 Offset: 0x20AC784 VA: 0x20AC784
	private UIGachaIchisChestContentController.FlyOutV3Card FindFlyOutV3Survivor() { }

	// RVA: 0x20ACF28 Offset: 0x20ACF28 VA: 0x20ACF28
	private void CloseFlyOutV3CardsExcept(UIGachaIchisNormalTableController survivor) { }

	// RVA: 0x20ACFA8 Offset: 0x20ACFA8 VA: 0x20ACFA8
	private void CloseFlyOutV3CardList(List<UIGachaIchisChestContentController.FlyOutV3Card> cards, UIGachaIchisNormalTableController survivor) { }

	// RVA: 0x20ACDCC Offset: 0x20ACDCC VA: 0x20ACDCC
	private void CancelDelayCallList(List<uint> ids) { }

	// RVA: 0x20AD1B0 Offset: 0x20AD1B0 VA: 0x20AD1B0
	public void DebugTriggerPoolFlyOutV3Animation() { }

	// RVA: 0x20A64B0 Offset: 0x20A64B0 VA: 0x20A64B0
	private void RefreshPoolItemsDisplay() { }

	// RVA: 0x20A667C Offset: 0x20A667C VA: 0x20A667C
	private void RefreshTierRemainingDisplay() { }

	// RVA: 0x20A6754 Offset: 0x20A6754 VA: 0x20A6754
	private void RefreshAccountCountDisplay() { }

	// RVA: 0x20A76D0 Offset: 0x20A76D0 VA: 0x20A76D0
	private bool RefreshChangedPoolItemsDisplay(object[] param) { }

	// RVA: 0x20A7814 Offset: 0x20A7814 VA: 0x20A7814
	private bool TryRefreshAllItemsInPlaceForTcpDraw(UIModelIchis.PoolDataUpdateSource poolUpdateSource) { }

	// RVA: 0x20A7C58 Offset: 0x20A7C58 VA: 0x20A7C58
	private static uint[] GetChangedPoolItemIds(object[] param) { }

	// RVA: 0x20A8444 Offset: 0x20A8444 VA: 0x20A8444
	private void OnSwitchPoolFailed() { }

	// RVA: 0x20A81F8 Offset: 0x20A81F8 VA: 0x20A81F8
	private void OnPoolSwitched() { }

	// RVA: 0x20AD3D8 Offset: 0x20AD3D8 VA: 0x20AD3D8
	private void BeginPoolSwitchAnimation() { }

	// RVA: 0x20AA634 Offset: 0x20AA634 VA: 0x20AA634
	private void PlaySwitchPoolSound() { }

	// RVA: 0x20AD458 Offset: 0x20AD458 VA: 0x20AD458
	private bool TryBeginChainedPoolSwitchAnimation() { }

	// RVA: 0x20AD6E8 Offset: 0x20AD6E8 VA: 0x20AD6E8
	private void PlayNextSwitchAnimationSegment() { }

	// RVA: 0x20ABBE8 Offset: 0x20ABBE8 VA: 0x20ABBE8
	private void BindSwitchTable(UIGachaIchisNormalTableController table, bool useRealPool) { }

	// RVA: 0x20ADDD0 Offset: 0x20ADDD0 VA: 0x20ADDD0
	private void RefreshSwitchFakeTableIfNeeded(UIGachaIchisNormalTableController table) { }

	// RVA: 0x20ADFA0 Offset: 0x20ADFA0 VA: 0x20ADFA0
	private IchisTransitionPoolDisplayData BuildSwitchFakePoolDisplayData() { }

	// RVA: 0x20AE030 Offset: 0x20AE030 VA: 0x20AE030
	private bool GetSwitchTableFakeFlag(UIGachaIchisNormalTableController table) { }

	// RVA: 0x20ADE5C Offset: 0x20ADE5C VA: 0x20ADE5C
	private void SetSwitchTableFakeFlag(UIGachaIchisNormalTableController table, bool isFakePool) { }

	// RVA: 0x20AE178 Offset: 0x20AE178 VA: 0x20AE178
	private void OnSwitchAnimEnd() { }

	// RVA: 0x20AE490 Offset: 0x20AE490 VA: 0x20AE490
	private void CompleteSwitchAnimationSegment() { }

	// RVA: 0x20AE894 Offset: 0x20AE894 VA: 0x20AE894
	private void EnsureSwitchAnimationFinalized() { }

	// RVA: 0x20A4468 Offset: 0x20A4468 VA: 0x20A4468
	private void EnsurePoolSwitchAnimationsFinalized() { }

	// RVA: 0x20ADB04 Offset: 0x20ADB04 VA: 0x20ADB04
	private void FinalizeSwitchAnimation() { }

	// RVA: 0x20AE75C Offset: 0x20AE75C VA: 0x20AE75C
	private void KillSlideTween(UIGachaIchisNormalTableController ctrl) { }

	// RVA: 0x20AD358 Offset: 0x20AD358 VA: 0x20AD358
	private void BeginPoolCarouselSwitchAnimation() { }

	// RVA: 0x20AE988 Offset: 0x20AE988 VA: 0x20AE988
	private bool TryBeginCarouselSwitchAnimation() { }

	// RVA: 0x20AF8D0 Offset: 0x20AF8D0 VA: 0x20AF8D0
	private UIGachaIchisNormalTableController CreateCarouselBoard(int parkSlot) { }

	// RVA: 0x20AFE2C Offset: 0x20AFE2C VA: 0x20AFE2C
	private Vector3 GetCarouselCenterPos(float scale) { }

	// RVA: 0x20AFD2C Offset: 0x20AFD2C VA: 0x20AFD2C
	private Vector3 GetCarouselSlotPos(int slot) { }

	// RVA: 0x20AFAE8 Offset: 0x20AFAE8 VA: 0x20AFAE8
	private void ApplyCarouselBoardClipWindow(UIGachaIchisNormalTableController board) { }

	// RVA: 0x20AFEE0 Offset: 0x20AFEE0 VA: 0x20AFEE0
	private void UpdateCarouselBoardClipOffset(UIGachaIchisNormalTableController board) { }

	// RVA: 0x20AFC50 Offset: 0x20AFC50 VA: 0x20AFC50
	private void SuspendCarouselContainerClip() { }

	// RVA: 0x20B0030 Offset: 0x20B0030 VA: 0x20B0030
	private void RestoreCarouselContainerClip() { }

	// RVA: 0x20AF25C Offset: 0x20AF25C VA: 0x20AF25C
	private void PlayCarouselShrinkPhase() { }

	// RVA: 0x20B0158 Offset: 0x20B0158 VA: 0x20B0158
	private void OnCarouselShrinkEnd() { }

	// RVA: 0x20B01D8 Offset: 0x20B01D8 VA: 0x20B01D8
	private void SnapCarouselBoardsToSlots() { }

	// RVA: 0x20B0398 Offset: 0x20B0398 VA: 0x20B0398
	private void PlayNextCarouselSegment() { }

	// RVA: 0x20B07B4 Offset: 0x20B07B4 VA: 0x20B07B4
	private void OnCarouselSegmentEnd() { }

	// RVA: 0x20B0650 Offset: 0x20B0650 VA: 0x20B0650
	private void StartCarouselSlide(float duration, bool easeOut) { }

	// RVA: 0x20B0BC4 Offset: 0x20B0BC4 VA: 0x20B0BC4
	private void StopCarouselSlideTick() { }

	// RVA: 0x20B0C80 Offset: 0x20B0C80 VA: 0x20B0C80
	private void OnCarouselSlideTick() { }

	// RVA: 0x20B0934 Offset: 0x20B0934 VA: 0x20B0934
	private void CompleteCarouselSegment() { }

	// RVA: 0x20B0F70 Offset: 0x20B0F70 VA: 0x20B0F70
	private void PlayCarouselHighlightPhase() { }

	// RVA: 0x20B1130 Offset: 0x20B1130 VA: 0x20B1130
	private void OnCarouselHighlightHoldEnd() { }

	// RVA: 0x20B15D8 Offset: 0x20B15D8 VA: 0x20B15D8
	private void OnCarouselRestoreEnd() { }

	// RVA: 0x20AE90C Offset: 0x20AE90C VA: 0x20AE90C
	private void EnsureCarouselSwitchAnimationFinalized() { }

	// RVA: 0x20AF4CC Offset: 0x20AF4CC VA: 0x20AF4CC
	private void FinishCarouselSwitchAnimation(bool interrupted) { }

	// RVA: 0x20A86FC Offset: 0x20A86FC VA: 0x20A86FC
	private void OnDrawResult() { }

	// RVA: 0x20B1654 Offset: 0x20B1654 VA: 0x20B1654
	private void HandleDrawStatusFanOut() { }

	// RVA: 0x20B1730 Offset: 0x20B1730 VA: 0x20B1730
	private void PlayDrawAnimAndReward(ESharedGacha.DrawStatus status) { }

	// RVA: 0x20B1A58 Offset: 0x20B1A58 VA: 0x20B1A58
	private void ResetBuyBtnAfterDraw() { }

	// RVA: 0x20B1B38 Offset: 0x20B1B38 VA: 0x20B1B38
	private void OnDrawAnimEnd(ESharedGacha.DrawStatus status) { }

	// RVA: 0x20B1BAC Offset: 0x20B1BAC VA: 0x20B1BAC
	private void ShowIchisRewardWnd(ESharedGacha.DrawStatus status) { }

	// RVA: 0x20B2268 Offset: 0x20B2268 VA: 0x20B2268
	private List<CommonRewardItemInfo> BuildIchisCongratulationsList(List<CommonRewardItemInfo> rewardInfoList, List<ExchangedAward> awards) { }

	// RVA: 0x20B2094 Offset: 0x20B2094 VA: 0x20B2094
	private uint GetIchisAwardSourceItemId(ExchangedAward award, CommonRewardItemInfo info) { }

	// RVA: 0x20B2158 Offset: 0x20B2158 VA: 0x20B2158
	private void ApplyIchisAutoOpenSourceTag(CommonRewardItemInfo info, ExchangedAward award) { }

	// RVA: 0x20B26E8 Offset: 0x20B26E8 VA: 0x20B26E8
	private CommonRewardItemInfo BuildIchisCongratulationsInfo(CommonRewardItemInfo info, uint itemId) { }

	// RVA: 0x20B2660 Offset: 0x20B2660 VA: 0x20B2660
	private void PlayIchisCongratulations(List<CommonRewardItemInfo> showCongratulationsList, Action onComplete) { }

	// RVA: 0x20B2888 Offset: 0x20B2888 VA: 0x20B2888
	private void PlayIchisCongratulationsAt(List<CommonRewardItemInfo> showCongratulationsList, int index, Action onComplete) { }

	// RVA: 0x20B2C64 Offset: 0x20B2C64 VA: 0x20B2C64
	private void OpenIchisRewardWnd(List<CommonRewardItemInfo> rewardInfoList, List<IchisBarrageData> selfBarrageData, ESharedGacha.DrawStatus status, Action onStickerRewardClose) { }

	// RVA: 0x20B3124 Offset: 0x20B3124 VA: 0x20B3124
	private Action BuildPostRewardCloseAction(ESharedGacha.DrawStatus status) { }

	// RVA: 0x20B3740 Offset: 0x20B3740 VA: 0x20B3740
	private void ShowDrawPartialPopup(Action onClose) { }

	// RVA: 0x20B330C Offset: 0x20B330C VA: 0x20B330C
	private bool TryEnableIchisContinueDraw(UICommonRewardWndController ctrl, ELottery.LotteryType drawType) { }

	// RVA: 0x20B3A68 Offset: 0x20B3A68 VA: 0x20B3A68
	private UIGachaBuyBtnController.BuyBtnState ResolveIchisAwareOneBuyBtnState() { }

	// RVA: 0x20B394C Offset: 0x20B394C VA: 0x20B394C
	private UIGachaBuyBtnController.BuyBtnState ResolveIchisAwareTenBuyBtnState() { }

	// RVA: 0x20B3D78 Offset: 0x20B3D78 VA: 0x20B3D78
	private uint ResolveIchisCurrencyPrice(UIModelGacha.GachaDrawType dType) { }

	// RVA: 0x20B3B5C Offset: 0x20B3B5C VA: 0x20B3B5C
	private string ResolveIchisRepurchaseLabel(UIModelGacha.GachaDrawType dType) { }

	// RVA: 0x20A87D4 Offset: 0x20A87D4 VA: 0x20A87D4
	private void OnDrawFailed() { }

	// RVA: 0x20A4DE8 Offset: 0x20A4DE8 VA: 0x20A4DE8
	private void StartOnlineCountPolling() { }

	// RVA: 0x20A4610 Offset: 0x20A4610 VA: 0x20A4610
	private void StopOnlineCountPolling() { }

	[IteratorStateMachine]
	// RVA: 0x20B3EE8 Offset: 0x20B3EE8 VA: 0x20B3EE8
	private IEnumerator OnlineCountPollingLoop() { }

	// RVA: 0x20A88C0 Offset: 0x20A88C0 VA: 0x20A88C0
	private void RefreshOnlineCountDisplay() { }

	// RVA: 0x20B3FC4 Offset: 0x20B3FC4 VA: 0x20B3FC4
	public void .ctor() { }

	// RVA: 0x20B41E0 Offset: 0x20B41E0 VA: 0x20B41E0
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x20B4230 Offset: 0x20B4230 VA: 0x20B4230
	private void <RefreshCDNTitle>b__102_0() { }

	[CompilerGenerated]
	// RVA: 0x20B42D8 Offset: 0x20B42D8 VA: 0x20B42D8
	private void <RefreshCountDownLabel>b__103_0() { }

	[CompilerGenerated]
	// RVA: 0x20B4370 Offset: 0x20B4370 VA: 0x20B4370
	private void <BuildPostRewardCloseAction>b__218_1() { }

	[CompilerGenerated]
	// RVA: 0x20B43A0 Offset: 0x20B43A0 VA: 0x20B43A0
	private void <BuildPostRewardCloseAction>b__218_2() { }

	// RVA: 0x20B43D0 Offset: 0x20B43D0 VA: 0x20B43D0
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x20B43D8 Offset: 0x20B43D8 VA: 0x20B43D8
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x20B43E0 Offset: 0x20B43E0 VA: 0x20B43E0
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x20B43E8 Offset: 0x20B43E8 VA: 0x20B43E8
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x20B43F0 Offset: 0x20B43F0 VA: 0x20B43F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20B43F8 Offset: 0x20B43F8 VA: 0x20B43F8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x20B4400 Offset: 0x20B4400 VA: 0x20B4400
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x20B4408 Offset: 0x20B4408 VA: 0x20B4408
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x20B4410 Offset: 0x20B4410 VA: 0x20B4410
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x20B4418 Offset: 0x20B4418 VA: 0x20B4418
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FlyOutV3Card // TypeDefIndex: 17102
{

	// Fields
	public UIGachaIchisNormalTableController Ctrl; // 0x10
	public int LogicalIndex; // 0x18
	public int AppliedDepthOffset; // 0x1C

	// Methods

	// RVA: 0x20AB920 Offset: 0x20AB920 VA: 0x20AB920
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17103
{

	// Fields
	public static readonly UIGachaIchisChestContentController.<>c <>9; // 0x0
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__210_0; // 0x8

	// Methods

	// RVA: 0x20B4420 Offset: 0x20B4420 VA: 0x20B4420
	private static void .cctor() { }

	// RVA: 0x20B4484 Offset: 0x20B4484 VA: 0x20B4484
	public void .ctor() { }

	// RVA: 0x20B448C Offset: 0x20B448C VA: 0x20B448C
	internal CommonRewardItemInfo <ShowIchisRewardWnd>b__210_0(ExchangedAward item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 17104
{

	// Fields
	public bool recheckForceReasonOnClose; // 0x10
	public UIGachaIchisChestContentController <>4__this; // 0x18
	public uint chestId; // 0x20
	public uint chestSubId; // 0x24
	public CSSwitchSharedGachaPoolReq.SwitchType switchType; // 0x28

	// Methods

	// RVA: 0x20A922C Offset: 0x20A922C VA: 0x20A922C
	public void .ctor() { }

	// RVA: 0x20B4498 Offset: 0x20B4498 VA: 0x20B4498
	internal void <BuildForceSwitchAction>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass143_0 // TypeDefIndex: 17105
{

	// Fields
	public int slot; // 0x10
	public int beatIndex; // 0x14
	public UIGachaIchisChestContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x20AC000 Offset: 0x20AC000 VA: 0x20AC000
	public void .ctor() { }

	// RVA: 0x20B4518 Offset: 0x20B4518 VA: 0x20B4518
	internal void <ScheduleFlyOutV3Beats>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 17106
{

	// Fields
	public int slot; // 0x10
	public UIGachaIchisChestContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x20ACBB0 Offset: 0x20ACBB0 VA: 0x20ACBB0
	public void .ctor() { }

	// RVA: 0x20B45A8 Offset: 0x20B45A8 VA: 0x20B45A8
	internal void <ScheduleFlyOutV3BottomRecycle>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass207_0 // TypeDefIndex: 17107
{

	// Fields
	public UIGachaIchisChestContentController <>4__this; // 0x10
	public ESharedGacha.DrawStatus capturedStatus; // 0x18

	// Methods

	// RVA: 0x20B1B30 Offset: 0x20B1B30 VA: 0x20B1B30
	public void .ctor() { }

	// RVA: 0x20B4634 Offset: 0x20B4634 VA: 0x20B4634
	internal void <PlayDrawAnimAndReward>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass210_0 // TypeDefIndex: 17108
{

	// Fields
	public UIGachaIchisChestContentController <>4__this; // 0x10
	public List<CommonRewardItemInfo> rewardInfoList; // 0x18
	public List<IchisBarrageData> selfBarrageData; // 0x20
	public ESharedGacha.DrawStatus status; // 0x28
	public Action onStickerRewardClose; // 0x30

	// Methods

	// RVA: 0x20B208C Offset: 0x20B208C VA: 0x20B208C
	public void .ctor() { }

	// RVA: 0x20B46AC Offset: 0x20B46AC VA: 0x20B46AC
	internal void <ShowIchisRewardWnd>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass216_0 // TypeDefIndex: 17109
{

	// Fields
	public UIGachaIchisChestContentController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18
	public int index; // 0x20
	public Action onComplete; // 0x28

	// Methods

	// RVA: 0x20B2C5C Offset: 0x20B2C5C VA: 0x20B2C5C
	public void .ctor() { }

	// RVA: 0x20B46D4 Offset: 0x20B46D4 VA: 0x20B46D4
	internal void <PlayIchisCongratulationsAt>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass217_0 // TypeDefIndex: 17110
{

	// Fields
	public UIGachaIchisChestContentController <>4__this; // 0x10
	public List<IchisBarrageData> selfBarrageData; // 0x18

	// Methods

	// RVA: 0x20B311C Offset: 0x20B311C VA: 0x20B311C
	public void .ctor() { }

	// RVA: 0x20B4700 Offset: 0x20B4700 VA: 0x20B4700
	internal void <OpenIchisRewardWnd>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass218_0 // TypeDefIndex: 17111
{

	// Fields
	public Action onSwitch; // 0x10
	public UIGachaIchisChestContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x20B3738 Offset: 0x20B3738 VA: 0x20B3738
	public void .ctor() { }

	// RVA: 0x20B4730 Offset: 0x20B4730 VA: 0x20B4730
	internal void <BuildPostRewardCloseAction>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 17112
{

	// Fields
	public bool consumed; // 0x10
	public UIGachaIchisChestContentController <>4__this; // 0x18
	public uint session; // 0x20
	public List<IchisStickerData> snapshot; // 0x28

	// Methods

	// RVA: 0x20A8FEC Offset: 0x20A8FEC VA: 0x20A8FEC
	public void .ctor() { }

	// RVA: 0x20B4750 Offset: 0x20B4750 VA: 0x20B4750
	internal void <BuildSelfStickerRewardCloseAction>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitBarrageLaunchers>d__87 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17113
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaIchisChestContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x20A50CC Offset: 0x20A50CC VA: 0x20A50CC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x20B4A18 Offset: 0x20B4A18 VA: 0x20B4A18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x20B4A1C Offset: 0x20B4A1C VA: 0x20B4A1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x20B4D4C Offset: 0x20B4D4C VA: 0x20B4D4C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x20B4D54 Offset: 0x20B4D54 VA: 0x20B4D54 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x20B4D94 Offset: 0x20B4D94 VA: 0x20B4D94 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnlineCountPollingLoop>d__228 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17114
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaIchisChestContentController <>4__this; // 0x20
	private WaitForSeconds <wait>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x20B3F98 Offset: 0x20B3F98 VA: 0x20B3F98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x20B4D9C Offset: 0x20B4D9C VA: 0x20B4D9C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x20B4DA0 Offset: 0x20B4DA0 VA: 0x20B4DA0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x20B4E94 Offset: 0x20B4E94 VA: 0x20B4E94 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x20B4E9C Offset: 0x20B4E9C VA: 0x20B4E9C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x20B4EDC Offset: 0x20B4EDC VA: 0x20B4EDC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
