// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 20584
{

	// Fields
	private const string SHOW_ANIM_KEY = "ShowAnim_Gacha_";
	private const int MAXTABNUMINGRID = 6;
	private const int MAXCOUPONCOUNT = 3;
	private UIGachaView m_View; // 0x150
	private UIModelGacha m_ModelGacha; // 0x158
	private UIModelIchis m_ModelIchis; // 0x160
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x168
	private UIModelInventory m_ModelInventory; // 0x170
	private uint m_LimitPoolGotoTokenChestID; // 0x178
	private int m_SelectedTabIdx; // 0x17C
	private int m_LastSelectedTabIdx; // 0x180
	private uint m_SelectedChestID; // 0x184
	private bool m_NeedShowFilteredGachaTips; // 0x188
	private List<UIGachaTabItemController> m_TabCtrlList; // 0x190
	private UIGachaNormalContent m_NormalContentCtrl; // 0x198
	private UIGachaTurntableContent m_TurntabelContentCtrl; // 0x1A0
	private UIGachaLimitContent m_LimitContentCtrl; // 0x1A8
	private UIGachaTokenContent m_TokenContentCtrl; // 0x1B0
	private UIGachaLimitChestContentController m_limitChestContentCtrl; // 0x1B8
	private UIGachaUnlimitedChestContentController m_UnlimitedChestContentCtrl; // 0x1C0
	private UIWB_Gacha_TW_ContentController m_WBGachaTWContentCtrl; // 0x1C8
	private UINIP26_GachaContentController m_NightPartyGachaContentCtrl; // 0x1D0
	private UIGachaIIVTWContentController m_IIVTWContentCtrl; // 0x1D8
	private UIGachalegendaryNewContentController m_LegendaryContentCtrl; // 0x1E0
	private UIGachaELS_TT53ContentController m_ELSContentCtrl; // 0x1E8
	private UIGachaSilverbladeContentController m_SilverbladeContentCtrl; // 0x1F0
	private UIGachaNB2ContentController m_NB2ContentCtrl; // 0x1F8
	private UIGachaDoubleWheelContentController m_DoubleWheelContentCtrl; // 0x200
	private UISH_GachaContentController m_SH_GachaContentCtrl; // 0x208
	private UIGachaIchisChestContentController m_IchisContentCtrl; // 0x210
	private UIGachaContentBase m_CurContent; // 0x218
	private ILuckySpinContent m_LuckySpinContent; // 0x220
	public UIGachaPreviewManager GachaPreviewManager; // 0x228
	private float m_CGPlayTime; // 0x230
	private bool m_IsActive; // 0x234
	private float m_EnterTime; // 0x238
	private bool m_LoggedWaitNetTime; // 0x23C
	private uint m_GoPosGachaRewradItemId; // 0x240
	private bool m_ForbidEsc; // 0x244
	private FrontendPreviewType m_FrontendPreviewType; // 0x248
	private Vector3 m_OriginalMaskLabelPos; // 0x24C
	private bool m_IsShowAnimHideByPreviewPop; // 0x258
	private UIGachaController.CouponInsufficientPopUpInfo m_LastCouponInsufficientInfo; // 0x260
	public static List<Type> InterestedModel; // 0x0

	// Methods

	// RVA: 0x31440A4 Offset: 0x31440A4 VA: 0x31440A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3144150 Offset: 0x3144150 VA: 0x3144150
	public void Update() { }

	// RVA: 0x31441E0 Offset: 0x31441E0 VA: 0x31441E0
	public static void BeforeInit() { }

	// RVA: 0x31443AC Offset: 0x31443AC VA: 0x31443AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3144EE8 Offset: 0x3144EE8 VA: 0x3144EE8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3144F5C Offset: 0x3144F5C VA: 0x3144F5C Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x3144FBC Offset: 0x3144FBC VA: 0x3144FBC
	public bool IsBlockAchievementTips() { }

	// RVA: 0x3145288 Offset: 0x3145288 VA: 0x3145288
	public void ChangeForbidEscState(bool isForbid) { }

	// RVA: 0x31452E8 Offset: 0x31452E8 VA: 0x31452E8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3140198 Offset: 0x3140198 VA: 0x3140198
	public void RecoverNavigationView() { }

	// RVA: 0x31474A4 Offset: 0x31474A4 VA: 0x31474A4 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3147858 Offset: 0x3147858 VA: 0x3147858 Slot: 71
	protected override bool NeedWaitDataReady() { }

	// RVA: 0x31478B8 Offset: 0x31478B8 VA: 0x31478B8 Slot: 96
	protected override bool NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x3147974 Offset: 0x3147974 VA: 0x3147974 Slot: 106
	protected override void OnTempHidePreview() { }

	// RVA: 0x3147A7C Offset: 0x3147A7C VA: 0x3147A7C Slot: 107
	protected override void OnRecoverPreview() { }

	// RVA: 0x3147B84 Offset: 0x3147B84 VA: 0x3147B84 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x3148310 Offset: 0x3148310 VA: 0x3148310 Slot: 61
	public override void OnCloseAllPopupWindows() { }

	// RVA: 0x3148400 Offset: 0x3148400 VA: 0x3148400 Slot: 116
	protected override bool RecoverPreviewNeedSkipAnim() { }

	// RVA: 0x3148460 Offset: 0x3148460 VA: 0x3148460 Slot: 117
	protected override bool RecoverPreviewNeedSkipKillNotify() { }

	// RVA: 0x31484C0 Offset: 0x31484C0 VA: 0x31484C0 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x314860C Offset: 0x314860C VA: 0x314860C Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x314A6B8 Offset: 0x314A6B8 VA: 0x314A6B8 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x314A864 Offset: 0x314A864 VA: 0x314A864
	private void OpenRulesPopup(uint gachaID) { }

	// RVA: 0x3145F0C Offset: 0x3145F0C VA: 0x3145F0C
	private void SelectChooseTab() { }

	// RVA: 0x314AAA0 Offset: 0x314AAA0 VA: 0x314AAA0
	private void OnAnimPlayBtnClick() { }

	// RVA: 0x314ACEC Offset: 0x314ACEC VA: 0x314ACEC
	private void OnCDNChangeBtnClick() { }

	// RVA: 0x314B78C Offset: 0x314B78C VA: 0x314B78C
	private void OnTitleBtnClick() { }

	// RVA: 0x314B864 Offset: 0x314B864 VA: 0x314B864
	private void OnInterfaceMackClick() { }

	// RVA: 0x314B8C4 Offset: 0x314B8C4 VA: 0x314B8C4
	public void SkipCurrentDrawAnimation() { }

	// RVA: 0x314B9D4 Offset: 0x314B9D4 VA: 0x314B9D4
	private void OnInterfaceContentMaskClick() { }

	// RVA: 0x3145E4C Offset: 0x3145E4C VA: 0x3145E4C
	private int GetDefTabIdx() { }

	// RVA: 0x3145DD8 Offset: 0x3145DD8 VA: 0x3145DD8
	private int ChestID2TabIdx(int chestID) { }

	// RVA: 0x3146160 Offset: 0x3146160 VA: 0x3146160
	private uint TabIdx2ChestID(int tabIdx) { }

	// RVA: 0x3149100 Offset: 0x3149100 VA: 0x3149100
	private bool RefreshSelectedTabAfterGachaTabsFilter() { }

	// RVA: 0x314BC0C Offset: 0x314BC0C VA: 0x314BC0C
	public bool OnTakeScreenshotInSystem() { }

	// RVA: 0x314BF68 Offset: 0x314BF68 VA: 0x314BF68
	public bool CanRespondToGachaTabClick() { }

	// RVA: 0x31492C8 Offset: 0x31492C8 VA: 0x31492C8
	public void OnGachaTabClick(int tabIndex, bool forceRefresh = false) { }

	// RVA: 0x314BFD4 Offset: 0x314BFD4 VA: 0x314BFD4
	public void OnGachaCouponInsufficientBuyClick(uint chestID, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x314A2A4 Offset: 0x314A2A4 VA: 0x314A2A4
	private void ShowGachaCouponInsufficientPopUp(uint chestID, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x31461D8 Offset: 0x31461D8 VA: 0x31461D8
	private void RefreshTabBtnState(bool forceRefresh = false) { }

	// RVA: 0x31496BC Offset: 0x31496BC VA: 0x31496BC
	private void LogLobbyPerformanceWaitNetTime() { }

	// RVA: 0x314C114 Offset: 0x314C114 VA: 0x314C114
	public void RefreshLuckySpinTab(bool needCenter) { }

	// RVA: 0x314C2F0 Offset: 0x314C2F0 VA: 0x314C2F0
	public void ShowLuckySpinTabVFX() { }

	// RVA: 0x314C390 Offset: 0x314C390 VA: 0x314C390
	public void OnlyResetPreviewItemPanelSize() { }

	// RVA: 0x314C598 Offset: 0x314C598 VA: 0x314C598
	private void NavigationToGachaReward(bool isInterrupted) { }

	// RVA: 0x31463FC Offset: 0x31463FC VA: 0x31463FC
	public void RefreshGachaScene() { }

	// RVA: 0x314AED0 Offset: 0x314AED0 VA: 0x314AED0
	private bool CheckNeedPlayAnimation() { }

	// RVA: 0x314D3C4 Offset: 0x314D3C4 VA: 0x314D3C4
	private void RefreshUIScene() { }

	// RVA: 0x3148F88 Offset: 0x3148F88 VA: 0x3148F88
	private void RefreshGachaTabsView() { }

	// RVA: 0x3146B98 Offset: 0x3146B98 VA: 0x3146B98
	private void RefreshGachaBG() { }

	// RVA: 0x3149C74 Offset: 0x3149C74 VA: 0x3149C74
	private void RefreshAnimPlayBtnView() { }

	// RVA: 0x314D69C Offset: 0x314D69C VA: 0x314D69C
	private void RefreshShowChangePlayBtnView() { }

	// RVA: 0x31471FC Offset: 0x31471FC VA: 0x31471FC
	private void RefreshPropsViewNew() { }

	// RVA: 0x314D928 Offset: 0x314D928 VA: 0x314D928
	private bool GetValidLimitPoolTokenUseChannel(uint tokenItemID) { }

	// RVA: 0x314DA90 Offset: 0x314DA90 VA: 0x314DA90
	private void RefreshLimitPoolGotoToken(uint chestID, uint tokenItemID) { }

	// RVA: 0x314D89C Offset: 0x314D89C VA: 0x314D89C
	private void CloseLimitPoolGotoToken() { }

	// RVA: 0x314DCE8 Offset: 0x314DCE8 VA: 0x314DCE8
	private void OnLimitPoolExchangeClick() { }

	// RVA: 0x314D4C4 Offset: 0x314D4C4 VA: 0x314D4C4
	private void RefreshContentView() { }

	// RVA: 0x314DF38 Offset: 0x314DF38 VA: 0x314DF38
	public void RefreshGameViewSetting() { }

	// RVA: 0x314E070 Offset: 0x314E070 VA: 0x314E070
	public void RefreshShowAvatar() { }

	// RVA: 0x314E150 Offset: 0x314E150 VA: 0x314E150 Slot: 40
	public override void Hide() { }

	// RVA: 0x314E254 Offset: 0x314E254 VA: 0x314E254 Slot: 39
	public override void Show() { }

	// RVA: 0x314E328 Offset: 0x314E328 VA: 0x314E328
	private void HideViewOnPlayAnimtion(UiGachaHideContentContext ctx) { }

	// RVA: 0x314E674 Offset: 0x314E674 VA: 0x314E674
	private void ShowViewOnOverAnimtion(UiGachaShowContentContext ctx) { }

	// RVA: 0x314E9A4 Offset: 0x314E9A4 VA: 0x314E9A4
	public uint GetCurGachaId() { }

	// RVA: 0x314EA50 Offset: 0x314EA50 VA: 0x314EA50
	public bool ShouldScalePreviewPanByViewport(FrontendPreviewType previewType) { }

	// RVA: 0x314C6AC Offset: 0x314C6AC VA: 0x314C6AC
	private UIGachaContentBase GetGachaContent(ELottery.Type type, uint gachaID) { }

	// RVA: 0x314EBF8 Offset: 0x314EBF8 VA: 0x314EBF8
	public bool NeedUpdateTokenByBackPack() { }

	// RVA: 0x3148DF8 Offset: 0x3148DF8 VA: 0x3148DF8
	private void CheckGachaOpen() { }

	// RVA: 0x314978C Offset: 0x314978C VA: 0x314978C
	private void InitGachaTab() { }

	// RVA: 0x314EDB0 Offset: 0x314EDB0 VA: 0x314EDB0
	private void OnOpenRewardPanel() { }

	// RVA: 0x314EE1C Offset: 0x314EE1C VA: 0x314EE1C
	private void OnCloseRewardPanel(UiGachaOnCloseRewardpanelContext ctx) { }

	// RVA: 0x314F048 Offset: 0x314F048 VA: 0x314F048
	private bool ShowLuckySpinPhase1() { }

	// RVA: 0x3149A54 Offset: 0x3149A54 VA: 0x3149A54
	private bool ShowLuckySpinPhase2() { }

	// RVA: 0x314F268 Offset: 0x314F268 VA: 0x314F268
	private void OnGachaAnimSkip() { }

	// RVA: 0x314E588 Offset: 0x314E588 VA: 0x314E588
	public void PlayShowAnim(bool isShow) { }

	// RVA: 0x314F2D0 Offset: 0x314F2D0 VA: 0x314F2D0
	public void SetInterfaceMaskEnable(UiGachaSkipMaskShowContext ctx) { }

	// RVA: 0x314E4D8 Offset: 0x314E4D8 VA: 0x314E4D8
	public void SetContentMaskEnable(bool v) { }

	// RVA: 0x314F708 Offset: 0x314F708 VA: 0x314F708 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x314F7E0 Offset: 0x314F7E0 VA: 0x314F7E0
	private void OnRewardPoolOpen() { }

	// RVA: 0x314FA48 Offset: 0x314FA48 VA: 0x314FA48
	private void OnRewardPoolClose(uint gachaId) { }

	// RVA: 0x314F9C0 Offset: 0x314F9C0 VA: 0x314F9C0
	private void ShowChangeSceneMask() { }

	// RVA: 0x314776C Offset: 0x314776C VA: 0x314776C
	private void CloseRewardPool() { }

	// RVA: 0x314FC14 Offset: 0x314FC14 VA: 0x314FC14
	private void OnRewardPoolItemSelected(UiGachaPoolItemSelectContext ctx) { }

	// RVA: 0x314FDFC Offset: 0x314FDFC VA: 0x314FDFC
	private void OnAnimOver() { }

	// RVA: 0x314FF28 Offset: 0x314FF28 VA: 0x314FF28
	private void OnAvatarClear() { }

	// RVA: 0x314D43C Offset: 0x314D43C VA: 0x314D43C
	private bool CurrentAnimationIsFullScreen() { }

	// RVA: 0x314B448 Offset: 0x314B448 VA: 0x314B448
	private void CheckForPlayGachaAnimation() { }

	// RVA: 0x314FF90 Offset: 0x314FF90 VA: 0x314FF90
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3150050 Offset: 0x3150050 VA: 0x3150050
	private void OnExchangeExtraReward(UiGachaExchangeSucessContext ctx) { }

	// RVA: 0x31500B8 Offset: 0x31500B8 VA: 0x31500B8
	private void OnCompletionExtraRewardClaimed(uint chestID) { }

	// RVA: 0x3150120 Offset: 0x3150120 VA: 0x3150120
	private void OnTokenTowerPrivilegeSelect(LegendClothPrivilege ctx) { }

	// RVA: 0x3150194 Offset: 0x3150194 VA: 0x3150194
	private void OnBooyahPassPreviewShow() { }

	// RVA: 0x3150354 Offset: 0x3150354 VA: 0x3150354 Slot: 73
	public override List<string> GetNeedShowUI3dObjectNames() { }

	// RVA: 0x31504AC Offset: 0x31504AC VA: 0x31504AC Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3150514 Offset: 0x3150514 VA: 0x3150514 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x315067C Offset: 0x315067C VA: 0x315067C Slot: 99
	protected override FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x3150718 Offset: 0x3150718 VA: 0x3150718
	public void .ctor() { }

	// RVA: 0x31507C0 Offset: 0x31507C0 VA: 0x31507C0
	private static void .cctor() { }

	// RVA: 0x3150AE0 Offset: 0x3150AE0 VA: 0x3150AE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3150AE8 Offset: 0x3150AE8 VA: 0x3150AE8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3150AF0 Offset: 0x3150AF0 VA: 0x3150AF0
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x3150AF8 Offset: 0x3150AF8 VA: 0x3150AF8
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3150B00 Offset: 0x3150B00 VA: 0x3150B00
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3150B08 Offset: 0x3150B08 VA: 0x3150B08
	public bool <>iFixBaseProxy_NeedWaitDataReady() { }

	// RVA: 0x3150B10 Offset: 0x3150B10 VA: 0x3150B10
	public bool <>iFixBaseProxy_NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x3150B18 Offset: 0x3150B18 VA: 0x3150B18
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x3150B20 Offset: 0x3150B20 VA: 0x3150B20
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x3150B28 Offset: 0x3150B28 VA: 0x3150B28
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x3150B30 Offset: 0x3150B30 VA: 0x3150B30
	public void <>iFixBaseProxy_OnCloseAllPopupWindows() { }

	// RVA: 0x3150B38 Offset: 0x3150B38 VA: 0x3150B38
	public bool <>iFixBaseProxy_RecoverPreviewNeedSkipAnim() { }

	// RVA: 0x3150B40 Offset: 0x3150B40 VA: 0x3150B40
	public bool <>iFixBaseProxy_RecoverPreviewNeedSkipKillNotify() { }

	// RVA: 0x3150B48 Offset: 0x3150B48 VA: 0x3150B48
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x3150B50 Offset: 0x3150B50 VA: 0x3150B50
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3150B58 Offset: 0x3150B58 VA: 0x3150B58
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3150B60 Offset: 0x3150B60 VA: 0x3150B60
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x3150B68 Offset: 0x3150B68 VA: 0x3150B68
	public List<string> <>iFixBaseProxy_GetNeedShowUI3dObjectNames() { }

	// RVA: 0x3150B70 Offset: 0x3150B70 VA: 0x3150B70
	public FrontEndPreviewComponent <>iFixBaseProxy_GetFrontEndPreviewComponent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CouponInsufficientPopUpInfo // TypeDefIndex: 20580
{

	// Fields
	public uint ChestID; // 0x10
	public UIModelGacha.GachaDrawType DrawType; // 0x14

	// Methods

	// RVA: 0x314C0CC Offset: 0x314C0CC VA: 0x314C0CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20581
{

	// Fields
	public static readonly UIGachaController.<>c <>9; // 0x0
	public static Converter<CSSharedItemData, uint> <>9__83_0; // 0x8

	// Methods

	// RVA: 0x3150B78 Offset: 0x3150B78 VA: 0x3150B78
	private static void .cctor() { }

	// RVA: 0x3150BDC Offset: 0x3150BDC VA: 0x3150BDC
	public void .ctor() { }

	// RVA: 0x3150BE4 Offset: 0x3150BE4 VA: 0x3150BE4
	internal uint <ShowGachaCouponInsufficientPopUp>b__83_0(CSSharedItemData coupon) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 20582
{

	// Fields
	public UIGachaController <>4__this; // 0x10
	public bool needShowAnim; // 0x18

	// Methods

	// RVA: 0x314C6A4 Offset: 0x314C6A4 VA: 0x314C6A4
	public void .ctor() { }

	// RVA: 0x3150BFC Offset: 0x3150BFC VA: 0x3150BFC
	internal void <RefreshGachaScene>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass99_0 // TypeDefIndex: 20583
{

	// Fields
	public uint tokenItemID; // 0x10

	// Methods

	// RVA: 0x3150EB4 Offset: 0x3150EB4 VA: 0x3150EB4
	public void .ctor() { }

	// RVA: 0x3150EBC Offset: 0x3150EBC VA: 0x3150EBC
	internal void <RefreshLimitPoolGotoToken>b__0() { }
}
