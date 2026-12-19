// Dll : Firebase.App.dll
// Namespace: Firebase
internal class AppUtilPINVOKE // TypeDefIndex: 44213
{

	// Fields
	protected static AppUtilPINVOKE.SWIGExceptionHelper swigExceptionHelper; // 0x0
	protected static AppUtilPINVOKE.SWIGStringHelper swigStringHelper; // 0x8

	// Methods

	// RVA: 0x782C194 Offset: 0x782C194 VA: 0x782C194
	private static void .cctor() { }

	// RVA: 0x78205C0 Offset: 0x78205C0 VA: 0x78205C0
	public static extern void delete_FutureBase(HandleRef jarg1) { }

	// RVA: 0x7820748 Offset: 0x7820748 VA: 0x7820748
	public static extern int FutureBase_status(HandleRef jarg1) { }

	// RVA: 0x7820B58 Offset: 0x7820B58 VA: 0x7820B58
	public static extern int FutureBase_error(HandleRef jarg1) { }

	// RVA: 0x7820CC0 Offset: 0x7820CC0 VA: 0x7820CC0
	public static extern string FutureBase_error_message(HandleRef jarg1) { }

	// RVA: 0x7822E60 Offset: 0x7822E60 VA: 0x7822E60
	public static extern IntPtr new_StringStringMap__SWIG_0() { }

	// RVA: 0x7822E64 Offset: 0x7822E64 VA: 0x7822E64
	public static extern uint StringStringMap_size(HandleRef jarg1) { }

	// RVA: 0x7822FE0 Offset: 0x7822FE0 VA: 0x7822FE0
	public static extern void StringStringMap_Clear(HandleRef jarg1) { }

	// RVA: 0x7822FE8 Offset: 0x7822FE8 VA: 0x7822FE8
	public static extern string StringStringMap_getitem(HandleRef jarg1, string jarg2) { }

	// RVA: 0x7823044 Offset: 0x7823044 VA: 0x7823044
	public static extern void StringStringMap_setitem(HandleRef jarg1, string jarg2, string jarg3) { }

	// RVA: 0x78230A0 Offset: 0x78230A0 VA: 0x78230A0
	public static extern bool StringStringMap_ContainsKey(HandleRef jarg1, string jarg2) { }

	// RVA: 0x78230E8 Offset: 0x78230E8 VA: 0x78230E8
	public static extern void StringStringMap_Add(HandleRef jarg1, string jarg2, string jarg3) { }

	// RVA: 0x7823144 Offset: 0x7823144 VA: 0x7823144
	public static extern bool StringStringMap_Remove(HandleRef jarg1, string jarg2) { }

	// RVA: 0x782318C Offset: 0x782318C VA: 0x782318C
	public static extern IntPtr StringStringMap_create_iterator_begin(HandleRef jarg1) { }

	// RVA: 0x7823194 Offset: 0x7823194 VA: 0x7823194
	public static extern string StringStringMap_get_next_key(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x78231D0 Offset: 0x78231D0 VA: 0x78231D0
	public static extern void StringStringMap_destroy_iterator(HandleRef jarg1, IntPtr jarg2) { }

	// RVA: 0x78210C8 Offset: 0x78210C8 VA: 0x78210C8
	public static extern void delete_StringStringMap(HandleRef jarg1) { }

	// RVA: 0x782458C Offset: 0x782458C VA: 0x782458C
	public static extern IntPtr FutureString_SWIG_OnCompletion(HandleRef jarg1, FutureString.SWIG_CompletionDelegate jarg2, int jarg3) { }

	// RVA: 0x78245C0 Offset: 0x78245C0 VA: 0x78245C0
	public static extern void FutureString_SWIG_FreeCompletionData(IntPtr jarg1) { }

	// RVA: 0x7824724 Offset: 0x7824724 VA: 0x7824724
	public static extern string FutureString_GetResult(HandleRef jarg1) { }

	// RVA: 0x78239F4 Offset: 0x78239F4 VA: 0x78239F4
	public static extern void delete_FutureString(HandleRef jarg1) { }

	// RVA: 0x7825E50 Offset: 0x7825E50 VA: 0x7825E50
	public static extern IntPtr FutureVoid_SWIG_OnCompletion(HandleRef jarg1, FutureVoid.SWIG_CompletionDelegate jarg2, int jarg3) { }

	// RVA: 0x7825E84 Offset: 0x7825E84 VA: 0x7825E84
	public static extern void FutureVoid_SWIG_FreeCompletionData(IntPtr jarg1) { }

	// RVA: 0x78252B8 Offset: 0x78252B8 VA: 0x78252B8
	public static extern void delete_FutureVoid(HandleRef jarg1) { }

	// RVA: 0x782B774 Offset: 0x782B774 VA: 0x782B774
	public static extern string FirebaseApp_NameInternal_get(HandleRef jarg1) { }

	// RVA: 0x782B618 Offset: 0x782B618 VA: 0x782B618
	public static extern IntPtr FirebaseApp_CreateInternal__SWIG_0() { }

	// RVA: 0x782B980 Offset: 0x782B980 VA: 0x782B980
	internal static extern void FirebaseApp_ReleaseReferenceInternal(HandleRef jarg1) { }

	// RVA: 0x78283B0 Offset: 0x78283B0 VA: 0x78283B0
	internal static extern void FirebaseApp_SetLogLevelInternal(int jarg1) { }

	// RVA: 0x782832C Offset: 0x782832C VA: 0x782832C
	internal static extern int FirebaseApp_GetLogLevelInternal() { }

	// RVA: 0x782B988 Offset: 0x782B988 VA: 0x782B988
	internal static extern void FirebaseApp_RegisterLibrariesInternal(HandleRef jarg1) { }

	// RVA: 0x782B990 Offset: 0x782B990 VA: 0x782B990
	internal static extern void FirebaseApp_LogHeartbeatInternal(HandleRef jarg1) { }

	// RVA: 0x782B998 Offset: 0x782B998 VA: 0x782B998
	public static extern void FirebaseApp_AppSetDefaultConfigPath(string jarg1) { }

	// RVA: 0x782B9C0 Offset: 0x782B9C0 VA: 0x782B9C0
	public static extern string FirebaseApp_DefaultName_get() { }

	// RVA: 0x782C260 Offset: 0x782C260 VA: 0x782C260
	public static extern void PollCallbacks() { }

	// RVA: 0x782C264 Offset: 0x782C264 VA: 0x782C264
	public static extern void AppEnableLogCallback(bool jarg1) { }

	// RVA: 0x782C268 Offset: 0x782C268 VA: 0x782C268
	public static extern void SetEnabledAllAppCallbacks(bool jarg1) { }

	// RVA: 0x782C26C Offset: 0x782C26C VA: 0x782C26C
	public static extern void SetEnabledAppCallbackByName(string jarg1, bool jarg2) { }

	// RVA: 0x782C29C Offset: 0x782C29C VA: 0x782C29C
	public static extern bool GetEnabledAppCallbackByName(string jarg1) { }

	// RVA: 0x782C2D4 Offset: 0x782C2D4 VA: 0x782C2D4
	public static extern void SetLogFunction(LogUtil.LogMessageDelegate jarg1) { }

	// RVA: 0x782C2E8 Offset: 0x782C2E8 VA: 0x782C2E8
	public static extern int CheckAndroidDependencies() { }

	// RVA: 0x782C2EC Offset: 0x782C2EC VA: 0x782C2EC
	public static extern IntPtr FixAndroidDependencies() { }

	// RVA: 0x782C2F0 Offset: 0x782C2F0 VA: 0x782C2F0
	internal static extern void InitializePlayServicesInternal() { }

	// RVA: 0x782C2F4 Offset: 0x782C2F4 VA: 0x782C2F4
	internal static extern void TerminatePlayServicesInternal() { }

	// RVA: 0x7823664 Offset: 0x7823664 VA: 0x7823664
	public static extern IntPtr FutureString_SWIGUpcast(IntPtr jarg1) { }

	// RVA: 0x7824F28 Offset: 0x7824F28 VA: 0x7824F28
	public static extern IntPtr FutureVoid_SWIGUpcast(IntPtr jarg1) { }
}

// Dll : Firebase.App.dll
// Namespace: 
protected class SWIGExceptionHelper // TypeDefIndex: 44209
{

	// Fields
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x782D1AC Offset: 0x782D1AC VA: 0x782D1AC
	public static extern void SWIGRegisterExceptionCallbacks_AppUtil(AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x782D2B4 Offset: 0x782D2B4 VA: 0x782D2B4
	public static extern void SWIGRegisterExceptionCallbacksArgument_AppUtil(AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, AppUtilPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallback]
	// RVA: 0x782C34C Offset: 0x782C34C VA: 0x782C34C
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782C438 Offset: 0x782C438 VA: 0x782C438
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782C524 Offset: 0x782C524 VA: 0x782C524
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782C610 Offset: 0x782C610 VA: 0x782C610
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782C6FC Offset: 0x782C6FC VA: 0x782C6FC
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782C7E8 Offset: 0x782C7E8 VA: 0x782C7E8
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782C8D4 Offset: 0x782C8D4 VA: 0x782C8D4
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782C9C0 Offset: 0x782C9C0 VA: 0x782C9C0
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782CAAC Offset: 0x782CAAC VA: 0x782CAAC
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782CB98 Offset: 0x782CB98 VA: 0x782CB98
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782CC84 Offset: 0x782CC84 VA: 0x782CC84
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x782CD9C Offset: 0x782CD9C VA: 0x782CD9C
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallback]
	// RVA: 0x782CEBC Offset: 0x782CEBC VA: 0x782CEBC
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallback]
	// RVA: 0x782D074 Offset: 0x782D074 VA: 0x782D074
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }

	// RVA: 0x782D530 Offset: 0x782D530 VA: 0x782D530
	private static void .cctor() { }

	// RVA: 0x782C250 Offset: 0x782C250 VA: 0x782C250
	public void .ctor() { }
}

// Dll : Firebase.App.dll
// Namespace: 
public sealed class ExceptionDelegate : MulticastDelegate // TypeDefIndex: 44207
{

	// Methods

	// RVA: 0x782DF40 Offset: 0x782DF40 VA: 0x782DF40
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x782E164 Offset: 0x782E164 VA: 0x782E164 Slot: 13
	public virtual void Invoke(string message);
}

// Dll : Firebase.App.dll
// Namespace: 
public sealed class ExceptionArgumentDelegate : MulticastDelegate // TypeDefIndex: 44208
{

	// Methods

	// RVA: 0x782DFF4 Offset: 0x782DFF4 VA: 0x782DFF4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x782E264 Offset: 0x782E264 VA: 0x782E264 Slot: 13
	public virtual void Invoke(string message, string paramName);
}

// Dll : Firebase.App.dll
// Namespace: 
public class SWIGPendingException // TypeDefIndex: 44210
{

	// Fields
	[ThreadStatic]
	private static Exception pendingException; // 0x0
	private static int numExceptionsPending; // 0x0
	private static object exceptionsLock; // 0x8

	// Properties
	public static bool Pending { get; }

	// Methods

	// RVA: 0x7820750 Offset: 0x7820750 VA: 0x7820750
	public static bool get_Pending() { }

	// RVA: 0x782D304 Offset: 0x782D304 VA: 0x782D304
	public static void Set(Exception e) { }

	// RVA: 0x7820800 Offset: 0x7820800 VA: 0x7820800
	public static Exception Retrieve() { }

	// RVA: 0x782E278 Offset: 0x782E278 VA: 0x782E278
	private static void .cctor() { }
}

// Dll : Firebase.App.dll
// Namespace: 
protected class SWIGStringHelper // TypeDefIndex: 44212
{

	// Fields
	private static AppUtilPINVOKE.SWIGStringHelper.SWIGStringDelegate stringDelegate; // 0x0

	// Methods

	// RVA: 0x782E3A0 Offset: 0x782E3A0 VA: 0x782E3A0
	public static extern void SWIGRegisterStringCallback_AppUtil(AppUtilPINVOKE.SWIGStringHelper.SWIGStringDelegate stringDelegate) { }

	[MonoPInvokeCallback]
	// RVA: 0x782E39C Offset: 0x782E39C VA: 0x782E39C
	private static string CreateString(string cString) { }

	// RVA: 0x782E3B4 Offset: 0x782E3B4 VA: 0x782E3B4
	private static void .cctor() { }

	// RVA: 0x782C258 Offset: 0x782C258 VA: 0x782C258
	public void .ctor() { }
}

// Dll : Firebase.App.dll
// Namespace: 
public sealed class SWIGStringDelegate : MulticastDelegate // TypeDefIndex: 44211
{

	// Methods

	// RVA: 0x782E4E4 Offset: 0x782E4E4 VA: 0x782E4E4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x782E684 Offset: 0x782E684 VA: 0x782E684 Slot: 13
	public virtual string Invoke(string message);
}
