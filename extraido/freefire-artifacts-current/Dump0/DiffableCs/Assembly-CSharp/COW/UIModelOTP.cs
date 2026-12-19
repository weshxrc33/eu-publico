// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelOTP : UIBaseModel // TypeDefIndex: 26732
{

	// Fields
	private OTPBindInfo m_OTPBindInfo; // 0x20
	private OTPProcess m_Process; // 0x28
	private OTPSupportVerifyAccess m_OTPSupportVerifyAccess; // 0x30
	private OTPSupportVerifyAccess m_OTPRecommendVerifyAccess; // 0x34
	private OTPPhoneVerifyAccess m_OTPSupportPhoneVerifyAccess; // 0x38
	private AccountSecurityData m_AccountSecurity; // 0x40
	private AccountBindPhoneData m_BindPhone; // 0x48
	private AccountBindEmailData m_BindEmail; // 0x50
	private AccountSecurityIPData m_AccountSecurityIP; // 0x58
	private OTPSwapOldInfo m_SwapOldInfo; // 0x60
	private CSVAsyncDataMap<uint, AccountSecurityData> m_AccountSecurityDatas; // 0x68
	private CSVAsyncDataMap<uint, AccountBindPhoneData> m_AccountBindPhoneDatas; // 0x70
	private CSVAsyncDataMap<uint, AccountBindEmailData> m_AccountBindEmailDatas; // 0x78
	private CSVAsyncDataMap<uint, MailBindBlacklistData> m_MailBindBlacklistDatas; // 0x80
	private CSVAsyncDataMap<uint, AccountSecurityIPData> m_AccountSecurityIPDatas; // 0x88
	public const uint PropID_GetBindInfo = 1;
	public const uint PropID_SendOTPPhone = 2;
	public const uint PropID_SendOTPEmail = 4;
	public const uint PropID_VerifyOTPPhone = 8;
	public const uint PropID_VerifyOTPEmail = 16;
	public const uint PropID_VerifyIdentity = 32;
	public const uint PropID_CreateBind = 64;
	public const uint PropID_CreateRebind = 128;
	public const uint PropID_CreateUnbind = 256;
	public const uint PropID_CancelRequest = 512;
	public const uint PropID_CreateSwap = 1024;
	public const uint PropID_GetAccountIDByOpenID = 2048;
	public const uint PropID_GetAccountBriefInfoBeforeLogin = 4096;
	public const uint PropID_SwapBindingOpenID = 16384;
	public const uint PropID_VerifyIdentityByOTP = 8192;
	public const uint PropID_VerifyOTPFailed = 32768;
	public const uint PropID_VerifyPasswordUnmatched = 65536;
	private UIModelUser m_ModelUser; // 0x90
	private const string TODAY_SEND_PHONE_OTP_TIMES = "TodaySendPhoneOTPTimes";
	private const string TODAY_SEND_EMAIL_OTP_TIMES = "TodaySendEmailOTPTimes";
	private const string TODAY_VERIFY_PHONE_OTP_TIMES = "TodayVerifyPhoneOTPTimes";
	private const string TODAY_VERIFY_EMAIL_OTP_TIMES = "TodayVerifyEmailOTPTimes";
	private bool m_HasShowLoginExceptionRemind; // 0x98
	private bool m_HasShowAndCloseOTPRemindTipsInLobby; // 0x99
	private bool m_IsOTPSwapReady; // 0x9A
	private bool m_HasRequestBindInfo; // 0x9B
	private bool m_RecommendBindOTP; // 0x9C
	private bool m_HasLoadAccountSecurityAfterLogin; // 0x9D
	private bool m_HasLoadAccountSecurityBeforeLogin; // 0x9E
	private bool m_HasLoadAccountBindPhoneAfterLogin; // 0x9F
	private bool m_HasLoadAccountBindEmailAfterLogin; // 0xA0
	private bool m_HasLoadAccountBindEmailBeforeLogin; // 0xA1

	// Properties
	private AccountSecurityData AccountSecurity { get; }
	private AccountBindPhoneData BindPhone { get; }
	private AccountBindEmailData BindEmail { get; }
	public bool HasShowLoginExceptionRemind { get; }
	public bool HasShowAndCloseOTPRemindTipsInLobby { get; set; }
	public bool IsOTPSwapReady { get; }
	public bool HasRequestBindInfo { get; }
	public bool RecommendBindOTP { get; set; }

	// Methods

	// RVA: 0x4B89000 Offset: 0x4B89000 VA: 0x4B89000
	private AccountSecurityData get_AccountSecurity() { }

	// RVA: 0x4B898EC Offset: 0x4B898EC VA: 0x4B898EC
	private AccountBindPhoneData get_BindPhone() { }

	// RVA: 0x4B89D1C Offset: 0x4B89D1C VA: 0x4B89D1C
	private AccountBindEmailData get_BindEmail() { }

	// RVA: 0x4B8A208 Offset: 0x4B8A208 VA: 0x4B8A208
	public bool get_HasShowLoginExceptionRemind() { }

	// RVA: 0x4B8A268 Offset: 0x4B8A268 VA: 0x4B8A268
	public bool get_HasShowAndCloseOTPRemindTipsInLobby() { }

	// RVA: 0x4B8A2C0 Offset: 0x4B8A2C0 VA: 0x4B8A2C0
	public void set_HasShowAndCloseOTPRemindTipsInLobby(bool value) { }

	// RVA: 0x4B8A328 Offset: 0x4B8A328 VA: 0x4B8A328
	public bool get_IsOTPSwapReady() { }

	// RVA: 0x4B8A388 Offset: 0x4B8A388 VA: 0x4B8A388
	public bool get_HasRequestBindInfo() { }

	// RVA: 0x4B8A3E8 Offset: 0x4B8A3E8 VA: 0x4B8A3E8
	public bool get_RecommendBindOTP() { }

	// RVA: 0x4B8A448 Offset: 0x4B8A448 VA: 0x4B8A448
	public void set_RecommendBindOTP(bool value) { }

	// RVA: 0x4B8A4A8 Offset: 0x4B8A4A8 VA: 0x4B8A4A8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4B8A508 Offset: 0x4B8A508 VA: 0x4B8A508 Slot: 4
	public override void Init() { }

	// RVA: 0x4B8A7C0 Offset: 0x4B8A7C0 VA: 0x4B8A7C0 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4B8A830 Offset: 0x4B8A830 VA: 0x4B8A830 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4B8A8C4 Offset: 0x4B8A8C4 VA: 0x4B8A8C4
	public void RequestOTPBindInfo() { }

	// RVA: 0x4B8AD20 Offset: 0x4B8AD20 VA: 0x4B8AD20
	private void SetOTPBindInfo(AccountSecurityState state, OTPVerifyAccess access, SDKOTP.GetBindInfoResult res) { }

	// RVA: 0x4B8AF54 Offset: 0x4B8AF54 VA: 0x4B8AF54
	public void SetBindInfoState(AccountSecurityState state) { }

	// RVA: 0x4B8AFC4 Offset: 0x4B8AFC4 VA: 0x4B8AFC4
	public OTPBindInfo GetOTPBindInfo() { }

	// RVA: 0x4B8B024 Offset: 0x4B8B024 VA: 0x4B8B024
	public ulong GetOTPBindCoolStamp() { }

	// RVA: 0x4B8B09C Offset: 0x4B8B09C VA: 0x4B8B09C
	public AccountSecurityState GetCurrentAccountSecurityState() { }

	// RVA: 0x4B8B10C Offset: 0x4B8B10C VA: 0x4B8B10C
	public AccountSecurityLevel GetCurrentAccountSecurityLevel() { }

	[IDTag(0)]
	// RVA: 0x4B8B1E0 Offset: 0x4B8B1E0 VA: 0x4B8B1E0
	public void StartOTPProcess(OTPOperationType operation) { }

	[IDTag(1)]
	// RVA: 0x4B8BD68 Offset: 0x4B8BD68 VA: 0x4B8BD68
	public void StartOTPProcess(OTPOperationType operation, OTPSupportVerifyAccess supportAccess = 3, OTPVerifyAccess otpVerifyAccess = 0) { }

	// RVA: 0x4B8C1F4 Offset: 0x4B8C1F4 VA: 0x4B8C1F4
	public void GoOTPNextState() { }

	// RVA: 0x4B8DC94 Offset: 0x4B8DC94 VA: 0x4B8DC94
	public void BackOTPState() { }

	// RVA: 0x4B8E18C Offset: 0x4B8E18C VA: 0x4B8E18C
	public void ExitOTPProcess() { }

	// RVA: 0x4B8E350 Offset: 0x4B8E350 VA: 0x4B8E350
	public void FinishOTPProcess() { }

	// RVA: 0x4B8E514 Offset: 0x4B8E514 VA: 0x4B8E514
	private void InitGarenaMSDK() { }

	// RVA: 0x4B8E680 Offset: 0x4B8E680 VA: 0x4B8E680
	public void RequestSendOTPByPhoneNumber() { }

	// RVA: 0x4B8F3A4 Offset: 0x4B8F3A4 VA: 0x4B8F3A4
	public void RequestSendOTPByEmail() { }

	// RVA: 0x4B8F988 Offset: 0x4B8F988 VA: 0x4B8F988
	public void RequestVerifyOTPPhone() { }

	// RVA: 0x4B8FBD4 Offset: 0x4B8FBD4 VA: 0x4B8FBD4
	public void RequestVerifyOTPEmail() { }

	// RVA: 0x4B8FE20 Offset: 0x4B8FE20 VA: 0x4B8FE20
	public void RequestVerifyIdentity() { }

	// RVA: 0x4B8FF8C Offset: 0x4B8FF8C VA: 0x4B8FF8C
	public void RequestVerifyIdentityByOTPPhone() { }

	// RVA: 0x4B900F4 Offset: 0x4B900F4 VA: 0x4B900F4
	public void RequestVerifyIdentityByOTPEmail() { }

	// RVA: 0x4B9025C Offset: 0x4B9025C VA: 0x4B9025C
	public void RequestCreateBind() { }

	// RVA: 0x4B903C8 Offset: 0x4B903C8 VA: 0x4B903C8
	public void RequestCancelRequest(bool isFromBanAccount = false, string region = "", ulong accountId = 0) { }

	// RVA: 0x4B9054C Offset: 0x4B9054C VA: 0x4B9054C
	public void RequestCreateReBind() { }

	// RVA: 0x4B90688 Offset: 0x4B90688 VA: 0x4B90688
	public void RequestCreateUnbind() { }

	// RVA: 0x4B90798 Offset: 0x4B90798 VA: 0x4B90798
	public void RequestSwapNewAccount(AccountPlatform platform) { }

	// RVA: 0x4B909E0 Offset: 0x4B909E0 VA: 0x4B909E0
	public string GetBindingPhoneOrEmail() { }

	// RVA: 0x4B90AAC Offset: 0x4B90AAC VA: 0x4B90AAC
	public string GetBindingOriPhoneOrEmail() { }

	// RVA: 0x4B90B78 Offset: 0x4B90B78 VA: 0x4B90B78
	public void RequestCoolDown(AccountSecurityState type) { }

	// RVA: 0x4B90CA8 Offset: 0x4B90CA8 VA: 0x4B90CA8
	public void ChangeHasShowLoginExceptionRemind() { }

	// RVA: 0x4B90D0C Offset: 0x4B90D0C VA: 0x4B90D0C
	public bool IsNeedOTPBindRemind() { }

	// RVA: 0x4B90E18 Offset: 0x4B90E18 VA: 0x4B90E18
	public uint GetOTPLevel() { }

	// RVA: 0x4B90EA0 Offset: 0x4B90EA0 VA: 0x4B90EA0
	public string GetOTPSecurityLevelExplanationCDN() { }

	// RVA: 0x4B9117C Offset: 0x4B9117C VA: 0x4B9117C
	public string GetOTPAccountRetrievalIntroductionCDN() { }

	// RVA: 0x4B91670 Offset: 0x4B91670 VA: 0x4B91670
	public int GetOTPCoolingDownDays() { }

	// RVA: 0x4B91750 Offset: 0x4B91750 VA: 0x4B91750
	public int GetOTPRebindCoolingDownDays() { }

	// RVA: 0x4B91830 Offset: 0x4B91830 VA: 0x4B91830
	public bool GetOTPReminder() { }

	// RVA: 0x4B8B66C Offset: 0x4B8B66C VA: 0x4B8B66C
	public bool CheckOTPOpen() { }

	// RVA: 0x4B8AC00 Offset: 0x4B8AC00 VA: 0x4B8AC00
	public bool CheckOTPOpenWithOutLevel() { }

	// RVA: 0x4B918C0 Offset: 0x4B918C0 VA: 0x4B918C0
	public OTPProcess GetCurrentOTPProcess() { }

	// RVA: 0x4B91920 Offset: 0x4B91920 VA: 0x4B91920
	public void ClearCurrentOTPProcess() { }

	// RVA: 0x4B91988 Offset: 0x4B91988 VA: 0x4B91988
	public OTPVerifyInfo GetOTPProcessVerifyInfo() { }

	// RVA: 0x4B919F0 Offset: 0x4B919F0 VA: 0x4B919F0
	public OTPPhoneVerifyInfo GetOTPPhoneVerifyInfo() { }

	// RVA: 0x4B91A60 Offset: 0x4B91A60 VA: 0x4B91A60
	public void InitPhoneVerifyInfo() { }

	// RVA: 0x4B91E04 Offset: 0x4B91E04 VA: 0x4B91E04
	public OTPEmailVerifyInfo GetOTPEmailVerifyInfo() { }

	// RVA: 0x4B91E74 Offset: 0x4B91E74 VA: 0x4B91E74
	public void InitEmailVerifyInfo() { }

	// RVA: 0x4B91F54 Offset: 0x4B91F54 VA: 0x4B91F54
	public int GetOTPTodaySendCodeTimes() { }

	// RVA: 0x4B92008 Offset: 0x4B92008 VA: 0x4B92008
	public int GetOTPTodaySendCodeTimesLimit() { }

	// RVA: 0x4B92114 Offset: 0x4B92114 VA: 0x4B92114
	public bool CheckOTPTodaySendCodeReachLimit() { }

	// RVA: 0x4B9218C Offset: 0x4B9218C VA: 0x4B9218C
	public int GetOTPTodayVerifyCodeTimes() { }

	// RVA: 0x4B92240 Offset: 0x4B92240 VA: 0x4B92240
	public int GetOTPTodayVerifyCodeTimesLimit() { }

	// RVA: 0x4B9234C Offset: 0x4B9234C VA: 0x4B9234C
	public bool CheckOTPTodayVerifyCodeReachLimit() { }

	// RVA: 0x4B923C4 Offset: 0x4B923C4 VA: 0x4B923C4
	public bool CheckPhoneNumberLengthValid(string phoneNumber) { }

	// RVA: 0x4B92544 Offset: 0x4B92544 VA: 0x4B92544
	public int GetOTPPhoneVerifyCodeLength() { }

	// RVA: 0x4B925A4 Offset: 0x4B925A4 VA: 0x4B925A4
	public int GetOTPEmailVerifyCodeLength() { }

	// RVA: 0x4B92604 Offset: 0x4B92604 VA: 0x4B92604
	public int GetOTPPasswordCodeLength() { }

	// RVA: 0x4B92664 Offset: 0x4B92664 VA: 0x4B92664
	public ulong GetOTPVerifySendCodeCD() { }

	// RVA: 0x4B92770 Offset: 0x4B92770 VA: 0x4B92770
	public int GetPhoneNumberInputLimit() { }

	// RVA: 0x4B9282C Offset: 0x4B9282C VA: 0x4B9282C
	public int GetEmailInputLimit() { }

	// RVA: 0x4B92898 Offset: 0x4B92898 VA: 0x4B92898
	public string GetOTPAreaCode() { }

	// RVA: 0x4B92910 Offset: 0x4B92910 VA: 0x4B92910
	public string GetOTPAreaCodeWithPlus() { }

	// RVA: 0x4B929B8 Offset: 0x4B929B8 VA: 0x4B929B8
	public List<string> GetAreaCodeList() { }

	// RVA: 0x4B92B70 Offset: 0x4B92B70 VA: 0x4B92B70
	public OTPSupportVerifyAccess GetOTPRecommendAccess() { }

	// RVA: 0x4B92BD0 Offset: 0x4B92BD0 VA: 0x4B92BD0
	public OTPPhoneVerifyAccess GetOTPPhoneRecommendAccess() { }

	// RVA: 0x4B92C3C Offset: 0x4B92C3C VA: 0x4B92C3C
	public bool CheckWhatsAppFirst() { }

	// RVA: 0x4B92CD0 Offset: 0x4B92CD0 VA: 0x4B92CD0
	public string GetProtectedPhoneNumber(string phoneNumber) { }

	// RVA: 0x4B92F54 Offset: 0x4B92F54 VA: 0x4B92F54
	public string GetProtectedEmail(string email) { }

	// RVA: 0x4B93178 Offset: 0x4B93178 VA: 0x4B93178
	public ulong GetNextCanSendOTPTimeStamp() { }

	// RVA: 0x4B9322C Offset: 0x4B9322C VA: 0x4B9322C
	public void SetNextCanSendPhoneTimeStamp(ulong time) { }

	// RVA: 0x4B8E124 Offset: 0x4B8E124 VA: 0x4B8E124
	public bool NeedShowChooseVerifyAccess() { }

	// RVA: 0x4B91D9C Offset: 0x4B91D9C VA: 0x4B91D9C
	public bool NeedShowChoosePhoneVerifyAccess() { }

	// RVA: 0x4B932D8 Offset: 0x4B932D8 VA: 0x4B932D8
	public bool CheckInputEmailValid(string email) { }

	// RVA: 0x4B9375C Offset: 0x4B9375C VA: 0x4B9375C
	private bool ShouldCheckMailBindBlacklist() { }

	// RVA: 0x4B9345C Offset: 0x4B9345C VA: 0x4B9345C
	private bool IsMailBindBlacklisted(string email) { }

	// RVA: 0x4B93850 Offset: 0x4B93850 VA: 0x4B93850
	public void ResetSwapReady() { }

	// RVA: 0x4B938BC Offset: 0x4B938BC VA: 0x4B938BC
	public string GetSwapOldOpenId() { }

	// RVA: 0x4B93964 Offset: 0x4B93964 VA: 0x4B93964
	public OTPVerifyAccess GetSwapRecoveryType() { }

	// RVA: 0x4B939DC Offset: 0x4B939DC VA: 0x4B939DC
	public void SetSwapAccountId(ulong id) { }

	// RVA: 0x4B93A4C Offset: 0x4B93A4C VA: 0x4B93A4C
	public string GetPrivacyPolicyText() { }

	// RVA: 0x4B8B808 Offset: 0x4B8B808 VA: 0x4B8B808
	public void LoadTodaySendOTPTimes(OTPVerifyAccess access) { }

	// RVA: 0x4B93AF8 Offset: 0x4B93AF8 VA: 0x4B93AF8
	public void AddSendOTPTimes() { }

	// RVA: 0x4B8BAB8 Offset: 0x4B8BAB8 VA: 0x4B8BAB8
	public void LoadTodayVerifyOTPTimes(OTPVerifyAccess access) { }

	// RVA: 0x4B93DAC Offset: 0x4B93DAC VA: 0x4B93DAC
	public void AddVerifyOTPTimes() { }

	// RVA: 0x4B8C33C Offset: 0x4B8C33C VA: 0x4B8C33C
	private void GoOTPBindProcess() { }

	// RVA: 0x4B8C894 Offset: 0x4B8C894 VA: 0x4B8C894
	private void GoOTPRebindProcess() { }

	// RVA: 0x4B8CEF4 Offset: 0x4B8CEF4 VA: 0x4B8CEF4
	private void GoOTPUnbindProcess() { }

	// RVA: 0x4B8D43C Offset: 0x4B8D43C VA: 0x4B8D43C
	private void GetOTPSwapProcess() { }

	// RVA: 0x4B8D904 Offset: 0x4B8D904 VA: 0x4B8D904
	private void GetOTPCoolDownCancelProcess() { }

	// RVA: 0x4B8A5D4 Offset: 0x4B8A5D4 VA: 0x4B8A5D4
	private void LoadOTPData() { }

	// RVA: 0x4B94060 Offset: 0x4B94060 VA: 0x4B94060
	private bool IsDefault(string input) { }

	// RVA: 0x4B8EAD8 Offset: 0x4B8EAD8 VA: 0x4B8EAD8
	private int GetOTPProcessRecipientType() { }

	// RVA: 0x4B8EB88 Offset: 0x4B8EB88 VA: 0x4B8EB88
	private string GetOTPProcessRecipient() { }

	// RVA: 0x4B8EC6C Offset: 0x4B8EC6C VA: 0x4B8EC6C
	private int GetOTPProcessFlow() { }

	// RVA: 0x4B8ED00 Offset: 0x4B8ED00 VA: 0x4B8ED00
	private void ProcessOTPErrorCode(ErrorCode errorCode) { }

	// RVA: 0x4B90F5C Offset: 0x4B90F5C VA: 0x4B90F5C
	private string CdnChangeLoclizationLanguage(string cdnUrl) { }

	// RVA: 0x4B891B4 Offset: 0x4B891B4 VA: 0x4B891B4
	private void LoadAccountSecurity() { }

	// RVA: 0x4B89964 Offset: 0x4B89964 VA: 0x4B89964
	private void LoadBindPhone() { }

	// RVA: 0x4B89DCC Offset: 0x4B89DCC VA: 0x4B89DCC
	private void LoadBindEmail() { }

	// RVA: 0x4B895E8 Offset: 0x4B895E8 VA: 0x4B895E8
	private void LoadAccountSecurityIP() { }

	// RVA: 0x4B91240 Offset: 0x4B91240 VA: 0x4B91240
	private void LoadAccountSecurityIPHotFix() { }

	// RVA: 0x4B94208 Offset: 0x4B94208 VA: 0x4B94208
	public void RequestAccountIDByOpenID() { }

	// RVA: 0x4B94404 Offset: 0x4B94404 VA: 0x4B94404
	public void RequestAccountBriefInfoBeforeLogin() { }

	// RVA: 0x4B94600 Offset: 0x4B94600 VA: 0x4B94600
	public void RequestSwapBindingOpenID(LoginResp resp, AccountPlatform platform) { }

	// RVA: 0x4B948DC Offset: 0x4B948DC VA: 0x4B948DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4B948E4 Offset: 0x4B948E4 VA: 0x4B948E4
	private void <RequestOTPBindInfo>b__64_0(SDKOTP.GetBindInfoResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B94CF0 Offset: 0x4B94CF0 VA: 0x4B94CF0
	private void <RequestSendOTPByPhoneNumber>b__78_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B94DE4 Offset: 0x4B94DE4 VA: 0x4B94DE4
	private void <RequestSendOTPByPhoneNumber>b__78_1(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B94ED8 Offset: 0x4B94ED8 VA: 0x4B94ED8
	private void <RequestSendOTPByEmail>b__79_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B94FCC Offset: 0x4B94FCC VA: 0x4B94FCC
	private void <RequestSendOTPByEmail>b__79_1(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B950C0 Offset: 0x4B950C0 VA: 0x4B950C0
	private void <RequestVerifyOTPPhone>b__80_0(SDKOTP.SwapAccountByOTPResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B95240 Offset: 0x4B95240 VA: 0x4B95240
	private void <RequestVerifyOTPPhone>b__80_1(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B95384 Offset: 0x4B95384 VA: 0x4B95384
	private void <RequestVerifyOTPEmail>b__81_0(SDKOTP.SwapAccountByOTPResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B954C4 Offset: 0x4B954C4 VA: 0x4B954C4
	private void <RequestVerifyOTPEmail>b__81_1(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B95608 Offset: 0x4B95608 VA: 0x4B95608
	private void <RequestVerifyIdentity>b__82_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B95704 Offset: 0x4B95704 VA: 0x4B95704
	private void <RequestVerifyIdentityByOTPPhone>b__83_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B95808 Offset: 0x4B95808 VA: 0x4B95808
	private void <RequestVerifyIdentityByOTPEmail>b__84_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B9590C Offset: 0x4B9590C VA: 0x4B9590C
	private void <RequestCreateBind>b__85_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B95B88 Offset: 0x4B95B88 VA: 0x4B95B88
	private void <RequestCreateReBind>b__87_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B95EEC Offset: 0x4B95EEC VA: 0x4B95EEC
	private void <RequestCreateUnbind>b__88_0(MSDKResult res) { }

	[CompilerGenerated]
	// RVA: 0x4B960F0 Offset: 0x4B960F0 VA: 0x4B960F0
	private void <RequestAccountIDByOpenID>b__169_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4B962D0 Offset: 0x4B962D0 VA: 0x4B962D0
	private void <RequestAccountBriefInfoBeforeLogin>b__170_0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x4B96438 Offset: 0x4B96438 VA: 0x4B96438
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4B96440 Offset: 0x4B96440 VA: 0x4B96440
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4B96448 Offset: 0x4B96448 VA: 0x4B96448
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26728
{

	// Fields
	public static readonly UIModelOTP.<>c <>9; // 0x0
	public static Action <>9__171_1; // 0x8

	// Methods

	// RVA: 0x4B96450 Offset: 0x4B96450 VA: 0x4B96450
	private static void .cctor() { }

	// RVA: 0x4B964B4 Offset: 0x4B964B4 VA: 0x4B964B4
	public void .ctor() { }

	// RVA: 0x4B964BC Offset: 0x4B964BC VA: 0x4B964BC
	internal void <RequestSwapBindingOpenID>b__171_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass171_0 // TypeDefIndex: 26729
{

	// Fields
	public UIModelOTP <>4__this; // 0x10
	public AccountPlatform platform; // 0x18
	public LoginResp resp; // 0x20

	// Methods

	// RVA: 0x4B964C0 Offset: 0x4B964C0 VA: 0x4B964C0
	public void .ctor() { }

	// RVA: 0x4B964C8 Offset: 0x4B964C8 VA: 0x4B964C8
	internal void <RequestSwapBindingOpenID>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 26730
{

	// Fields
	public UIModelOTP <>4__this; // 0x10
	public bool isFromBanAccount; // 0x18
	public ulong accountId; // 0x20
	public string region; // 0x28

	// Methods

	// RVA: 0x4B967FC Offset: 0x4B967FC VA: 0x4B967FC
	public void .ctor() { }

	// RVA: 0x4B96804 Offset: 0x4B96804 VA: 0x4B96804
	internal void <RequestCancelRequest>b__0(MSDKResult res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 26731
{

	// Fields
	public UIModelOTP <>4__this; // 0x10
	public AccountPlatform platform; // 0x18

	// Methods

	// RVA: 0x4B96BCC Offset: 0x4B96BCC VA: 0x4B96BCC
	public void .ctor() { }

	// RVA: 0x4B96BD4 Offset: 0x4B96BD4 VA: 0x4B96BD4
	internal void <RequestSwapNewAccount>b__0(LoginResp resp) { }
}
