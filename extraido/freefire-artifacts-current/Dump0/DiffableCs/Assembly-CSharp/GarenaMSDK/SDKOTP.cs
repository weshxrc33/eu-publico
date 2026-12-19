// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class SDKOTP // TypeDefIndex: 39724
{

	// Fields
	private static Action<MSDKResult> _OnSendOTP; // 0x0
	private static Action<MSDKResult> _OnVerifyOTP; // 0x8
	private static Action<MSDKResult> _OnBindMobilePhoneNumber; // 0x10
	private static Action<MSDKResult> _OnUnbindMobilePhoneNumber; // 0x18
	private static Action<MSDKResult, SDKOTP.MobileNumberBindInfo> _OnGetMobileNumberBindInfo; // 0x20
	private static Action<SDKOTP.GetBindInfoResult> _GetBindInfoCallback; // 0x28
	private static Action<MSDKResult> _GetBindAccountOTPCallback; // 0x30
	private static Action<MSDKResult> _VerifyBindAccountOTPCallback; // 0x38
	private static Action<MSDKResult> _CreateBindRequestCallback; // 0x40
	private static Action<MSDKResult> _CreateRebindRequestCallback; // 0x48
	private static Action<MSDKResult> _CreateUnbindRequestCallback; // 0x50
	private static Action<MSDKResult> _CancelRequestCallback; // 0x58
	private static Action<MSDKResult> _GetSwapAccountOTPCallback; // 0x60
	private static Action<SDKOTP.SwapAccountByOTPResult> _VerifySwapAccountOTPCallback; // 0x68
	private static Action<LoginResp> _GetSwapSessionCallback; // 0x70
	private static Action _ClearSwapSessionCallback; // 0x78

	// Properties
	public static bool SupportOTP { get; }

	// Methods

	// RVA: 0x7781CC8 Offset: 0x7781CC8 VA: 0x7781CC8
	public static bool get_SupportOTP() { }

	// RVA: 0x7781F14 Offset: 0x7781F14 VA: 0x7781F14
	public static bool ResultOK(MSDKResult result) { }

	// RVA: 0x778200C Offset: 0x778200C VA: 0x778200C
	public static void SendOTP(string phoneNo, string countryCode, Action<MSDKResult> callback) { }

	// RVA: 0x7782268 Offset: 0x7782268 VA: 0x7782268
	private static void OnSendOTP(MSDKResult result) { }

	// RVA: 0x7782424 Offset: 0x7782424 VA: 0x7782424
	public static void VerifyOTP(string phoneNo, string code, Action<MSDKResult> callback) { }

	// RVA: 0x7782680 Offset: 0x7782680 VA: 0x7782680
	private static void OnVerifyOTP(MSDKResult result) { }

	// RVA: 0x778283C Offset: 0x778283C VA: 0x778283C
	public static void BindMobilePhoneNumber(string phoneNo, string code, Action<MSDKResult> callback) { }

	// RVA: 0x7782A98 Offset: 0x7782A98 VA: 0x7782A98
	private static void OnBindMobilePhoneNumber(MSDKResult result) { }

	// RVA: 0x7782C54 Offset: 0x7782C54 VA: 0x7782C54
	public static void UnbindMobilePhoneNumber(string phoneNo, string code, Action<MSDKResult> callback) { }

	// RVA: 0x7782EB0 Offset: 0x7782EB0 VA: 0x7782EB0
	private static void OnUnbindMobilePhoneNumber(MSDKResult result) { }

	// RVA: 0x778306C Offset: 0x778306C VA: 0x778306C
	public static void GetMobileNumberBindInfo(Action<MSDKResult, SDKOTP.MobileNumberBindInfo> callback) { }

	// RVA: 0x7783258 Offset: 0x7783258 VA: 0x7783258
	private static void OnGetMobileNumberBindInfo(MSDKResult result, SDKOTP.MobileNumberBindInfo info) { }

	// RVA: 0x7783420 Offset: 0x7783420 VA: 0x7783420
	public static void GetBindInfo(Action<SDKOTP.GetBindInfoResult> callback) { }

	// RVA: 0x77835F0 Offset: 0x77835F0 VA: 0x77835F0
	private static void OnGetBindInfo(SDKOTP.GetBindInfoResult result) { }

	// RVA: 0x77837AC Offset: 0x77837AC VA: 0x77837AC
	public static void GetBindAccountOTP(string region, int otp_recipient_type, string otp_recipient, int otp_flow, Action<MSDKResult> callback) { }

	// RVA: 0x77839B8 Offset: 0x77839B8 VA: 0x77839B8
	private static bool IsValidOTPFlow(int otp_flow) { }

	// RVA: 0x7783C54 Offset: 0x7783C54 VA: 0x7783C54
	private static string GetOTPFlowString(int otp_flow) { }

	// RVA: 0x7783AA0 Offset: 0x7783AA0 VA: 0x7783AA0
	private static void OnGetBindAccountOTP(MSDKResult result) { }

	// RVA: 0x7783FC0 Offset: 0x7783FC0 VA: 0x7783FC0
	public static void VerifyBindAccountOTP(string otp, int otp_recipient_type, string otp_recipient, Action<MSDKResult> callback) { }

	// RVA: 0x7784298 Offset: 0x7784298 VA: 0x7784298
	private static void OnVerifyBindAccountOTP(MSDKResult result) { }

	// RVA: 0x7784454 Offset: 0x7784454 VA: 0x7784454
	public static void CreateBindRequest(string second_password, int otp_recipient_type, string otp_recipient, Action<MSDKResult> callback) { }

	// RVA: 0x77846F4 Offset: 0x77846F4 VA: 0x77846F4
	private static void OnCreateBindRequest(MSDKResult result) { }

	// RVA: 0x77848B0 Offset: 0x77848B0 VA: 0x77848B0
	public static void CreateRebindRequest(int otp_recipient_type, string otp_recipient, Action<MSDKResult> callback) { }

	// RVA: 0x7784B18 Offset: 0x7784B18 VA: 0x7784B18
	private static void OnCreateRebindRequest(MSDKResult result) { }

	// RVA: 0x7784CD4 Offset: 0x7784CD4 VA: 0x7784CD4
	public static void CreateUnbindRequest(Action<MSDKResult> callback) { }

	// RVA: 0x7784EC0 Offset: 0x7784EC0 VA: 0x7784EC0
	private static void OnCreateUnbindRequest(MSDKResult result) { }

	// RVA: 0x778507C Offset: 0x778507C VA: 0x778507C
	public static void VerifyIdentityByOTP(string otp, int otp_recipient_type, string otp_recipient, Action<MSDKResult> callback) { }

	// RVA: 0x7785358 Offset: 0x7785358 VA: 0x7785358
	public static void VerifyIdentityByPassword(string password, int otpRecipientType, string otpRecipient, Action<MSDKResult> callback) { }

	// RVA: 0x7785484 Offset: 0x7785484 VA: 0x7785484
	public static void CancelRequest(Action<MSDKResult> callback) { }

	// RVA: 0x7785670 Offset: 0x7785670 VA: 0x7785670
	private static void OnCancelRequest(MSDKResult result) { }

	// RVA: 0x778582C Offset: 0x778582C VA: 0x778582C
	public static void GetSwapAccountOTP(string region, int otp_recipient_type, string otp_recipient, Action<MSDKResult> callback) { }

	// RVA: 0x7785B04 Offset: 0x7785B04 VA: 0x7785B04
	private static void OnGetSwapAccountOTP(MSDKResult result) { }

	// RVA: 0x7785CC0 Offset: 0x7785CC0 VA: 0x7785CC0
	public static void VerifySwapAccountOTP(string otp, int otp_recipient_type, string otp_recipient, Action<SDKOTP.SwapAccountByOTPResult> callback) { }

	// RVA: 0x7785F98 Offset: 0x7785F98 VA: 0x7785F98
	private static void OnVerifySwapAccountOTP(SDKOTP.SwapAccountByOTPResult result) { }

	// RVA: 0x7786154 Offset: 0x7786154 VA: 0x7786154
	public static void GetSwapSession(AccountPlatform accountPlatform, string appKey, Action<LoginResp> callback) { }

	// RVA: 0x778639C Offset: 0x778639C VA: 0x778639C
	public static void GetSwapSessionWithRegion(AccountPlatform accountPlatform, string appKey, string region, Action<LoginResp> callback) { }

	// RVA: 0x778661C Offset: 0x778661C VA: 0x778661C
	private static void OnGetSwapSession(LoginResp loginRsp) { }

	// RVA: 0x77867D8 Offset: 0x77867D8 VA: 0x77867D8
	public static void ClearSwapSession(Action callback) { }

	// RVA: 0x77868F0 Offset: 0x77868F0 VA: 0x77868F0
	private static void OnClearSwapSession() { }

	// RVA: 0x7786AE0 Offset: 0x7786AE0 VA: 0x7786AE0
	public static LoginResp RestoreSwapSession() { }

	// RVA: 0x7786BB8 Offset: 0x7786BB8 VA: 0x7786BB8
	internal static void CompleteSwap() { }

	// RVA: 0x7786D60 Offset: 0x7786D60 VA: 0x7786D60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MobileNumberBindInfo // TypeDefIndex: 39698
{

	// Fields
	public string Number; // 0x10
	public long LastUpdateTime; // 0x18

	// Methods

	// RVA: 0x7786D68 Offset: 0x7786D68 VA: 0x7786D68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GetBindInfoResult // TypeDefIndex: 39699
{

	// Fields
	public int Result; // 0x10
	public string Description; // 0x18
	public string Mobile; // 0x20
	public string MobileToBe; // 0x28
	public string Email; // 0x30
	public string EmailToBe; // 0x38
	public long CoolDown; // 0x40

	// Methods

	// RVA: 0x7786D70 Offset: 0x7786D70 VA: 0x7786D70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class OTPRecipientType // TypeDefIndex: 39700
{

	// Fields
	public const int Mobile = 1;
	public const int Email = 2;
	public const int WhatsApp = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class OTPFlow // TypeDefIndex: 39701
{

	// Fields
	public const int Bind = 1;
	public const int Rebind = 2;
	public const int Unbind = 3;
	public const int Verify = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SwapAccountByOTPResult // TypeDefIndex: 39702
{

	// Fields
	public int Result; // 0x10
	public string Description; // 0x18
	public string Token; // 0x20
	public string OpenID; // 0x28

	// Methods

	// RVA: 0x7786D78 Offset: 0x7786D78 VA: 0x7786D78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class iOS // TypeDefIndex: 39707
{

	// Fields
	private static Action<MSDKResult> _RequestVerifyIdentityCallback; // 0x0

	// Methods

	// RVA: 0x7786D80 Offset: 0x7786D80 VA: 0x7786D80
	private static extern void GarenaMSDK_RequestSendOTP(string phoneNo, string countryCode) { }

	// RVA: 0x7786DC8 Offset: 0x7786DC8 VA: 0x7786DC8
	private static extern void GarenaMSDK_VerifyOTP(string phoneNo, string code) { }

	// RVA: 0x7786E10 Offset: 0x7786E10 VA: 0x7786E10
	private static extern void GarenaMSDK_BindMobileNo(string phoneNo, string code) { }

	// RVA: 0x7786E58 Offset: 0x7786E58 VA: 0x7786E58
	private static extern void GarenaMSDK_UnbindMobileNo(string phoneNo, string code) { }

	// RVA: 0x7786EA0 Offset: 0x7786EA0 VA: 0x7786EA0
	private static extern void GarenaMSDK_GetMobileNo() { }

	// RVA: 0x7786EA4 Offset: 0x7786EA4 VA: 0x7786EA4
	private static extern void GarenaMSDK_RequestBindSendOTP(string region, string mobile, string email, string gateway, string flow) { }

	// RVA: 0x7786F50 Offset: 0x7786F50 VA: 0x7786F50
	private static extern void GarenaMSDK_RequestVerifyIdentity(string otp, string pswd2, string mobile, string email) { }

	// RVA: 0x7786FD8 Offset: 0x7786FD8 VA: 0x7786FD8
	private static extern void GarenaMSDK_RequestVerifyOTP(string otp, string mobile, string email, string gateway) { }

	// RVA: 0x7787060 Offset: 0x7787060 VA: 0x7787060
	private static extern void GarenaMSDK_CreateBindRequest(string pswd2, string mobile, string email) { }

	// RVA: 0x77870CC Offset: 0x77870CC VA: 0x77870CC
	private static extern void GarenaMSDK_CancelBindRequest() { }

	// RVA: 0x77870D0 Offset: 0x77870D0 VA: 0x77870D0
	private static extern void GarenaMSDK_CreateRebindRequest(string mobile, string email) { }

	// RVA: 0x7787118 Offset: 0x7787118 VA: 0x7787118
	private static extern void GarenaMSDK_CreateUnbindRequest() { }

	// RVA: 0x778711C Offset: 0x778711C VA: 0x778711C
	private static extern void GarenaMSDK_GetBindInfo() { }

	// RVA: 0x7787120 Offset: 0x7787120 VA: 0x7787120
	private static extern void GarenaMSDK_RequestSwapSendOTP(string region, string mobile, string email, string gateway) { }

	// RVA: 0x77871A8 Offset: 0x77871A8 VA: 0x77871A8
	private static extern void GarenaMSDK_SwapVerifyOTP(string otp, string mobile, string email, string gateway) { }

	// RVA: 0x7787230 Offset: 0x7787230 VA: 0x7787230
	private static extern void GarenaMSDK_SwapGetNewAccount(int accountPlatform, string key) { }

	// RVA: 0x7787268 Offset: 0x7787268 VA: 0x7787268
	private static extern void GarenaMSDK_SwapGetNewAccountWithRegion(int accountPlatform, string key, string region) { }

	// RVA: 0x77872C4 Offset: 0x77872C4 VA: 0x77872C4
	private static extern void GarenaMSDK_CompleteSwap() { }

	// RVA: 0x7782148 Offset: 0x7782148 VA: 0x7782148
	public static void RequestSendOTP(string phoneNo, string countryCode) { }

	// RVA: 0x77872C8 Offset: 0x77872C8 VA: 0x77872C8
	internal static void OnRequestSendOTP(CallbackFlag_iOS callbackFlag) { }

	// RVA: 0x7782560 Offset: 0x7782560 VA: 0x7782560
	public static void VerifyOTP(string phoneNo, string code) { }

	// RVA: 0x778741C Offset: 0x778741C VA: 0x778741C
	internal static void OnVerifyOTP(CallbackFlag_iOS callbackFlag) { }

	// RVA: 0x7782978 Offset: 0x7782978 VA: 0x7782978
	public static void BindMobileNo(string phoneNo, string code) { }

	// RVA: 0x7787570 Offset: 0x7787570 VA: 0x7787570
	internal static void OnBindMobileNo(CallbackFlag_iOS callbackFlag) { }

	// RVA: 0x7782D90 Offset: 0x7782D90 VA: 0x7782D90
	public static void UnbindMobileNo(string phoneNo, string code) { }

	// RVA: 0x77876C4 Offset: 0x77876C4 VA: 0x77876C4
	internal static void OnUnbindMobileNo(CallbackFlag_iOS callbackFlag) { }

	// RVA: 0x7783184 Offset: 0x7783184 VA: 0x7783184
	public static void GetMobileNo() { }

	// RVA: 0x7787818 Offset: 0x7787818 VA: 0x7787818
	internal static void OnGetMobileNo(SDKOTP.iOS.GetMobileInfoRet ret) { }

	// RVA: 0x7783E2C Offset: 0x7783E2C VA: 0x7783E2C
	internal static void RequestBindSendOTP(string region, string mobile, string email, string gateway, string flow) { }

	// RVA: 0x77879A4 Offset: 0x77879A4 VA: 0x77879A4
	internal static void OnRequestBindSendOTPNotify(CallbackFlag_iOS ret) { }

	// RVA: 0x77851A8 Offset: 0x77851A8 VA: 0x77851A8
	internal static void RequestVerifyIdentity(string otp, string pswd2, string mobile, string email, Action<MSDKResult> callback) { }

	// RVA: 0x7787AF8 Offset: 0x7787AF8 VA: 0x7787AF8
	internal static void OnBindVerifyIdentityNotify(CallbackFlag_iOS ret) { }

	// RVA: 0x778412C Offset: 0x778412C VA: 0x778412C
	internal static void RequestVerifyOTP(string otp, string mobile, string email, string gateway) { }

	// RVA: 0x7787CB4 Offset: 0x7787CB4 VA: 0x7787CB4
	internal static void OnBindVerifyOTPNotify(CallbackFlag_iOS ret) { }

	// RVA: 0x77845B4 Offset: 0x77845B4 VA: 0x77845B4
	internal static void CreateBindRequest(string pswd2, string mobile, string email) { }

	// RVA: 0x7787E08 Offset: 0x7787E08 VA: 0x7787E08
	internal static void OnCreateBindRequestNotify(CallbackFlag_iOS ret) { }

	// RVA: 0x778559C Offset: 0x778559C VA: 0x778559C
	internal static void CancelBindRequest() { }

	// RVA: 0x7787F5C Offset: 0x7787F5C VA: 0x7787F5C
	internal static void OnCancelBindRequestNotify(CallbackFlag_iOS ret) { }

	// RVA: 0x77849F8 Offset: 0x77849F8 VA: 0x77849F8
	internal static void CreateRebindRequest(string mobile, string email) { }

	// RVA: 0x77880B0 Offset: 0x77880B0 VA: 0x77880B0
	internal static void OnCreateRebindRequestNotify(CallbackFlag_iOS ret) { }

	// RVA: 0x7784DEC Offset: 0x7784DEC VA: 0x7784DEC
	internal static void CreateUnbindRequest() { }

	// RVA: 0x7788204 Offset: 0x7788204 VA: 0x7788204
	internal static void OnCreateUnbindRequestNotify(CallbackFlag_iOS ret) { }

	// RVA: 0x7783530 Offset: 0x7783530 VA: 0x7783530
	internal static void GetBindInfo() { }

	// RVA: 0x7788358 Offset: 0x7788358 VA: 0x7788358
	internal static void OnGetBindInfoNotify(SDKOTP.iOS.GetBindMobileInfoRet ret) { }

	// RVA: 0x7785998 Offset: 0x7785998 VA: 0x7785998
	internal static void RequestSwapSendOTP(string region, string mobile, string email, string gateway) { }

	// RVA: 0x77884F0 Offset: 0x77884F0 VA: 0x77884F0
	internal static void OnRequestSwapSendOTPNotify(CallbackFlag_iOS ret) { }

	// RVA: 0x7785E2C Offset: 0x7785E2C VA: 0x7785E2C
	internal static void SwapVerifyOTP(string otp, string mobile, string email, string gateway) { }

	// RVA: 0x7788644 Offset: 0x7788644 VA: 0x7788644
	internal static void OnSwapVerifyOTPNotify(SDKOTP.iOS.SwapTokenInfoRet ret) { }

	// RVA: 0x7786290 Offset: 0x7786290 VA: 0x7786290
	internal static void SwapGetNewAccount(AccountPlatform accountPlatform, string key) { }

	// RVA: 0x77864F0 Offset: 0x77864F0 VA: 0x77864F0
	internal static void SwapGetNewAccountWithRegion(AccountPlatform accountPlatform, string key, string region) { }

	// RVA: 0x77887B4 Offset: 0x77887B4 VA: 0x77887B4
	internal static void OnSwapGetNewAccountNotify(LoginResp loginRsp) { }

	// RVA: 0x7786C8C Offset: 0x7786C8C VA: 0x7786C8C
	internal static void CompleteSwap() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GetMobileInfoRet // TypeDefIndex: 39703
{

	// Fields
	public int flag; // 0x10
	public string mobileNo; // 0x18
	public int mobileLastUpdateTime; // 0x20

	// Methods

	// RVA: 0x7788894 Offset: 0x7788894 VA: 0x7788894
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GetBindMobileInfoRet // TypeDefIndex: 39704
{

	// Fields
	public int flag; // 0x10
	public string mobile; // 0x18
	public string email; // 0x20
	public string mobileToBe; // 0x28
	public string emailToBe; // 0x30
	public int requestExecCountdown; // 0x38
	public string desc; // 0x40

	// Methods

	// RVA: 0x778889C Offset: 0x778889C VA: 0x778889C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SwapTokenInfoRet // TypeDefIndex: 39705
{

	// Fields
	public int flag; // 0x10
	public string desc; // 0x18
	public string token; // 0x20
	public string openID; // 0x28

	// Methods

	// RVA: 0x77888A4 Offset: 0x77888A4 VA: 0x77888A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 39706
{

	// Fields
	public CallbackFlag_iOS ret; // 0x10

	// Methods

	// RVA: 0x7787CAC Offset: 0x7787CAC VA: 0x7787CAC
	public void .ctor() { }

	// RVA: 0x77888AC Offset: 0x77888AC VA: 0x77888AC
	internal void <OnBindVerifyIdentityNotify>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39708
{

	// Fields
	public static readonly SDKOTP.<>c <>9; // 0x0
	public static Action <>9__60_0; // 0x8

	// Methods

	// RVA: 0x7788988 Offset: 0x7788988 VA: 0x7788988
	private static void .cctor() { }

	// RVA: 0x77889EC Offset: 0x77889EC VA: 0x77889EC
	public void .ctor() { }

	// RVA: 0x77889F4 Offset: 0x77889F4 VA: 0x77889F4
	internal void <OnClearSwapSession>b__60_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 39709
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x7782C4C Offset: 0x7782C4C VA: 0x7782C4C
	public void .ctor() { }

	// RVA: 0x7788A5C Offset: 0x7788A5C VA: 0x7788A5C
	internal void <OnBindMobilePhoneNumber>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 39710
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x7783064 Offset: 0x7783064 VA: 0x7783064
	public void .ctor() { }

	// RVA: 0x7788AD8 Offset: 0x7788AD8 VA: 0x7788AD8
	internal void <OnUnbindMobilePhoneNumber>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 39711
{

	// Fields
	public MSDKResult result; // 0x10
	public SDKOTP.MobileNumberBindInfo info; // 0x18

	// Methods

	// RVA: 0x7783418 Offset: 0x7783418 VA: 0x7783418
	public void .ctor() { }

	// RVA: 0x7788B54 Offset: 0x7788B54 VA: 0x7788B54
	internal void <OnGetMobileNumberBindInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 39712
{

	// Fields
	public SDKOTP.GetBindInfoResult result; // 0x10

	// Methods

	// RVA: 0x77837A4 Offset: 0x77837A4 VA: 0x77837A4
	public void .ctor() { }

	// RVA: 0x7788BD0 Offset: 0x7788BD0 VA: 0x7788BD0
	internal void <OnGetBindInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 39713
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x7783FB8 Offset: 0x7783FB8 VA: 0x7783FB8
	public void .ctor() { }

	// RVA: 0x7788C4C Offset: 0x7788C4C VA: 0x7788C4C
	internal void <OnGetBindAccountOTP>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 39714
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x778444C Offset: 0x778444C VA: 0x778444C
	public void .ctor() { }

	// RVA: 0x7788CC8 Offset: 0x7788CC8 VA: 0x7788CC8
	internal void <OnVerifyBindAccountOTP>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 39715
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x77848A8 Offset: 0x77848A8 VA: 0x77848A8
	public void .ctor() { }

	// RVA: 0x7788D44 Offset: 0x7788D44 VA: 0x7788D44
	internal void <OnCreateBindRequest>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 39716
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x7784CCC Offset: 0x7784CCC VA: 0x7784CCC
	public void .ctor() { }

	// RVA: 0x7788DC0 Offset: 0x7788DC0 VA: 0x7788DC0
	internal void <OnCreateRebindRequest>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 39717
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x7785074 Offset: 0x7785074 VA: 0x7785074
	public void .ctor() { }

	// RVA: 0x7788E3C Offset: 0x7788E3C VA: 0x7788E3C
	internal void <OnCreateUnbindRequest>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 39718
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x7785824 Offset: 0x7785824 VA: 0x7785824
	public void .ctor() { }

	// RVA: 0x7788EB8 Offset: 0x7788EB8 VA: 0x7788EB8
	internal void <OnCancelRequest>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 39719
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x7785CB8 Offset: 0x7785CB8 VA: 0x7785CB8
	public void .ctor() { }

	// RVA: 0x7788F34 Offset: 0x7788F34 VA: 0x7788F34
	internal void <OnGetSwapAccountOTP>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 39720
{

	// Fields
	public SDKOTP.SwapAccountByOTPResult result; // 0x10

	// Methods

	// RVA: 0x778614C Offset: 0x778614C VA: 0x778614C
	public void .ctor() { }

	// RVA: 0x7788FB0 Offset: 0x7788FB0 VA: 0x7788FB0
	internal void <OnVerifySwapAccountOTP>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 39721
{

	// Fields
	public LoginResp loginRsp; // 0x10

	// Methods

	// RVA: 0x77867D0 Offset: 0x77867D0 VA: 0x77867D0
	public void .ctor() { }

	// RVA: 0x778902C Offset: 0x778902C VA: 0x778902C
	internal void <OnGetSwapSession>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 39722
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x778241C Offset: 0x778241C VA: 0x778241C
	public void .ctor() { }

	// RVA: 0x77890A8 Offset: 0x77890A8 VA: 0x77890A8
	internal void <OnSendOTP>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 39723
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x7782834 Offset: 0x7782834 VA: 0x7782834
	public void .ctor() { }

	// RVA: 0x7789124 Offset: 0x7789124 VA: 0x7789124
	internal void <OnVerifyOTP>b__0() { }
}
