// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class RegFormCallback // TypeDefIndex: 39609
{

	// Fields
	private static RegFormCallback _I; // 0x0
	private Action<RegFormCallback.RequirementInfo> _OnGetIdentificationFormRequirement; // 0x10
	private Action<MSDKResult> _OnBindGuardianEmail; // 0x18
	private HashSet<RegFormCallback.IRegFormObserver> _RegFormObservers; // 0x20
	private readonly object _RegFormObserversLock; // 0x28
	private readonly object _TimeoutLock; // 0x30
	private readonly Dictionary<string, RegFormCallback.RegFormTimeout> _RegFormTimeoutSettings; // 0x38
	private long _Generation; // 0x40
	private RegFormCallback.RegFormStatus _Status; // 0x48
	private RegFormCallback.RegFormTimeout _EffectiveTimeoutSetting; // 0x50
	private RegFormCallback.BgThreadTimer _BeforeShownTimer; // 0x58
	private RegFormCallback.BgThreadTimer _AfterClosedTimer; // 0x60

	// Properties
	public static RegFormCallback I { get; }

	// Methods

	// RVA: 0x73362E8 Offset: 0x73362E8 VA: 0x73362E8
	public static RegFormCallback get_I() { }

	// RVA: 0x7336E04 Offset: 0x7336E04 VA: 0x7336E04
	internal void SetGetIdentificationFormRequirementCallback(Action<RegFormCallback.RequirementInfo> callback) { }

	// RVA: 0x7337088 Offset: 0x7337088 VA: 0x7337088
	internal void SetBindGuardianEmailCallback(Action<MSDKResult> callback) { }

	// RVA: 0x733ADC4 Offset: 0x733ADC4 VA: 0x733ADC4
	private void _NotifyGetIdentificationFormRequirement(RegFormCallback.RequirementInfo info) { }

	// RVA: 0x733AE6C Offset: 0x733AE6C VA: 0x733AE6C
	private void _NotifyBindGuardianEmail(MSDKResult result) { }

	// RVA: 0x733AF14 Offset: 0x733AF14 VA: 0x733AF14
	public void SetRegFormTimeout(string region, int beforeShownMs, int afterClosedMs) { }

	// RVA: 0x73363C0 Offset: 0x73363C0 VA: 0x73363C0
	public void BeforeOpenRegForm(string region) { }

	// RVA: 0x7336924 Offset: 0x7336924 VA: 0x7336924
	public void BeforeCloseRegForm(bool timeoutBeforeShown, bool timeoutAfterClosed) { }

	// RVA: 0x733B17C Offset: 0x733B17C VA: 0x733B17C
	private void TimeoutBeforeShown(long generation, int elapsedMs) { }

	// RVA: 0x733B5BC Offset: 0x733B5BC VA: 0x733B5BC
	private void TimeoutAfterClosed(long generation, int elapsedMs) { }

	// RVA: 0x733B0E8 Offset: 0x733B0E8 VA: 0x733B0E8
	private void CancelTimersLocked() { }

	// RVA: 0x733B898 Offset: 0x733B898 VA: 0x733B898
	public void Observe(RegFormCallback.IRegFormObserver observer) { }

	// RVA: 0x733BA00 Offset: 0x733BA00 VA: 0x733BA00
	public void Unobserve(RegFormCallback.IRegFormObserver observer) { }

	// RVA: 0x733B470 Offset: 0x733B470 VA: 0x733B470
	private RegFormCallback.IRegFormObserver[] GetRegFormObservers() { }

	// RVA: 0x733BB68 Offset: 0x733BB68 VA: 0x733BB68
	private void _NotifyGetUserVerificationInfo(RegFormCallback.VerificationInfo info) { }

	// RVA: 0x733BCC8 Offset: 0x733BCC8 VA: 0x733BCC8
	private void _NotifyCompleted(RegFormCallback.Result ret) { }

	// RVA: 0x733BF3C Offset: 0x733BF3C VA: 0x733BF3C
	private void _NotifyShown() { }

	// RVA: 0x733C1CC Offset: 0x733C1CC VA: 0x733C1CC
	private void _NotifyClosed(int type) { }

	// RVA: 0x733C534 Offset: 0x733C534 VA: 0x733C534
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Result // TypeDefIndex: 39584
{

	// Fields
	public static readonly RegFormCallback.Result SKIP; // 0x0
	public int flag; // 0x10
	public bool required; // 0x14
	public int gameMinAge; // 0x18
	public int govMinAge; // 0x1C
	public bool skippable; // 0x20
	public bool skipped; // 0x21
	public bool identified; // 0x22
	public bool wasFormDisplayed; // 0x23
	public VerificationStatus verificationStatus; // 0x24
	public string ageGroup; // 0x28
	public VerifySource verifySource; // 0x30
	public string[] verifyOrder; // 0x38
	public string policyRegion; // 0x40
	public bool guardianBindEnabled; // 0x48
	public bool hasBoundGuardian; // 0x49

	// Methods

	// RVA: 0x733C71C Offset: 0x733C71C VA: 0x733C71C
	public void .ctor() { }

	// RVA: 0x733C724 Offset: 0x733C724 VA: 0x733C724
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class VerificationInfo // TypeDefIndex: 39585
{

	// Fields
	public ErrorCode flag; // 0x10
	public VerificationStatus verificationStatus; // 0x14
	public string ageGroup; // 0x18
	public VerifySource verifySource; // 0x20
	public bool hasBoundGuardian; // 0x24

	// Methods

	// RVA: 0x733C7A0 Offset: 0x733C7A0 VA: 0x733C7A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IRegFormObserver // TypeDefIndex: 39586
{

	// Methods

	//  Slot: 0
	public abstract void OnCompleted(RegFormCallback.Result ret);

	//  Slot: 1
	public abstract void OnShown();

	//  Slot: 2
	public abstract void OnClosed(int closeType);

	//  Slot: 3
	public abstract void OnTimeoutBeforeShown(int elapsedMs);

	//  Slot: 4
	public abstract void OnTimeoutAfterClosed(int elapsedMs);

	//  Slot: 5
	public abstract void OnGetUserVerificationInfo(RegFormCallback.VerificationInfo info);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class CloseType // TypeDefIndex: 39587
{

	// Fields
	public const int Unknown = -1;
	public const int WebViewExit = 0;
	public const int SystemBack = 1;

	// Methods

	// RVA: 0x733C7A8 Offset: 0x733C7A8 VA: 0x733C7A8
	public static string ToString(int closeType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RequirementInfo // TypeDefIndex: 39588
{

	// Fields
	public ErrorCode flag; // 0x10
	public bool required; // 0x14
	public int gameMinAge; // 0x18
	public int govMinAge; // 0x1C
	public bool skippable; // 0x20
	public string[] verifyOrder; // 0x28
	public bool guardianBindEnabled; // 0x30
	public string policyRegion; // 0x38

	// Methods

	// RVA: 0x733C8C0 Offset: 0x733C8C0 VA: 0x733C8C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RegFormTimeout // TypeDefIndex: 39589
{

	// Fields
	public int BeforeShown; // 0x10
	public int AfterClosed; // 0x14

	// Methods

	// RVA: 0x733C8C8 Offset: 0x733C8C8 VA: 0x733C8C8
	public RegFormCallback.RegFormTimeout Clone() { }

	// RVA: 0x733C968 Offset: 0x733C968 VA: 0x733C968
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RegFormStatus // TypeDefIndex: 39590
{

	// Fields
	public bool Shown; // 0x10
	public bool Closed; // 0x11
	public bool Completed; // 0x12
	public bool IntentionalClose; // 0x13
	public bool TimeoutBeforeShown; // 0x14
	public bool TimeoutAfterClosed; // 0x15

	// Methods

	// RVA: 0x733C970 Offset: 0x733C970 VA: 0x733C970
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class BgThreadTimer // TypeDefIndex: 39592
{

	// Fields
	private readonly ManualResetEvent _Cancel; // 0x10

	// Methods

	// RVA: 0x733C978 Offset: 0x733C978 VA: 0x733C978
	public void .ctor(int timeoutMs, Action<int> callback) { }

	// RVA: 0x733CB34 Offset: 0x733CB34 VA: 0x733CB34
	public void Cancel() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1_0 // TypeDefIndex: 39591
{

	// Fields
	public RegFormCallback.BgThreadTimer <>4__this; // 0x10
	public int timeoutMs; // 0x18
	public Action<int> callback; // 0x20
	public Stopwatch stopwatch; // 0x28

	// Methods

	// RVA: 0x733CB2C Offset: 0x733CB2C VA: 0x733CB2C
	public void .ctor() { }

	// RVA: 0x733CB94 Offset: 0x733CB94 VA: 0x733CB94
	internal void <.ctor>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_iOS : RegFormCallback // TypeDefIndex: 39604
{

	// Fields
	private static RegFormCallback.Impl_iOS.OnOpenFormCallbackDelegate _OnOpenFormDelegate; // 0x0
	private static RegFormCallback.Impl_iOS.OnRegFormShownCallbackDelegate _OnRegFormShownDelegate; // 0x8
	private static RegFormCallback.Impl_iOS.OnRegFormClosedCallbackDelegate _OnRegFormClosedDelegate; // 0x10
	private static RegFormCallback.Impl_iOS.OnGetUserVerificationInfoCallbackDelegate _OnGetUserVerificationInfoDelegate; // 0x18
	private static RegFormCallback.Impl_iOS.OnGetIdentificationFormRequirementCallbackDelegate _OnGetIdentificationFormRequirementDelegate; // 0x20
	private static RegFormCallback.Impl_iOS.OnBindGuardianEmailCallbackDelegate _OnBindGuardianEmailDelegate; // 0x28

	// Methods

	// RVA: 0x733DB08 Offset: 0x733DB08 VA: 0x733DB08
	private static extern void _SetCallback_OnOpenForm(IntPtr funcPtr) { }

	// RVA: 0x733DB0C Offset: 0x733DB0C VA: 0x733DB0C
	private static extern void _SetCallback_OnRegFormShown(IntPtr funcPtr) { }

	// RVA: 0x733DB10 Offset: 0x733DB10 VA: 0x733DB10
	private static extern void _SetCallback_OnRegFormClosed(IntPtr funcPtr) { }

	// RVA: 0x733DB14 Offset: 0x733DB14 VA: 0x733DB14
	private static extern void _SetCallback_OnGetUserVerificationInfo(IntPtr funcPtr) { }

	// RVA: 0x733DB18 Offset: 0x733DB18 VA: 0x733DB18
	private static extern void _SetCallback_OnGetIdentificationFormRequirement(IntPtr funcPtr) { }

	// RVA: 0x733DB1C Offset: 0x733DB1C VA: 0x733DB1C
	private static extern void _SetCallback_OnBindGuardianEmail(IntPtr funcPtr) { }

	// RVA: 0x733DB20 Offset: 0x733DB20 VA: 0x733DB20
	public void .ctor() { }

	[MonoPInvokeCallback]
	// RVA: 0x733CCCC Offset: 0x733CCCC VA: 0x733CCCC
	private static void _OnGetIdentificationFormRequirement(string retJson) { }

	[MonoPInvokeCallback]
	// RVA: 0x733CF6C Offset: 0x733CF6C VA: 0x733CF6C
	private static void _OnBindGuardianEmail(string retJson) { }

	[MonoPInvokeCallback]
	// RVA: 0x733D26C Offset: 0x733D26C VA: 0x733D26C
	private static void _OnGetUserVerificationInfo(string retJson) { }

	[MonoPInvokeCallback]
	// RVA: 0x733D51C Offset: 0x733D51C VA: 0x733D51C
	private static void _OnOpenForm(string retJson) { }

	[MonoPInvokeCallback]
	// RVA: 0x733D7C8 Offset: 0x733D7C8 VA: 0x733D7C8
	private static void _OnRegFormShown() { }

	[MonoPInvokeCallback]
	// RVA: 0x733D98C Offset: 0x733D98C VA: 0x733D98C
	private static void _OnRegFormClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnOpenFormCallbackDelegate : MulticastDelegate // TypeDefIndex: 39593
{

	// Methods

	// RVA: 0x733E22C Offset: 0x733E22C VA: 0x733E22C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x733E710 Offset: 0x733E710 VA: 0x733E710 Slot: 13
	public virtual void Invoke(string retJson);

	// RVA: 0x733E724 Offset: 0x733E724 VA: 0x733E724 Slot: 14
	public virtual IAsyncResult BeginInvoke(string retJson, AsyncCallback callback, object object);

	// RVA: 0x733E774 Offset: 0x733E774 VA: 0x733E774 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnRegFormShownCallbackDelegate : MulticastDelegate // TypeDefIndex: 39594
{

	// Methods

	// RVA: 0x733E2E0 Offset: 0x733E2E0 VA: 0x733E2E0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x733E7D8 Offset: 0x733E7D8 VA: 0x733E7D8 Slot: 13
	public virtual void Invoke();

	// RVA: 0x733E7EC Offset: 0x733E7EC VA: 0x733E7EC Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x733E844 Offset: 0x733E844 VA: 0x733E844 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnRegFormClosedCallbackDelegate : MulticastDelegate // TypeDefIndex: 39595
{

	// Methods

	// RVA: 0x733E380 Offset: 0x733E380 VA: 0x733E380
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x733E8A8 Offset: 0x733E8A8 VA: 0x733E8A8 Slot: 13
	public virtual void Invoke();

	// RVA: 0x733E8BC Offset: 0x733E8BC VA: 0x733E8BC Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x733E914 Offset: 0x733E914 VA: 0x733E914 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnGetUserVerificationInfoCallbackDelegate : MulticastDelegate // TypeDefIndex: 39596
{

	// Methods

	// RVA: 0x733E420 Offset: 0x733E420 VA: 0x733E420
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x733E9D4 Offset: 0x733E9D4 VA: 0x733E9D4 Slot: 13
	public virtual void Invoke(string retJson);

	// RVA: 0x733E9E8 Offset: 0x733E9E8 VA: 0x733E9E8 Slot: 14
	public virtual IAsyncResult BeginInvoke(string retJson, AsyncCallback callback, object object);

	// RVA: 0x733EA38 Offset: 0x733EA38 VA: 0x733EA38 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnGetIdentificationFormRequirementCallbackDelegate : MulticastDelegate // TypeDefIndex: 39597
{

	// Methods

	// RVA: 0x733E4D4 Offset: 0x733E4D4 VA: 0x733E4D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x733EAF8 Offset: 0x733EAF8 VA: 0x733EAF8 Slot: 13
	public virtual void Invoke(string retJson);

	// RVA: 0x733EB0C Offset: 0x733EB0C VA: 0x733EB0C Slot: 14
	public virtual IAsyncResult BeginInvoke(string retJson, AsyncCallback callback, object object);

	// RVA: 0x733EB5C Offset: 0x733EB5C VA: 0x733EB5C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnBindGuardianEmailCallbackDelegate : MulticastDelegate // TypeDefIndex: 39598
{

	// Methods

	// RVA: 0x733E588 Offset: 0x733E588 VA: 0x733E588
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x733EC1C Offset: 0x733EC1C VA: 0x733EC1C Slot: 13
	public virtual void Invoke(string retJson);

	// RVA: 0x733EC30 Offset: 0x733EC30 VA: 0x733EC30 Slot: 14
	public virtual IAsyncResult BeginInvoke(string retJson, AsyncCallback callback, object object);

	// RVA: 0x733EC80 Offset: 0x733EC80 VA: 0x733EC80 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39599
{

	// Fields
	public static readonly RegFormCallback.Impl_iOS.<>c <>9; // 0x0
	public static Action <>9__23_0; // 0x8
	public static Action <>9__24_0; // 0x10

	// Methods

	// RVA: 0x733EC8C Offset: 0x733EC8C VA: 0x733EC8C
	private static void .cctor() { }

	// RVA: 0x733ECF0 Offset: 0x733ECF0 VA: 0x733ECF0
	public void .ctor() { }

	// RVA: 0x733ECF8 Offset: 0x733ECF8 VA: 0x733ECF8
	internal void <_OnRegFormShown>b__23_0() { }

	// RVA: 0x733ED1C Offset: 0x733ED1C VA: 0x733ED1C
	internal void <_OnRegFormClosed>b__24_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 39600
{

	// Fields
	public RegFormCallback.RequirementInfo info; // 0x10

	// Methods

	// RVA: 0x733E63C Offset: 0x733E63C VA: 0x733E63C
	public void .ctor() { }

	// RVA: 0x733ED44 Offset: 0x733ED44 VA: 0x733ED44
	internal void <_OnGetIdentificationFormRequirement>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 39601
{

	// Fields
	public MSDKResult result; // 0x10

	// Methods

	// RVA: 0x733E644 Offset: 0x733E644 VA: 0x733E644
	public void .ctor() { }

	// RVA: 0x733ED78 Offset: 0x733ED78 VA: 0x733ED78
	internal void <_OnBindGuardianEmail>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 39602
{

	// Fields
	public RegFormCallback.VerificationInfo info; // 0x10

	// Methods

	// RVA: 0x733E64C Offset: 0x733E64C VA: 0x733E64C
	public void .ctor() { }

	// RVA: 0x733EE28 Offset: 0x733EE28 VA: 0x733EE28
	internal void <_OnGetUserVerificationInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 39603
{

	// Fields
	public RegFormCallback.Result result; // 0x10

	// Methods

	// RVA: 0x733E654 Offset: 0x733E654 VA: 0x733E654
	public void .ctor() { }

	// RVA: 0x733EE5C Offset: 0x733EE5C VA: 0x733EE5C
	internal void <_OnOpenForm>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 39605
{

	// Fields
	public RegFormCallback <>4__this; // 0x10
	public long generation; // 0x18

	// Methods

	// RVA: 0x733EE90 Offset: 0x733EE90 VA: 0x733EE90
	public void .ctor() { }

	// RVA: 0x733EE98 Offset: 0x733EE98 VA: 0x733EE98
	internal void <BeforeOpenRegForm>b__0(int elapsedMs) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_1 // TypeDefIndex: 39606
{

	// Fields
	public int elapsedMs; // 0x10
	public RegFormCallback.<>c__DisplayClass27_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x733EF90 Offset: 0x733EF90 VA: 0x733EF90
	public void .ctor() { }

	// RVA: 0x733EF98 Offset: 0x733EF98 VA: 0x733EF98
	internal void <BeforeOpenRegForm>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 39607
{

	// Fields
	public RegFormCallback <>4__this; // 0x10
	public long generation; // 0x18

	// Methods

	// RVA: 0x733EFCC Offset: 0x733EFCC VA: 0x733EFCC
	public void .ctor() { }

	// RVA: 0x733EFD4 Offset: 0x733EFD4 VA: 0x733EFD4
	internal void <_NotifyClosed>b__0(int elapsedMs) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_1 // TypeDefIndex: 39608
{

	// Fields
	public int elapsedMs; // 0x10
	public RegFormCallback.<>c__DisplayClass38_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x733F0CC Offset: 0x733F0CC VA: 0x733F0CC
	public void .ctor() { }

	// RVA: 0x733F0D4 Offset: 0x733F0D4 VA: 0x733F0D4
	internal void <_NotifyClosed>b__1() { }
}
