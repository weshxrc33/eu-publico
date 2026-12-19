// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class SDKSocialMediaProfile // TypeDefIndex: 39757
{

	// Fields
	private static SDKSocialMediaProfile _I; // 0x0

	// Properties
	public static SDKSocialMediaProfile I { get; }

	// Methods

	// RVA: 0x778C8C8 Offset: 0x778C8C8 VA: 0x778C8C8
	public static SDKSocialMediaProfile get_I() { }

	// RVA: 0x778CF14 Offset: 0x778CF14 VA: 0x778CF14
	protected void .ctor() { }

	// RVA: 0x778CF1C Offset: 0x778CF1C VA: 0x778CF1C Slot: 4
	public virtual void GetProfileInfo(bool refresh, Action<SDKSocialMediaProfile.ProfileInfoResult> callback) { }

	// RVA: 0x778D0D8 Offset: 0x778D0D8 VA: 0x778D0D8 Slot: 5
	public virtual void Unlink(int platform, Action<SDKSocialMediaProfile.UnlinkResult> callback) { }

	// RVA: 0x778D29C Offset: 0x778D29C VA: 0x778D29C Slot: 6
	public virtual void OpenProfile(int platform, Action<SDKSocialMediaProfile.OpenProfileResult> callback) { }

	// RVA: 0x778D460 Offset: 0x778D460 VA: 0x778D460 Slot: 7
	public virtual void Link(int platform, Action<SDKSocialMediaProfile.LinkResult> callback) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Platform // TypeDefIndex: 39737
{

	// Fields
	public const int None = 0;
	public const int Facebook = 3;
	public const int VKontakte = 5;
	public const int TikTok = 15;
	public const int Youtube = 16;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SocialMediaProfileData // TypeDefIndex: 39738
{

	// Fields
	public string Name; // 0x10
	public string PlatformUID; // 0x18
	public int Platform; // 0x20
	public string Icon; // 0x28
	public string WebUrl; // 0x30
	public string Deeplink; // 0x38
	public long UpdateTime; // 0x40
	public bool IsTokenValid; // 0x48

	// Methods

	// RVA: 0x778D624 Offset: 0x778D624 VA: 0x778D624
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ProfileInfoResult // TypeDefIndex: 39739
{

	// Fields
	public int ErrorCode; // 0x10
	public string ErrorMsg; // 0x18
	public int[] AvailablePlatformsToLink; // 0x20
	public SDKSocialMediaProfile.SocialMediaProfileData[] Profiles; // 0x28

	// Methods

	// RVA: 0x778D0D0 Offset: 0x778D0D0 VA: 0x778D0D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UnlinkResult // TypeDefIndex: 39740
{

	// Fields
	public int ErrorCode; // 0x10
	public string ErrorMsg; // 0x18
	public int Platform; // 0x20

	// Methods

	// RVA: 0x778D294 Offset: 0x778D294 VA: 0x778D294
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OpenProfileResult // TypeDefIndex: 39741
{

	// Fields
	public int ErrorCode; // 0x10
	public string ErrorMsg; // 0x18
	public bool Success; // 0x20

	// Methods

	// RVA: 0x778D458 Offset: 0x778D458 VA: 0x778D458
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LinkResult // TypeDefIndex: 39742
{

	// Fields
	public int ErrorCode; // 0x10
	public string ErrorMsg; // 0x18
	public SDKSocialMediaProfile.SocialMediaProfileData Profile; // 0x20

	// Methods

	// RVA: 0x778D61C Offset: 0x778D61C VA: 0x778D61C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_iOS : SDKSocialMediaProfile // TypeDefIndex: 39756
{

	// Fields
	private static Action<SDKSocialMediaProfile.ProfileInfoResult> _getProfileInfoCallback; // 0x0
	private static Action<SDKSocialMediaProfile.UnlinkResult> _unlinkCallback; // 0x8
	private static Action<SDKSocialMediaProfile.OpenProfileResult> _openProfileCallback; // 0x10
	private static Action<SDKSocialMediaProfile.LinkResult> _linkCallback; // 0x18
	private static SDKSocialMediaProfile.Impl_iOS.OnGetProfileInfoDelegate _onGetProfileInfoDelegate; // 0x20
	private static SDKSocialMediaProfile.Impl_iOS.OnUnlinkDelegate _onUnlinkDelegate; // 0x28
	private static SDKSocialMediaProfile.Impl_iOS.OnOpenProfileDelegate _onOpenProfileDelegate; // 0x30
	private static SDKSocialMediaProfile.Impl_iOS.OnLinkDelegate _onLinkDelegate; // 0x38

	// Methods

	// RVA: 0x778E50C Offset: 0x778E50C VA: 0x778E50C
	private static SDKSocialMediaProfile.SocialMediaProfileData ConvertProfile(SDKSocialMediaProfile.Impl_iOS.iOSSocialMediaProfileData iOSProfile) { }

	// RVA: 0x778E6B4 Offset: 0x778E6B4 VA: 0x778E6B4
	private static extern void _GetProfileInfo(bool refresh) { }

	// RVA: 0x778E6B8 Offset: 0x778E6B8 VA: 0x778E6B8
	private static extern void _Unlink(int platform) { }

	// RVA: 0x778E6BC Offset: 0x778E6BC VA: 0x778E6BC
	private static extern void _OpenProfile(int platform) { }

	// RVA: 0x778E6C0 Offset: 0x778E6C0 VA: 0x778E6C0
	private static extern void _Link(int platform) { }

	// RVA: 0x778E6C4 Offset: 0x778E6C4 VA: 0x778E6C4
	private static extern void _SetCallback_OnGetProfileInfo(IntPtr funcPtr) { }

	// RVA: 0x778E6C8 Offset: 0x778E6C8 VA: 0x778E6C8
	private static extern void _SetCallback_OnUnlink(IntPtr funcPtr) { }

	// RVA: 0x778E6CC Offset: 0x778E6CC VA: 0x778E6CC
	private static extern void _SetCallback_OnOpenProfile(IntPtr funcPtr) { }

	// RVA: 0x778E6D0 Offset: 0x778E6D0 VA: 0x778E6D0
	private static extern void _SetCallback_OnLink(IntPtr funcPtr) { }

	// RVA: 0x778CA10 Offset: 0x778CA10 VA: 0x778CA10
	public void .ctor() { }

	[MonoPInvokeCallback]
	// RVA: 0x778D680 Offset: 0x778D680 VA: 0x778D680
	private static void _OnGetProfileInfo(string profileInfoJson) { }

	[MonoPInvokeCallback]
	// RVA: 0x778DAA0 Offset: 0x778DAA0 VA: 0x778DAA0
	private static void _OnUnlink(string unlinkResultJson) { }

	[MonoPInvokeCallback]
	// RVA: 0x778DE30 Offset: 0x778DE30 VA: 0x778DE30
	private static void _OnOpenProfile(string openResultJson) { }

	[MonoPInvokeCallback]
	// RVA: 0x778E1C0 Offset: 0x778E1C0 VA: 0x778E1C0
	private static void _OnLink(string linkResultJson) { }

	// RVA: 0x778E9C4 Offset: 0x778E9C4 VA: 0x778E9C4 Slot: 4
	public override void GetProfileInfo(bool refresh, Action<SDKSocialMediaProfile.ProfileInfoResult> callback) { }

	// RVA: 0x778EAFC Offset: 0x778EAFC VA: 0x778EAFC Slot: 5
	public override void Unlink(int platform, Action<SDKSocialMediaProfile.UnlinkResult> callback) { }

	// RVA: 0x778EC34 Offset: 0x778EC34 VA: 0x778EC34 Slot: 6
	public override void OpenProfile(int platform, Action<SDKSocialMediaProfile.OpenProfileResult> callback) { }

	// RVA: 0x778ED6C Offset: 0x778ED6C VA: 0x778ED6C Slot: 7
	public override void Link(int platform, Action<SDKSocialMediaProfile.LinkResult> callback) { }

	// RVA: 0x778EEA4 Offset: 0x778EEA4 VA: 0x778EEA4
	public void <>iFixBaseProxy_GetProfileInfo(bool P0, Action<SDKSocialMediaProfile.ProfileInfoResult> P1) { }

	// RVA: 0x778EEA8 Offset: 0x778EEA8 VA: 0x778EEA8
	public void <>iFixBaseProxy_Unlink(int P0, Action<SDKSocialMediaProfile.UnlinkResult> P1) { }

	// RVA: 0x778EEAC Offset: 0x778EEAC VA: 0x778EEAC
	public void <>iFixBaseProxy_OpenProfile(int P0, Action<SDKSocialMediaProfile.OpenProfileResult> P1) { }

	// RVA: 0x778EEB0 Offset: 0x778EEB0 VA: 0x778EEB0
	public void <>iFixBaseProxy_Link(int P0, Action<SDKSocialMediaProfile.LinkResult> P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class iOSSocialMediaProfileData // TypeDefIndex: 39743
{

	// Fields
	public string name; // 0x10
	public string platformUID; // 0x18
	public int platform; // 0x20
	public string icon; // 0x28
	public string webUrl; // 0x30
	public string deeplink; // 0x38
	public long updateTime; // 0x40
	public bool isTokenValid; // 0x48

	// Methods

	// RVA: 0x778EEB4 Offset: 0x778EEB4 VA: 0x778EEB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class iOSProfileInfoResult // TypeDefIndex: 39744
{

	// Fields
	public int errorCode; // 0x10
	public string errorMsg; // 0x18
	public int[] availablePlatformsToLink; // 0x20
	public SDKSocialMediaProfile.Impl_iOS.iOSSocialMediaProfileData[] profiles; // 0x28

	// Methods

	// RVA: 0x778EEBC Offset: 0x778EEBC VA: 0x778EEBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class iOSUnlinkResult // TypeDefIndex: 39745
{

	// Fields
	public int errorCode; // 0x10
	public string errorMsg; // 0x18
	public int platform; // 0x20

	// Methods

	// RVA: 0x778EEC4 Offset: 0x778EEC4 VA: 0x778EEC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class iOSOpenProfileResult // TypeDefIndex: 39746
{

	// Fields
	public int errorCode; // 0x10
	public string errorMsg; // 0x18
	public bool success; // 0x20

	// Methods

	// RVA: 0x778EECC Offset: 0x778EECC VA: 0x778EECC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class iOSLinkResult // TypeDefIndex: 39747
{

	// Fields
	public int errorCode; // 0x10
	public string errorMsg; // 0x18
	public SDKSocialMediaProfile.Impl_iOS.iOSSocialMediaProfileData profile; // 0x20

	// Methods

	// RVA: 0x778EED4 Offset: 0x778EED4 VA: 0x778EED4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnGetProfileInfoDelegate : MulticastDelegate // TypeDefIndex: 39748
{

	// Methods

	// RVA: 0x778E6D4 Offset: 0x778E6D4 VA: 0x778E6D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x778EF90 Offset: 0x778EF90 VA: 0x778EF90 Slot: 13
	public virtual void Invoke(string profileInfoJson);

	// RVA: 0x778EFA4 Offset: 0x778EFA4 VA: 0x778EFA4 Slot: 14
	public virtual IAsyncResult BeginInvoke(string profileInfoJson, AsyncCallback callback, object object);

	// RVA: 0x778EFF4 Offset: 0x778EFF4 VA: 0x778EFF4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnUnlinkDelegate : MulticastDelegate // TypeDefIndex: 39749
{

	// Methods

	// RVA: 0x778E788 Offset: 0x778E788 VA: 0x778E788
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x778F0B4 Offset: 0x778F0B4 VA: 0x778F0B4 Slot: 13
	public virtual void Invoke(string unlinkResultJson);

	// RVA: 0x778F0C8 Offset: 0x778F0C8 VA: 0x778F0C8 Slot: 14
	public virtual IAsyncResult BeginInvoke(string unlinkResultJson, AsyncCallback callback, object object);

	// RVA: 0x778F118 Offset: 0x778F118 VA: 0x778F118 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnOpenProfileDelegate : MulticastDelegate // TypeDefIndex: 39750
{

	// Methods

	// RVA: 0x778E83C Offset: 0x778E83C VA: 0x778E83C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x778F1D8 Offset: 0x778F1D8 VA: 0x778F1D8 Slot: 13
	public virtual void Invoke(string openResultJson);

	// RVA: 0x778F1EC Offset: 0x778F1EC VA: 0x778F1EC Slot: 14
	public virtual IAsyncResult BeginInvoke(string openResultJson, AsyncCallback callback, object object);

	// RVA: 0x778F23C Offset: 0x778F23C VA: 0x778F23C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnLinkDelegate : MulticastDelegate // TypeDefIndex: 39751
{

	// Methods

	// RVA: 0x778E8F0 Offset: 0x778E8F0 VA: 0x778E8F0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x778F2FC Offset: 0x778F2FC VA: 0x778F2FC Slot: 13
	public virtual void Invoke(string linkResultJson);

	// RVA: 0x778F310 Offset: 0x778F310 VA: 0x778F310 Slot: 14
	public virtual IAsyncResult BeginInvoke(string linkResultJson, AsyncCallback callback, object object);

	// RVA: 0x778F360 Offset: 0x778F360 VA: 0x778F360 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 39752
{

	// Fields
	public SDKSocialMediaProfile.ProfileInfoResult result; // 0x10

	// Methods

	// RVA: 0x778E9A4 Offset: 0x778E9A4 VA: 0x778E9A4
	public void .ctor() { }

	// RVA: 0x778F36C Offset: 0x778F36C VA: 0x778F36C
	internal void <_OnGetProfileInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 39753
{

	// Fields
	public SDKSocialMediaProfile.UnlinkResult result; // 0x10

	// Methods

	// RVA: 0x778E9AC Offset: 0x778E9AC VA: 0x778E9AC
	public void .ctor() { }

	// RVA: 0x778F3F4 Offset: 0x778F3F4 VA: 0x778F3F4
	internal void <_OnUnlink>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 39754
{

	// Fields
	public SDKSocialMediaProfile.OpenProfileResult result; // 0x10

	// Methods

	// RVA: 0x778E9B4 Offset: 0x778E9B4 VA: 0x778E9B4
	public void .ctor() { }

	// RVA: 0x778F47C Offset: 0x778F47C VA: 0x778F47C
	internal void <_OnOpenProfile>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 39755
{

	// Fields
	public SDKSocialMediaProfile.LinkResult result; // 0x10

	// Methods

	// RVA: 0x778E9BC Offset: 0x778E9BC VA: 0x778E9BC
	public void .ctor() { }

	// RVA: 0x778F504 Offset: 0x778F504 VA: 0x778F504
	internal void <_OnLink>b__0() { }
}
