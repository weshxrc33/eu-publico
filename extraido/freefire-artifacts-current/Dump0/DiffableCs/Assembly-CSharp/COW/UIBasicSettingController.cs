// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBasicSettingController : UISettingContentBase, IUIModelDataChangeObserver // TypeDefIndex: 19059
{

	// Fields
	private const int TOGGLE_GROUP_ID = 117;
	private UIBasicSettingView m_View; // 0xC0
	private UIModelSetting m_Model; // 0xC8
	private UITipsNormalController m_BindAccountTipsController; // 0xD0
	private UITipsNormalController m_AntiAddictionBRMinorBindRequestTipsController; // 0xD8
	private UITipsNormalController m_AntiAddictionBRAgeVerifyTipsController; // 0xE0
	private string FIRSTSYNCEDUIFX; // 0xE8
	private UICommonSettingItemController m_AutoUploadItemCtrl; // 0xF0
	private UIModelConnectionReport m_ConnectionModel; // 0xF8
	private UIButton[] m_HideIngameGO; // 0x100
	private List<PopMenuData> m_LanDataList; // 0x108
	private List<UISettingAccountBtnController> m_AccountBtnList; // 0x110
	private UIModelLogin m_LoginModel; // 0x118
	private UIModelPlayGamesService m_ModelPGS; // 0x120
	private BasicSettingInfo m_SettingInfo; // 0x128
	private UISelectLanguageController m_UISelectLanguageController; // 0x130
	private Dictionary<int, bool> m_PlatformSupportSignin; // 0x138
	private bool m_NeedRefreshBtnState; // 0x140
	private UIModelUser m_UserModel; // 0x148
	private UIModelAntiAddiction m_AntiAddictionModel; // 0x150
	private UIModelOTP m_OTPModel; // 0x158
	private UIModelAgeCtrlByStore m_AgeCtrlByStoreModel; // 0x160
	private UIModelSceneEdit m_ModelSceneEdit; // 0x168
	private int m_BRAgeVerifyStateLabelDefaultWidth; // 0x170
	private int m_BRAgeVerifyStateLabelDefaultHeight; // 0x174
	private int m_BRAgeVerifyStateLabelDefaultLeftAnchor; // 0x178
	private int m_BRAgeVerifyStateLabelDefaultRightAnchor; // 0x17C
	private bool m_IsBRSettingVerificationInfoPending; // 0x180
	private const float BR_AGE_VERIFY_LOADING_TIMEOUT_SECONDS = 15;
	private bool m_IsBRAgeVerifyRequesting; // 0x181
	private uint m_BRAgeVerifyLoadingTimeoutCallId; // 0x184
	private UIWaitingForRequestCircleController m_BRAgeVerifyLoadingCtrl; // 0x188
	private UIModelProfile m_ModelProfile; // 0x190
	private UIModelWeaponPower m_ModelWeaponPower; // 0x198
	private UIModelLocation m_ModelLocalization; // 0x1A0
	private bool m_OccupationShow; // 0x1A8
	private uint m_LeftTimeDelayCallId; // 0x1AC
	private uint m_TRLeftTimeDelayCallId; // 0x1B0
	private uint m_UnbindCoolDownDelayCallId; // 0x1B4
	private bool m_SocialPrivacyShow; // 0x1B8
	private bool m_SocialPrivacyShowClick; // 0x1B9
	private const uint RED_TIP_ID_SYNC_SETTING = 10100001;
	private const uint RED_TIP_ID_AUTO_UPLOAD_SETTING = 10100002;
	private const uint RED_TIP_ID_BROWSER_CACHE = 10100003;
	private const string US_AGE_VERIFY_BUTTON_ENABLED_SPRITE = "UI_Btn_01_Small_Press";
	private const string US_AGE_VERIFY_BUTTON_DISABLED_SPRITE = "UI_Btn_0102_Small_Disable";
	private List<UICommonSettingContentController> m_CtrlList; // 0x1C0
	private List<CommonSettingContentData> m_DataList; // 0x1C8
	private UISyncSettingConfirmController m_Ctrl; // 0x1D0
	private const string m_PageShownPlayerPrefsKey = "NetworkSettingPageShown";

	// Properties
	private UIModelConnectionReport ConnectionModel { get; }
	private bool ShowOccupationSwitch { get; }

	// Methods

	// RVA: 0x29DCCC4 Offset: 0x29DCCC4 VA: 0x29DCCC4
	private UIModelConnectionReport get_ConnectionModel() { }

	// RVA: 0x29DCD98 Offset: 0x29DCD98 VA: 0x29DCD98 Slot: 56
	public override void SetInGameShow(bool isInGame) { }

	// RVA: 0x29DCE8C Offset: 0x29DCE8C VA: 0x29DCE8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x29DCF38 Offset: 0x29DCF38 VA: 0x29DCF38 Slot: 57
	protected override void InitSettingInfo() { }

	// RVA: 0x29DD058 Offset: 0x29DD058 VA: 0x29DD058 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x29DD32C Offset: 0x29DD32C VA: 0x29DD32C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x29DDD70 Offset: 0x29DDD70 VA: 0x29DDD70 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x29DE26C Offset: 0x29DE26C VA: 0x29DE26C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29E1D1C Offset: 0x29E1D1C VA: 0x29E1D1C
	protected void InitChooseAgeView() { }

	// RVA: 0x29E48BC Offset: 0x29E48BC VA: 0x29E48BC
	private void RefreshChooseAgeVerifyView(bool forceCDOK = false) { }

	// RVA: 0x29E4E4C Offset: 0x29E4E4C VA: 0x29E4E4C
	private void OnBtnAgeGroupChildWithVerifyClick() { }

	// RVA: 0x29E51B8 Offset: 0x29E51B8 VA: 0x29E51B8
	private void OnBtnAgeGroupAdultWithVerifyClick() { }

	// RVA: 0x29E5524 Offset: 0x29E5524 VA: 0x29E5524
	private void OnBtnAgeGroupCannotChangeClick() { }

	// RVA: 0x29E560C Offset: 0x29E560C VA: 0x29E560C
	private void OnBtnRebindPhoneClick() { }

	// RVA: 0x29E5844 Offset: 0x29E5844 VA: 0x29E5844
	private void OnBtnCannotRebindPhoneClick() { }

	// RVA: 0x29E592C Offset: 0x29E592C VA: 0x29E592C
	private void OnLoginHistoryBtnClick() { }

	// RVA: 0x29E5AAC Offset: 0x29E5AAC VA: 0x29E5AAC
	private void OnBindAccountBtnClick() { }

	// RVA: 0x29E5D3C Offset: 0x29E5D3C VA: 0x29E5D3C
	private void OnAccountManagementBtnClick() { }

	// RVA: 0x29E5F0C Offset: 0x29E5F0C VA: 0x29E5F0C
	private void OnSecurityCenterBtnClick() { }

	// RVA: 0x29E2178 Offset: 0x29E2178 VA: 0x29E2178
	private void InitRedTip() { }

	// RVA: 0x29E60BC Offset: 0x29E60BC VA: 0x29E60BC
	private void OnSecurityLevelTipClick() { }

	// RVA: 0x29E6238 Offset: 0x29E6238 VA: 0x29E6238
	private void OnAccountBindBtnClick() { }

	// RVA: 0x29E635C Offset: 0x29E635C VA: 0x29E635C
	private void OnAccountUnBindBtnClick() { }

	// RVA: 0x29E6480 Offset: 0x29E6480 VA: 0x29E6480
	private void OnBtnDMAPolicyClick() { }

	// RVA: 0x29E664C Offset: 0x29E664C VA: 0x29E664C
	private void OnAccountReBindBtnClick() { }

	// RVA: 0x29E6770 Offset: 0x29E6770 VA: 0x29E6770
	private void OnAccountCancelBindBtnClick() { }

	// RVA: 0x29E6A48 Offset: 0x29E6A48 VA: 0x29E6A48
	private void OnCoolDownTipClick() { }

	// RVA: 0x29E3990 Offset: 0x29E3990 VA: 0x29E3990
	private void InitPGSConnection() { }

	// RVA: 0x29E3B10 Offset: 0x29E3B10 VA: 0x29E3B10
	private void InitDMABtn() { }

	// RVA: 0x29E6E1C Offset: 0x29E6E1C VA: 0x29E6E1C
	private bool ShouldShowPGSConnectionBtn() { }

	// RVA: 0x29E7040 Offset: 0x29E7040 VA: 0x29E7040
	private bool CanWriteToPGSRecall() { }

	// RVA: 0x29E43CC Offset: 0x29E43CC VA: 0x29E43CC
	private void RefreshAutoDownloadSetting() { }

	// RVA: 0x29E730C Offset: 0x29E730C VA: 0x29E730C
	private CommonSettingItemDataToggleBtns CreateAutoDownloadSettingData() { }

	// RVA: 0x29E4224 Offset: 0x29E4224 VA: 0x29E4224
	private void InitDebugUpload() { }

	// RVA: 0x29E780C Offset: 0x29E780C VA: 0x29E780C
	private void OnBtnBugReportClick() { }

	// RVA: 0x29E7960 Offset: 0x29E7960 VA: 0x29E7960
	public void OnBtnDeleteAccountClick() { }

	// RVA: 0x29E7E44 Offset: 0x29E7E44 VA: 0x29E7E44
	private void CheckCommerceIAPMapForDelAccount(UISecondConfirmContoller confirmWnd) { }

	// RVA: 0x29E802C Offset: 0x29E802C VA: 0x29E802C
	private void OnRequestSlotInfoDoneForDelAccount(UISecondConfirmContoller confirmWnd, bool success) { }

	// RVA: 0x29E82BC Offset: 0x29E82BC VA: 0x29E82BC
	private bool HasAnyPublishedCommerceIAPMap() { }

	// RVA: 0x29E84DC Offset: 0x29E84DC VA: 0x29E84DC Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x29E8560 Offset: 0x29E8560 VA: 0x29E8560
	private IEnumerator RefreshScroll() { }

	// RVA: 0x29E46D8 Offset: 0x29E46D8 VA: 0x29E46D8
	private void ResetScrollViewWidth() { }

	// RVA: 0x29E8764 Offset: 0x29E8764 VA: 0x29E8764
	public void SetPopupWnd(UIModelSetting.SyncStatus status) { }

	// RVA: 0x29E89CC Offset: 0x29E89CC VA: 0x29E89CC
	public void UploadSetting() { }

	// RVA: 0x29E8A34 Offset: 0x29E8A34 VA: 0x29E8A34
	private void OnWebViewClearCacheClick() { }

	[IteratorStateMachine]
	// RVA: 0x29E8EC4 Offset: 0x29E8EC4 VA: 0x29E8EC4
	private IEnumerator RepositionSettingTableNextFrame() { }

	// RVA: 0x29E8F78 Offset: 0x29E8F78 VA: 0x29E8F78
	private void OnBtnSendNetworkReportClick() { }

	// RVA: 0x29E6F9C Offset: 0x29E6F9C VA: 0x29E6F9C
	private void RefreshPGSConnectionView() { }

	// RVA: 0x29E906C Offset: 0x29E906C VA: 0x29E906C
	private void RefreshPGSConnectionLabel(bool isAuthorized) { }

	// RVA: 0x29E9168 Offset: 0x29E9168 VA: 0x29E9168
	private void ShowPGSConnectedTips() { }

	// RVA: 0x29E9250 Offset: 0x29E9250 VA: 0x29E9250
	private void AfterPGSManualSignIn() { }

	// RVA: 0x29E92B8 Offset: 0x29E92B8 VA: 0x29E92B8
	private void SignInPGS() { }

	// RVA: 0x29E9408 Offset: 0x29E9408 VA: 0x29E9408
	private void OnBtnPGSConnectionClick() { }

	// RVA: 0x29E98E0 Offset: 0x29E98E0 VA: 0x29E98E0
	private void RefreshNetworkReportBtnState(bool reset_to_default = false) { }

	// RVA: 0x29E9A78 Offset: 0x29E9A78 VA: 0x29E9A78
	private void OnDownloadClick() { }

	// RVA: 0x29E9BC8 Offset: 0x29E9BC8 VA: 0x29E9BC8
	private void OnUploadClick() { }

	// RVA: 0x29E9D18 Offset: 0x29E9D18 VA: 0x29E9D18
	private void OnSyncSettingBtnClick() { }

	// RVA: 0x29E9DF0 Offset: 0x29E9DF0 VA: 0x29E9DF0
	private void OnBrowserCacheSettingTipClick() { }

	// RVA: 0x29E9EC8 Offset: 0x29E9EC8 VA: 0x29E9EC8
	private void OnSyncSettingTipClick() { }

	// RVA: 0x29EA0F4 Offset: 0x29EA0F4 VA: 0x29EA0F4
	private void OnNetworkReportTipClick() { }

	// RVA: 0x29E1740 Offset: 0x29E1740 VA: 0x29E1740
	private void InitBindPlatformDict() { }

	// RVA: 0x29EA320 Offset: 0x29EA320 VA: 0x29EA320
	private void CheckPlatformBtnState(PlatformType platformType) { }

	// RVA: 0x29EA3E4 Offset: 0x29EA3E4 VA: 0x29EA3E4
	private bool CheckPlatformBindBtnCanShow(PlatformType platformType) { }

	// RVA: 0x29DFCD8 Offset: 0x29DFCD8 VA: 0x29DFCD8
	private void SetSecondaryShow() { }

	// RVA: 0x29DFFE0 Offset: 0x29DFFE0 VA: 0x29DFFE0
	private void SetThirdShow() { }

	// RVA: 0x29EA4C8 Offset: 0x29EA4C8 VA: 0x29EA4C8
	private void RefreshBindshow() { }

	// RVA: 0x29EA930 Offset: 0x29EA930 VA: 0x29EA930
	private void CloseAllBindUI() { }

	// RVA: 0x29EAA68 Offset: 0x29EAA68 VA: 0x29EAA68
	private void ResetThirdStateLabel() { }

	// RVA: 0x29E8614 Offset: 0x29E8614 VA: 0x29E8614
	private void RefreshRecommendIcon() { }

	// RVA: 0x29EA704 Offset: 0x29EA704 VA: 0x29EA704
	private void RefreshSecurityLevelShow() { }

	// RVA: 0x29EAB34 Offset: 0x29EAB34 VA: 0x29EAB34
	private void RefreshEmailOrPhone() { }

	// RVA: 0x29EAD24 Offset: 0x29EAD24 VA: 0x29EAD24
	private void RefreshCoolDownState() { }

	// RVA: 0x29EAE5C Offset: 0x29EAE5C VA: 0x29EAE5C
	private void CheckCountDownFinishedProcess() { }

	// RVA: 0x29E2370 Offset: 0x29E2370 VA: 0x29E2370
	private void InitBindAccountSetting(SDKBind.PlatformBindingInfo info) { }

	// RVA: 0x29E150C Offset: 0x29E150C VA: 0x29E150C
	private void UpdateBindAccountTips() { }

	// RVA: 0x29E342C Offset: 0x29E342C VA: 0x29E342C
	private bool ShouldShowCustomService() { }

	// RVA: 0x29E3770 Offset: 0x29E3770 VA: 0x29E3770
	private bool ShouldShowBugReportBtn() { }

	// RVA: 0x29E35F8 Offset: 0x29E35F8 VA: 0x29E35F8
	private bool ShouldShowDeleteAccountBtn() { }

	// RVA: 0x29E1A20 Offset: 0x29E1A20 VA: 0x29E1A20
	private void InitBtnClickDelegete() { }

	// RVA: 0x29E18FC Offset: 0x29E18FC VA: 0x29E18FC
	private void InitLanguageSetting() { }

	// RVA: 0x29EB634 Offset: 0x29EB634 VA: 0x29EB634
	public void RefreshSyncSetting() { }

	// RVA: 0x29EB298 Offset: 0x29EB298 VA: 0x29EB298
	private void InitLanguageList() { }

	// RVA: 0x29EB9E4 Offset: 0x29EB9E4 VA: 0x29EB9E4
	public void ConfirmSetLan(int value) { }

	// RVA: 0x29EBC0C Offset: 0x29EBC0C VA: 0x29EBC0C
	private CommonSettingItemDataToggleBtns CreateAccountRestoreData() { }

	// RVA: 0x29EBF54 Offset: 0x29EBF54 VA: 0x29EBF54
	private void OnAccountRestoreTipClick() { }

	// RVA: 0x29EC180 Offset: 0x29EC180 VA: 0x29EC180
	private CommonSettingItemDataToggleBtns CreateAccountBackUpData() { }

	// RVA: 0x29EC4C8 Offset: 0x29EC4C8 VA: 0x29EC4C8
	private void OnAccountBackUpTipClick() { }

	// RVA: 0x29EC6F4 Offset: 0x29EC6F4 VA: 0x29EC6F4
	private void OnBtnAccountRestoreClick() { }

	// RVA: 0x29EC94C Offset: 0x29EC94C VA: 0x29EC94C
	private void RefreshAccountRestoreAndBackUpContainer() { }

	// RVA: 0x29ECAF0 Offset: 0x29ECAF0 VA: 0x29ECAF0
	private void OnBtnAccountBackUpClick() { }

	// RVA: 0x29E3CBC Offset: 0x29E3CBC VA: 0x29E3CBC
	private CommonSettingContentData CreateAccountRestoreAndBackUpBlockData() { }

	// RVA: 0x29ECD24 Offset: 0x29ECD24 VA: 0x29ECD24
	private void onBtnTermsOfServiceClick() { }

	// RVA: 0x29ECE24 Offset: 0x29ECE24 VA: 0x29ECE24
	private void onBtnPrivacyPolicyClick() { }

	// RVA: 0x29ECF24 Offset: 0x29ECF24 VA: 0x29ECF24
	private void OnLanPopMenuBtnClick() { }

	// RVA: 0x29ED1B0 Offset: 0x29ED1B0 VA: 0x29ED1B0
	private void OnRestoreBtnClick() { }

	// RVA: 0x29ED350 Offset: 0x29ED350 VA: 0x29ED350
	private void GotoCustomerService() { }

	[IteratorStateMachine]
	// RVA: 0x29ED29C Offset: 0x29ED29C VA: 0x29ED29C
	private IEnumerator RestoreCoroutine() { }

	// RVA: 0x29ED450 Offset: 0x29ED450 VA: 0x29ED450
	private bool IsNeedShowLogOutAllDevice() { }

	// RVA: 0x29ED53C Offset: 0x29ED53C VA: 0x29ED53C
	private void OnDebugUploadBtnClick() { }

	// RVA: 0x29E0250 Offset: 0x29E0250 VA: 0x29E0250
	private void SetFourthShow() { }

	// RVA: 0x29ED9B0 Offset: 0x29ED9B0 VA: 0x29ED9B0
	private bool HasCompletedAgeAuthForSetting() { }

	// RVA: 0x29DFC30 Offset: 0x29DFC30 VA: 0x29DFC30
	private void CacheBRAgeVerifyStateLabelLayout() { }

	// RVA: 0x29ED870 Offset: 0x29ED870 VA: 0x29ED870
	private void SetBRAgeVerifyStateLabelLayout(bool isCommsRestricted) { }

	// RVA: 0x29ED768 Offset: 0x29ED768 VA: 0x29ED768
	private bool IsUSAgeRestricted() { }

	// RVA: 0x29ED654 Offset: 0x29ED654 VA: 0x29ED654
	private void RefreshUSAgeVerificationButtonState(bool canInteract) { }

	// RVA: 0x29EDA80 Offset: 0x29EDA80 VA: 0x29EDA80
	private bool CanShowAgeVerifyEntry() { }

	// RVA: 0x29EDB04 Offset: 0x29EDB04 VA: 0x29EDB04
	private bool CanShowAgeResetEntry() { }

	// RVA: 0x29E014C Offset: 0x29E014C VA: 0x29E014C
	private void RequestUserVerificationInfoForAntiAddict() { }

	// RVA: 0x29E0F0C Offset: 0x29E0F0C VA: 0x29E0F0C
	private void RefreshAntiAddictionBRContainer() { }

	[IteratorStateMachine]
	// RVA: 0x29EDE44 Offset: 0x29EDE44 VA: 0x29EDE44
	private IEnumerator RefreshAntiAddictionBRLayoutCoroutine() { }

	// RVA: 0x29EDEF8 Offset: 0x29EDEF8 VA: 0x29EDEF8
	private void RefreshMinorGuardianInfo() { }

	// RVA: 0x29EDC70 Offset: 0x29EDC70 VA: 0x29EDC70
	private void RefreshMinorPlayedTime() { }

	// RVA: 0x29EE754 Offset: 0x29EE754 VA: 0x29EE754
	private void StartLeftTimeUpdate() { }

	// RVA: 0x29DD600 Offset: 0x29DD600 VA: 0x29DD600
	private void StopLeftTimeUpdate() { }

	// RVA: 0x29EE550 Offset: 0x29EE550 VA: 0x29EE550
	private void StartUnbindCoolDownCountDown() { }

	// RVA: 0x29EE878 Offset: 0x29EE878 VA: 0x29EE878
	private void UpdateUnbindCoolDownLabel(ulong remainingSeconds) { }

	// RVA: 0x29DD778 Offset: 0x29DD778 VA: 0x29DD778
	private void StopUnbindCoolDownUpdate() { }

	// RVA: 0x29EEAF8 Offset: 0x29EEAF8 VA: 0x29EEAF8
	private void RefreshAdultInfo() { }

	[IteratorStateMachine]
	// RVA: 0x29EEBEC Offset: 0x29EEBEC VA: 0x29EEBEC
	private IEnumerator RefreshAdultInfoCourtine() { }

	// RVA: 0x29EECA0 Offset: 0x29EECA0 VA: 0x29EECA0
	private void BeginBRAgeVerifyLoading() { }

	// RVA: 0x29DD4A4 Offset: 0x29DD4A4 VA: 0x29DD4A4
	private void EndBRAgeVerifyLoading() { }

	// RVA: 0x29EEFC0 Offset: 0x29EEFC0 VA: 0x29EEFC0
	private void OnAntiAddictionBRVerifyBtnClick() { }

	// RVA: 0x29EF490 Offset: 0x29EF490 VA: 0x29EF490
	private void OnAntiAddictionBRChangeBindBtnClick() { }

	// RVA: 0x29EF860 Offset: 0x29EF860 VA: 0x29EF860
	private void OnAntiAddictionBRMinorBindBtnClick() { }

	// RVA: 0x29EF978 Offset: 0x29EF978 VA: 0x29EF978
	private void OnAntiAddictionBRMinorCancelBindBtnClick() { }

	// RVA: 0x29EF9E0 Offset: 0x29EF9E0 VA: 0x29EF9E0
	private void OnAntiAddictionBRMinorUnBindBtnClick() { }

	// RVA: 0x29EFF54 Offset: 0x29EFF54 VA: 0x29EFF54
	private void OnAntiAddictionBRMinorCancelUnBindBtnClick() { }

	// RVA: 0x29F0324 Offset: 0x29F0324 VA: 0x29F0324
	private void OnAntiAddictionBRMinorBindRequestBtnClick() { }

	// RVA: 0x29F0460 Offset: 0x29F0460 VA: 0x29F0460
	private void OnAntiAddictionBRAdultManagementBtnClick() { }

	// RVA: 0x29F0570 Offset: 0x29F0570 VA: 0x29F0570
	private void OnAntiAddictionBRVerifyCDTipsBtnClick() { }

	// RVA: 0x29F0764 Offset: 0x29F0764 VA: 0x29F0764
	private string GetAgeResetBlockedTips() { }

	// RVA: 0x29E0BC4 Offset: 0x29E0BC4 VA: 0x29E0BC4
	private void SetAntiAddictionTRShow() { }

	[IteratorStateMachine]
	// RVA: 0x29F0CA4 Offset: 0x29F0CA4 VA: 0x29F0CA4
	private IEnumerator RefreshAntiAddictionTRLayoutCoroutine() { }

	// RVA: 0x29F0854 Offset: 0x29F0854 VA: 0x29F0854
	private void RefreshTRMinorUnBind(bool hasMsdkGuardian) { }

	// RVA: 0x29F0D58 Offset: 0x29F0D58 VA: 0x29F0D58
	private void OnAntiAddictionTRMinorUnBindBtnClick() { }

	// RVA: 0x29F097C Offset: 0x29F097C VA: 0x29F097C
	private void RefreshTRMinorPlayedTime() { }

	// RVA: 0x29F1128 Offset: 0x29F1128 VA: 0x29F1128
	private void StartTRLeftTimeUpdate() { }

	// RVA: 0x29DD6BC Offset: 0x29DD6BC VA: 0x29DD6BC
	private void StopTRLeftTimeUpdate() { }

	// RVA: 0x29F124C Offset: 0x29F124C VA: 0x29F124C
	private void OnAntiAddictionTRBindLinkBtnClick() { }

	// RVA: 0x29F1324 Offset: 0x29F1324 VA: 0x29F1324
	private void OnAntiAddictionTRWebLinkBtnClick() { }

	// RVA: 0x29DD834 Offset: 0x29DD834 VA: 0x29DD834
	private bool get_ShowOccupationSwitch() { }

	// RVA: 0x29E3FA0 Offset: 0x29E3FA0 VA: 0x29E3FA0
	private CommonSettingContentData CreatePrivateSettingBlockData() { }

	// RVA: 0x29F2144 Offset: 0x29F2144 VA: 0x29F2144
	private CommonSettingItemDataToggleBtns CreateWeaponPowerData() { }

	// RVA: 0x29F33F4 Offset: 0x29F33F4 VA: 0x29F33F4
	public void OnWeaponPowerLeaderBoardPrivacySwitchClick(bool enable) { }

	// RVA: 0x29F347C Offset: 0x29F347C VA: 0x29F347C
	private int SetWeaponSkinLeaderBoardHidePlayerInfoSetting() { }

	// RVA: 0x29F1DDC Offset: 0x29F1DDC VA: 0x29F1DDC
	private CommonSettingItemDataToggleBtns CreateOccupationShowData() { }

	// RVA: 0x29F3510 Offset: 0x29F3510 VA: 0x29F3510
	private void OnOccupationSwitchClick(bool show) { }

	// RVA: 0x29F3578 Offset: 0x29F3578 VA: 0x29F3578
	private int GetOccupationOpenSetting() { }

	// RVA: 0x29F1A74 Offset: 0x29F1A74 VA: 0x29F1A74
	private CommonSettingItemDataToggleBtns CreateSocialPrivacyShowData() { }

	// RVA: 0x29F3620 Offset: 0x29F3620 VA: 0x29F3620
	private void OnSocialPrivacyClick(bool open) { }

	// RVA: 0x29F3688 Offset: 0x29F3688 VA: 0x29F3688
	private int GetSocialPrivacySetting() { }

	// RVA: 0x29F1618 Offset: 0x29F1618 VA: 0x29F1618
	private CommonSettingItemDataToggleBtns CreateFriendObservationData() { }

	// RVA: 0x29F38C8 Offset: 0x29F38C8 VA: 0x29F38C8
	private int SetFriendObservationOpenSetting() { }

	// RVA: 0x29F3948 Offset: 0x29F3948 VA: 0x29F3948
	public void OnFriendObservationSwitchClick(bool enable) { }

	// RVA: 0x29F256C Offset: 0x29F256C VA: 0x29F256C
	private CommonSettingItemDataToggleBtns CreateNearbyPeopleDiscoverableData() { }

	// RVA: 0x29F2A88 Offset: 0x29F2A88 VA: 0x29F2A88
	private CommonSettingItemDataToggleBtns CreateNearbyPeopleLocationPrecisionData() { }

	// RVA: 0x29F2EC8 Offset: 0x29F2EC8 VA: 0x29F2EC8
	private CommonSettingItemDataToggleBtns CreatesFollowEmoteBeFollowedBtnData() { }

	// RVA: 0x29F39D0 Offset: 0x29F39D0 VA: 0x29F39D0
	private void OnNearbyPeopleDiscoverableClick(bool isEnable) { }

	// RVA: 0x29F3BDC Offset: 0x29F3BDC VA: 0x29F3BDC
	private void UpdateNearbyPeopleLocationPrecisionChildItem(bool show) { }

	// RVA: 0x29F1400 Offset: 0x29F1400 VA: 0x29F1400
	private bool ShowPrivacy() { }

	// RVA: 0x29DD8C8 Offset: 0x29DD8C8 VA: 0x29DD8C8
	private bool IsSocialPrivacyOpen() { }

	// RVA: 0x29E3E30 Offset: 0x29E3E30 VA: 0x29E3E30
	private CommonSettingContentData CreateNetworkSettingBlockData() { }

	// RVA: 0x29F3E3C Offset: 0x29F3E3C VA: 0x29F3E3C
	private CommonSettingItemDataToggleBtns CreateOptimizeMultiSessionAllowed() { }

	// RVA: 0x29F421C Offset: 0x29F421C VA: 0x29F421C
	private static void OnNetworkOptimizeMultiSessionToggleOn() { }

	// RVA: 0x29F45A8 Offset: 0x29F45A8 VA: 0x29F45A8
	private static void OnMultiSessionSecondConfirmProceed() { }

	// RVA: 0x29F4698 Offset: 0x29F4698 VA: 0x29F4698
	private static void OnMultiSessionSecondConfirmExit() { }

	// RVA: 0x29F4750 Offset: 0x29F4750 VA: 0x29F4750
	private static void OnNetworkOptimizeMultiSessionToggleOff() { }

	// RVA: 0x29F4840 Offset: 0x29F4840 VA: 0x29F4840
	private static void OnNetworkOptimizeMultiSessionTipsBtnClick() { }

	// RVA: 0x29F4BB4 Offset: 0x29F4BB4 VA: 0x29F4BB4
	private static int GetNetworkOptimizeMultiSessionSelectedRightToLeft() { }

	// RVA: 0x29E480C Offset: 0x29E480C VA: 0x29E480C
	private static void SetNetworkSettingPageShown() { }

	// RVA: 0x29F48C0 Offset: 0x29F48C0 VA: 0x29F48C0
	private static void OnNetworkTipsBtnClick(string content) { }

	// RVA: 0x29F4C64 Offset: 0x29F4C64 VA: 0x29F4C64 Slot: 61
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29F552C Offset: 0x29F552C VA: 0x29F552C Slot: 62
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x29DD17C Offset: 0x29DD17C VA: 0x29DD17C
	private void RefreshBtnsState(object[] param) { }

	// RVA: 0x29F56F0 Offset: 0x29F56F0 VA: 0x29F56F0
	public void ScrollToPrivacySetting() { }

	[IteratorStateMachine]
	// RVA: 0x29F5760 Offset: 0x29F5760 VA: 0x29F5760
	private IEnumerator ScrollToPrivacySettingDelayed() { }

	// RVA: 0x29F5814 Offset: 0x29F5814 VA: 0x29F5814
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29F59C8 Offset: 0x29F59C8 VA: 0x29F59C8
	private void <RefreshChooseAgeVerifyView>b__60_0() { }

	[CompilerGenerated]
	// RVA: 0x29F59D0 Offset: 0x29F59D0 VA: 0x29F59D0
	private void <OnBtnAgeGroupChildWithVerifyClick>b__61_1() { }

	[CompilerGenerated]
	// RVA: 0x29F5A6C Offset: 0x29F5A6C VA: 0x29F5A6C
	private void <OnBtnAgeGroupChildWithVerifyClick>b__61_2() { }

	[CompilerGenerated]
	// RVA: 0x29F5B48 Offset: 0x29F5B48 VA: 0x29F5B48
	private void <OnBtnAgeGroupChildWithVerifyClick>b__61_0() { }

	[CompilerGenerated]
	// RVA: 0x29F5C24 Offset: 0x29F5C24 VA: 0x29F5C24
	private void <OnBtnAgeGroupAdultWithVerifyClick>b__62_1() { }

	[CompilerGenerated]
	// RVA: 0x29F5CC0 Offset: 0x29F5CC0 VA: 0x29F5CC0
	private void <OnBtnAgeGroupAdultWithVerifyClick>b__62_2() { }

	[CompilerGenerated]
	// RVA: 0x29F5D9C Offset: 0x29F5D9C VA: 0x29F5D9C
	private void <OnBtnAgeGroupAdultWithVerifyClick>b__62_0() { }

	[CompilerGenerated]
	// RVA: 0x29F5E78 Offset: 0x29F5E78 VA: 0x29F5E78
	private void <OnBtnRebindPhoneClick>b__64_0() { }

	[CompilerGenerated]
	// RVA: 0x29F5EB0 Offset: 0x29F5EB0 VA: 0x29F5EB0
	private void <OnAccountCancelBindBtnClick>b__76_0() { }

	[CompilerGenerated]
	// RVA: 0x29F5F10 Offset: 0x29F5F10 VA: 0x29F5F10
	private void <SignInPGS>b__102_0(string msg) { }

	[CompilerGenerated]
	// RVA: 0x29F60B4 Offset: 0x29F60B4 VA: 0x29F60B4
	private void <SignInPGS>b__102_1(string str) { }

	[CompilerGenerated]
	// RVA: 0x29F62A4 Offset: 0x29F62A4 VA: 0x29F62A4
	private void <OnBtnPGSConnectionClick>b__103_0() { }

	[CompilerGenerated]
	// RVA: 0x29F62A8 Offset: 0x29F62A8 VA: 0x29F62A8
	private void <OnBtnPGSConnectionClick>b__103_1() { }

	[CompilerGenerated]
	// RVA: 0x29F62C8 Offset: 0x29F62C8 VA: 0x29F62C8
	private void <RefreshCoolDownState>b__123_0() { }

	[CompilerGenerated]
	// RVA: 0x29F62CC Offset: 0x29F62CC VA: 0x29F62CC
	private void <InitLanguageList>b__133_0(object lan) { }

	[CompilerGenerated]
	// RVA: 0x29F63CC Offset: 0x29F63CC VA: 0x29F63CC
	private void <CreateAccountRestoreData>b__135_1() { }

	[CompilerGenerated]
	// RVA: 0x29F63D0 Offset: 0x29F63D0 VA: 0x29F63D0
	private void <CreateAccountBackUpData>b__137_1() { }

	[CompilerGenerated]
	// RVA: 0x29F63D4 Offset: 0x29F63D4 VA: 0x29F63D4
	private void <OnBtnAccountRestoreClick>b__139_0() { }

	[CompilerGenerated]
	// RVA: 0x29F6408 Offset: 0x29F6408 VA: 0x29F6408
	private void <OnBtnAccountBackUpClick>b__141_0() { }

	[CompilerGenerated]
	// RVA: 0x29F6424 Offset: 0x29F6424 VA: 0x29F6424
	private void <SetFourthShow>b__151_0() { }

	[CompilerGenerated]
	// RVA: 0x29F650C Offset: 0x29F650C VA: 0x29F650C
	private void <SetFourthShow>b__151_1() { }

	[CompilerGenerated]
	// RVA: 0x29F65F4 Offset: 0x29F65F4 VA: 0x29F65F4
	private void <StartLeftTimeUpdate>b__164_0() { }

	[CompilerGenerated]
	// RVA: 0x29F67C4 Offset: 0x29F67C4 VA: 0x29F67C4
	private void <StartUnbindCoolDownCountDown>b__166_0() { }

	[CompilerGenerated]
	// RVA: 0x29F6890 Offset: 0x29F6890 VA: 0x29F6890
	private void <BeginBRAgeVerifyLoading>b__171_0() { }

	[CompilerGenerated]
	// RVA: 0x29F68B8 Offset: 0x29F68B8 VA: 0x29F68B8
	private void <StartTRLeftTimeUpdate>b__188_0() { }

	[CompilerGenerated]
	// RVA: 0x29F6AE4 Offset: 0x29F6AE4 VA: 0x29F6AE4
	private void <CreateWeaponPowerData>b__196_1() { }

	[CompilerGenerated]
	// RVA: 0x29F6AEC Offset: 0x29F6AEC VA: 0x29F6AEC
	private void <CreateWeaponPowerData>b__196_2() { }

	[CompilerGenerated]
	// RVA: 0x29F6AF4 Offset: 0x29F6AF4 VA: 0x29F6AF4
	private void <CreateOccupationShowData>b__199_0() { }

	[CompilerGenerated]
	// RVA: 0x29F6B5C Offset: 0x29F6B5C VA: 0x29F6B5C
	private void <CreateOccupationShowData>b__199_1() { }

	[CompilerGenerated]
	// RVA: 0x29F6BC0 Offset: 0x29F6BC0 VA: 0x29F6BC0
	private void <CreateSocialPrivacyShowData>b__202_0() { }

	[CompilerGenerated]
	// RVA: 0x29F6C28 Offset: 0x29F6C28 VA: 0x29F6C28
	private void <CreateSocialPrivacyShowData>b__202_1() { }

	[CompilerGenerated]
	// RVA: 0x29F6C8C Offset: 0x29F6C8C VA: 0x29F6C8C
	private void <CreateFriendObservationData>b__205_1() { }

	[CompilerGenerated]
	// RVA: 0x29F6C94 Offset: 0x29F6C94 VA: 0x29F6C94
	private void <CreateFriendObservationData>b__205_2() { }

	[CompilerGenerated]
	// RVA: 0x29F6C9C Offset: 0x29F6C9C VA: 0x29F6C9C
	private void <CreateNearbyPeopleDiscoverableData>b__208_2() { }

	[CompilerGenerated]
	// RVA: 0x29F6CA4 Offset: 0x29F6CA4 VA: 0x29F6CA4
	private void <CreateNearbyPeopleDiscoverableData>b__208_3() { }

	[CompilerGenerated]
	// RVA: 0x29F6CAC Offset: 0x29F6CAC VA: 0x29F6CAC
	private void <CreateNearbyPeopleLocationPrecisionData>b__209_1() { }

	[CompilerGenerated]
	// RVA: 0x29F6D38 Offset: 0x29F6D38 VA: 0x29F6D38
	private void <CreateNearbyPeopleLocationPrecisionData>b__209_2() { }

	[CompilerGenerated]
	// RVA: 0x29F6DC4 Offset: 0x29F6DC4 VA: 0x29F6DC4
	private void <CreatesFollowEmoteBeFollowedBtnData>b__210_1() { }

	[CompilerGenerated]
	// RVA: 0x29F6E50 Offset: 0x29F6E50 VA: 0x29F6E50
	private void <CreatesFollowEmoteBeFollowedBtnData>b__210_2() { }

	[CompilerGenerated]
	// RVA: 0x29F6EDC Offset: 0x29F6EDC VA: 0x29F6EDC
	private void <CreatesFollowEmoteBeFollowedBtnData>b__210_3() { }

	[CompilerGenerated]
	// RVA: 0x29F6F68 Offset: 0x29F6F68 VA: 0x29F6F68
	private void <OnNearbyPeopleDiscoverableClick>b__211_0(GPSManager.LocationServiceStatus result) { }

	// RVA: 0x29F7030 Offset: 0x29F7030 VA: 0x29F7030
	public void <>iFixBaseProxy_SetInGameShow(bool P0) { }

	// RVA: 0x29F7038 Offset: 0x29F7038 VA: 0x29F7038
	public void <>iFixBaseProxy_InitSettingInfo() { }

	// RVA: 0x29F7040 Offset: 0x29F7040 VA: 0x29F7040
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x29F7048 Offset: 0x29F7048 VA: 0x29F7048
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x29F7050 Offset: 0x29F7050 VA: 0x29F7050
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x29F7058 Offset: 0x29F7058 VA: 0x29F7058
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29F7060 Offset: 0x29F7060 VA: 0x29F7060
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum Block // TypeDefIndex: 19040
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSettingController.Block AccountRestoreAndBackUp = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BasicSettingKey // TypeDefIndex: 19041
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSettingController.BasicSettingKey AntiAddict = 0;
	public const UIBasicSettingController.BasicSettingKey AccountRestore = 1;
	public const UIBasicSettingController.BasicSettingKey AccountBackUp = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PrivacySettingKey // TypeDefIndex: 19042
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSettingController.PrivacySettingKey WeaponPowerHidePlayerInfo = 0;
	public const UIBasicSettingController.PrivacySettingKey FriendObservationOpen = 1;
	public const UIBasicSettingController.PrivacySettingKey OccpationShow = 2;
	public const UIBasicSettingController.PrivacySettingKey SocialPrivacy = 3;
	public const UIBasicSettingController.PrivacySettingKey NearbyPeopleDiscoverable = 4;
	public const UIBasicSettingController.PrivacySettingKey NearbyPeopleLocationPrecision = 5;
	public const UIBasicSettingController.PrivacySettingKey FollowEmoteBeFollowedSetting = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum NetworkSettingBasicItemType // TypeDefIndex: 19043
{

	// Fields
	public int value__; // 0x0
	public const UIBasicSettingController.NetworkSettingBasicItemType MultiSession = 0;
	public const UIBasicSettingController.NetworkSettingBasicItemType SelfDamageShowType = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19044
{

	// Fields
	public static readonly UIBasicSettingController.<>c <>9; // 0x0
	public static Func<int> <>9__83_0; // 0x8
	public static Action <>9__83_1; // 0x10
	public static Action <>9__83_2; // 0x18
	public static Action <>9__95_0; // 0x20
	public static Func<int> <>9__135_0; // 0x28
	public static Func<int> <>9__137_0; // 0x30
	public static Action <>9__196_0; // 0x38
	public static Action <>9__205_0; // 0x40
	public static Action <>9__208_0; // 0x48
	public static Func<int> <>9__208_1; // 0x50
	public static Func<int> <>9__209_0; // 0x58
	public static Func<int> <>9__210_0; // 0x60

	// Methods

	// RVA: 0x2A05998 Offset: 0x2A05998 VA: 0x2A05998
	private static void .cctor() { }

	// RVA: 0x2A059FC Offset: 0x2A059FC VA: 0x2A059FC
	public void .ctor() { }

	// RVA: 0x2A05A04 Offset: 0x2A05A04 VA: 0x2A05A04
	internal int <CreateAutoDownloadSettingData>b__83_0() { }

	// RVA: 0x2A05A64 Offset: 0x2A05A64 VA: 0x2A05A64
	internal void <CreateAutoDownloadSettingData>b__83_1() { }

	// RVA: 0x2A05ADC Offset: 0x2A05ADC VA: 0x2A05ADC
	internal void <CreateAutoDownloadSettingData>b__83_2() { }

	// RVA: 0x2A05B54 Offset: 0x2A05B54 VA: 0x2A05B54
	internal void <OnWebViewClearCacheClick>b__95_0() { }

	// RVA: 0x2A05E00 Offset: 0x2A05E00 VA: 0x2A05E00
	internal int <CreateAccountRestoreData>b__135_0() { }

	// RVA: 0x2A05E08 Offset: 0x2A05E08 VA: 0x2A05E08
	internal int <CreateAccountBackUpData>b__137_0() { }

	// RVA: 0x2A05E10 Offset: 0x2A05E10 VA: 0x2A05E10
	internal void <CreateWeaponPowerData>b__196_0() { }

	// RVA: 0x2A05FF8 Offset: 0x2A05FF8 VA: 0x2A05FF8
	internal void <CreateFriendObservationData>b__205_0() { }

	// RVA: 0x2A061E0 Offset: 0x2A061E0 VA: 0x2A061E0
	internal void <CreateNearbyPeopleDiscoverableData>b__208_0() { }

	// RVA: 0x2A063C8 Offset: 0x2A063C8 VA: 0x2A063C8
	internal int <CreateNearbyPeopleDiscoverableData>b__208_1() { }

	// RVA: 0x2A06448 Offset: 0x2A06448 VA: 0x2A06448
	internal int <CreateNearbyPeopleLocationPrecisionData>b__209_0() { }

	// RVA: 0x2A064C8 Offset: 0x2A064C8 VA: 0x2A064C8
	internal int <CreatesFollowEmoteBeFollowedBtnData>b__210_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass173_0 // TypeDefIndex: 19045
{

	// Fields
	public UIBasicSettingController <>4__this; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x2A06534 Offset: 0x2A06534 VA: 0x2A06534
	public void .ctor() { }

	// RVA: 0x2A0653C Offset: 0x2A0653C VA: 0x2A0653C
	internal void <OnAntiAddictionBRVerifyBtnClick>b__0() { }

	// RVA: 0x2A065F0 Offset: 0x2A065F0 VA: 0x2A065F0
	internal void <OnAntiAddictionBRVerifyBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass174_0 // TypeDefIndex: 19046
{

	// Fields
	public UIBasicSettingController <>4__this; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x2A0660C Offset: 0x2A0660C VA: 0x2A0660C
	public void .ctor() { }

	// RVA: 0x2A06614 Offset: 0x2A06614 VA: 0x2A06614
	internal void <OnAntiAddictionBRChangeBindBtnClick>b__0() { }

	// RVA: 0x2A06778 Offset: 0x2A06778 VA: 0x2A06778
	internal void <OnAntiAddictionBRChangeBindBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass177_0 // TypeDefIndex: 19047
{

	// Fields
	public UIBasicSettingController <>4__this; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x2A06794 Offset: 0x2A06794 VA: 0x2A06794
	public void .ctor() { }

	// RVA: 0x2A0679C Offset: 0x2A0679C VA: 0x2A0679C
	internal void <OnAntiAddictionBRMinorUnBindBtnClick>b__0() { }

	// RVA: 0x2A067C8 Offset: 0x2A067C8 VA: 0x2A067C8
	internal void <OnAntiAddictionBRMinorUnBindBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass178_0 // TypeDefIndex: 19048
{

	// Fields
	public UIBasicSettingController <>4__this; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x2A067E4 Offset: 0x2A067E4 VA: 0x2A067E4
	public void .ctor() { }

	// RVA: 0x2A067EC Offset: 0x2A067EC VA: 0x2A067EC
	internal void <OnAntiAddictionBRMinorCancelUnBindBtnClick>b__0() { }

	// RVA: 0x2A06814 Offset: 0x2A06814 VA: 0x2A06814
	internal void <OnAntiAddictionBRMinorCancelUnBindBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass186_0 // TypeDefIndex: 19049
{

	// Fields
	public UIBasicSettingController <>4__this; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x2A06830 Offset: 0x2A06830 VA: 0x2A06830
	public void .ctor() { }

	// RVA: 0x2A06838 Offset: 0x2A06838 VA: 0x2A06838
	internal void <OnAntiAddictionTRMinorUnBindBtnClick>b__0() { }

	// RVA: 0x2A06864 Offset: 0x2A06864 VA: 0x2A06864
	internal void <OnAntiAddictionTRMinorUnBindBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 19050
{

	// Fields
	public UIBasicSettingController <>4__this; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x2A06880 Offset: 0x2A06880 VA: 0x2A06880
	public void .ctor() { }

	// RVA: 0x2A06888 Offset: 0x2A06888 VA: 0x2A06888
	internal void <OnBtnDeleteAccountClick>b__0() { }

	// RVA: 0x2A069C8 Offset: 0x2A069C8 VA: 0x2A069C8
	internal void <OnBtnDeleteAccountClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 19051
{

	// Fields
	public UIBasicSettingController <>4__this; // 0x10
	public UISecondConfirmContoller confirmWnd; // 0x18

	// Methods

	// RVA: 0x2A06B04 Offset: 0x2A06B04 VA: 0x2A06B04
	public void .ctor() { }

	// RVA: 0x2A06B0C Offset: 0x2A06B0C VA: 0x2A06B0C
	internal void <CheckCommerceIAPMapForDelAccount>b__0(bool success) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshAdultInfoCourtine>d__170 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19052
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBasicSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A06B34 Offset: 0x2A06B34 VA: 0x2A06B34
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A06B60 Offset: 0x2A06B60 VA: 0x2A06B60 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A06B64 Offset: 0x2A06B64 VA: 0x2A06B64 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A06C04 Offset: 0x2A06C04 VA: 0x2A06C04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A06C0C Offset: 0x2A06C0C VA: 0x2A06C0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A06C4C Offset: 0x2A06C4C VA: 0x2A06C4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshAntiAddictionBRLayoutCoroutine>d__161 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19053
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBasicSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A06C54 Offset: 0x2A06C54 VA: 0x2A06C54
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A06C80 Offset: 0x2A06C80 VA: 0x2A06C80 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A06C84 Offset: 0x2A06C84 VA: 0x2A06C84 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A06DAC Offset: 0x2A06DAC VA: 0x2A06DAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A06DB4 Offset: 0x2A06DB4 VA: 0x2A06DB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A06DF4 Offset: 0x2A06DF4 VA: 0x2A06DF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshAntiAddictionTRLayoutCoroutine>d__184 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19054
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBasicSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A06DFC Offset: 0x2A06DFC VA: 0x2A06DFC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A06E28 Offset: 0x2A06E28 VA: 0x2A06E28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A06E2C Offset: 0x2A06E2C VA: 0x2A06E2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A06F54 Offset: 0x2A06F54 VA: 0x2A06F54 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A06F5C Offset: 0x2A06F5C VA: 0x2A06F5C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A06F9C Offset: 0x2A06F9C VA: 0x2A06F9C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__91 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19055
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBasicSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A06FA4 Offset: 0x2A06FA4 VA: 0x2A06FA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A06FD0 Offset: 0x2A06FD0 VA: 0x2A06FD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A06FD4 Offset: 0x2A06FD4 VA: 0x2A06FD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A0718C Offset: 0x2A0718C VA: 0x2A0718C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A07194 Offset: 0x2A07194 VA: 0x2A07194 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A071D4 Offset: 0x2A071D4 VA: 0x2A071D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RepositionSettingTableNextFrame>d__96 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19056
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBasicSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A071DC Offset: 0x2A071DC VA: 0x2A071DC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A07208 Offset: 0x2A07208 VA: 0x2A07208 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A0720C Offset: 0x2A0720C VA: 0x2A0720C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A07324 Offset: 0x2A07324 VA: 0x2A07324 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A0732C Offset: 0x2A0732C VA: 0x2A0732C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A0736C Offset: 0x2A0736C VA: 0x2A0736C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RestoreCoroutine>d__148 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19057
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBasicSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A07374 Offset: 0x2A07374 VA: 0x2A07374
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A073A0 Offset: 0x2A073A0 VA: 0x2A073A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A073A4 Offset: 0x2A073A4 VA: 0x2A073A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A07590 Offset: 0x2A07590 VA: 0x2A07590 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A07598 Offset: 0x2A07598 VA: 0x2A07598 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A075D8 Offset: 0x2A075D8 VA: 0x2A075D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollToPrivacySettingDelayed>d__231 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19058
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBasicSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A075E0 Offset: 0x2A075E0 VA: 0x2A075E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A0760C Offset: 0x2A0760C VA: 0x2A0760C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A07610 Offset: 0x2A07610 VA: 0x2A07610 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A0775C Offset: 0x2A0775C VA: 0x2A0775C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A07764 Offset: 0x2A07764 VA: 0x2A07764 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A077A4 Offset: 0x2A077A4 VA: 0x2A077A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
