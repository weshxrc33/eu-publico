// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class SDKBind // TypeDefIndex: 39620
{

	// Fields
	protected SDKBind.GetBindSessionSuccessCb getBindSessionSuccessCb; // 0x10
	protected SDKBind.GetBindSessionFaildCb getBindSessionFaildCb; // 0x18
	protected SDKBind.ClearThirdPartySessionCb clearThirdPartySessionCb; // 0x20
	public string bindOpenId; // 0x28
	public string bindAccessToken; // 0x30
	public AccountPlatform bindPlatform; // 0x38
	private Action<SDKBind.PlatformBindingInfo> _OnGetPlatformBindingInfo; // 0x40
	private Action<BindSessionResp> _OnGetPlatformBindingSessionResult; // 0x48
	private Action<SDKBind.CreatePlatformBindingResult> _OnCreatePlatformBindingResult; // 0x50

	// Methods

	// RVA: 0x733F110 Offset: 0x733F110 VA: 0x733F110
	public void .ctor() { }

	// RVA: 0x733F118 Offset: 0x733F118 VA: 0x733F118
	private static BindSessionResp CreateFailedBindSessionResp(ErrorCode errCode, string exception) { }

	// RVA: 0x733F1E0 Offset: 0x733F1E0 VA: 0x733F1E0
	private void FailGetBindSession(ErrorCode errCode, string exception) { }

	// RVA: 0x733F28C Offset: 0x733F28C VA: 0x733F28C
	public void GetBindSession(AccountPlatform accountType, SDKBind.GetBindSessionSuccessCb getBindSessionSuccessCb, SDKBind.GetBindSessionFaildCb getBindSessionFaildCb) { }

	// RVA: 0x733F480 Offset: 0x733F480 VA: 0x733F480
	public void GetBindSessionWithRegion(AccountPlatform accountType, string region, SDKBind.GetBindSessionSuccessCb getBindSessionSuccessCb, SDKBind.GetBindSessionFaildCb getBindSessionFaildCb) { }

	// RVA: 0x733F3E8 Offset: 0x733F3E8 VA: 0x733F3E8
	private void SetGetBindSessionCallbacks(SDKBind.GetBindSessionSuccessCb getBindSessionSuccessCb, SDKBind.GetBindSessionFaildCb getBindSessionFaildCb) { }

	// RVA: 0x733F47C Offset: 0x733F47C VA: 0x733F47C
	private static extern void GarenaMSDK_GetBindSession(int platform) { }

	// RVA: 0x733F5FC Offset: 0x733F5FC VA: 0x733F5FC
	private static extern void GarenaMSDK_GetBindSessionWithRegion(int platform, string region) { }

	// RVA: 0x733F634 Offset: 0x733F634 VA: 0x733F634
	public void ResetGuest() { }

	// RVA: 0x733F688 Offset: 0x733F688 VA: 0x733F688
	private static extern void GarenaMSDK_ResetGuest() { }

	// RVA: 0x733F68C Offset: 0x733F68C VA: 0x733F68C
	public void OnGetBindSession(string msg) { }

	// RVA: 0x733F98C Offset: 0x733F98C VA: 0x733F98C
	public bool CanClearThirdPartySession() { }

	// RVA: 0x733F9E8 Offset: 0x733F9E8 VA: 0x733F9E8
	public void ClearThirdPartySession(SDKBind.ClearThirdPartySessionCb cb) { }

	// RVA: 0x733FA4C Offset: 0x733FA4C VA: 0x733FA4C
	public void OnClearThirdPartySession() { }

	// RVA: 0x733FAC8 Offset: 0x733FAC8 VA: 0x733FAC8
	public void GetPlatformBindingInfo(Action<SDKBind.PlatformBindingInfo> callback) { }

	// RVA: 0x733FB40 Offset: 0x733FB40 VA: 0x733FB40
	public void GetPlatformBindingSession(AccountPlatform platform, Action<BindSessionResp> callback) { }

	// RVA: 0x733FBD0 Offset: 0x733FBD0 VA: 0x733FBD0
	public void GetPlatformBindingSessionWithRegion(AccountPlatform platform, string region, Action<BindSessionResp> callback) { }

	// RVA: 0x733FCB4 Offset: 0x733FCB4 VA: 0x733FCB4
	public void OnGetPlatformBindingSession(string result) { }

	// RVA: 0x733FB3C Offset: 0x733FB3C VA: 0x733FB3C
	private static extern void GarenaMSDK_RequestPlatformBindingInfo() { }

	// RVA: 0x733FE94 Offset: 0x733FE94 VA: 0x733FE94
	public void OnReceivePlatformBindingInfo_iOS(string result) { }

	// RVA: 0x734019C Offset: 0x734019C VA: 0x734019C
	public void CreatePlatformBinding(AccountPlatform platform, Action<SDKBind.CreatePlatformBindingResult> callback) { }

	// RVA: 0x7340228 Offset: 0x7340228 VA: 0x7340228
	private static extern void GarenaMSDK_CreatePlatformBinding(int platform) { }

	// RVA: 0x734022C Offset: 0x734022C VA: 0x734022C
	public void OnCreatePlatformBindingFinish_iOS(string result) { }

	// RVA: 0x733FBCC Offset: 0x733FBCC VA: 0x733FBCC
	private static extern void GarenaMSDK_GetPlatformBindingSession(int platform) { }

	// RVA: 0x733FC7C Offset: 0x733FC7C VA: 0x733FC7C
	private static extern void GarenaMSDK_GetPlatformBindingSessionWithRegion(int platform, string region) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class GetBindSessionSuccessCb : MulticastDelegate // TypeDefIndex: 39611
{

	// Methods

	// RVA: 0x7340600 Offset: 0x7340600 VA: 0x7340600
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7340724 Offset: 0x7340724 VA: 0x7340724 Slot: 13
	public virtual void Invoke(BindSessionResp rsp);

	// RVA: 0x7340738 Offset: 0x7340738 VA: 0x7340738 Slot: 14
	public virtual IAsyncResult BeginInvoke(BindSessionResp rsp, AsyncCallback callback, object object);

	// RVA: 0x7340788 Offset: 0x7340788 VA: 0x7340788 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class GetBindSessionFaildCb : MulticastDelegate // TypeDefIndex: 39612
{

	// Methods

	// RVA: 0x7340A0C Offset: 0x7340A0C VA: 0x7340A0C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7340B30 Offset: 0x7340B30 VA: 0x7340B30 Slot: 13
	public virtual void Invoke(BindSessionResp rsp);

	// RVA: 0x7340B44 Offset: 0x7340B44 VA: 0x7340B44 Slot: 14
	public virtual IAsyncResult BeginInvoke(BindSessionResp rsp, AsyncCallback callback, object object);

	// RVA: 0x7340B94 Offset: 0x7340B94 VA: 0x7340B94 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ClearThirdPartySessionCb : MulticastDelegate // TypeDefIndex: 39613
{

	// Methods

	// RVA: 0x7340BF8 Offset: 0x7340BF8 VA: 0x7340BF8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7340C98 Offset: 0x7340C98 VA: 0x7340C98 Slot: 13
	public virtual void Invoke();

	// RVA: 0x7340CAC Offset: 0x7340CAC VA: 0x7340CAC Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x7340D04 Offset: 0x7340D04 VA: 0x7340D04 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PlatformBindingInfo // TypeDefIndex: 39616
{

	// Fields
	public int[] AvailablePlatforms; // 0x10
	public SDKBind.PlatformBindingInfo.PlatformAccount[] PlatformAccounts; // 0x18

	// Methods

	// RVA: 0x7340D10 Offset: 0x7340D10 VA: 0x7340D10
	private static AccountPlatform _(int p) { }

	// RVA: 0x734002C Offset: 0x734002C VA: 0x734002C
	public void .ctor(SDKBind.PlatformBindingInfo_iOS ios) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PlatformAccount // TypeDefIndex: 39614
{

	// Fields
	public AccountPlatform Platform; // 0x10
	public ulong UID; // 0x18
	public uint CreateTime; // 0x20
	public string Nickname; // 0x28
	public int Gender; // 0x30
	public const int GENDER_UNKNOWN = 0;
	public const int GENDER_MALE = 1;
	public const int GENDER_FEMAILE = 2;
	public string IconUrl; // 0x38

	// Methods

	// RVA: 0x7340D70 Offset: 0x7340D70 VA: 0x7340D70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39615
{

	// Fields
	public static readonly SDKBind.PlatformBindingInfo.<>c <>9; // 0x0
	public static Converter<SDKBind.PlatformBindingInfo_iOS.BoundAccountInfo, SDKBind.PlatformBindingInfo.PlatformAccount> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x7340D78 Offset: 0x7340D78 VA: 0x7340D78
	private static void .cctor() { }

	// RVA: 0x7340DDC Offset: 0x7340DDC VA: 0x7340DDC
	public void .ctor() { }

	// RVA: 0x7340DE4 Offset: 0x7340DE4 VA: 0x7340DE4
	internal SDKBind.PlatformBindingInfo.PlatformAccount <.ctor>b__4_0(SDKBind.PlatformBindingInfo_iOS.BoundAccountInfo account) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class PlatformBindingInfo_iOS // TypeDefIndex: 39618
{

	// Fields
	public int flag; // 0x10
	public int[] available_platforms; // 0x18
	public SDKBind.PlatformBindingInfo_iOS.BoundAccountInfo[] bound_accounts; // 0x20

	// Methods

	// RVA: 0x7340ECC Offset: 0x7340ECC VA: 0x7340ECC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class BoundAccountInfo // TypeDefIndex: 39617
{

	// Fields
	public int platform; // 0x10
	public ulong uid; // 0x18
	public uint create_time; // 0x20
	public string nickname; // 0x28
	public int gender; // 0x30
	public string icon_url; // 0x38

	// Methods

	// RVA: 0x7340ED4 Offset: 0x7340ED4 VA: 0x7340ED4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CreatePlatformBindingResult // TypeDefIndex: 39619
{

	// Fields
	public int flag; // 0x10
	public int platform; // 0x14

	// Methods

	// RVA: 0x7340EDC Offset: 0x7340EDC VA: 0x7340EDC
	public void .ctor() { }
}
