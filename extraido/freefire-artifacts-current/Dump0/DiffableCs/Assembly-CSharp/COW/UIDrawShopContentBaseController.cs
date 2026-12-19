// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIDrawShopContentBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16501
{

	// Fields
	protected UIDrawShopController m_ParentController; // 0xB0
	protected UINavigationTopbarViewData m_TopbarViewData; // 0xB8
	protected UIModelDrawShop m_ModelDrawShop; // 0xC0
	protected UIModelInventory m_ModelInventory; // 0xC8
	protected UIModelGacha m_ModelGacha; // 0xD0
	protected UIDrawShopPreviewManager m_PreviewManager; // 0xD8
	protected FrontEndPreviewComponent_Gacha m_FrontEndPreviewComponent; // 0xE0
	protected uint m_CurrentChestId; // 0xE8
	protected UIModelDrawShop.DrawShopInfoData m_CurrentChestInfo; // 0xF0
	protected DrawShopBuyButtonComponent m_BuyButtonComponent; // 0xF8
	protected DrawShopDownloadComponent m_DownloadComponent; // 0x100
	protected UIDrawShopContentViewSetting m_ViewSetting; // 0x108
	protected GameObject m_AniReplayBtnNode; // 0x110
	protected UIButton m_CGPlayButton; // 0x118
	protected Transform m_AnimDownloadCtrlPos; // 0x120
	protected bool m_IsPlayingDrawAnimation; // 0x128
	protected bool m_SkipBundleOpenVFX; // 0x129
	protected const float ENTRANCE_ANIM_START_DELAY = 0.5;
	protected uint m_EntranceAnimStartDelayCall; // 0x12C
	protected bool m_IsWaitingEntranceAnim; // 0x130
	protected UIPrimeGachaPrimeTipsController m_PrimeTipsController; // 0x138
	protected UIPrimeGachaCountDownController m_PrimeCountDownController; // 0x140
	protected UIPrimeGachaNoPrimeTipsController m_NoPrimeTipsController; // 0x148
	private const float DEFAULT_CAROUSEL_TIME = 5;
	private uint m_CarouselDelayCallId; // 0x150
	private int m_CarouselIndex; // 0x154
	private bool m_CarouselPaused; // 0x158
	private bool m_CarouselStoppedBySelection; // 0x159
	private bool m_IsCarouselPreviewCall; // 0x15A
	private bool m_NeedStartCarousel; // 0x15B
	protected bool m_HasEntranceAnimPlayed; // 0x15C
	protected bool m_IsShowingContentGuide; // 0x15D
	protected bool m_HasReceivedPrefabAnimFinish; // 0x15E
	protected bool m_IsEntranceAnimDone; // 0x15F
	private bool m_IsContentVisible; // 0x160
	protected UINewDownloadInfoController m_AnimDownloadCtrl; // 0x168

	// Properties
	protected bool IsCarouselPreviewCall { get; }

	// Methods

	//  Slot: 58
	protected abstract void InitBuyButtons();

	//  Slot: 59
	protected abstract void OnRefreshContentUI();

	//  Slot: 60
	protected abstract UIWidget GetContentPreviewBorder();

	//  Slot: 61
	protected abstract FrontendPreviewType GetContentPreviewType();

	// RVA: 0x1DE893C Offset: 0x1DE893C VA: 0x1DE893C Slot: 62
	protected virtual UIDrawShopUnlimitedCardPoolController GetCardPoolController() { }

	// RVA: 0x1DE8994 Offset: 0x1DE8994 VA: 0x1DE8994 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DE8E60 Offset: 0x1DE8E60 VA: 0x1DE8E60 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1DE8BD4 Offset: 0x1DE8BD4 VA: 0x1DE8BD4
	private void InitComponents() { }

	// RVA: 0x1DE9024 Offset: 0x1DE9024 VA: 0x1DE9024
	private void DisposeComponents() { }

	// RVA: 0x1DE8D40 Offset: 0x1DE8D40 VA: 0x1DE8D40
	private void RegisterModels() { }

	// RVA: 0x1DE8DA4 Offset: 0x1DE8DA4 VA: 0x1DE8DA4
	private void RegisterEvents() { }

	// RVA: 0x1DE9258 Offset: 0x1DE9258 VA: 0x1DE9258
	public void SetParentController(UIDrawShopController parent) { }

	// RVA: 0x1DE92C0 Offset: 0x1DE92C0 VA: 0x1DE92C0
	public void SetTopbarViewData(UINavigationTopbarViewData topbarViewData) { }

	// RVA: 0x1DE9328 Offset: 0x1DE9328 VA: 0x1DE9328 Slot: 63
	public virtual void ShowViewOnOverAnimation() { }

	// RVA: 0x1DE937C Offset: 0x1DE937C VA: 0x1DE937C Slot: 64
	public virtual void RefreshTopbarDisplay() { }

	// RVA: 0x1DE9580 Offset: 0x1DE9580 VA: 0x1DE9580
	private void OnMainCurrencyClick() { }

	// RVA: 0x1DE9620 Offset: 0x1DE9620 VA: 0x1DE9620 Slot: 65
	protected virtual bool HasExchangeItems() { }

	// RVA: 0x1DE96D0 Offset: 0x1DE96D0 VA: 0x1DE96D0
	public void RefreshContent(uint DrawShopId) { }

	// RVA: 0x1DE9930 Offset: 0x1DE9930 VA: 0x1DE9930 Slot: 66
	public virtual void OnContentClose() { }

	// RVA: 0x1DE99B0 Offset: 0x1DE99B0 VA: 0x1DE99B0 Slot: 67
	public virtual void OnTempHidePreview() { }

	// RVA: 0x1DE9A04 Offset: 0x1DE9A04 VA: 0x1DE9A04 Slot: 68
	public virtual void OnRecoverPreview() { }

	// RVA: 0x1DE9A58 Offset: 0x1DE9A58 VA: 0x1DE9A58 Slot: 69
	public virtual void OnContentShow() { }

	// RVA: 0x1DE9DFC Offset: 0x1DE9DFC VA: 0x1DE9DFC Slot: 70
	public virtual void ClearCache() { }

	// RVA: 0x1DE9E50 Offset: 0x1DE9E50 VA: 0x1DE9E50 Slot: 71
	public virtual void NavigateToItem(uint itemId) { }

	// RVA: 0x1DE9EAC Offset: 0x1DE9EAC VA: 0x1DE9EAC Slot: 72
	public virtual void OnAnimEvent(string param) { }

	// RVA: 0x1DE9F08 Offset: 0x1DE9F08 VA: 0x1DE9F08 Slot: 73
	public virtual void OnSkipDrawAnimation() { }

	// RVA: 0x1DEA044 Offset: 0x1DEA044 VA: 0x1DEA044 Slot: 74
	protected virtual void ForceSkipDrawAnimation() { }

	// RVA: 0x1DEA0B0 Offset: 0x1DEA0B0 VA: 0x1DEA0B0 Slot: 75
	public virtual void OnSkipFullScreenAnimation() { }

	// RVA: 0x1DEA104 Offset: 0x1DEA104 VA: 0x1DEA104 Slot: 76
	public virtual void OnAnimationComplete() { }

	// RVA: 0x1DEA15C Offset: 0x1DEA15C VA: 0x1DEA15C Slot: 77
	protected virtual bool IsFirstTimeEnterPool() { }

	// RVA: 0x1DEA28C Offset: 0x1DEA28C VA: 0x1DEA28C Slot: 78
	protected virtual void MarkPoolAsVisited() { }

	// RVA: 0x1DEA3BC Offset: 0x1DEA3BC VA: 0x1DEA3BC
	protected void TryStartEntranceAnimation() { }

	// RVA: 0x1DEA4EC Offset: 0x1DEA4EC VA: 0x1DEA4EC Slot: 79
	protected virtual void StartEntranceAnimationSequence(UIDrawShopUnlimitedCardPoolController cardPoolController) { }

	// RVA: 0x1DEA7E4 Offset: 0x1DEA7E4 VA: 0x1DEA7E4 Slot: 80
	protected virtual void SkipEntranceAnimation() { }

	// RVA: 0x1DE8F70 Offset: 0x1DE8F70 VA: 0x1DE8F70
	protected void CancelEntranceAnimStartDelayCall() { }

	// RVA: 0x1DEAA44 Offset: 0x1DEAA44 VA: 0x1DEAA44 Slot: 81
	public virtual void OnEntranceAnimationEnd() { }

	// RVA: 0x1DEAB04 Offset: 0x1DEAB04 VA: 0x1DEAB04 Slot: 82
	public virtual void ResetToDefaultPreview() { }

	// RVA: 0x1DEAB58 Offset: 0x1DEAB58 VA: 0x1DEAB58 Slot: 83
	protected virtual uint[] GetCarouselModelIds() { }

	// RVA: 0x1DEABB0 Offset: 0x1DEABB0 VA: 0x1DEABB0 Slot: 84
	protected virtual float GetCarouselInterval() { }

	// RVA: 0x1DEAC08 Offset: 0x1DEAC08 VA: 0x1DEAC08 Slot: 85
	protected virtual void ShowCarouselPreview(uint itemId) { }

	// RVA: 0x1DEAC64 Offset: 0x1DEAC64 VA: 0x1DEAC64
	protected bool get_IsCarouselPreviewCall() { }

	// RVA: 0x1DE9BA0 Offset: 0x1DE9BA0 VA: 0x1DE9BA0
	protected void StartCarousel() { }

	// RVA: 0x1DEAE3C Offset: 0x1DEAE3C VA: 0x1DEAE3C
	protected void StopCarouselBySelection() { }

	// RVA: 0x1DEAF50 Offset: 0x1DEAF50 VA: 0x1DEAF50
	protected void PauseCarousel() { }

	// RVA: 0x1DEAFB0 Offset: 0x1DEAFB0 VA: 0x1DEAFB0
	protected void ResumeCarousel() { }

	// RVA: 0x1DEACBC Offset: 0x1DEACBC VA: 0x1DEACBC
	private void ScheduleNextCarousel() { }

	// RVA: 0x1DEB020 Offset: 0x1DEB020 VA: 0x1DEB020
	private void OnCarouselTick() { }

	// RVA: 0x1DE8F0C Offset: 0x1DE8F0C VA: 0x1DE8F0C
	private void CancelCarousel() { }

	// RVA: 0x1DEAE9C Offset: 0x1DEAE9C VA: 0x1DEAE9C
	private void CancelCarouselDelayCall() { }

	// RVA: 0x1DEB114 Offset: 0x1DEB114 VA: 0x1DEB114
	protected void OnPrefabAnimFinished() { }

	// RVA: 0x1DE9CC8 Offset: 0x1DE9CC8 VA: 0x1DE9CC8
	protected void OnEntranceAnimDone() { }

	// RVA: 0x1DE9D60 Offset: 0x1DE9D60 VA: 0x1DE9D60
	private void CheckAndShowContentGuide() { }

	// RVA: 0x1DEB1AC Offset: 0x1DEB1AC VA: 0x1DEB1AC Slot: 86
	protected virtual void TryShowContentGuide() { }

	// RVA: 0x1DEB200 Offset: 0x1DEB200 VA: 0x1DEB200 Slot: 87
	public virtual void OnDrawSuccess(object[] param) { }

	// RVA: 0x1DEB25C Offset: 0x1DEB25C VA: 0x1DEB25C Slot: 88
	public virtual void OnDrawFailed(object[] param) { }

	// RVA: 0x1DEB2B8 Offset: 0x1DEB2B8 VA: 0x1DEB2B8 Slot: 89
	public virtual void OnTokenUpdated() { }

	// RVA: 0x1DEB324 Offset: 0x1DEB324 VA: 0x1DEB324 Slot: 90
	public virtual void OnTokenRewardClaimed(object[] param) { }

	// RVA: 0x1DEB380 Offset: 0x1DEB380 VA: 0x1DEB380 Slot: 91
	public virtual void OnExchangeSuccess(object[] param) { }

	// RVA: 0x1DEB3DC Offset: 0x1DEB3DC VA: 0x1DEB3DC Slot: 92
	public virtual void OnDiscountUpdated() { }

	// RVA: 0x1DEB448 Offset: 0x1DEB448 VA: 0x1DEB448 Slot: 93
	public virtual void OnItemOwnershipStateChanged() { }

	// RVA: 0x1DEB4B4 Offset: 0x1DEB4B4 VA: 0x1DEB4B4 Slot: 94
	public virtual void RefreshBuyButtonState() { }

	// RVA: 0x1DEB5A8 Offset: 0x1DEB5A8 VA: 0x1DEB5A8 Slot: 95
	public virtual void OnPurchaseSuccess(bool isRepurchase) { }

	// RVA: 0x1DEB61C Offset: 0x1DEB61C VA: 0x1DEB61C Slot: 96
	public virtual void OnPurchaseFailed() { }

	// RVA: 0x1DEB688 Offset: 0x1DEB688 VA: 0x1DEB688 Slot: 97
	protected virtual void OnSingleBuy() { }

	// RVA: 0x1DEB6DC Offset: 0x1DEB6DC VA: 0x1DEB6DC Slot: 98
	protected virtual void OnMultiBuy() { }

	// RVA: 0x1DEB730 Offset: 0x1DEB730 VA: 0x1DEB730
	public UIWidget GetPreviewBorder() { }

	// RVA: 0x1DEB79C Offset: 0x1DEB79C VA: 0x1DEB79C Slot: 99
	public virtual FrontendPreviewType GetPreviewType() { }

	// RVA: 0x1DEB808 Offset: 0x1DEB808 VA: 0x1DEB808 Slot: 100
	public virtual void OnPreviewTypeChanged() { }

	// RVA: 0x1DE9834 Offset: 0x1DE9834 VA: 0x1DE9834
	protected void RefreshDownloadButton() { }

	// RVA: 0x1DEB85C Offset: 0x1DEB85C VA: 0x1DEB85C Slot: 101
	protected virtual List<ResourceID> GetAnimationResources() { }

	// RVA: 0x1DEB8B4 Offset: 0x1DEB8B4 VA: 0x1DEB8B4
	public void ShowDownloadButton() { }

	// RVA: 0x1DEBAE4 Offset: 0x1DEBAE4 VA: 0x1DEBAE4
	public void HideDownloadButton() { }

	// RVA: 0x1DEBD14 Offset: 0x1DEBD14 VA: 0x1DEBD14 Slot: 102
	public virtual void InitShowOptionalDownloadInfo(List<ResourceID> resList) { }

	// RVA: 0x1DEBFE4 Offset: 0x1DEBFE4 VA: 0x1DEBFE4
	public void HideAnimDownloadCtrl() { }

	// RVA: 0x1DEC174 Offset: 0x1DEC174 VA: 0x1DEC174
	public void HideAnimPlayBtn() { }

	// RVA: 0x1DEC29C Offset: 0x1DEC29C VA: 0x1DEC29C
	public void ShowAnimDownloadCtrl() { }

	// RVA: 0x1DEC42C Offset: 0x1DEC42C VA: 0x1DEC42C
	public void RefreshAniReplayBtnVisibility(FullscreenCgDesc animData) { }

	// RVA: 0x1DEC584 Offset: 0x1DEC584 VA: 0x1DEC584
	public void RefreshAnimPlayBtnView(FullscreenCgDesc animData) { }

	// RVA: 0x1DEA6A8 Offset: 0x1DEA6A8 VA: 0x1DEA6A8
	protected void NotifyAnimationStart(bool isFullScreen) { }

	// RVA: 0x1DEA974 Offset: 0x1DEA974 VA: 0x1DEA974
	public void NotifyAnimationEnd() { }

	// RVA: 0x1DECAE8 Offset: 0x1DECAE8 VA: 0x1DECAE8
	protected void SetSkipMaskVisible(bool drawMask, bool fullScreenMask) { }

	// RVA: 0x1DECBDC Offset: 0x1DECBDC VA: 0x1DECBDC Slot: 103
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DECC60 Offset: 0x1DECC60 VA: 0x1DECC60 Slot: 104
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DECDC8 Offset: 0x1DECDC8 VA: 0x1DECDC8
	protected void OpenRewardWindow(EDrawShopRewardStyle style, DrawShopRewardContext context) { }

	// RVA: 0x1DECF0C Offset: 0x1DECF0C VA: 0x1DECF0C
	private IDrawShopRewardWindowStrategy GetRewardWindowStrategy(EDrawShopRewardStyle style) { }

	// RVA: 0x1DECF6C Offset: 0x1DECF6C VA: 0x1DECF6C Slot: 105
	protected virtual void OnRewardWindowClosed(object[] param) { }

	// RVA: 0x1DECFC8 Offset: 0x1DECFC8 VA: 0x1DECFC8 Slot: 106
	protected virtual void ShowPrimeAccess() { }

	// RVA: 0x1DED3D0 Offset: 0x1DED3D0 VA: 0x1DED3D0 Slot: 107
	protected virtual void HidePrimeAccess() { }

	// RVA: 0x1DED4B4 Offset: 0x1DED4B4 VA: 0x1DED4B4 Slot: 108
	protected virtual void ShowPrimeCountDownController(EGachaPrimeCountDownStyle style, long primeStartTime, long startTimeStamp, Action onCountDownFinished) { }

	// RVA: 0x1DED760 Offset: 0x1DED760 VA: 0x1DED760 Slot: 109
	protected virtual void ShowPrimeLimitedTips(EGachaPrimeLimitedTipsStyle style, long primeStartTime, long startTimeStamp, Action onCountDownFinished) { }

	// RVA: 0x1DEDA20 Offset: 0x1DEDA20 VA: 0x1DEDA20 Slot: 110
	public virtual Transform GetPrimeCountDownPos() { }

	// RVA: 0x1DEDA78 Offset: 0x1DEDA78 VA: 0x1DEDA78 Slot: 111
	public virtual Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x1DEDAD0 Offset: 0x1DEDAD0 VA: 0x1DEDAD0
	protected bool IsInPrimeExclusivePeriod() { }

	// RVA: 0x1DEDB58 Offset: 0x1DEDB58 VA: 0x1DEDB58
	protected bool HasPrimePrivilege() { }

	// RVA: 0x1DEDC0C Offset: 0x1DEDC0C VA: 0x1DEDC0C Slot: 112
	public virtual GameObject GetTimeContainsObject() { }

	// RVA: 0x1DEDC64 Offset: 0x1DEDC64 VA: 0x1DEDC64 Slot: 113
	public virtual GameObject GetGuaranteedDropObject() { }

	// RVA: 0x1DEDCBC Offset: 0x1DEDCBC VA: 0x1DEDCBC Slot: 114
	public virtual GameObject GetBuyButtonObject() { }

	// RVA: 0x1DEDD14 Offset: 0x1DEDD14 VA: 0x1DEDD14
	public void CheckCanShowPrimeAccess() { }

	// RVA: 0x1DEDDBC Offset: 0x1DEDDBC VA: 0x1DEDDBC
	protected void RefreshPrimeShowState() { }

	// RVA: 0x1DEE640 Offset: 0x1DEE640 VA: 0x1DEE640
	private void OnPrimeCountDownFinished() { }

	// RVA: 0x1DEDF88 Offset: 0x1DEDF88 VA: 0x1DEDF88
	private void ApplyPrimeWithPrivilegeState() { }

	// RVA: 0x1DEE29C Offset: 0x1DEE29C VA: 0x1DEE29C
	private void ApplyPrimeWithoutPrivilegeState() { }

	// RVA: 0x1DEE96C Offset: 0x1DEE96C VA: 0x1DEE96C Slot: 115
	protected virtual void ApplyNonPrimeState() { }

	// RVA: 0x1DEEC80 Offset: 0x1DEEC80 VA: 0x1DEEC80
	protected void AdjustWidgetToFullScreen(UIWidget widget) { }

	// RVA: 0x1DEEDD8 Offset: 0x1DEEDD8 VA: 0x1DEEDD8
	protected UIDrawShopController GetParentController() { }

	// RVA: 0x1DEEE30 Offset: 0x1DEEE30 VA: 0x1DEEE30
	protected uint GetCurrentChestId() { }

	// RVA: 0x1DEEE88 Offset: 0x1DEEE88 VA: 0x1DEEE88
	protected UIModelDrawShop.DrawShopInfoData GetCurrentChestInfo() { }

	// RVA: 0x1DEEEE0 Offset: 0x1DEEEE0 VA: 0x1DEEEE0
	protected uint GetActualPrice(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DEEF5C Offset: 0x1DEEF5C VA: 0x1DEEF5C
	protected uint GetOriginalPrice(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DEEFD8 Offset: 0x1DEEFD8 VA: 0x1DEEFD8
	protected uint GetDrawCount() { }

	// RVA: 0x1DEF048 Offset: 0x1DEF048 VA: 0x1DEF048
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1DEF0D0 Offset: 0x1DEF0D0 VA: 0x1DEF0D0
	private void <StartEntranceAnimationSequence>b__62_0() { }

	// RVA: 0x1DEF198 Offset: 0x1DEF198 VA: 0x1DEF198
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DEF1A0 Offset: 0x1DEF1A0 VA: 0x1DEF1A0
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 16500
{

	// Fields
	public UIDrawShopContentBaseController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x1DEBFDC Offset: 0x1DEBFDC VA: 0x1DEBFDC
	public void .ctor() { }

	// RVA: 0x1DEF1A8 Offset: 0x1DEF1A8 VA: 0x1DEF1A8
	internal void <InitShowOptionalDownloadInfo>b__0() { }
}
