// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class GarenaMSDKMgr : MonoBehaviour // TypeDefIndex: 39576
{

	// Fields
	public bool EnableDebugLog; // 0x20
	public bool UseSupportPGS; // 0x21
	[CompilerGenerated]
	private string <GuestOpenID>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <GuestAccessToken>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <OpenID>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <AccessToken>k__BackingField; // 0x40
	[CompilerGenerated]
	private AccountPlatform <Platform>k__BackingField; // 0x48
	[CompilerGenerated]
	private AccountPlatform <LoginPlatform>k__BackingField; // 0x4C
	[CompilerGenerated]
	private AccountPlatform <OriginalPlatform>k__BackingField; // 0x50
	private string appId; // 0x58
	private string appKey; // 0x60
	private string appPushKey; // 0x68
	private SDKLogin sdkLogin; // 0x70
	private SDKBind sdkBind; // 0x78
	private Action<string> _OnGetGOPDeviceID; // 0x80
	private bool _IsGettingGOPDeviceID; // 0x88
	private static bool s_BlockNativeCallbacksOnApplicationQuit; // 0x0
	private static GarenaMSDKMgr instance; // 0x8
	private static bool InitFlag; // 0x10
	private Action<LoginResp> _OnSwapCompletedCallback; // 0x90
	[CompilerGenerated]
	private SDKBind.PlatformBindingInfo <PlatformBindingInfo>k__BackingField; // 0x98

	// Properties
	public string GuestOpenID { get; set; }
	public string GuestAccessToken { get; set; }
	public string OpenID { get; set; }
	public string AccessToken { get; set; }
	public AccountPlatform Platform { get; set; }
	public AccountPlatform LoginPlatform { get; set; }
	public AccountPlatform PrimaryPlatform { get; }
	public AccountPlatform OriginalPlatform { get; set; }
	public static GarenaMSDKMgr Instance { get; }
	public SDKBind.PlatformBindingInfo PlatformBindingInfo { get; set; }
	public bool FacebookAutoLogAppEvents { get; set; }
	public bool FacebookAdvertisingIDCollectionEnabled { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7333394 Offset: 0x7333394 VA: 0x7333394
	public string get_GuestOpenID() { }

	[CompilerGenerated]
	// RVA: 0x733339C Offset: 0x733339C VA: 0x733339C
	public void set_GuestOpenID(string value) { }

	[CompilerGenerated]
	// RVA: 0x73333A4 Offset: 0x73333A4 VA: 0x73333A4
	public string get_GuestAccessToken() { }

	[CompilerGenerated]
	// RVA: 0x73333AC Offset: 0x73333AC VA: 0x73333AC
	public void set_GuestAccessToken(string value) { }

	[CompilerGenerated]
	// RVA: 0x73333B4 Offset: 0x73333B4 VA: 0x73333B4
	public string get_OpenID() { }

	[CompilerGenerated]
	// RVA: 0x73333BC Offset: 0x73333BC VA: 0x73333BC
	public void set_OpenID(string value) { }

	[CompilerGenerated]
	// RVA: 0x73333C4 Offset: 0x73333C4 VA: 0x73333C4
	public string get_AccessToken() { }

	[CompilerGenerated]
	// RVA: 0x73333CC Offset: 0x73333CC VA: 0x73333CC
	public void set_AccessToken(string value) { }

	[CompilerGenerated]
	// RVA: 0x73333D4 Offset: 0x73333D4 VA: 0x73333D4
	public AccountPlatform get_Platform() { }

	[CompilerGenerated]
	// RVA: 0x73333DC Offset: 0x73333DC VA: 0x73333DC
	public void set_Platform(AccountPlatform value) { }

	[CompilerGenerated]
	// RVA: 0x73333E4 Offset: 0x73333E4 VA: 0x73333E4
	public AccountPlatform get_LoginPlatform() { }

	[CompilerGenerated]
	// RVA: 0x73333EC Offset: 0x73333EC VA: 0x73333EC
	public void set_LoginPlatform(AccountPlatform value) { }

	// RVA: 0x73333F4 Offset: 0x73333F4 VA: 0x73333F4
	public AccountPlatform get_PrimaryPlatform() { }

	[CompilerGenerated]
	// RVA: 0x7333454 Offset: 0x7333454 VA: 0x7333454
	public AccountPlatform get_OriginalPlatform() { }

	[CompilerGenerated]
	// RVA: 0x733345C Offset: 0x733345C VA: 0x733345C
	public void set_OriginalPlatform(AccountPlatform value) { }

	// RVA: 0x7333464 Offset: 0x7333464 VA: 0x7333464
	public static GarenaMSDKMgr get_Instance() { }

	// RVA: 0x7333508 Offset: 0x7333508 VA: 0x7333508
	private void Awake() { }

	// RVA: 0x7333634 Offset: 0x7333634 VA: 0x7333634
	private void Start() { }

	// RVA: 0x7333690 Offset: 0x7333690 VA: 0x7333690
	private void Update() { }

	// RVA: 0x73336EC Offset: 0x73336EC VA: 0x73336EC
	public static void SetBlockNativeCallbacksOnApplicationQuit(bool block) { }

	// RVA: 0x73337A0 Offset: 0x73337A0 VA: 0x73337A0
	private void OnApplicationQuit() { }

	// RVA: 0x73337FC Offset: 0x73337FC VA: 0x73337FC
	public bool IsPlatformInstalled(AccountPlatform platform) { }

	// RVA: 0x73338AC Offset: 0x73338AC VA: 0x73338AC
	private static extern bool GarenaMSDK_IsPlatformInstalled(int platform) { }

	// RVA: 0x73338C8 Offset: 0x73338C8 VA: 0x73338C8
	public void SetDataDomeSDKKey(string sdkKey) { }

	// RVA: 0x7333928 Offset: 0x7333928 VA: 0x7333928
	public bool SetPlatformAuthStrategy(AccountPlatform accountPlatform, int strategy) { }

	// RVA: 0x7333A00 Offset: 0x7333A00 VA: 0x7333A00
	public void InitSDK(string appId, string appKey, string appPushKey, bool production, bool force = false) { }

	// RVA: 0x7333C6C Offset: 0x7333C6C VA: 0x7333C6C
	private static extern void GarenaSDK_ShouldTrackAppDidBecomeActive(bool track) { }

	// RVA: 0x7333C70 Offset: 0x7333C70 VA: 0x7333C70
	private static extern void GarenaSDK_OverrideFBGraphAPIVersion(string version) { }

	// RVA: 0x7333C98 Offset: 0x7333C98 VA: 0x7333C98
	private static extern void GarenaSDK_SetMsdkAuthDomain(string domain) { }

	// RVA: 0x7333CC0 Offset: 0x7333CC0 VA: 0x7333CC0
	private static extern void GarenaSDK_SetMsdkPayDomain(string domain) { }

	// RVA: 0x7333BF4 Offset: 0x7333BF4 VA: 0x7333BF4
	private static extern void GarenaMSDK_SetLog(bool log, bool logError) { }

	// RVA: 0x7333BF0 Offset: 0x7333BF0 VA: 0x7333BF0
	private static extern void GarenaMSDK_EnableDebugLog() { }

	// RVA: 0x7333CE8 Offset: 0x7333CE8 VA: 0x7333CE8
	private static extern void GarenaMSDK_EnableSensitiveLogHiding(bool enable) { }

	// RVA: 0x7333BF8 Offset: 0x7333BF8 VA: 0x7333BF8
	private static extern void GarenaMSDK_Init(string appId, string appKey, string appPushKey, bool production) { }

	// RVA: 0x73339E4 Offset: 0x73339E4 VA: 0x73339E4
	private static extern bool GarenaMSDK_SetPlatformAuthStrategy(int platform, int strategy) { }

	// RVA: 0x7333CEC Offset: 0x7333CEC VA: 0x7333CEC
	public static void EnableSensitiveLogHiding(bool enable) { }

	// RVA: 0x7333D8C Offset: 0x7333D8C VA: 0x7333D8C
	public static void ShouldTrackAppDidBecomeActive(bool track) { }

	// RVA: 0x7333E34 Offset: 0x7333E34 VA: 0x7333E34
	public static void OverrideFBGraphAPIVersion(string version) { }

	// RVA: 0x7333ED4 Offset: 0x7333ED4 VA: 0x7333ED4
	public static void SetOverrideDomainUrl(string authUrl, string payUrl) { }

	// RVA: 0x7333FE8 Offset: 0x7333FE8 VA: 0x7333FE8
	public static void SetGoogleClientID(string googleClientID) { }

	// RVA: 0x733403C Offset: 0x733403C VA: 0x733403C
	public AccountPlatform GetLoginRecord() { }

	// RVA: 0x73340A4 Offset: 0x73340A4 VA: 0x73340A4
	public bool SupportGuestMigration() { }

	// RVA: 0x733410C Offset: 0x733410C VA: 0x733410C
	public bool NeedGuestMigration() { }

	// RVA: 0x7334174 Offset: 0x7334174 VA: 0x7334174
	public void MigrateGuest(SDKLogin.SAFGuestCb onMigrate) { }

	// RVA: 0x73341E8 Offset: 0x73341E8 VA: 0x73341E8
	public bool SupportGuestBackup() { }

	// RVA: 0x7334250 Offset: 0x7334250 VA: 0x7334250
	public void AutosaveGuest(SDKLogin.SAFGuestCb onAutosave) { }

	// RVA: 0x73342C4 Offset: 0x73342C4 VA: 0x73342C4
	public bool PlatformAvailable(AccountPlatform platform) { }

	// RVA: 0x7334330 Offset: 0x7334330 VA: 0x7334330
	public void Login(AccountPlatform accountPlatform, bool autoLogin, SDKLogin.LoginCallback loginSuccess, SDKLogin.LoginCallback loginFail) { }

	// RVA: 0x73344C0 Offset: 0x73344C0 VA: 0x73344C0
	public void LoginWithRegion(AccountPlatform accountPlatform, bool autoLogin, string region, SDKLogin.LoginCallback loginSuccess, SDKLogin.LoginCallback loginFail) { }

	// RVA: 0x7334668 Offset: 0x7334668 VA: 0x7334668
	public void Logout() { }

	// RVA: 0x73346DC Offset: 0x73346DC VA: 0x73346DC
	public void OnLogin(string msg) { }

	// RVA: 0x7334750 Offset: 0x7334750 VA: 0x7334750
	public bool SupportPGSRecall() { }

	// RVA: 0x73347D4 Offset: 0x73347D4 VA: 0x73347D4
	public void GetAuthStateInPGS(Action<string> callback) { }

	// RVA: 0x7334840 Offset: 0x7334840 VA: 0x7334840
	public void SignInPGS(Action<string> callback) { }

	// RVA: 0x73348B4 Offset: 0x73348B4 VA: 0x73348B4
	public void GetCurrentPGSPlayerId(Action<GetCurrentPGSPlayerIdResult> callback) { }

	// RVA: 0x7334928 Offset: 0x7334928 VA: 0x7334928
	public void WriteSessionToPGS(Action<string> callback) { }

	// RVA: 0x7334994 Offset: 0x7334994 VA: 0x7334994
	public void ReadSessionFromPGS(Action<LoginResp> success, Action<string> failure) { }

	// RVA: 0x7334A20 Offset: 0x7334A20 VA: 0x7334A20
	public void RequestAuthCodePGS(string serverOAuthClientId, bool forceRefreshToken, Action<RequestAuthCodePGSResult> callback) { }

	// RVA: 0x7334AB8 Offset: 0x7334AB8 VA: 0x7334AB8
	public void GetBindSession(AccountPlatform platform, SDKBind.GetBindSessionSuccessCb getBindSessionSuccess, SDKBind.GetBindSessionFaildCb getBindSessionFaild) { }

	// RVA: 0x7334C50 Offset: 0x7334C50 VA: 0x7334C50
	public void GetBindSessionWithRegion(AccountPlatform platform, string region, SDKBind.GetBindSessionSuccessCb getBindSessionSuccess, SDKBind.GetBindSessionFaildCb getBindSessionFaild) { }

	// RVA: 0x7334DF4 Offset: 0x7334DF4 VA: 0x7334DF4
	public void OnGetBindSession(string msg) { }

	// RVA: 0x7334E68 Offset: 0x7334E68 VA: 0x7334E68
	public void ResetGuest() { }

	// RVA: 0x7334F18 Offset: 0x7334F18 VA: 0x7334F18
	public void OnMigrateGuestResult(string result) { }

	// RVA: 0x7334F8C Offset: 0x7334F8C VA: 0x7334F8C
	public void OnBackupGuestResult(string result) { }

	// RVA: 0x7335000 Offset: 0x7335000 VA: 0x7335000
	public void OnAutosaveGuestResult(string result) { }

	// RVA: 0x7335074 Offset: 0x7335074 VA: 0x7335074
	public void ClearSwapSession(Action callback) { }

	// RVA: 0x73350E0 Offset: 0x73350E0 VA: 0x73350E0
	public void CompleteSwap(Action<LoginResp> callback) { }

	// RVA: 0x7335158 Offset: 0x7335158 VA: 0x7335158
	private void _OnSwapCompleted(LoginResp loginResp) { }

	// RVA: 0x73352B8 Offset: 0x73352B8 VA: 0x73352B8
	public void OnRequestOTPNotify(string ret) { }

	// RVA: 0x7335378 Offset: 0x7335378 VA: 0x7335378
	public void OnVerifyOTPNotify(string ret) { }

	// RVA: 0x7335438 Offset: 0x7335438 VA: 0x7335438
	public void OnBindMobileNotify(string ret) { }

	// RVA: 0x73354F8 Offset: 0x73354F8 VA: 0x73354F8
	public void OnUnbindMobileNotify(string ret) { }

	// RVA: 0x73355B8 Offset: 0x73355B8 VA: 0x73355B8
	public void OnGetMobileInfoNotify(string ret) { }

	// RVA: 0x7335678 Offset: 0x7335678 VA: 0x7335678
	public void OnRequestBindSendOTPNotify(string ret) { }

	// RVA: 0x7335738 Offset: 0x7335738 VA: 0x7335738
	public void OnBindVerifyIdentityNotify(string ret) { }

	// RVA: 0x73357F8 Offset: 0x73357F8 VA: 0x73357F8
	public void OnBindVerifyOTPNotify(string ret) { }

	// RVA: 0x73358B8 Offset: 0x73358B8 VA: 0x73358B8
	public void OnCreateBindRequestNotify(string ret) { }

	// RVA: 0x7335978 Offset: 0x7335978 VA: 0x7335978
	public void OnCancelBindRequestNotify(string ret) { }

	// RVA: 0x7335A38 Offset: 0x7335A38 VA: 0x7335A38
	public void OnCreateRebindRequestNotify(string ret) { }

	// RVA: 0x7335AF8 Offset: 0x7335AF8 VA: 0x7335AF8
	public void OnCreateUnbindRequestNotify(string ret) { }

	// RVA: 0x7335BB8 Offset: 0x7335BB8 VA: 0x7335BB8
	public void OnGetBindInfoNotify(string ret) { }

	// RVA: 0x7335C78 Offset: 0x7335C78 VA: 0x7335C78
	public void OnRequestSwapSendOTPNotify(string ret) { }

	// RVA: 0x7335D38 Offset: 0x7335D38 VA: 0x7335D38
	public void OnSwapVerifyOTPNotify(string ret) { }

	// RVA: 0x7335DF8 Offset: 0x7335DF8 VA: 0x7335DF8
	public void OnSwapGetNewAccountNotify(string ret) { }

	// RVA: 0x7335EB8 Offset: 0x7335EB8 VA: 0x7335EB8
	public void OnSwapCompleteCallback(string ret) { }

	// RVA: 0x7335F7C Offset: 0x7335F7C VA: 0x7335F7C
	private static extern void GarenaMSDK_OpenForm(string region, string locale, bool forceDisplay) { }

	// RVA: 0x7335FD4 Offset: 0x7335FD4 VA: 0x7335FD4
	private static extern void GarenaMSDK_OpenFormWithIpRegion(string region, string locale, bool forceDisplay, string ipRegion) { }

	// RVA: 0x7336048 Offset: 0x7336048 VA: 0x7336048
	private static extern void GarenaMSDK_GetIdentificationFormRequirement(string region) { }

	// RVA: 0x7336070 Offset: 0x7336070 VA: 0x7336070
	private static extern void GarenaMSDK_BindGuardianEmail(string region, string ipRegion) { }

	// RVA: 0x73360B8 Offset: 0x73360B8 VA: 0x73360B8
	private static extern void GarenaMSDK_SetGOPDeviceIDEnabled(bool enabled) { }

	// RVA: 0x73360BC Offset: 0x73360BC VA: 0x73360BC
	private static extern void GarenaMSDK_GetGOPDeviceID(string appKey) { }

	// RVA: 0x73360E4 Offset: 0x73360E4 VA: 0x73360E4
	private static extern void GarenaMSDK_CloseForm() { }

	// RVA: 0x73360E8 Offset: 0x73360E8 VA: 0x73360E8
	public bool SupportRegistrationForm() { }

	// RVA: 0x7336140 Offset: 0x7336140 VA: 0x7336140
	public void ProtectWebViewForRegistrationForm(bool protect) { }

	[IDTag(1)]
	// RVA: 0x73361B0 Offset: 0x73361B0 VA: 0x73361B0
	public bool OpenRegistrationForm(string region, string locale, bool forceDisplay) { }

	[IDTag(0)]
	// RVA: 0x73366C0 Offset: 0x73366C0 VA: 0x73366C0
	public bool OpenRegistrationForm(string region, string locale, bool forceDisplay, string ipRegion) { }

	// RVA: 0x7336818 Offset: 0x7336818 VA: 0x7336818
	public void CloseRegistrationForm(bool timeoutBeforeShown = false, bool timeoutAfterClosed = false) { }

	// RVA: 0x7336B54 Offset: 0x7336B54 VA: 0x7336B54
	private static extern void GarenaMSDK_GetUserVerificationInfo(string region) { }

	// RVA: 0x7336B7C Offset: 0x7336B7C VA: 0x7336B7C
	public void GetUserVerificationInfo(string region) { }

	// RVA: 0x7336C70 Offset: 0x7336C70 VA: 0x7336C70
	public void GetIdentificationFormRequirement(string region, Action<RegFormCallback.RequirementInfo> callback) { }

	// RVA: 0x7336E74 Offset: 0x7336E74 VA: 0x7336E74
	public void BindGuardianEmail(string region, string ipRegion, Action<MSDKResult> callback) { }

	// RVA: 0x73370F0 Offset: 0x73370F0 VA: 0x73370F0
	public void SetGOPDeviceIDEnabled(bool enabled) { }

	// RVA: 0x73371A8 Offset: 0x73371A8 VA: 0x73371A8
	public void GetGOPDeviceID(Action<string> callback) { }

	// RVA: 0x7337320 Offset: 0x7337320 VA: 0x7337320
	private void _CompleteGetGOPDeviceID(string deviceID) { }

	// RVA: 0x73373CC Offset: 0x73373CC VA: 0x73373CC
	public void OnGetGOPDeviceID(string deviceID) { }

	// RVA: 0x733752C Offset: 0x733752C VA: 0x733752C
	public bool SupportGoogleUserIdentification() { }

	// RVA: 0x7337580 Offset: 0x7337580 VA: 0x7337580
	public bool SupportAppleUserIdentification() { }

	// RVA: 0x73375D8 Offset: 0x73375D8 VA: 0x73375D8
	public bool RequestGoogleUserIdentification(string region, Action<SdkUserIdentification.GoogleUserIdentificationInfo> callback) { }

	// RVA: 0x7337698 Offset: 0x7337698 VA: 0x7337698
	public bool RequestAppleUserIdentification(string region, Action<SdkUserIdentification.AppleUserIdentificationInfo> callback, bool enableCustomAgeGate = false, int ageGateThreshold1 = -1, int ageGateThreshold2 = -1, int ageGateThreshold3 = -1) { }

	// RVA: 0x73377A0 Offset: 0x73377A0 VA: 0x73377A0
	public void SetAppleCustomAgeGates(int threshold1, int threshold2 = -1, int threshold3 = -1) { }

	[CompilerGenerated]
	// RVA: 0x7337834 Offset: 0x7337834 VA: 0x7337834
	public SDKBind.PlatformBindingInfo get_PlatformBindingInfo() { }

	[CompilerGenerated]
	// RVA: 0x733783C Offset: 0x733783C VA: 0x733783C
	private void set_PlatformBindingInfo(SDKBind.PlatformBindingInfo value) { }

	// RVA: 0x7337844 Offset: 0x7337844 VA: 0x7337844
	public void GetPlatformBindingInfo(Action<SDKBind.PlatformBindingInfo> callback) { }

	// RVA: 0x73379D0 Offset: 0x73379D0 VA: 0x73379D0
	public void OnReceivePlatformBindingInfo(string platformBindingInfo) { }

	// RVA: 0x7337B94 Offset: 0x7337B94 VA: 0x7337B94
	public void CreatePlatformBinding(AccountPlatform platform, Action<SDKBind.CreatePlatformBindingResult> callback) { }

	// RVA: 0x7337C78 Offset: 0x7337C78 VA: 0x7337C78
	public void OnCreatePlatformBindingFinish(string createPlatformBindingResult) { }

	// RVA: 0x7337E3C Offset: 0x7337E3C VA: 0x7337E3C
	public void GetPlatformBindingSession(AccountPlatform platform, Action<BindSessionResp> callback) { }

	// RVA: 0x7337F68 Offset: 0x7337F68 VA: 0x7337F68
	public void GetPlatformBindingSessionWithRegion(AccountPlatform platform, string region, Action<BindSessionResp> callback) { }

	// RVA: 0x73380AC Offset: 0x73380AC VA: 0x73380AC
	public void OnGetPlatformBindingSession(string loginRsp) { }

	// RVA: 0x7338270 Offset: 0x7338270 VA: 0x7338270
	public void OnShareNotify(string shareResult) { }

	// RVA: 0x7338358 Offset: 0x7338358 VA: 0x7338358
	public void OnShareCallback(string shareResult) { }

	// RVA: 0x7338434 Offset: 0x7338434 VA: 0x7338434
	public void OnIAPPayFinish(string iapRequestInfo) { }

	// RVA: 0x7338558 Offset: 0x7338558 VA: 0x7338558
	public void OnIAPPayFail(string iapRequestInfo) { }

	// RVA: 0x733867C Offset: 0x733867C VA: 0x733867C
	public void OnDistributeGoodsFinish(string iapRequestInfo) { }

	// RVA: 0x73387A0 Offset: 0x73387A0 VA: 0x73387A0
	public void OnDistributeGoodsFailure(string iapRequestInfo) { }

	// RVA: 0x73388C4 Offset: 0x73388C4 VA: 0x73388C4
	public void OnNetworkError(string iapRequestInfo) { }

	// RVA: 0x73389E8 Offset: 0x73389E8 VA: 0x73389E8
	public void OnLoadPaymentOptionsNotify(string paymentOptionsInfo) { }

	// RVA: 0x7338B0C Offset: 0x7338B0C VA: 0x7338B0C
	public void OnPaymentInfoRetrievalFinish(string result) { }

	// RVA: 0x7338BE8 Offset: 0x7338BE8 VA: 0x7338BE8
	public void OnPaymentInfoRetrievalFail(string result) { }

	// RVA: 0x7338CC4 Offset: 0x7338CC4 VA: 0x7338CC4
	public void OnRebatePurchaseNotify(string rebatePurchaseInfo) { }

	// RVA: 0x7338DE8 Offset: 0x7338DE8 VA: 0x7338DE8
	public void OnRedeemNotify(string redeemRet) { }

	// RVA: 0x7338F0C Offset: 0x7338F0C VA: 0x7338F0C
	public void OnRebateOptionsNotify(string rebateOptionsRet) { }

	// RVA: 0x7339030 Offset: 0x7339030 VA: 0x7339030
	public void OnLoadEventConfigs(string eventsRet) { }

	// RVA: 0x7339154 Offset: 0x7339154 VA: 0x7339154
	public void OnLoadEventPaymentOptionsNotify(string eventPaymentOptionsRet) { }

	// RVA: -1 Offset: -1
	private static void _DebugCallback<T>(string cb, string tString) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7952BA4 Offset: 0x7952BA4 VA: 0x7952BA4
	|-GarenaMSDKMgr._DebugCallback<object>
	|
	|-RVA: 0x7952BA8 Offset: 0x7952BA8 VA: 0x7952BA8
	|-GarenaMSDKMgr._DebugCallback<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x7339278 Offset: 0x7339278 VA: 0x7339278
	private static bool TryParseGoogleAuthExtraMessage(string extraMessage, out GoogleAuthExtraMessage info) { }

	// RVA: 0x7339418 Offset: 0x7339418 VA: 0x7339418
	public static void LogAuthExtraMessage(string source, AccountPlatform platform, string extraMessage) { }

	[IDTag(0)]
	// RVA: 0x73396D0 Offset: 0x73396D0 VA: 0x73396D0
	private static void LogAuthException(string source, BindSessionResp rsp) { }

	[IDTag(1)]
	// RVA: 0x733991C Offset: 0x733991C VA: 0x733991C
	private static void LogAuthException(string source, LoginResp resp) { }

	// RVA: 0x7339980 Offset: 0x7339980 VA: 0x7339980
	private static void LogGoogleAuthExtraMessage(string source, string extraMessage) { }

	// RVA: 0x7339E5C Offset: 0x7339E5C VA: 0x7339E5C
	public bool ShouldLogoutForErrorCode(ErrorCode errorCode) { }

	// RVA: 0x7339F08 Offset: 0x7339F08 VA: 0x7339F08
	public bool get_FacebookAutoLogAppEvents() { }

	// RVA: 0x7339F74 Offset: 0x7339F74 VA: 0x7339F74
	public void set_FacebookAutoLogAppEvents(bool value) { }

	// RVA: 0x7339FEC Offset: 0x7339FEC VA: 0x7339FEC
	public bool get_FacebookAdvertisingIDCollectionEnabled() { }

	// RVA: 0x733A058 Offset: 0x733A058 VA: 0x733A058
	public void set_FacebookAdvertisingIDCollectionEnabled(bool value) { }

	// RVA: 0x733A0D0 Offset: 0x733A0D0 VA: 0x733A0D0
	public void .ctor() { }

	// RVA: 0x733A188 Offset: 0x733A188 VA: 0x733A188
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 39564
{

	// Fields
	public GarenaMSDKMgr <>4__this; // 0x10
	public string deviceID; // 0x18

	// Methods

	// RVA: 0x7337524 Offset: 0x7337524 VA: 0x7337524
	public void .ctor() { }

	// RVA: 0x733A1DC Offset: 0x733A1DC VA: 0x733A1DC
	internal void <OnGetGOPDeviceID>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass143_0 // TypeDefIndex: 39565
{

	// Fields
	public GarenaMSDKMgr <>4__this; // 0x10
	public Action<SDKBind.PlatformBindingInfo> callback; // 0x18

	// Methods

	// RVA: 0x73379C8 Offset: 0x73379C8 VA: 0x73379C8
	public void .ctor() { }

	// RVA: 0x733A28C Offset: 0x733A28C VA: 0x733A28C
	internal void <GetPlatformBindingInfo>b__0(SDKBind.PlatformBindingInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass144_0 // TypeDefIndex: 39566
{

	// Fields
	public GarenaMSDKMgr <>4__this; // 0x10
	public string platformBindingInfo; // 0x18

	// Methods

	// RVA: 0x7337B8C Offset: 0x7337B8C VA: 0x7337B8C
	public void .ctor() { }

	// RVA: 0x733A2E4 Offset: 0x733A2E4 VA: 0x733A2E4
	internal void <OnReceivePlatformBindingInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 39567
{

	// Fields
	public GarenaMSDKMgr <>4__this; // 0x10
	public string createPlatformBindingResult; // 0x18

	// Methods

	// RVA: 0x7337E34 Offset: 0x7337E34 VA: 0x7337E34
	public void .ctor() { }

	// RVA: 0x733A314 Offset: 0x733A314 VA: 0x733A314
	internal void <OnCreatePlatformBindingFinish>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 39568
{

	// Fields
	public Action<BindSessionResp> callback; // 0x10

	// Methods

	// RVA: 0x7337F60 Offset: 0x7337F60 VA: 0x7337F60
	public void .ctor() { }

	// RVA: 0x733A344 Offset: 0x733A344 VA: 0x733A344
	internal void <GetPlatformBindingSession>b__0(BindSessionResp rsp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 39569
{

	// Fields
	public Action<BindSessionResp> callback; // 0x10

	// Methods

	// RVA: 0x73380A4 Offset: 0x73380A4 VA: 0x73380A4
	public void .ctor() { }

	// RVA: 0x733A430 Offset: 0x733A430 VA: 0x733A430
	internal void <GetPlatformBindingSessionWithRegion>b__0(BindSessionResp rsp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass149_0 // TypeDefIndex: 39570
{

	// Fields
	public GarenaMSDKMgr <>4__this; // 0x10
	public string loginRsp; // 0x18

	// Methods

	// RVA: 0x7338268 Offset: 0x7338268 VA: 0x7338268
	public void .ctor() { }

	// RVA: 0x733A51C Offset: 0x733A51C VA: 0x733A51C
	internal void <OnGetPlatformBindingSession>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_0 // TypeDefIndex: 39571
{

	// Fields
	public SDKLogin.LoginCallback loginSuccess; // 0x10
	public SDKLogin.LoginCallback loginFail; // 0x18

	// Methods

	// RVA: 0x73344B8 Offset: 0x73344B8 VA: 0x73344B8
	public void .ctor() { }

	// RVA: 0x733A54C Offset: 0x733A54C VA: 0x733A54C
	internal void <Login>b__0(LoginResp resp) { }

	// RVA: 0x733A66C Offset: 0x733A66C VA: 0x733A66C
	internal void <Login>b__1(LoginResp resp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 39572
{

	// Fields
	public SDKLogin.LoginCallback loginSuccess; // 0x10
	public SDKLogin.LoginCallback loginFail; // 0x18

	// Methods

	// RVA: 0x7334660 Offset: 0x7334660 VA: 0x7334660
	public void .ctor() { }

	// RVA: 0x733A78C Offset: 0x733A78C VA: 0x733A78C
	internal void <LoginWithRegion>b__0(LoginResp resp) { }

	// RVA: 0x733A8AC Offset: 0x733A8AC VA: 0x733A8AC
	internal void <LoginWithRegion>b__1(LoginResp resp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 39573
{

	// Fields
	public SDKBind.GetBindSessionSuccessCb getBindSessionSuccess; // 0x10
	public SDKBind.GetBindSessionFaildCb getBindSessionFaild; // 0x18

	// Methods

	// RVA: 0x7334C48 Offset: 0x7334C48 VA: 0x7334C48
	public void .ctor() { }

	// RVA: 0x733A9CC Offset: 0x733A9CC VA: 0x733A9CC
	internal void <GetBindSession>b__0(BindSessionResp rsp) { }

	// RVA: 0x733AAB8 Offset: 0x733AAB8 VA: 0x733AAB8
	internal void <GetBindSession>b__1(BindSessionResp rsp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 39574
{

	// Fields
	public SDKBind.GetBindSessionSuccessCb getBindSessionSuccess; // 0x10
	public SDKBind.GetBindSessionFaildCb getBindSessionFaild; // 0x18

	// Methods

	// RVA: 0x7334DEC Offset: 0x7334DEC VA: 0x7334DEC
	public void .ctor() { }

	// RVA: 0x733ABA4 Offset: 0x733ABA4 VA: 0x733ABA4
	internal void <GetBindSessionWithRegion>b__0(BindSessionResp rsp) { }

	// RVA: 0x733AC90 Offset: 0x733AC90 VA: 0x733AC90
	internal void <GetBindSessionWithRegion>b__1(BindSessionResp rsp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass96_0 // TypeDefIndex: 39575
{

	// Fields
	public GarenaMSDKMgr <>4__this; // 0x10
	public LoginResp loginResp; // 0x18

	// Methods

	// RVA: 0x73352B0 Offset: 0x73352B0 VA: 0x73352B0
	public void .ctor() { }

	// RVA: 0x733AD7C Offset: 0x733AD7C VA: 0x733AD7C
	internal void <_OnSwapCompleted>b__0() { }
}
