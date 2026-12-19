// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNormalTableController : UIBaseController // TypeDefIndex: 17131
{

	// Fields
	private UIGachaIchisNormalTableView m_View; // 0xB0
	private UIGachaIchisTableBaseView m_BaseView; // 0xB8
	private UIModelIchis m_ModelIchis; // 0xC0
	private UIModelFriends m_ModelFriends; // 0xC8
	private uint m_JackPot; // 0xD0
	private uint m_ChestId; // 0xD4
	private uint m_ChestSubId; // 0xD8
	private List<IchisTableRowData> m_RowDataList; // 0xE0
	private Action m_OnSwitchPoolClick; // 0xE8
	private Action m_OnSwitchCooldownFinished; // 0xF0
	private bool m_PendingQualificationVFX; // 0xF8
	private bool m_MaskPoolCounts; // 0xF9
	private bool m_UseStaticDefaultAvatars; // 0xFA
	private bool m_DisableCodeDrivenEffects; // 0xFB
	private bool m_TableInteractionEnabled; // 0xFC
	private bool m_ShowTcpEmptyPoolSwitchEntry; // 0xFD
	private UIGachaIchisNormalKellyTipsController m_TcpEmptyPoolKellyTipsCtrl; // 0x100
	private IchisKellyTipsMode m_CurrentKellyTipsMode; // 0x108
	private const float SWITCH_COOLDOWN_COUNTDOWN_AUTO_SHOW_DURATION = 10;
	private bool m_ShowCDCountDown; // 0x10C
	private bool m_InCDState; // 0x10D
	private uint m_SwitchCooldownAutoHideDelayCallID; // 0x110
	private List<UIGachaIchisNoramlQualityBlockItemController> m_TierBackplateCtrls; // 0x118
	private List<UIGachaIchisNormalTableController.TierBackplateGroup> m_TierBackplateGroups; // 0x120
	private List<UIGachaIchisLeftPrizeNumberItemController> m_NumberItems; // 0x128
	private int m_LastPrizesLeft; // 0x130
	private int m_TotalCapacity; // 0x134
	private bool m_PrizesLeftRolling; // 0x138
	private int m_PendingPrizesLeft; // 0x13C
	private uint m_PrizesLeftRollEndDelayCallID; // 0x140
	private const int MAX_CAROUSEL_ITEM = 3;
	private const float CAROUSEL_INTERVAL = 0.65;
	private const float CAROUSEL_SLIDE_DURATION = 0.65;
	private const float CAROUSEL_SLOT_SPACING = 50;
	private const int CAROUSEL_SLOT_DEPTH_STEP = 10;
	private const int CAROUSEL_SLOT_DEPTH_BASE = 1;
	private const string MASKED_COUNT_TEXT = "?";
	private const string MASKED_ACCOUNT_COUNT_TEXT = "???";
	private static readonly Vector3 TCP_EMPTY_POOL_TIPS_LOCAL_POSITION; // 0x0
	private List<UIGachaIchisCarouselHeadPicItemController> m_CarouselItems; // 0x148
	private List<TweenPosition> m_CarouselTweens; // 0x150
	private List<TweenAlpha> m_CarouselAlphaTweens; // 0x158
	private List<ulong> m_CarouselAccountIds; // 0x160
	private int m_CarouselCursor; // 0x168
	private uint m_CarouselTickDelayCallID; // 0x16C
	private uint m_CarouselSlideEndDelayCallID; // 0x170
	private static readonly Vector2 WHOLE_ROW_SIZE; // 0xC
	private static readonly Vector2 WHOLE_ROW_MULTI_SIZE; // 0x14
	private static readonly Vector2 S_TIER_SPECIAL_ROW_SIZE; // 0x1C
	private static readonly UITable2.Margin DEFAULT_ROW_MARGIN; // 0x28
	private const string SCALE_UP_CLIP_NAME_KEY = "MainScale1";
	private const string SCALE_DOWN_CLIP_NAME_KEY = "MainScale2";
	private const string FLY_CLIP_NAME_KEY = "Main1";
	private bool m_SwitchDepthBaseCached; // 0x174
	private int m_SwitchRootBaseDepth; // 0x178
	private int m_SwitchMidBaseDepth; // 0x17C
	private int m_SwitchPrizeBaseDepth; // 0x180

	// Methods

	// RVA: 0x20C74B4 Offset: 0x20C74B4 VA: 0x20C74B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x20C7568 Offset: 0x20C7568 VA: 0x20C7568 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20C8260 Offset: 0x20C8260 VA: 0x20C8260 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20C8FA4 Offset: 0x20C8FA4 VA: 0x20C8FA4
	private void OnChangePoolBtnClick() { }

	// RVA: 0x20C9800 Offset: 0x20C9800 VA: 0x20C9800
	private void OnSwitchPoolConfirmed() { }

	// RVA: 0x20C9974 Offset: 0x20C9974 VA: 0x20C9974
	private void OnPrizeLeftBtnClick() { }

	// RVA: 0x20C9CB4 Offset: 0x20C9CB4 VA: 0x20C9CB4
	private void OnCarouselBtnClick() { }

	// RVA: 0x20C99EC Offset: 0x20C99EC VA: 0x20C99EC
	private void OpenIchisOverviewPopup() { }

	// RVA: 0x20C7B04 Offset: 0x20C7B04 VA: 0x20C7B04
	private void InitTable2Templates() { }

	// RVA: 0x20C9EC4 Offset: 0x20C9EC4 VA: 0x20C9EC4
	public void SetJackPot(uint jackPot) { }

	// RVA: 0x20C9F2C Offset: 0x20C9F2C VA: 0x20C9F2C
	public void PlayStickers(List<IchisStickerData> stickers) { }

	// RVA: 0x20CA0AC Offset: 0x20CA0AC VA: 0x20CA0AC
	public void SetChestIds(uint chestId, uint chestSubId) { }

	// RVA: 0x20CA888 Offset: 0x20CA888 VA: 0x20CA888
	public void OnPoolSwitchedReset() { }

	// RVA: 0x20CA8F0 Offset: 0x20CA8F0 VA: 0x20CA8F0
	public void SetSwitchPoolClickCallback(Action callback) { }

	// RVA: 0x20CA960 Offset: 0x20CA960 VA: 0x20CA960
	public void SetSwitchCooldownFinishedCallback(Action callback) { }

	// RVA: 0x20CA9D0 Offset: 0x20CA9D0 VA: 0x20CA9D0
	public void ShowSwitchCooldownCountdownTemporarily() { }

	// RVA: 0x20CAD84 Offset: 0x20CAD84 VA: 0x20CAD84
	public void SetTcpEmptyPoolSwitchEntry(bool show) { }

	// RVA: 0x20C9778 Offset: 0x20C9778 VA: 0x20C9778
	public bool IsTcpEmptyPoolSwitchEntryActive() { }

	// RVA: 0x20CBA80 Offset: 0x20CBA80 VA: 0x20CBA80
	public void SetTableInteractionEnabled(bool enabled) { }

	[IDTag(3)]
	// RVA: 0x20CBE3C Offset: 0x20CBE3C VA: 0x20CBE3C
	public bool PlayTableTweenPosition(Vector3 from, Vector3 to) { }

	[IDTag(2)]
	// RVA: 0x20CBF0C Offset: 0x20CBF0C VA: 0x20CBF0C
	public bool PlayTableTweenPosition(Vector3 from, Vector3 to, float duration) { }

	[IDTag(1)]
	// RVA: 0x20CC068 Offset: 0x20CC068 VA: 0x20CC068
	public bool PlayTableTweenPosition(Vector3 from, Vector3 to, float duration, UITweener.Method method) { }

	[IDTag(0)]
	// RVA: 0x20CC15C Offset: 0x20CC15C VA: 0x20CC15C
	public bool PlayTableTweenPosition(Vector3 from, Vector3 to, float duration, UITweener.Method method, EventDelegate.Callback onFinished) { }

	// RVA: 0x20C8520 Offset: 0x20C8520 VA: 0x20C8520
	public void StopTableTweenPosition() { }

	// RVA: 0x20CC4A8 Offset: 0x20CC4A8 VA: 0x20CC4A8
	private AnimationState GetStartAnimState() { }

	// RVA: 0x20CC974 Offset: 0x20CC974 VA: 0x20CC974
	private AnimationState GetEndAnimState() { }

	// RVA: 0x20CCA00 Offset: 0x20CCA00 VA: 0x20CCA00
	private AnimationState GetFlyAnimState() { }

	// RVA: 0x20CC534 Offset: 0x20CC534 VA: 0x20CC534
	private AnimationState GetMainAnimStateByNameKey(string nameKey) { }

	// RVA: 0x20CCA8C Offset: 0x20CCA8C VA: 0x20CCA8C
	public void DisableInUIFX() { }

	// RVA: 0x20CCBA0 Offset: 0x20CCBA0 VA: 0x20CCBA0
	public void EnableInUIFX() { }

	// RVA: 0x20CCCB4 Offset: 0x20CCCB4 VA: 0x20CCCB4
	public void DisableDefaultMainAnimAutoPlay() { }

	// RVA: 0x20CCDA0 Offset: 0x20CCDA0 VA: 0x20CCDA0
	public void RestoreDefaultMainAnimAutoPlay() { }

	// RVA: 0x20CCE8C Offset: 0x20CCE8C VA: 0x20CCE8C
	public bool PlayStartAnim(float speed) { }

	// RVA: 0x20CD154 Offset: 0x20CD154 VA: 0x20CD154
	public bool PlayEndAnim(float speed) { }

	// RVA: 0x20CD23C Offset: 0x20CD23C VA: 0x20CD23C
	public bool PlayFlyAnim(float speed) { }

	// RVA: 0x20CCF74 Offset: 0x20CCF74 VA: 0x20CCF74
	private bool PlaySwitchClip(AnimationState state, float speed) { }

	// RVA: 0x20CD324 Offset: 0x20CD324 VA: 0x20CD324
	public void StopAllSwitchAnims() { }

	// RVA: 0x20CD524 Offset: 0x20CD524 VA: 0x20CD524
	private void StopSwitchClip(AnimationState state) { }

	// RVA: 0x20CD694 Offset: 0x20CD694 VA: 0x20CD694
	public float GetFlyClipLength() { }

	// RVA: 0x20CD81C Offset: 0x20CD81C VA: 0x20CD81C
	public float GetStartClipLength() { }

	// RVA: 0x20CD9A4 Offset: 0x20CD9A4 VA: 0x20CD9A4
	public float GetEndClipLength() { }

	// RVA: 0x20CDB2C Offset: 0x20CDB2C VA: 0x20CDB2C
	public void SampleAppearEndAsBase() { }

	// RVA: 0x20CDCA0 Offset: 0x20CDCA0 VA: 0x20CDCA0
	public void ResetAnimToDefault() { }

	// RVA: 0x20CE268 Offset: 0x20CE268 VA: 0x20CE268
	public float GetTableTweenTotalDuration(float fallbackDuration) { }

	[IDTag(1)]
	// RVA: 0x20CE45C Offset: 0x20CE45C VA: 0x20CE45C
	public bool PlayBoardScaleTween(Vector3 from, Vector3 to, float duration, UITweener.Method method) { }

	[IDTag(0)]
	// RVA: 0x20CE550 Offset: 0x20CE550 VA: 0x20CE550
	public bool PlayBoardScaleTween(Vector3 from, Vector3 to, float duration, UITweener.Method method, EventDelegate.Callback onFinished) { }

	// RVA: 0x20C86AC Offset: 0x20C86AC VA: 0x20C86AC
	public void StopBoardScaleTween() { }

	// RVA: 0x20CE778 Offset: 0x20CE778 VA: 0x20CE778
	public bool PlayBoardFadeTween(float to, float duration) { }

	// RVA: 0x20C882C Offset: 0x20C882C VA: 0x20C882C
	public void StopBoardFadeTween() { }

	// RVA: 0x20CE92C Offset: 0x20CE92C VA: 0x20CE92C
	public void SetBoardAlpha(float alpha) { }

	// RVA: 0x20CEA40 Offset: 0x20CEA40 VA: 0x20CEA40
	public void ShowSwitchHighlight() { }

	// RVA: 0x20C814C Offset: 0x20C814C VA: 0x20C814C
	public void HideSwitchHighlight() { }

	// RVA: 0x20CEB70 Offset: 0x20CEB70 VA: 0x20CEB70
	public void EnableCarouselClipWindow(Vector4 baseRegion, Vector2 softness) { }

	// RVA: 0x20CED04 Offset: 0x20CED04 VA: 0x20CED04
	public void SetCarouselClipOffset(Vector2 offset) { }

	// RVA: 0x20CEE14 Offset: 0x20CEE14 VA: 0x20CEE14
	public void DisableCarouselClipWindow() { }

	// RVA: 0x20CEF5C Offset: 0x20CEF5C VA: 0x20CEF5C
	public void ResetBoardPresentation() { }

	[IDTag(1)]
	// RVA: 0x20CF048 Offset: 0x20CF048 VA: 0x20CF048
	public void RefreshDisplay() { }

	[IDTag(0)]
	// RVA: 0x20CF720 Offset: 0x20CF720 VA: 0x20CF720
	public void RefreshDisplay(IchisTransitionPoolDisplayData displayData) { }

	// RVA: 0x20CF38C Offset: 0x20CF38C VA: 0x20CF38C
	private void RefreshRows(List<IchisTableRowData> rowLayout) { }

	// RVA: 0x20D073C Offset: 0x20D073C VA: 0x20D073C
	private void MarkMultiRowTierGroups(List<IchisTableRowData> rowLayout) { }

	// RVA: 0x20D1400 Offset: 0x20D1400 VA: 0x20D1400
	private void FlushTierBackplateGroup(List<IchisTableRowData> rowLayout, int start, int end) { }

	// RVA: 0x20D0C64 Offset: 0x20D0C64 VA: 0x20D0C64
	private void RefreshTierBackplates() { }

	// RVA: 0x20D15D4 Offset: 0x20D15D4 VA: 0x20D15D4
	private UIGachaIchisNoramlQualityBlockItemController GetOrCreateTierBackplate(int index) { }

	// RVA: 0x20D05B0 Offset: 0x20D05B0 VA: 0x20D05B0
	private void HideTierBackplates() { }

	// RVA: 0x20D1818 Offset: 0x20D1818 VA: 0x20D1818
	public void ResetScrollViewToTop() { }

	// RVA: 0x20D1878 Offset: 0x20D1878 VA: 0x20D1878
	public void ForceResetScrollViewToTop() { }

	// RVA: 0x20D19F4 Offset: 0x20D19F4 VA: 0x20D19F4
	public void UpdateItemByUniqueId(uint uniqueId) { }

	// RVA: 0x20D1AB4 Offset: 0x20D1AB4 VA: 0x20D1AB4
	public bool UpdateItemsByUniqueIds(ICollection<uint> uniqueIds) { }

	// RVA: 0x20D1FEC Offset: 0x20D1FEC VA: 0x20D1FEC
	public bool RefreshAllItemsInPlace() { }

	// RVA: 0x20D0B10 Offset: 0x20D0B10 VA: 0x20D0B10
	private Vector2 GetRowSize(IchisTableRowData rowData) { }

	// RVA: 0x20CE3E4 Offset: 0x20CE3E4 VA: 0x20CE3E4
	private TweenPosition GetTableTweenPosition() { }

	// RVA: 0x20CC35C Offset: 0x20CC35C VA: 0x20CC35C
	private void StopChildTableTweenPosition() { }

	// RVA: 0x20CF248 Offset: 0x20CF248 VA: 0x20CF248
	private void SetPrizePoolScrollEnabled(bool enabled) { }

	// RVA: 0x20D0954 Offset: 0x20D0954 VA: 0x20D0954
	private int GetPrizePoolChildPanelDepth() { }

	// RVA: 0x20D22F4 Offset: 0x20D22F4 VA: 0x20D22F4
	private void CacheSwitchDepthBaseIfNeeded() { }

	// RVA: 0x20D24C4 Offset: 0x20D24C4 VA: 0x20D24C4
	public void SetSwitchPanelDepthOffset(int offset) { }

	// RVA: 0x20D26D0 Offset: 0x20D26D0 VA: 0x20D26D0
	private void RefreshBlockPanelDepth() { }

	// RVA: 0x20CF1BC Offset: 0x20CF1BC VA: 0x20CF1BC
	private void SetPresentationFlags(bool maskPoolCounts, bool useStaticDefaultAvatars, bool disableCodeDrivenEffects) { }

	// RVA: 0x20CFAE4 Offset: 0x20CFAE4 VA: 0x20CFAE4
	private void SetCodeDrivenEffectsActive(bool active) { }

	// RVA: 0x20CBC20 Offset: 0x20CBC20 VA: 0x20CBC20
	private void SetSwitchPoolLoopActive(bool active) { }

	// RVA: 0x20CBB08 Offset: 0x20CBB08 VA: 0x20CBB08
	private void RefreshTableButtonCollider() { }

	// RVA: 0x20D2A68 Offset: 0x20D2A68 VA: 0x20D2A68
	private void SetButtonColliderEnabled(UIButton button, bool enabled) { }

	// RVA: 0x20D118C Offset: 0x20D118C VA: 0x20D118C
	private void ResetPrizePoolScrollViewToCalculatedTop() { }

	// RVA: 0x20D1EE8 Offset: 0x20D1EE8 VA: 0x20D1EE8
	private void RefreshSortableGoodsState(IchisSortableGoodsData data) { }

	// RVA: 0x20D2C10 Offset: 0x20D2C10 VA: 0x20D2C10
	private void RefreshPrizesLeftNumberGrid(int totalRemaining, int totalCapacity) { }

	// RVA: 0x20D32DC Offset: 0x20D32DC VA: 0x20D32DC
	private void UpdateQuestionMarkItems(int digitCount) { }

	[IDTag(1)]
	// RVA: 0x20D345C Offset: 0x20D345C VA: 0x20D345C
	private void UpdateDigitItems(int totalRemaining, int digitCount) { }

	[IDTag(0)]
	// RVA: 0x20D34E4 Offset: 0x20D34E4 VA: 0x20D34E4
	private void UpdateDigitItems(int totalRemaining, int digitCount, bool forceAnimateAll) { }

	// RVA: 0x20D3A8C Offset: 0x20D3A8C VA: 0x20D3A8C
	private int[] ExtractDigits(int value, int digitCount) { }

	// RVA: 0x20D312C Offset: 0x20D312C VA: 0x20D312C
	private void ClearNumberItems() { }

	// RVA: 0x20D3B90 Offset: 0x20D3B90 VA: 0x20D3B90
	private void OnPrizesLeftRollFinished() { }

	// RVA: 0x20C8D24 Offset: 0x20C8D24 VA: 0x20C8D24
	private void ResetPrizesLeftRollState() { }

	// RVA: 0x20D3CC4 Offset: 0x20D3CC4 VA: 0x20D3CC4
	public void PlayPoolCountReveal() { }

	// RVA: 0x20D3F2C Offset: 0x20D3F2C VA: 0x20D3F2C
	private void PlayPrizesLeftReveal(int totalRemaining, int totalCapacity) { }

	// RVA: 0x20D4554 Offset: 0x20D4554 VA: 0x20D4554
	private void EnsureNumberGrid(int totalCapacity, int digitCount) { }

	// RVA: 0x20D4270 Offset: 0x20D4270 VA: 0x20D4270
	private void PlayItemsCountRefresh() { }

	// RVA: 0x20CB010 Offset: 0x20CB010 VA: 0x20CB010
	public void RefreshSwitchPoolUI() { }

	// RVA: 0x20D4A0C Offset: 0x20D4A0C VA: 0x20D4A0C
	private void OnCDStateLabelBtnClick() { }

	// RVA: 0x20D4AA4 Offset: 0x20D4AA4 VA: 0x20D4AA4
	private void OnSwitchCooldownAutoHide() { }

	// RVA: 0x20C8DEC Offset: 0x20C8DEC VA: 0x20C8DEC
	private void CancelSwitchCooldownAutoHideCall() { }

	// RVA: 0x20CAB6C Offset: 0x20CAB6C VA: 0x20CAB6C
	private void ApplyCDSubState() { }

	// RVA: 0x20C7CFC Offset: 0x20C7CFC VA: 0x20C7CFC
	public void HideSwitchPoolUI() { }

	// RVA: 0x20D4900 Offset: 0x20D4900 VA: 0x20D4900
	private void RefreshKellyTips(bool poolEmptyEntry, bool hasQualification) { }

	// RVA: 0x20CA170 Offset: 0x20CA170 VA: 0x20CA170
	private void ApplyKellyTipsView(IchisKellyTipsMode mode) { }

	// RVA: 0x20C8EA8 Offset: 0x20C8EA8 VA: 0x20C8EA8
	private void CloseTcpEmptyPoolKellyTips() { }

	// RVA: 0x20D4B24 Offset: 0x20D4B24 VA: 0x20D4B24
	private void OnSwitchCooldownFinished() { }

	[IDTag(1)]
	// RVA: 0x20D4BAC Offset: 0x20D4BAC VA: 0x20D4BAC
	public void RefreshTierCounts() { }

	[IDTag(0)]
	// RVA: 0x20CF954 Offset: 0x20CF954 VA: 0x20CF954
	public void RefreshTierCounts(int totalRemaining, int totalCapacity) { }

	// RVA: 0x20CFC5C Offset: 0x20CFC5C VA: 0x20CFC5C
	public void RefreshAccountCount(uint count) { }

	// RVA: 0x20CFEF0 Offset: 0x20CFEF0 VA: 0x20CFEF0
	public void RefreshCarousel(ICollection<ulong> accountIds) { }

	// RVA: 0x20CFE8C Offset: 0x20CFE8C VA: 0x20CFE8C
	private void RefreshStaticDefaultCarousel() { }

	// RVA: 0x20D4E0C Offset: 0x20D4E0C VA: 0x20D4E0C
	private void EnsureCarouselItems() { }

	// RVA: 0x20D564C Offset: 0x20D564C VA: 0x20D564C
	private void PrefetchAccountInfos() { }

	// RVA: 0x20D5BB8 Offset: 0x20D5BB8 VA: 0x20D5BB8
	private void OnAccountInfosPrefetched(List<AccountInfoBasic> accountInfos) { }

	// RVA: 0x20D50B0 Offset: 0x20D50B0 VA: 0x20D50B0
	private void ApplyCarouselSlotLayout(int visibleSlotCount) { }

	// RVA: 0x20D577C Offset: 0x20D577C VA: 0x20D577C
	private void FillCarouselItems() { }

	// RVA: 0x20D5280 Offset: 0x20D5280 VA: 0x20D5280
	private void FillStaticDefaultCarouselItems() { }

	// RVA: 0x20D5A90 Offset: 0x20D5A90 VA: 0x20D5A90
	private void StartCarouselAutoPlay() { }

	// RVA: 0x20C89A4 Offset: 0x20C89A4 VA: 0x20C89A4
	private void StopCarouselAutoPlay() { }

	// RVA: 0x20D5DAC Offset: 0x20D5DAC VA: 0x20D5DAC
	private void CancelCarouselTickCall() { }

	// RVA: 0x20C8A04 Offset: 0x20C8A04 VA: 0x20C8A04
	private void CancelCarouselSlideEndCall() { }

	// RVA: 0x20C8AC0 Offset: 0x20C8AC0 VA: 0x20C8AC0
	private void KillCarouselTweens() { }

	// RVA: 0x20D5E68 Offset: 0x20D5E68 VA: 0x20D5E68
	private void OnCarouselTick() { }

	// RVA: 0x20D641C Offset: 0x20D641C VA: 0x20D641C
	private void OnCarouselSlideFinished() { }

	// RVA: 0x20D68CC Offset: 0x20D68CC VA: 0x20D68CC
	public void .ctor() { }

	// RVA: 0x20D6BC4 Offset: 0x20D6BC4 VA: 0x20D6BC4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x20D6C90 Offset: 0x20D6C90 VA: 0x20D6C90
	private UITable2.IUITable2Item <InitTable2Templates>b__58_0() { }

	[CompilerGenerated]
	// RVA: 0x20D6D44 Offset: 0x20D6D44 VA: 0x20D6D44
	private UITable2.IUITable2Item <InitTable2Templates>b__58_1() { }

	// RVA: 0x20D6DF8 Offset: 0x20D6DF8 VA: 0x20D6DF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20D6E00 Offset: 0x20D6E00 VA: 0x20D6E00
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TierBackplateGroup // TypeDefIndex: 17130
{

	// Fields
	public int startIndex; // 0x10
	public int rowCount; // 0x14

	// Methods

	// RVA: 0x20D6E08 Offset: 0x20D6E08 VA: 0x20D6E08
	public void .ctor() { }
}
