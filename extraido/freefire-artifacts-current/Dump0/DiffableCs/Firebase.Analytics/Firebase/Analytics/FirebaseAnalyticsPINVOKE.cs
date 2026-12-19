// Dll : Firebase.Analytics.dll
// Namespace: Firebase.Analytics
internal class FirebaseAnalyticsPINVOKE // TypeDefIndex: 44467
{

	// Fields
	protected static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper swigExceptionHelper; // 0x0
	protected static FirebaseAnalyticsPINVOKE.SWIGStringHelper swigStringHelper; // 0x8

	// Methods

	// RVA: 0x781BF60 Offset: 0x781BF60 VA: 0x781BF60
	private static void .cctor() { }

	// RVA: 0x781C02C Offset: 0x781C02C VA: 0x781C02C
	public static extern string kUserPropertyAllowAdPersonalizationSignals_get() { }

	// RVA: 0x7819D1C Offset: 0x7819D1C VA: 0x7819D1C
	public static extern IntPtr new_Parameter__SWIG_0(string jarg1, string jarg2) { }

	// RVA: 0x7819EB0 Offset: 0x7819EB0 VA: 0x7819EB0
	public static extern IntPtr new_Parameter__SWIG_1(string jarg1, long jarg2) { }

	// RVA: 0x781A024 Offset: 0x781A024 VA: 0x781A024
	public static extern IntPtr new_Parameter__SWIG_2(string jarg1, double jarg2) { }

	// RVA: 0x7819BC4 Offset: 0x7819BC4 VA: 0x7819BC4
	public static extern void delete_Parameter(HandleRef jarg1) { }

	// RVA: 0x781C060 Offset: 0x781C060 VA: 0x781C060
	public static extern void SetAnalyticsCollectionEnabled(bool jarg1) { }

	// RVA: 0x781C064 Offset: 0x781C064 VA: 0x781C064
	public static extern void LogEvent__SWIG_4(string jarg1) { }

	// RVA: 0x781C08C Offset: 0x781C08C VA: 0x781C08C
	public static extern void LogEvent__SWIG_5(string jarg1, IntPtr arg, int jarg2) { }

	// RVA: 0x781C0CC Offset: 0x781C0CC VA: 0x781C0CC
	public static extern void SetUserProperty(string jarg1, string jarg2) { }

	// RVA: 0x781C114 Offset: 0x781C114 VA: 0x781C114
	public static extern void SetUserId(string jarg1) { }

	// RVA: 0x781C13C Offset: 0x781C13C VA: 0x781C13C
	internal static extern void SetConsentInternal(HandleRef jarg1) { }

	// RVA: 0x781BC94 Offset: 0x781BC94 VA: 0x781BC94
	public static extern IntPtr new_ConsentMap__SWIG_0() { }

	// RVA: 0x781BC98 Offset: 0x781BC98 VA: 0x781BC98
	public static extern uint ConsentMap_size(HandleRef jarg1) { }

	// RVA: 0x781BDA4 Offset: 0x781BDA4 VA: 0x781BDA4
	public static extern void ConsentMap_Clear(HandleRef jarg1) { }

	// RVA: 0x781BDAC Offset: 0x781BDAC VA: 0x781BDAC
	public static extern int ConsentMap_getitem(HandleRef jarg1, int jarg2) { }

	// RVA: 0x781BDB8 Offset: 0x781BDB8 VA: 0x781BDB8
	public static extern void ConsentMap_setitem(HandleRef jarg1, int jarg2, int jarg3) { }

	// RVA: 0x781BDC8 Offset: 0x781BDC8 VA: 0x781BDC8
	public static extern bool ConsentMap_ContainsKey(HandleRef jarg1, int jarg2) { }

	// RVA: 0x781BDEC Offset: 0x781BDEC VA: 0x781BDEC
	public static extern void ConsentMap_Add(HandleRef jarg1, int jarg2, int jarg3) { }

	// RVA: 0x781BDFC Offset: 0x781BDFC VA: 0x781BDFC
	public static extern bool ConsentMap_Remove(HandleRef jarg1, int jarg2) { }

	// RVA: 0x781BE20 Offset: 0x781BE20 VA: 0x781BE20
	public static extern IntPtr ConsentMap_create_iterator_begin(HandleRef jarg1) { }

	// RVA: 0x781BE28 Offset: 0x781BE28 VA: 0x781BE28
	public static extern int ConsentMap_get_next_key(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x781BE34 Offset: 0x781BE34 VA: 0x781BE34
	public static extern void ConsentMap_destroy_iterator(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x781A438 Offset: 0x781A438 VA: 0x781A438
	public static extern void delete_ConsentMap(HandleRef jarg1) { }
}

// Dll : Firebase.Analytics.dll
// Namespace: 
protected class SWIGExceptionHelper // TypeDefIndex: 44463
{

	// Fields
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x781CFF8 Offset: 0x781CFF8 VA: 0x781CFF8
	public static extern void SWIGRegisterExceptionCallbacks_FirebaseAnalytics(FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x781D100 Offset: 0x781D100 VA: 0x781D100
	public static extern void SWIGRegisterExceptionCallbacksArgument_FirebaseAnalytics(FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, FirebaseAnalyticsPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C198 Offset: 0x781C198 VA: 0x781C198
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C284 Offset: 0x781C284 VA: 0x781C284
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C370 Offset: 0x781C370 VA: 0x781C370
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C45C Offset: 0x781C45C VA: 0x781C45C
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C548 Offset: 0x781C548 VA: 0x781C548
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C634 Offset: 0x781C634 VA: 0x781C634
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C720 Offset: 0x781C720 VA: 0x781C720
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C80C Offset: 0x781C80C VA: 0x781C80C
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C8F8 Offset: 0x781C8F8 VA: 0x781C8F8
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781C9E4 Offset: 0x781C9E4 VA: 0x781C9E4
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781CAD0 Offset: 0x781CAD0 VA: 0x781CAD0
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x781CBE8 Offset: 0x781CBE8 VA: 0x781CBE8
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallback]
	// RVA: 0x781CD08 Offset: 0x781CD08 VA: 0x781CD08
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallback]
	// RVA: 0x781CEC0 Offset: 0x781CEC0 VA: 0x781CEC0
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }

	// RVA: 0x781D554 Offset: 0x781D554 VA: 0x781D554
	private static void .cctor() { }

	// RVA: 0x781C01C Offset: 0x781C01C VA: 0x781C01C
	public void .ctor() { }
}

// Dll : Firebase.Analytics.dll
// Namespace: 
public sealed class ExceptionDelegate : MulticastDelegate // TypeDefIndex: 44461
{

	// Methods

	// RVA: 0x781DF64 Offset: 0x781DF64 VA: 0x781DF64
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x781E188 Offset: 0x781E188 VA: 0x781E188 Slot: 13
	public virtual void Invoke(string message);
}

// Dll : Firebase.Analytics.dll
// Namespace: 
public sealed class ExceptionArgumentDelegate : MulticastDelegate // TypeDefIndex: 44462
{

	// Methods

	// RVA: 0x781E018 Offset: 0x781E018 VA: 0x781E018
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x781E288 Offset: 0x781E288 VA: 0x781E288 Slot: 13
	public virtual void Invoke(string message, string paramName);
}

// Dll : Firebase.Analytics.dll
// Namespace: 
public class SWIGPendingException // TypeDefIndex: 44464
{

	// Fields
	[ThreadStatic]
	private static Exception pendingException; // 0x0
	private static int numExceptionsPending; // 0x0
	private static object exceptionsLock; // 0x8

	// Methods

	// RVA: 0x781D328 Offset: 0x781D328 VA: 0x781D328
	public static void Set(Exception e) { }

	// RVA: 0x781D150 Offset: 0x781D150 VA: 0x781D150
	public static Exception Retrieve() { }

	// RVA: 0x781E29C Offset: 0x781E29C VA: 0x781E29C
	private static void .cctor() { }
}

// Dll : Firebase.Analytics.dll
// Namespace: 
protected class SWIGStringHelper // TypeDefIndex: 44466
{

	// Fields
	private static FirebaseAnalyticsPINVOKE.SWIGStringHelper.SWIGStringDelegate stringDelegate; // 0x0

	// Methods

	// RVA: 0x781E3C4 Offset: 0x781E3C4 VA: 0x781E3C4
	public static extern void SWIGRegisterStringCallback_FirebaseAnalytics(FirebaseAnalyticsPINVOKE.SWIGStringHelper.SWIGStringDelegate stringDelegate) { }

	[MonoPInvokeCallback]
	// RVA: 0x781E3C0 Offset: 0x781E3C0 VA: 0x781E3C0
	private static string CreateString(string cString) { }

	// RVA: 0x781E3D8 Offset: 0x781E3D8 VA: 0x781E3D8
	private static void .cctor() { }

	// RVA: 0x781C024 Offset: 0x781C024 VA: 0x781C024
	public void .ctor() { }
}

// Dll : Firebase.Analytics.dll
// Namespace: 
public sealed class SWIGStringDelegate : MulticastDelegate // TypeDefIndex: 44465
{

	// Methods

	// RVA: 0x781E508 Offset: 0x781E508 VA: 0x781E508
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x781E6A8 Offset: 0x781E6A8 VA: 0x781E6A8 Slot: 13
	public virtual string Invoke(string message);
}
