// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedTokenWheelContentController : UIDrawShopContentBaseController // TypeDefIndex: 16584
{

	// Fields
	protected UIDrawShopUnlimitedTokenWheelContentView m_View; // 0x170
	protected UIModelDrawShop.DrawShopWheelContentData m_ContentData; // 0x178
	protected UIDrawShopUnlimitedTokenWheelAwardItemBigController m_ExchangeItemBigController; // 0x180
	protected List<UIDrawShopUnlimitedTokenWheelAwardItemBaseController> m_ExchangeItemMidCtrlList; // 0x188
	protected List<UIDrawShopUnlimitedTokenWheelAwardItemBaseController> m_ExchangeItemSmallCtrlList; // 0x190
	protected UIDrawShopUnlimitedCardPoolController m_CardPoolController; // 0x198
	protected UIDrawShopUnlimitedBuyBtnController m_BuyController; // 0x1A0
	protected uint m_CurrentSelectedPoolAwardIndex; // 0x1A8
	private const string COMMON_IN_UIFX = "UIFX_DRAWSHOPWHEEL_COMMON_IN";
	private const string COMMON_TOP_RIGHT_ENTRANCE_UIFX = "UIFX_DRAWSHOPWHEEL_IN";
	private const string COMMON_BOTTOM_RIGHT_ENTRANCE_UIFX = "UIFX_DRAWSHOPWHEEL_IN2";
	private const string BR_BLOODMOON26_IN_UIFX = "UIFX_BRBLOODMOON26_TRANSITION";
	private const string BR_NINTH_IN_UIFX = "UIFX_BRNINTH_ADMISSION";
	private const string BR_NINTH_CHEST_CONTAINER_BURST_UIFX = "UIFX_BRNINTH_CHESTCONTAINER_BURST";
	private const string BR_NINTH_CHEST_CONTAINER_LOOP_UIFX = "UIFX_BRNINTH_CHESTCONTAINER_LOOP";
	protected GameObject m_ExchangeBtnVFXInstance; // 0x1B0
	protected GameObject m_TopRightEntranceVFXInstance; // 0x1B8
	protected GameObject m_TopRightPanelVFXInstance; // 0x1C0
	protected ResourceID m_InVFXResId; // 0x1C8
	protected ResourceID m_ChestContainerBurstVFXResId; // 0x1CC
	protected ResourceID m_ChestContainerLoopVFXResId; // 0x1D0
	protected ResourceID m_ExchangeBtnVFXResId; // 0x1D4
	protected ResourceID m_TopRightEntranceVFXResId; // 0x1D8
	protected ResourceID m_TopRightPanelVFXResId; // 0x1DC
	protected ResourceID m_BottomRightVFXResId; // 0x1E0
	protected uint m_LastToken1Count; // 0x1E4
	protected UICommonGuideController m_NoItemSelectedGuideCtrl; // 0x1E8
	private GameObject m_TitleVFXInstance; // 0x1F0
	private ResourceID m_TitleVFXResId; // 0x1F8
	private Color m_OrigTimeIconColor; // 0x1FC
	private bool m_TimeIconColorCached; // 0x20C
	private Color m_OrigCountdownColor; // 0x210
	private bool m_CountdownColorCached; // 0x220
	private Color m_OrigOriginalTxtColor; // 0x224
	private bool m_OriginalTxtColorCached; // 0x234
	private Color m_OrigChangedTxtColor; // 0x238
	private bool m_ChangedTxtColorCached; // 0x248

	// Properties
	protected Transform BuyContainer { get; }
	protected Transform CardPoolContainer { get; }

	// Methods

	// RVA: 0x1E3C5E0 Offset: 0x1E3C5E0 VA: 0x1E3C5E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E3C68C Offset: 0x1E3C68C VA: 0x1E3C68C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E3C990 Offset: 0x1E3C990 VA: 0x1E3C990
	private void InitCGReplayNodes() { }

	// RVA: 0x1E3CBC4 Offset: 0x1E3CBC4 VA: 0x1E3CBC4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E3D334 Offset: 0x1E3D334 VA: 0x1E3D334 Slot: 58
	protected override void InitBuyButtons() { }

	// RVA: 0x1E3D420 Offset: 0x1E3D420 VA: 0x1E3D420
	protected Transform get_BuyContainer() { }

	// RVA: 0x1E3D490 Offset: 0x1E3D490 VA: 0x1E3D490
	protected Transform get_CardPoolContainer() { }

	// RVA: 0x1E3D500 Offset: 0x1E3D500 VA: 0x1E3D500 Slot: 116
	protected virtual UIDrawShopUnlimitedBuyBtnController OpenBuyController() { }

	// RVA: 0x1E3D618 Offset: 0x1E3D618 VA: 0x1E3D618 Slot: 117
	protected virtual UIDrawShopUnlimitedCardPoolController OpenCardPoolController() { }

	// RVA: 0x1E3D730 Offset: 0x1E3D730 VA: 0x1E3D730
	private void LoadContentData() { }

	// RVA: 0x1E3D7A4 Offset: 0x1E3D7A4 VA: 0x1E3D7A4 Slot: 59
	protected override void OnRefreshContentUI() { }

	[IDTag(0)]
	// RVA: 0x1E3FDEC Offset: 0x1E3FDEC VA: 0x1E3FDEC Slot: 118
	public virtual void ShowPreview(uint itemID = 0) { }

	[IDTag(1)]
	// RVA: 0x1E3FF08 Offset: 0x1E3FF08 VA: 0x1E3FF08 Slot: 119
	public virtual void ShowPreview(BaseItemInfo itemInfo) { }

	// RVA: 0x1E4002C Offset: 0x1E4002C VA: 0x1E4002C
	protected uint GetDefaultPreviewItemID() { }

	// RVA: 0x1E400A0 Offset: 0x1E400A0 VA: 0x1E400A0 Slot: 82
	public override void ResetToDefaultPreview() { }

	// RVA: 0x1E40104 Offset: 0x1E40104 VA: 0x1E40104 Slot: 76
	public override void OnAnimationComplete() { }

	// RVA: 0x1E40170 Offset: 0x1E40170 VA: 0x1E40170 Slot: 62
	protected override UIDrawShopUnlimitedCardPoolController GetCardPoolController() { }

	// RVA: 0x1E3DD58 Offset: 0x1E3DD58 VA: 0x1E3DD58
	private void RefreshTitle() { }

	// RVA: 0x1E401D0 Offset: 0x1E401D0 VA: 0x1E401D0
	private void RefreshTitleVFX() { }

	// RVA: 0x1E40518 Offset: 0x1E40518 VA: 0x1E40518
	private void DestroyTitleVFX() { }

	// RVA: 0x1E3DF90 Offset: 0x1E3DF90 VA: 0x1E3DF90
	private void RefreshCountDownLabel() { }

	// RVA: 0x1E4062C Offset: 0x1E4062C VA: 0x1E4062C
	private void RefreshTimeTextColor() { }

	// RVA: 0x1E4093C Offset: 0x1E4093C VA: 0x1E4093C
	private void RefreshExchangeButtonTextColor() { }

	// RVA: 0x1E40780 Offset: 0x1E40780 VA: 0x1E40780
	private void ApplyWidgetTextColor(UIWidget widget, string hexColor, ref Color originalColor, ref bool cached) { }

	// RVA: 0x1E3E34C Offset: 0x1E3E34C VA: 0x1E3E34C
	private void RefreshBG() { }

	// RVA: 0x1E3E52C Offset: 0x1E3E52C VA: 0x1E3E52C
	private void RefreshExChangeBigAward() { }

	// RVA: 0x1E40E40 Offset: 0x1E40E40 VA: 0x1E40E40
	private UIDrawShopUnlimitedTokenWheelAwardItemBaseController GetOrCreateMidAwardItemController(int index, Transform parentTransform) { }

	// RVA: 0x1E410B0 Offset: 0x1E410B0 VA: 0x1E410B0
	private UIDrawShopUnlimitedTokenWheelAwardItemBaseController GetOrCreateSmallAwardItemController(int index, Transform parentTransform) { }

	// RVA: 0x1E41674 Offset: 0x1E41674 VA: 0x1E41674
	private bool IsSmallAwardItemControllerMatch(UIDrawShopUnlimitedTokenWheelAwardItemBaseController controller, bool useIconPlateItem) { }

	// RVA: 0x1E41570 Offset: 0x1E41570 VA: 0x1E41570
	private UIDrawShopUnlimitedTokenWheelAwardItemBaseController CreateMidAwardItemController(Transform parentTransform, bool useIconPlateItem) { }

	// RVA: 0x1E41454 Offset: 0x1E41454 VA: 0x1E41454
	private bool IsMidAwardItemControllerMatch(UIDrawShopUnlimitedTokenWheelAwardItemBaseController controller, bool useIconPlateItem) { }

	// RVA: 0x1E4138C Offset: 0x1E4138C VA: 0x1E4138C
	private bool ShouldUseIconPlateAwardItem() { }

	// RVA: 0x1E40A20 Offset: 0x1E40A20 VA: 0x1E40A20
	private void RefreshBigAwardCDNBG() { }

	// RVA: 0x1E3F1F0 Offset: 0x1E3F1F0 VA: 0x1E3F1F0
	private void RefreshExchangeBtn() { }

	// RVA: 0x1E3F788 Offset: 0x1E3F788 VA: 0x1E3F788
	private void RefreshCardPool() { }

	// RVA: 0x1E41800 Offset: 0x1E41800 VA: 0x1E41800 Slot: 94
	public override void RefreshBuyButtonState() { }

	// RVA: 0x1E3F90C Offset: 0x1E3F90C VA: 0x1E3F90C
	protected void RefreshBuyBtnState() { }

	// RVA: 0x1E418F8 Offset: 0x1E418F8 VA: 0x1E418F8 Slot: 120
	protected virtual void OnCardPoolItemSelected(UiDrawshopUnlimitedCardPoolItemSelectedContext ctx) { }

	// RVA: 0x1E41B14 Offset: 0x1E41B14 VA: 0x1E41B14 Slot: 60
	protected override UIWidget GetContentPreviewBorder() { }

	// RVA: 0x1E41BF0 Offset: 0x1E41BF0 VA: 0x1E41BF0 Slot: 61
	protected override FrontendPreviewType GetContentPreviewType() { }

	// RVA: 0x1E41C50 Offset: 0x1E41C50 VA: 0x1E41C50 Slot: 110
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x1E41CC0 Offset: 0x1E41CC0 VA: 0x1E41CC0 Slot: 111
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x1E41D30 Offset: 0x1E41D30 VA: 0x1E41D30 Slot: 69
	public override void OnContentShow() { }

	// RVA: 0x1E41DA4 Offset: 0x1E41DA4 VA: 0x1E41DA4 Slot: 66
	public override void OnContentClose() { }

	// RVA: 0x1E41E2C Offset: 0x1E41E2C VA: 0x1E41E2C Slot: 112
	public override GameObject GetTimeContainsObject() { }

	// RVA: 0x1E41E94 Offset: 0x1E41E94 VA: 0x1E41E94 Slot: 113
	public override GameObject GetGuaranteedDropObject() { }

	// RVA: 0x1E41EFC Offset: 0x1E41EFC VA: 0x1E41EFC Slot: 114
	public override GameObject GetBuyButtonObject() { }

	// RVA: 0x1E41FD8 Offset: 0x1E41FD8 VA: 0x1E41FD8
	private void UpdateExChangeBigAwardState() { }

	// RVA: 0x1E42458 Offset: 0x1E42458 VA: 0x1E42458
	private void UpdateExchangeBtnState() { }

	// RVA: 0x1E4259C Offset: 0x1E4259C VA: 0x1E4259C
	private void UpdateCardPoolState() { }

	// RVA: 0x1E4267C Offset: 0x1E4267C VA: 0x1E4267C
	private void ClearCardPoolSelectedState() { }

	// RVA: 0x1E42754 Offset: 0x1E42754 VA: 0x1E42754
	private void RefreshCardPoolAnimationDisplay(bool isSingle, uint index) { }

	// RVA: 0x1E42854 Offset: 0x1E42854 VA: 0x1E42854
	private void RefreshCardPoolImmediateWithFlash(bool isSingle, uint index) { }

	// RVA: 0x1E42954 Offset: 0x1E42954 VA: 0x1E42954
	private void StopCardPoolAnimationDisplay() { }

	// RVA: 0x1E3FA00 Offset: 0x1E3FA00 VA: 0x1E3FA00
	private void RefreshGuaranteedDropDisplay() { }

	// RVA: 0x1E3FD90 Offset: 0x1E3FD90 VA: 0x1E3FD90
	private void RefreshTokenProgressDisplay() { }

	// RVA: 0x1E42CB8 Offset: 0x1E42CB8 VA: 0x1E42CB8 Slot: 87
	public override void OnDrawSuccess(object[] param) { }

	// RVA: 0x1E42D38 Offset: 0x1E42D38 VA: 0x1E42D38 Slot: 89
	public override void OnTokenUpdated() { }

	// RVA: 0x1E42DC8 Offset: 0x1E42DC8 VA: 0x1E42DC8 Slot: 93
	public override void OnItemOwnershipStateChanged() { }

	// RVA: 0x1E42EC0 Offset: 0x1E42EC0 VA: 0x1E42EC0 Slot: 90
	public override void OnTokenRewardClaimed(object[] param) { }

	// RVA: 0x1E42F30 Offset: 0x1E42F30 VA: 0x1E42F30
	private void OnNoItemSelected(uint drawShopId) { }

	// RVA: 0x1E42FA8 Offset: 0x1E42FA8 VA: 0x1E42FA8
	private void ShowNoItemSelectedGuide() { }

	// RVA: 0x1E41A34 Offset: 0x1E41A34 VA: 0x1E41A34
	protected void CloseNoItemSelectedGuide() { }

	// RVA: 0x1E3F40C Offset: 0x1E3F40C VA: 0x1E3F40C
	private void RefreshExchangeButtonBGSkin() { }

	// RVA: 0x1E3F680 Offset: 0x1E3F680 VA: 0x1E3F680
	private void RefreshExchangeBtnVFX() { }

	// RVA: 0x1E40CF8 Offset: 0x1E40CF8 VA: 0x1E40CF8
	private void RefreshTopRightPanelVFX() { }

	// RVA: 0x1E3DBC4 Offset: 0x1E3DBC4 VA: 0x1E3DBC4
	private void RefreshEntranceSideVFX() { }

	// RVA: 0x1E439D0 Offset: 0x1E439D0 VA: 0x1E439D0
	private void RefreshTopRightEntranceVFX() { }

	// RVA: 0x1E43AF4 Offset: 0x1E43AF4 VA: 0x1E43AF4
	private void RefreshBottomRightVFX() { }

	// RVA: 0x1E3CE90 Offset: 0x1E3CE90 VA: 0x1E3CE90
	private void DestroyEntranceSideVFX() { }

	// RVA: 0x1E3DA20 Offset: 0x1E3DA20 VA: 0x1E3DA20
	private void RefreshInVFX() { }

	// RVA: 0x1E441BC Offset: 0x1E441BC VA: 0x1E441BC
	private void TriggerInVFXLoad() { }

	// RVA: 0x1E43E98 Offset: 0x1E43E98 VA: 0x1E43E98
	private string GetInVFXName() { }

	// RVA: 0x1E3DC3C Offset: 0x1E3DC3C VA: 0x1E3DC3C
	private void RefreshChestContainerNinthVFX() { }

	// RVA: 0x1E443A8 Offset: 0x1E443A8 VA: 0x1E443A8
	private bool IsBRNinthSkin() { }

	// RVA: 0x1E44464 Offset: 0x1E44464 VA: 0x1E44464
	private bool IsBRStyleWheelCustomType(UIModelDrawShop.EDrawShopWheelCustomType customType) { }

	// RVA: 0x1E43C28 Offset: 0x1E43C28 VA: 0x1E43C28
	private void ApplyHelperVFX(VFXCreateHelper helper, string vfxName, ref ResourceID cachedResId) { }

	// RVA: 0x1E3D134 Offset: 0x1E3D134 VA: 0x1E3D134
	private void DestroyHelperVFX(VFXCreateHelper helper, ref ResourceID cachedResId) { }

	// RVA: 0x1E43370 Offset: 0x1E43370 VA: 0x1E43370
	private void SetLocalCdnImage(GameObject localObject, GameObject cdnObject, UINetworkTexture cdnTexture, string cdnUrl, Action successAction) { }

	// RVA: 0x1E42A2C Offset: 0x1E42A2C VA: 0x1E42A2C
	private void RefreshGuaranteeBgCdn(bool showGuaranteedDropPanel) { }

	// RVA: 0x1E3CF20 Offset: 0x1E3CF20 VA: 0x1E3CF20
	private void StopGuaranteeBgCdnDownload() { }

	// RVA: 0x1E41790 Offset: 0x1E41790 VA: 0x1E41790
	private DrawShopWheelChangeSkinDesc GetChangeSkinDesc() { }

	// RVA: 0x1E43288 Offset: 0x1E43288 VA: 0x1E43288
	private string GetChangeSkinCDNUrl(string cdnUrl) { }

	// RVA: 0x1E436DC Offset: 0x1E436DC VA: 0x1E436DC
	private void ApplyChangeSkinVFX(GameObject container, string vfxName, ref GameObject vfxInstance, ref ResourceID cachedResId) { }

	// RVA: 0x1E43FDC Offset: 0x1E43FDC VA: 0x1E43FDC
	private ResourceID GetChangeSkinVFXResourceID(string vfxName) { }

	// RVA: 0x1E3D004 Offset: 0x1E3D004 VA: 0x1E3D004
	private void DestroyChangeSkinVFX(ref GameObject vfxInstance, ref ResourceID cachedResId) { }

	// RVA: 0x1E3CC98 Offset: 0x1E3CC98 VA: 0x1E3CC98
	private void DestroyInVFX() { }

	// RVA: 0x1E444DC Offset: 0x1E444DC VA: 0x1E444DC
	private void OnExchangeBtnClick() { }

	// RVA: 0x1E44638 Offset: 0x1E44638 VA: 0x1E44638 Slot: 105
	protected override void OnRewardWindowClosed(object[] param) { }

	// RVA: 0x1E4495C Offset: 0x1E4495C VA: 0x1E4495C
	private void CheckAndPlayTokenChangeVFX() { }

	// RVA: 0x1E44888 Offset: 0x1E44888 VA: 0x1E44888
	private void SyncToken1CountSnapshot() { }

	// RVA: 0x1E44A84 Offset: 0x1E44A84 VA: 0x1E44A84
	private void PlayTokenChangeVFX() { }

	// RVA: 0x1E44B8C Offset: 0x1E44B8C VA: 0x1E44B8C Slot: 73
	public override void OnSkipDrawAnimation() { }

	// RVA: 0x1E44C20 Offset: 0x1E44C20 VA: 0x1E44C20 Slot: 72
	public override void OnAnimEvent(string param) { }

	// RVA: 0x1E44CF8 Offset: 0x1E44CF8 VA: 0x1E44CF8 Slot: 86
	protected override void TryShowContentGuide() { }

	// RVA: 0x1E44E54 Offset: 0x1E44E54 VA: 0x1E44E54
	private void ShowWheelGuideStep1() { }

	// RVA: 0x1E451B0 Offset: 0x1E451B0 VA: 0x1E451B0
	private void ShowWheelGuideStep2() { }

	// RVA: 0x1E45514 Offset: 0x1E45514 VA: 0x1E45514
	private void ShowWheelGuideStep3() { }

	// RVA: 0x1E45878 Offset: 0x1E45878 VA: 0x1E45878
	private void ShowWheelGuideStep4() { }

	// RVA: 0x1E45BDC Offset: 0x1E45BDC VA: 0x1E45BDC Slot: 83
	protected override uint[] GetCarouselModelIds() { }

	// RVA: 0x1E45C5C Offset: 0x1E45C5C VA: 0x1E45C5C Slot: 84
	protected override float GetCarouselInterval() { }

	// RVA: 0x1E45CE8 Offset: 0x1E45CE8 VA: 0x1E45CE8 Slot: 85
	protected override void ShowCarouselPreview(uint itemId) { }

	// RVA: 0x1E45D68 Offset: 0x1E45D68 VA: 0x1E45D68
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E45E84 Offset: 0x1E45E84 VA: 0x1E45E84
	private void <RefreshTitle>b__46_0() { }

	[CompilerGenerated]
	// RVA: 0x1E45EBC Offset: 0x1E45EBC VA: 0x1E45EBC
	private void <RefreshCountDownLabel>b__51_0() { }

	[CompilerGenerated]
	// RVA: 0x1E45F54 Offset: 0x1E45F54 VA: 0x1E45F54
	private void <RefreshCountDownLabel>b__51_1() { }

	[CompilerGenerated]
	// RVA: 0x1E45F80 Offset: 0x1E45F80 VA: 0x1E45F80
	private void <RefreshBigAwardCDNBG>b__71_0() { }

	[CompilerGenerated]
	// RVA: 0x1E45FD4 Offset: 0x1E45FD4 VA: 0x1E45FD4
	private void <RefreshBigAwardCDNBG>b__71_1() { }

	[CompilerGenerated]
	// RVA: 0x1E46028 Offset: 0x1E46028 VA: 0x1E46028
	private void <ShowNoItemSelectedGuide>b__100_0() { }

	[CompilerGenerated]
	// RVA: 0x1E46038 Offset: 0x1E46038 VA: 0x1E46038
	private void <RefreshExchangeButtonBGSkin>b__102_0() { }

	[CompilerGenerated]
	// RVA: 0x1E460E8 Offset: 0x1E460E8 VA: 0x1E460E8
	private void <ShowWheelGuideStep1>b__134_0() { }

	[CompilerGenerated]
	// RVA: 0x1E461BC Offset: 0x1E461BC VA: 0x1E461BC
	private void <ShowWheelGuideStep2>b__135_0() { }

	[CompilerGenerated]
	// RVA: 0x1E46290 Offset: 0x1E46290 VA: 0x1E46290
	private void <ShowWheelGuideStep3>b__136_0() { }

	[CompilerGenerated]
	// RVA: 0x1E46364 Offset: 0x1E46364 VA: 0x1E46364
	private void <ShowWheelGuideStep4>b__137_0() { }

	// RVA: 0x1E4636C Offset: 0x1E4636C VA: 0x1E4636C
	public void <>iFixBaseProxy_OnContentShow() { }

	// RVA: 0x1E46374 Offset: 0x1E46374 VA: 0x1E46374
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E4637C Offset: 0x1E4637C VA: 0x1E4637C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1E46384 Offset: 0x1E46384 VA: 0x1E46384
	public void <>iFixBaseProxy_ResetToDefaultPreview() { }

	// RVA: 0x1E4638C Offset: 0x1E4638C VA: 0x1E4638C
	public void <>iFixBaseProxy_OnAnimationComplete() { }

	// RVA: 0x1E46394 Offset: 0x1E46394 VA: 0x1E46394
	public UIDrawShopUnlimitedCardPoolController <>iFixBaseProxy_GetCardPoolController() { }

	// RVA: 0x1E4639C Offset: 0x1E4639C VA: 0x1E4639C
	public void <>iFixBaseProxy_RefreshBuyButtonState() { }

	// RVA: 0x1E463A4 Offset: 0x1E463A4 VA: 0x1E463A4
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x1E463AC Offset: 0x1E463AC VA: 0x1E463AC
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x1E463B4 Offset: 0x1E463B4 VA: 0x1E463B4
	public void <>iFixBaseProxy_OnContentClose() { }

	// RVA: 0x1E463BC Offset: 0x1E463BC VA: 0x1E463BC
	public GameObject <>iFixBaseProxy_GetTimeContainsObject() { }

	// RVA: 0x1E463C4 Offset: 0x1E463C4 VA: 0x1E463C4
	public GameObject <>iFixBaseProxy_GetGuaranteedDropObject() { }

	// RVA: 0x1E463CC Offset: 0x1E463CC VA: 0x1E463CC
	public GameObject <>iFixBaseProxy_GetBuyButtonObject() { }

	// RVA: 0x1E463D4 Offset: 0x1E463D4 VA: 0x1E463D4
	public void <>iFixBaseProxy_OnDrawSuccess(object[] P0) { }

	// RVA: 0x1E463DC Offset: 0x1E463DC VA: 0x1E463DC
	public void <>iFixBaseProxy_OnTokenUpdated() { }

	// RVA: 0x1E463E4 Offset: 0x1E463E4 VA: 0x1E463E4
	public void <>iFixBaseProxy_OnItemOwnershipStateChanged() { }

	// RVA: 0x1E463EC Offset: 0x1E463EC VA: 0x1E463EC
	public void <>iFixBaseProxy_OnTokenRewardClaimed(object[] P0) { }

	// RVA: 0x1E463F4 Offset: 0x1E463F4 VA: 0x1E463F4
	public void <>iFixBaseProxy_OnRewardWindowClosed(object[] P0) { }

	// RVA: 0x1E463FC Offset: 0x1E463FC VA: 0x1E463FC
	public void <>iFixBaseProxy_OnSkipDrawAnimation() { }

	// RVA: 0x1E46404 Offset: 0x1E46404 VA: 0x1E46404
	public void <>iFixBaseProxy_OnAnimEvent(string P0) { }

	// RVA: 0x1E4640C Offset: 0x1E4640C VA: 0x1E4640C
	public void <>iFixBaseProxy_TryShowContentGuide() { }

	// RVA: 0x1E46414 Offset: 0x1E46414 VA: 0x1E46414
	public uint[] <>iFixBaseProxy_GetCarouselModelIds() { }

	// RVA: 0x1E4641C Offset: 0x1E4641C VA: 0x1E4641C
	public float <>iFixBaseProxy_GetCarouselInterval() { }

	// RVA: 0x1E46424 Offset: 0x1E46424 VA: 0x1E46424
	public void <>iFixBaseProxy_ShowCarouselPreview(uint P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16582
{

	// Fields
	public static readonly UIDrawShopUnlimitedTokenWheelContentController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__29_0; // 0x8
	public static Comparison<DrawShopWheelExchangeDesc> <>9__64_0; // 0x10

	// Methods

	// RVA: 0x1E4642C Offset: 0x1E4642C VA: 0x1E4642C
	private static void .cctor() { }

	// RVA: 0x1E46490 Offset: 0x1E46490 VA: 0x1E46490
	public void .ctor() { }

	// RVA: 0x1E46498 Offset: 0x1E46498 VA: 0x1E46498
	internal void <InitCGReplayNodes>b__29_0() { }

	// RVA: 0x1E46530 Offset: 0x1E46530 VA: 0x1E46530
	internal int <RefreshExChangeBigAward>b__64_0(DrawShopWheelExchangeDesc a, DrawShopWheelExchangeDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass117_0 // TypeDefIndex: 16583
{

	// Fields
	public GameObject cdnObject; // 0x10
	public GameObject localObject; // 0x18
	public Action successAction; // 0x20

	// Methods

	// RVA: 0x1E4655C Offset: 0x1E4655C VA: 0x1E4655C
	public void .ctor() { }

	// RVA: 0x1E46564 Offset: 0x1E46564 VA: 0x1E46564
	internal void <SetLocalCdnImage>b__0() { }
}
