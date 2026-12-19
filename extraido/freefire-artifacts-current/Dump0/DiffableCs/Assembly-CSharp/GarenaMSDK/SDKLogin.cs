// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class SDKLogin // TypeDefIndex: 39697
{

	// Fields
	private SDKLogin.LoginCallback _OnLoginSuccess; // 0x10
	private SDKLogin.LoginCallback _OnLoginFailure; // 0x18
	private SDKLogin.SAFGuestCb migrateGuestCb; // 0x20
	private SDKLogin.SAFGuestCb backupGuestCb; // 0x28
	private SDKLogin.SAFGuestCb autosaveGuestCb; // 0x30
	public const int SAF_SUCCESS = 0;
	public const int SAF_FAILURE = 1;
	public const int SAF_REFUSED = 2;
	public const int SAF_EXCEPTION = 3;
	private Action<string> _GetAuthStatusInPGSCallback; // 0x38
	private Action<string> _SignInPGSCallback; // 0x40
	private Action<GetCurrentPGSPlayerIdResult> _GetCurrentPGSPlayerIdCallback; // 0x48
	private Action<string> _WriteSessionToPGSCallback; // 0x50
	private Action<LoginResp> _ReadSessionFromPGSSuccessCallback; // 0x58
	private Action<string> _ReadSessionFromPGSFailureCallback; // 0x60
	private Action<RequestAuthCodePGSResult> _RequestAuthCodePGSCallback; // 0x68

	// Methods

	// RVA: 0x73585A8 Offset: 0x73585A8 VA: 0x73585A8
	private static LoginResp CreateFailedLoginResp(string exceptionMessage, string exceptionStackTrace) { }

	// RVA: 0x7358664 Offset: 0x7358664 VA: 0x7358664
	private void FailLoginWithParseError(string message, string stackTrace) { }

	// RVA: 0x7358710 Offset: 0x7358710 VA: 0x7358710
	public void .ctor() { }

	// RVA: 0x7358718 Offset: 0x7358718 VA: 0x7358718
	public AccountPlatform GetLoginRecord() { }

	// RVA: 0x7358774 Offset: 0x7358774 VA: 0x7358774
	private static extern int GarenaMSDK_GetLoginRecord() { }

	// RVA: 0x7358778 Offset: 0x7358778 VA: 0x7358778
	public bool NeedGuestMigration() { }

	// RVA: 0x73587D4 Offset: 0x73587D4 VA: 0x73587D4
	public bool SupportGuestMigration() { }

	// RVA: 0x7358830 Offset: 0x7358830 VA: 0x7358830
	public void MigrateGuest(SDKLogin.SAFGuestCb onMigrate) { }

	// RVA: 0x7358894 Offset: 0x7358894 VA: 0x7358894
	public bool NeedGuestBackup() { }

	// RVA: 0x73588F0 Offset: 0x73588F0 VA: 0x73588F0
	public bool SupportGuestBackup() { }

	// RVA: 0x735894C Offset: 0x735894C VA: 0x735894C
	public void BackupGuest(SDKLogin.SAFGuestCb onBackup) { }

	// RVA: 0x73589B0 Offset: 0x73589B0 VA: 0x73589B0
	public void AutosaveGuest(SDKLogin.SAFGuestCb onAutosave) { }

	// RVA: 0x7358A14 Offset: 0x7358A14 VA: 0x7358A14
	public void OnMigrateGuestResult(string result) { }

	// RVA: 0x7358B5C Offset: 0x7358B5C VA: 0x7358B5C
	public void OnBackupGuestResult(string result) { }

	// RVA: 0x7358CA4 Offset: 0x7358CA4 VA: 0x7358CA4
	public void OnAutosaveGuestResult(string result) { }

	// RVA: 0x7358DEC Offset: 0x7358DEC VA: 0x7358DEC
	public bool PlatformAvailable(AccountPlatform platform) { }

	// RVA: 0x7358E94 Offset: 0x7358E94 VA: 0x7358E94
	private static extern bool GarenaMSDK_PlatformAvailable(int platform) { }

	// RVA: 0x7358EB0 Offset: 0x7358EB0 VA: 0x7358EB0
	public void Login(AccountPlatform accountPlatform, bool autoLogin, SDKLogin.LoginCallback loginSuccess, SDKLogin.LoginCallback loginFailure) { }

	// RVA: 0x7359044 Offset: 0x7359044 VA: 0x7359044
	public void LoginWithRegion(AccountPlatform accountPlatform, bool autoLogin, string region, SDKLogin.LoginCallback loginSuccess, SDKLogin.LoginCallback loginFailure) { }

	// RVA: 0x7358FAC Offset: 0x7358FAC VA: 0x7358FAC
	private void SetLoginCallbacks(SDKLogin.LoginCallback loginSuccess, SDKLogin.LoginCallback loginFailure) { }

	// RVA: 0x7359040 Offset: 0x7359040 VA: 0x7359040
	private static extern void GarenaMSDK_Login(int platform, bool autoLogin) { }

	// RVA: 0x735916C Offset: 0x735916C VA: 0x735916C
	private static extern void GarenaMSDK_LoginWithRegion(int platform, bool autoLogin, string region) { }

	// RVA: 0x73591B4 Offset: 0x73591B4 VA: 0x73591B4
	public void Logout() { }

	// RVA: 0x7359208 Offset: 0x7359208 VA: 0x7359208
	private static extern void GarenaMSDK_Logout() { }

	// RVA: 0x735920C Offset: 0x735920C VA: 0x735920C
	public void OnLogin_iOS(string msg) { }

	// RVA: 0x73597B0 Offset: 0x73597B0 VA: 0x73597B0
	public bool SupportPGSRecall() { }

	// RVA: 0x7359804 Offset: 0x7359804 VA: 0x7359804
	public void GetAuthStatusInPGS(Action<string> callback) { }

	// RVA: 0x7359860 Offset: 0x7359860 VA: 0x7359860
	public void SignInPGS(Action<string> callback) { }

	// RVA: 0x73598C4 Offset: 0x73598C4 VA: 0x73598C4
	public void GetCurrentPGSPlayerId(Action<GetCurrentPGSPlayerIdResult> callback) { }

	// RVA: 0x7359928 Offset: 0x7359928 VA: 0x7359928
	public void WriteSessionToPGS(Action<string> callback) { }

	// RVA: 0x7359984 Offset: 0x7359984 VA: 0x7359984
	public void ReadSessionFromPGS(Action<LoginResp> success, Action<string> failure) { }

	// RVA: 0x73599FC Offset: 0x73599FC VA: 0x73599FC
	public void RequestAuthCodePGS(string serverOAuthClientId, bool forceRefreshToken, Action<RequestAuthCodePGSResult> callback) { }

	// RVA: 0x7359A7C Offset: 0x7359A7C VA: 0x7359A7C
	public void OnRequestAuthCodePGS(RequestAuthCodePGSResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class LoginCallback : MulticastDelegate // TypeDefIndex: 39694
{

	// Methods

	// RVA: 0x7781720 Offset: 0x7781720 VA: 0x7781720
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7781844 Offset: 0x7781844 VA: 0x7781844 Slot: 13
	public virtual void Invoke(LoginResp resp);

	// RVA: 0x7781858 Offset: 0x7781858 VA: 0x7781858 Slot: 14
	public virtual IAsyncResult BeginInvoke(LoginResp resp, AsyncCallback callback, object object);

	// RVA: 0x77818A8 Offset: 0x77818A8 VA: 0x77818A8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SAFGuestResult // TypeDefIndex: 39695
{

	// Fields
	public int result; // 0x10
	public string msg; // 0x18

	// Methods

	// RVA: 0x77818B4 Offset: 0x77818B4 VA: 0x77818B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class SAFGuestCb : MulticastDelegate // TypeDefIndex: 39696
{

	// Methods

	// RVA: 0x7781B34 Offset: 0x7781B34 VA: 0x7781B34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7781C58 Offset: 0x7781C58 VA: 0x7781C58 Slot: 13
	public virtual void Invoke(SDKLogin.SAFGuestResult result);

	// RVA: 0x7781C6C Offset: 0x7781C6C VA: 0x7781C6C Slot: 14
	public virtual IAsyncResult BeginInvoke(SDKLogin.SAFGuestResult result, AsyncCallback callback, object object);

	// RVA: 0x7781CBC Offset: 0x7781CBC VA: 0x7781CBC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
