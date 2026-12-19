// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public class UserAgeMgr : OpSysExt // TypeDefIndex: 32485
{

	// Fields
	private static UserAgeMgr _I; // 0x0
	private static bool _TestMode; // 0x8

	// Properties
	public static UserAgeMgr I { get; }
	public static bool TestMode { get; set; }
	public virtual string UsingAPI { get; }
	public virtual int AdultAge { get; }

	// Methods

	// RVA: 0x5620884 Offset: 0x5620884 VA: 0x5620884
	protected void .ctor() { }

	// RVA: 0x562088C Offset: 0x562088C VA: 0x562088C
	public static UserAgeMgr get_I() { }

	// RVA: 0x5620C54 Offset: 0x5620C54 VA: 0x5620C54
	public static bool get_TestMode() { }

	// RVA: 0x5620CDC Offset: 0x5620CDC VA: 0x5620CDC
	public static void set_TestMode(bool value) { }

	// RVA: 0x5620D8C Offset: 0x5620D8C VA: 0x5620D8C Slot: 4
	public virtual string get_UsingAPI() { }

	// RVA: 0x5620E14 Offset: 0x5620E14 VA: 0x5620E14
	public static bool IsErrorRetryable(string errorCode) { }

	// RVA: 0x5621114 Offset: 0x5621114 VA: 0x5621114
	public static bool RetryWithExpBackoff(string errorCode) { }

	// RVA: 0x5621224 Offset: 0x5621224 VA: 0x5621224 Slot: 5
	public virtual bool IsAvailable() { }

	// RVA: 0x5621280 Offset: 0x5621280 VA: 0x5621280 Slot: 6
	public virtual int get_AdultAge() { }

	// RVA: 0x56212E0 Offset: 0x56212E0 VA: 0x56212E0 Slot: 7
	public virtual bool OverrideAdultAge(int age) { }

	// RVA: 0x5621344 Offset: 0x5621344 VA: 0x5621344 Slot: 8
	public virtual void RequestAgeVerification(Action<UserAgeMgr.AgeResult> callback) { }

	// RVA: 0x562144C Offset: 0x562144C VA: 0x562144C Slot: 9
	public virtual void PrepareTestResult(UserAgeMgr.AgeResult result) { }

	// RVA: 0x56214B0 Offset: 0x56214B0 VA: 0x56214B0 Slot: 10
	public virtual bool CanSetAgeGates() { }

	// RVA: 0x562150C Offset: 0x562150C VA: 0x562150C Slot: 11
	public virtual void SetAgeGates(int[] ageGates) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AgeStatus // TypeDefIndex: 32468
{

	// Fields
	public int value__; // 0x0
	public const UserAgeMgr.AgeStatus Error = -1;
	public const UserAgeMgr.AgeStatus Unlegislated = 0;
	public const UserAgeMgr.AgeStatus Unverified = 1;
	public const UserAgeMgr.AgeStatus Undisclosed = 2;
	public const UserAgeMgr.AgeStatus Minor_Approved = 3;
	public const UserAgeMgr.AgeStatus Minor_Pending = 4;
	public const UserAgeMgr.AgeStatus Minor_Denied = 5;
	public const UserAgeMgr.AgeStatus Adult = 6;
	public const UserAgeMgr.AgeStatus Ranged = 7;
	public const UserAgeMgr.AgeStatus Declared = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class ErrorCode // TypeDefIndex: 32469
{

	// Fields
	public const string ANDROID_PLAY_STORE_NOT_FOUND = "ANDROID_PLAY_STORE_NOT_FOUND";
	public const string ANDROID_NETWORK_ERROR = "ANDROID_NETWORK_ERROR";
	public const string ANDROID_PLAY_SERVICES_NOT_FOUND = "ANDROID_PLAY_SERVICES_NOT_FOUND";
	public const string ANDROID_CANNOT_BIND_TO_SERVICE = "ANDROID_CANNOT_BIND_TO_SERVICE";
	public const string ANDROID_PLAY_STORE_VERSION_OUTDATED = "ANDROID_PLAY_STORE_VERSION_OUTDATED";
	public const string ANDROID_PLAY_SERVICES_VERSION_OUTDATED = "ANDROID_PLAY_SERVICES_VERSION_OUTDATED";
	public const string ANDROID_SDK_VERSION_OUTDATED = "ANDROID_SDK_VERSION_OUTDATED";
	public const string ANDROID_CLIENT_TRANSIENT_ERROR = "ANDROID_CLIENT_TRANSIENT_ERROR";
	public const string ANDROID_APP_NOT_OWNED = "ANDROID_APP_NOT_OWNED";
	public const string ANDROID_INTERNAL_ERROR = "ANDROID_INTERNAL_ERROR";
	public const string IOS_ROOT_VIEW_CONTROLLER_NOT_FOUND = "IOS_ROOT_VIEW_CONTROLLER_NOT_FOUND";
	public const string IOS_INVALID_REQUEST = "IOS_INVALID_REQUEST";
	public const string ANDROID_ACTIVITY_NULL = "ANDROID_ACTIVITY_NULL";
	public const string ANDROID_NULL_RESULT = "ANDROID_NULL_RESULT";
	public const string API_NOT_AVAILABLE = "API_NOT_AVAILABLE";
	public const string INTERNAL_ERROR = "INTERNAL_ERROR";
	public const string UNKNOWN_ERROR = "UNKNOWN_ERROR";
	public const string EXCEPTION = "EXCEPTION";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AgeRange // TypeDefIndex: 32470
{

	// Fields
	[CompilerGenerated]
	private int <MinAge>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <MaxAge>k__BackingField; // 0x14
	public const int AGE_UNDEFINED = -1;
	public static readonly UserAgeMgr.AgeRange KID; // 0x0
	public static readonly UserAgeMgr.AgeRange TEEN; // 0x8
	public static readonly UserAgeMgr.AgeRange MINOR; // 0x10
	public static readonly UserAgeMgr.AgeRange ADULT; // 0x18

	// Properties
	public int MinAge { get; set; }
	public int MaxAge { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5621570 Offset: 0x5621570 VA: 0x5621570
	public int get_MinAge() { }

	[CompilerGenerated]
	// RVA: 0x5621578 Offset: 0x5621578 VA: 0x5621578
	private void set_MinAge(int value) { }

	[CompilerGenerated]
	// RVA: 0x5621580 Offset: 0x5621580 VA: 0x5621580
	public int get_MaxAge() { }

	[CompilerGenerated]
	// RVA: 0x5621588 Offset: 0x5621588 VA: 0x5621588
	private void set_MaxAge(int value) { }

	// RVA: 0x5621590 Offset: 0x5621590 VA: 0x5621590
	public void .ctor(int min, int max) { }

	// RVA: 0x56215C8 Offset: 0x56215C8 VA: 0x56215C8
	public bool IsEmpty() { }

	// RVA: 0x562163C Offset: 0x562163C VA: 0x562163C
	public bool WithinRange(UserAgeMgr.AgeRange ageRange) { }

	// RVA: 0x56216F0 Offset: 0x56216F0 VA: 0x56216F0 Slot: 3
	public override string ToString() { }

	// RVA: 0x562185C Offset: 0x562185C VA: 0x562185C
	public string LogStr() { }

	// RVA: 0x5621944 Offset: 0x5621944 VA: 0x5621944
	private static void .cctor() { }

	// RVA: 0x5621A50 Offset: 0x5621A50 VA: 0x5621A50
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AgeResult // TypeDefIndex: 32478
{

	// Fields
	public UserAgeMgr.AgeStatus Status; // 0x10
	public UserAgeMgr.AgeRange AgeRange; // 0x18
	public string ErrorCode; // 0x20
	public string ErrorMessage; // 0x28
	public UserAgeMgr.AgeResult.iOS_Details iOS; // 0x30

	// Methods

	// RVA: 0x5621444 Offset: 0x5621444 VA: 0x5621444
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class iOS_Details // TypeDefIndex: 32473
{

	// Fields
	public UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity DeclaredBy; // 0x10
	public UserAgeMgr.AgeResult.iOS_Details.ParentalControlPolicy[] ParentalControls; // 0x18

	// Methods

	// RVA: 0x5621A58 Offset: 0x5621A58 VA: 0x5621A58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DeclaringEntity // TypeDefIndex: 32471
{

	// Fields
	public int value__; // 0x0
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity Unknown = 0;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity None = 1;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity SelfDeclared = 2;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity PaymentChecked = 3;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity GovernmentIDChecked = 4;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity CheckedByOtherMethod = 5;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity GuardianDeclared = 6;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity GuardianPaymentChecked = 7;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity GuardianGovernmentIDChecked = 8;
	public const UserAgeMgr.AgeResult.iOS_Details.DeclaringEntity GuardianCheckedByOtherMethod = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ParentalControlPolicy // TypeDefIndex: 32472
{

	// Fields
	public int value__; // 0x0
	public const UserAgeMgr.AgeResult.iOS_Details.ParentalControlPolicy CommunicationLimits = 1;
	public const UserAgeMgr.AgeResult.iOS_Details.ParentalControlPolicy SignificantAppChangeApprovalRequired = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Android_Details // TypeDefIndex: 32477
{

	// Fields
	public string InstallID; // 0x10
	public UserAgeMgr.AgeResult.Android_Details.AgeSignalsAccessStatus AccessStatus; // 0x18
	public UserAgeMgr.AgeResult.Android_Details.AgeRangeSource Source; // 0x1C
	public UserAgeMgr.AgeResult.Android_Details.SignificantChangeStatus ChangeStatus; // 0x20
	public long SignificantChangeApprovalTimestampMillis; // 0x28
	public bool IsRetryable; // 0x30

	// Properties
	public long MostRecentApprovalTimestamp { get; }

	// Methods

	// RVA: 0x5621ACC Offset: 0x5621ACC VA: 0x5621ACC
	public long get_MostRecentApprovalTimestamp() { }

	// RVA: 0x5621B5C Offset: 0x5621B5C VA: 0x5621B5C
	public Nullable<DateTimeOffset> GetSignificantChangeApprovalDateTime() { }

	// RVA: 0x5621C64 Offset: 0x5621C64 VA: 0x5621C64
	public Nullable<DateTime> GetApprovalDateTime() { }

	// RVA: 0x5621DAC Offset: 0x5621DAC VA: 0x5621DAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AgeSignalsAccessStatus // TypeDefIndex: 32474
{

	// Fields
	public int value__; // 0x0
	public const UserAgeMgr.AgeResult.Android_Details.AgeSignalsAccessStatus Undefined = -1;
	public const UserAgeMgr.AgeResult.Android_Details.AgeSignalsAccessStatus Unspecified = 0;
	public const UserAgeMgr.AgeResult.Android_Details.AgeSignalsAccessStatus Shared = 1;
	public const UserAgeMgr.AgeResult.Android_Details.AgeSignalsAccessStatus NotShared = 2;
	public const UserAgeMgr.AgeResult.Android_Details.AgeSignalsAccessStatus VerificationRequired = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AgeRangeSource // TypeDefIndex: 32475
{

	// Fields
	public int value__; // 0x0
	public const UserAgeMgr.AgeResult.Android_Details.AgeRangeSource Undefined = -1;
	public const UserAgeMgr.AgeResult.Android_Details.AgeRangeSource Unspecified = 0;
	public const UserAgeMgr.AgeResult.Android_Details.AgeRangeSource SelfDeclared = 1;
	public const UserAgeMgr.AgeResult.Android_Details.AgeRangeSource GuardianManaged = 2;
	public const UserAgeMgr.AgeResult.Android_Details.AgeRangeSource EvidenceAssessed = 3;
	public const UserAgeMgr.AgeResult.Android_Details.AgeRangeSource StronglyVerified = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SignificantChangeStatus // TypeDefIndex: 32476
{

	// Fields
	public int value__; // 0x0
	public const UserAgeMgr.AgeResult.Android_Details.SignificantChangeStatus Undefined = -1;
	public const UserAgeMgr.AgeResult.Android_Details.SignificantChangeStatus Unspecified = 0;
	public const UserAgeMgr.AgeResult.Android_Details.SignificantChangeStatus Approved = 1;
	public const UserAgeMgr.AgeResult.Android_Details.SignificantChangeStatus Pending = 2;
	public const UserAgeMgr.AgeResult.Android_Details.SignificantChangeStatus Declined = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_iOS : UserAgeMgr // TypeDefIndex: 32484
{

	// Fields
	private const string FUNC_PREFIX = "OpSysExt_UserAge_";
	private static UserAgeMgr.Impl_iOS.AgeVerificationCallback _ObjC_AgeVerificationCallback; // 0x0
	private static UserAgeMgr.Impl_iOS.AgeFeaturesEligibilityCallback _ObjC_AgeFeaturesEligibilityCallback; // 0x8
	private static OpSysExt.LongSeqPool<Action<UserAgeMgr.AgeResult>> _AgeVerificationCallbacks; // 0x10
	private static OpSysExt.LongSeqPool<Action<int, string, string>> _AgeFeaturesEligibilityCallbacks; // 0x18
	private static int[] _AgeGates; // 0x20
	private int _AdultAge; // 0x1C

	// Properties
	public override string UsingAPI { get; }
	public override int AdultAge { get; }

	// Methods

	// RVA: 0x5622354 Offset: 0x5622354 VA: 0x5622354 Slot: 4
	public override string get_UsingAPI() { }

	// RVA: 0x56223DC Offset: 0x56223DC VA: 0x56223DC
	private static extern void _ObjC_SetCallback_AgeVerification(IntPtr funcPtr) { }

	// RVA: 0x56223E0 Offset: 0x56223E0 VA: 0x56223E0
	private static extern void _ObjC_SetCallback_AgeFeaturesEligibility(IntPtr funcPtr) { }

	// RVA: 0x56223E4 Offset: 0x56223E4 VA: 0x56223E4
	private static extern bool _ObjC_IsAvailable() { }

	// RVA: 0x5622400 Offset: 0x5622400 VA: 0x5622400
	private static extern void _ObjC_RequestAgeVerification(long id, int[] ageGates, int ageGatesCount) { }

	// RVA: 0x5622410 Offset: 0x5622410 VA: 0x5622410
	private static extern void _ObjC_IsEligibleForAgeFeatures(long id) { }

	// RVA: 0x5622414 Offset: 0x5622414 VA: 0x5622414
	private static extern void _ObjC_SetVerboseLogging(bool enabled) { }

	// RVA: 0x5620960 Offset: 0x5620960 VA: 0x5620960
	public void .ctor() { }

	// RVA: 0x5622560 Offset: 0x5622560 VA: 0x5622560 Slot: 5
	public override bool IsAvailable() { }

	// RVA: 0x5622618 Offset: 0x5622618 VA: 0x5622618 Slot: 6
	public override int get_AdultAge() { }

	// RVA: 0x56226B8 Offset: 0x56226B8 VA: 0x56226B8 Slot: 7
	public override bool OverrideAdultAge(int age) { }

	// RVA: 0x5622724 Offset: 0x5622724 VA: 0x5622724 Slot: 8
	public override void RequestAgeVerification(Action<UserAgeMgr.AgeResult> callback) { }

	// RVA: 0x5622910 Offset: 0x5622910 VA: 0x5622910 Slot: 10
	public override bool CanSetAgeGates() { }

	// RVA: 0x5622970 Offset: 0x5622970 VA: 0x5622970 Slot: 11
	public override void SetAgeGates(int[] ageGates) { }

	// RVA: 0x5622838 Offset: 0x5622838 VA: 0x5622838
	private void IsEligibleForAgeFeatures(Action<int, string, string> callback) { }

	[MonoPInvokeCallback]
	// RVA: 0x5621E84 Offset: 0x5621E84 VA: 0x5621E84
	private static void _ObjC_OnAgeVerification(long id, int status, int minAge, int maxAge, string errorCode, string errorMessage, int declaration, IntPtr parentalControlsArrayPtr, int parentalControlsCount) { }

	[MonoPInvokeCallback]
	// RVA: 0x56221F0 Offset: 0x56221F0 VA: 0x56221F0
	private static void _ObjC_OnAgeFeaturesEligibilityCheck(long id, int result, string errorCode, string errorMessage) { }

	// RVA: 0x5622B70 Offset: 0x5622B70 VA: 0x5622B70
	private static void .cctor() { }

	// RVA: 0x5622C70 Offset: 0x5622C70 VA: 0x5622C70
	public string <>iFixBaseProxy_get_UsingAPI() { }

	// RVA: 0x5622CF8 Offset: 0x5622CF8 VA: 0x5622CF8
	public bool <>iFixBaseProxy_IsAvailable() { }

	// RVA: 0x5622D54 Offset: 0x5622D54 VA: 0x5622D54
	public int <>iFixBaseProxy_get_AdultAge() { }

	// RVA: 0x5622DB4 Offset: 0x5622DB4 VA: 0x5622DB4
	public bool <>iFixBaseProxy_OverrideAdultAge(int P0) { }

	// RVA: 0x5622E18 Offset: 0x5622E18 VA: 0x5622E18
	public void <>iFixBaseProxy_RequestAgeVerification(Action<UserAgeMgr.AgeResult> P0) { }

	// RVA: 0x5622E1C Offset: 0x5622E1C VA: 0x5622E1C
	public bool <>iFixBaseProxy_CanSetAgeGates() { }

	// RVA: 0x5622E78 Offset: 0x5622E78 VA: 0x5622E78
	public void <>iFixBaseProxy_SetAgeGates(int[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class AgeVerificationCallback : MulticastDelegate // TypeDefIndex: 32479
{

	// Methods

	// RVA: 0x5622418 Offset: 0x5622418 VA: 0x5622418
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x5623088 Offset: 0x5623088 VA: 0x5623088 Slot: 13
	public virtual void Invoke(long id, int status, int minAge, int maxAge, string errorCode, string errorMessage, int declaration, IntPtr parentalControlsArrayPtr, int parentalControlsCount);

	// RVA: 0x56230B0 Offset: 0x56230B0 VA: 0x56230B0 Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, int status, int minAge, int maxAge, string errorCode, string errorMessage, int declaration, IntPtr parentalControlsArrayPtr, int parentalControlsCount, AsyncCallback callback, object object);

	// RVA: 0x5623214 Offset: 0x5623214 VA: 0x5623214 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class AgeFeaturesEligibilityCallback : MulticastDelegate // TypeDefIndex: 32480
{

	// Methods

	// RVA: 0x56224BC Offset: 0x56224BC VA: 0x56224BC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x5623320 Offset: 0x5623320 VA: 0x5623320 Slot: 13
	public virtual void Invoke(long id, int result, string errorCode, string errorMessage);

	// RVA: 0x5623334 Offset: 0x5623334 VA: 0x5623334 Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, int result, string errorCode, string errorMessage, AsyncCallback callback, object object);

	// RVA: 0x562342C Offset: 0x562342C VA: 0x562342C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 32481
{

	// Fields
	public Action<UserAgeMgr.AgeResult> callback; // 0x10

	// Methods

	// RVA: 0x5622830 Offset: 0x5622830 VA: 0x5622830
	public void .ctor() { }

	// RVA: 0x5623438 Offset: 0x5623438 VA: 0x5623438
	internal void <RequestAgeVerification>b__0(int ret, string errorCode, string errorMessage) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 32482
{

	// Fields
	public long id; // 0x10
	public int status; // 0x18
	public int minAge; // 0x1C
	public int maxAge; // 0x20
	public string errorCode; // 0x28
	public string errorMessage; // 0x30
	public int declaration; // 0x38
	public UserAgeMgr.AgeResult.iOS_Details.ParentalControlPolicy[] parentalControlsArray; // 0x40

	// Methods

	// RVA: 0x5622B60 Offset: 0x5622B60 VA: 0x5622B60
	public void .ctor() { }

	// RVA: 0x5623674 Offset: 0x5623674 VA: 0x5623674
	internal void <_ObjC_OnAgeVerification>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 32483
{

	// Fields
	public long id; // 0x10
	public int result; // 0x18
	public string errorCode; // 0x20
	public string errorMessage; // 0x28

	// Methods

	// RVA: 0x5622B68 Offset: 0x5622B68 VA: 0x5622B68
	public void .ctor() { }

	// RVA: 0x5623964 Offset: 0x5623964 VA: 0x5623964
	internal void <_ObjC_OnAgeFeaturesEligibilityCheck>b__0() { }
}
