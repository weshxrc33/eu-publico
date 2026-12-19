// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
internal class CrashlyticsInternalPINVOKE // TypeDefIndex: 44277
{

	// Fields
	protected static CrashlyticsInternalPINVOKE.SWIGExceptionHelper swigExceptionHelper; // 0x0
	protected static CrashlyticsInternalPINVOKE.SWIGStringHelper swigStringHelper; // 0x8

	// Methods

	// RVA: 0x7836E18 Offset: 0x7836E18 VA: 0x7836E18
	private static void .cctor() { }

	// RVA: 0x7836EE4 Offset: 0x7836EE4 VA: 0x7836EE4
	public static extern void ExportFix() { }

	// RVA: 0x7833B10 Offset: 0x7833B10 VA: 0x7833B10
	public static extern IntPtr new_StackFrames__SWIG_0() { }

	// RVA: 0x7833C68 Offset: 0x7833C68 VA: 0x7833C68
	public static extern IntPtr new_StackFrames__SWIG_1(HandleRef jarg1) { }

	// RVA: 0x7833D74 Offset: 0x7833D74 VA: 0x7833D74
	public static extern void StackFrames_Clear(HandleRef jarg1) { }

	// RVA: 0x7833DC4 Offset: 0x7833DC4 VA: 0x7833DC4
	public static extern void StackFrames_Add(HandleRef jarg1, HandleRef jarg2) { }

	// RVA: 0x7833DD0 Offset: 0x7833DD0 VA: 0x7833DD0
	public static extern uint StackFrames_size(HandleRef jarg1) { }

	// RVA: 0x7833DD8 Offset: 0x7833DD8 VA: 0x7833DD8
	public static extern bool StackFrames_empty(HandleRef jarg1) { }

	// RVA: 0x7833DF8 Offset: 0x7833DF8 VA: 0x7833DF8
	public static extern uint StackFrames_capacity(HandleRef jarg1) { }

	// RVA: 0x7833E00 Offset: 0x7833E00 VA: 0x7833E00
	public static extern void StackFrames_reserve(HandleRef jarg1, uint jarg2) { }

	// RVA: 0x7833F24 Offset: 0x7833F24 VA: 0x7833F24
	public static extern IntPtr new_StackFrames__SWIG_2(int jarg1) { }

	// RVA: 0x7833F28 Offset: 0x7833F28 VA: 0x7833F28
	public static extern IntPtr StackFrames_getitemcopy(HandleRef jarg1, int jarg2) { }

	// RVA: 0x7833FA0 Offset: 0x7833FA0 VA: 0x7833FA0
	public static extern IntPtr StackFrames_getitem(HandleRef jarg1, int jarg2) { }

	// RVA: 0x7833FAC Offset: 0x7833FAC VA: 0x7833FAC
	public static extern void StackFrames_setitem(HandleRef jarg1, int jarg2, HandleRef jarg3) { }

	// RVA: 0x78340E0 Offset: 0x78340E0 VA: 0x78340E0
	public static extern void StackFrames_AddRange(HandleRef jarg1, HandleRef jarg2) { }

	// RVA: 0x7834268 Offset: 0x7834268 VA: 0x7834268
	public static extern IntPtr StackFrames_GetRange(HandleRef jarg1, int jarg2, int jarg3) { }

	// RVA: 0x78343A0 Offset: 0x78343A0 VA: 0x78343A0
	public static extern void StackFrames_Insert(HandleRef jarg1, int jarg2, HandleRef jarg3) { }

	// RVA: 0x78344D8 Offset: 0x78344D8 VA: 0x78344D8
	public static extern void StackFrames_InsertRange(HandleRef jarg1, int jarg2, HandleRef jarg3) { }

	// RVA: 0x78345F8 Offset: 0x78345F8 VA: 0x78345F8
	public static extern void StackFrames_RemoveAt(HandleRef jarg1, int jarg2) { }

	// RVA: 0x78346E8 Offset: 0x78346E8 VA: 0x78346E8
	public static extern void StackFrames_RemoveRange(HandleRef jarg1, int jarg2, int jarg3) { }

	// RVA: 0x7834894 Offset: 0x7834894 VA: 0x7834894
	public static extern IntPtr StackFrames_Repeat(HandleRef jarg1, int jarg2) { }

	// RVA: 0x78349A4 Offset: 0x78349A4 VA: 0x78349A4
	public static extern void StackFrames_Reverse__SWIG_0(HandleRef jarg1) { }

	// RVA: 0x7834A90 Offset: 0x7834A90 VA: 0x7834A90
	public static extern void StackFrames_Reverse__SWIG_1(HandleRef jarg1, int jarg2, int jarg3) { }

	// RVA: 0x7834BC8 Offset: 0x7834BC8 VA: 0x7834BC8
	public static extern void StackFrames_SetRange(HandleRef jarg1, int jarg2, HandleRef jarg3) { }

	// RVA: 0x78323B4 Offset: 0x78323B4 VA: 0x78323B4
	public static extern void delete_StackFrames(HandleRef jarg1) { }

	// RVA: 0x7835344 Offset: 0x7835344 VA: 0x7835344
	public static extern void FirebaseCrashlyticsFrame_library_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x7835460 Offset: 0x7835460 VA: 0x7835460
	public static extern string FirebaseCrashlyticsFrame_library_get(HandleRef jarg1) { }

	// RVA: 0x7835580 Offset: 0x7835580 VA: 0x7835580
	public static extern void FirebaseCrashlyticsFrame_symbol_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x783569C Offset: 0x783569C VA: 0x783569C
	public static extern string FirebaseCrashlyticsFrame_symbol_get(HandleRef jarg1) { }

	// RVA: 0x78357BC Offset: 0x78357BC VA: 0x78357BC
	public static extern void FirebaseCrashlyticsFrame_fileName_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x78358D8 Offset: 0x78358D8 VA: 0x78358D8
	public static extern string FirebaseCrashlyticsFrame_fileName_get(HandleRef jarg1) { }

	// RVA: 0x78359F8 Offset: 0x78359F8 VA: 0x78359F8
	public static extern void FirebaseCrashlyticsFrame_lineNumber_set(HandleRef jarg1, string jarg2) { }

	// RVA: 0x7835B14 Offset: 0x7835B14 VA: 0x7835B14
	public static extern string FirebaseCrashlyticsFrame_lineNumber_get(HandleRef jarg1) { }

	// RVA: 0x7835C5C Offset: 0x7835C5C VA: 0x7835C5C
	public static extern IntPtr new_FirebaseCrashlyticsFrame() { }

	// RVA: 0x7835254 Offset: 0x7835254 VA: 0x7835254
	public static extern void delete_FirebaseCrashlyticsFrame(HandleRef jarg1) { }

	// RVA: 0x7836EE8 Offset: 0x7836EE8 VA: 0x7836EE8
	internal static extern void delete_FirebaseCrashlyticsInternal(HandleRef jarg1) { }

	// RVA: 0x7836304 Offset: 0x7836304 VA: 0x7836304
	public static extern IntPtr FirebaseCrashlyticsInternal_GetInstance__SWIG_0(HandleRef jarg1, out int jarg2) { }

	// RVA: 0x78364A0 Offset: 0x78364A0 VA: 0x78364A0
	public static extern IntPtr FirebaseCrashlyticsInternal_GetInstance__SWIG_1(HandleRef jarg1) { }

	// RVA: 0x7836590 Offset: 0x7836590 VA: 0x7836590
	public static extern void FirebaseCrashlyticsInternal_Log(HandleRef jarg1, string jarg2) { }

	// RVA: 0x78366D4 Offset: 0x78366D4 VA: 0x78366D4
	public static extern void FirebaseCrashlyticsInternal_SetCustomKey(HandleRef jarg1, string jarg2, string jarg3) { }

	// RVA: 0x7836818 Offset: 0x7836818 VA: 0x7836818
	public static extern void FirebaseCrashlyticsInternal_SetUserId(HandleRef jarg1, string jarg2) { }

	// RVA: 0x78369A8 Offset: 0x78369A8 VA: 0x78369A8
	public static extern void FirebaseCrashlyticsInternal_LogException(HandleRef jarg1, string jarg2, string jarg3, HandleRef jarg4) { }

	// RVA: 0x7836B64 Offset: 0x7836B64 VA: 0x7836B64
	public static extern void FirebaseCrashlyticsInternal_LogExceptionAsFatal(HandleRef jarg1, string jarg2, string jarg3, HandleRef jarg4) { }

	// RVA: 0x7836CDC Offset: 0x7836CDC VA: 0x7836CDC
	public static extern bool FirebaseCrashlyticsInternal_IsCrashlyticsCollectionEnabled(HandleRef jarg1) { }

	// RVA: 0x7836E0C Offset: 0x7836E0C VA: 0x7836E0C
	public static extern void FirebaseCrashlyticsInternal_SetCrashlyticsCollectionEnabled(HandleRef jarg1, bool jarg2) { }

	// RVA: 0x7836EF0 Offset: 0x7836EF0 VA: 0x7836EF0
	public void .ctor() { }
}

// Dll : Firebase.Crashlytics.dll
// Namespace: 
protected class SWIGExceptionHelper // TypeDefIndex: 44273
{

	// Fields
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x7837DAC Offset: 0x7837DAC VA: 0x7837DAC
	internal static extern void SWIGRegisterExceptionCallbacks_CrashlyticsInternal(CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x7837EB4 Offset: 0x7837EB4 VA: 0x7837EB4
	internal static extern void SWIGRegisterExceptionCallbacksArgument_CrashlyticsInternal(CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, CrashlyticsInternalPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallback]
	// RVA: 0x7836F4C Offset: 0x7836F4C VA: 0x7836F4C
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x7837038 Offset: 0x7837038 VA: 0x7837038
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x7837124 Offset: 0x7837124 VA: 0x7837124
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x7837210 Offset: 0x7837210 VA: 0x7837210
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x78372FC Offset: 0x78372FC VA: 0x78372FC
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x78373E8 Offset: 0x78373E8 VA: 0x78373E8
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x78374D4 Offset: 0x78374D4 VA: 0x78374D4
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x78375C0 Offset: 0x78375C0 VA: 0x78375C0
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x78376AC Offset: 0x78376AC VA: 0x78376AC
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x7837798 Offset: 0x7837798 VA: 0x7837798
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x7837884 Offset: 0x7837884 VA: 0x7837884
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783799C Offset: 0x783799C VA: 0x783799C
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallback]
	// RVA: 0x7837ABC Offset: 0x7837ABC VA: 0x7837ABC
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallback]
	// RVA: 0x7837C74 Offset: 0x7837C74 VA: 0x7837C74
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }

	// RVA: 0x7838308 Offset: 0x7838308 VA: 0x7838308
	private static void .cctor() { }

	// RVA: 0x7836ED4 Offset: 0x7836ED4 VA: 0x7836ED4
	public void .ctor() { }
}

// Dll : Firebase.Crashlytics.dll
// Namespace: 
public sealed class ExceptionDelegate : MulticastDelegate // TypeDefIndex: 44271
{

	// Methods

	// RVA: 0x7838D18 Offset: 0x7838D18 VA: 0x7838D18
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7838F3C Offset: 0x7838F3C VA: 0x7838F3C Slot: 13
	public virtual void Invoke(string message);

	// RVA: 0x7838F50 Offset: 0x7838F50 VA: 0x7838F50 Slot: 14
	public virtual IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object);

	// RVA: 0x7838FA0 Offset: 0x7838FA0 VA: 0x7838FA0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Firebase.Crashlytics.dll
// Namespace: 
public sealed class ExceptionArgumentDelegate : MulticastDelegate // TypeDefIndex: 44272
{

	// Methods

	// RVA: 0x7838DCC Offset: 0x7838DCC VA: 0x7838DCC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7839098 Offset: 0x7839098 VA: 0x7839098 Slot: 13
	public virtual void Invoke(string message, string paramName);

	// RVA: 0x78390AC Offset: 0x78390AC VA: 0x78390AC Slot: 14
	public virtual IAsyncResult BeginInvoke(string message, string paramName, AsyncCallback callback, object object);

	// RVA: 0x7839108 Offset: 0x7839108 VA: 0x7839108 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Firebase.Crashlytics.dll
// Namespace: 
public class SWIGPendingException // TypeDefIndex: 44274
{

	// Fields
	[ThreadStatic]
	private static Exception pendingException; // 0x0
	private static int numExceptionsPending; // 0x0
	private static object exceptionsLock; // 0x8

	// Properties
	public static bool Pending { get; }

	// Methods

	// RVA: 0x7839114 Offset: 0x7839114 VA: 0x7839114
	public static bool get_Pending() { }

	// RVA: 0x78380DC Offset: 0x78380DC VA: 0x78380DC
	public static void Set(Exception e) { }

	// RVA: 0x7837F04 Offset: 0x7837F04 VA: 0x7837F04
	public static Exception Retrieve() { }

	// RVA: 0x78391C4 Offset: 0x78391C4 VA: 0x78391C4
	private static void .cctor() { }

	// RVA: 0x7839278 Offset: 0x7839278 VA: 0x7839278
	public void .ctor() { }
}

// Dll : Firebase.Crashlytics.dll
// Namespace: 
protected class SWIGStringHelper // TypeDefIndex: 44276
{

	// Fields
	private static CrashlyticsInternalPINVOKE.SWIGStringHelper.SWIGStringDelegate stringDelegate; // 0x0

	// Methods

	// RVA: 0x78392F4 Offset: 0x78392F4 VA: 0x78392F4
	internal static extern void SWIGRegisterStringCallback_CrashlyticsInternal(CrashlyticsInternalPINVOKE.SWIGStringHelper.SWIGStringDelegate stringDelegate) { }

	[MonoPInvokeCallback]
	// RVA: 0x78392F0 Offset: 0x78392F0 VA: 0x78392F0
	private static string CreateString(string cString) { }

	// RVA: 0x7839308 Offset: 0x7839308 VA: 0x7839308
	private static void .cctor() { }

	// RVA: 0x7836EDC Offset: 0x7836EDC VA: 0x7836EDC
	public void .ctor() { }
}

// Dll : Firebase.Crashlytics.dll
// Namespace: 
public sealed class SWIGStringDelegate : MulticastDelegate // TypeDefIndex: 44275
{

	// Methods

	// RVA: 0x7839438 Offset: 0x7839438 VA: 0x7839438
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x78395D8 Offset: 0x78395D8 VA: 0x78395D8 Slot: 13
	public virtual string Invoke(string message);

	// RVA: 0x78395EC Offset: 0x78395EC VA: 0x78395EC Slot: 14
	public virtual IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object);

	// RVA: 0x783963C Offset: 0x783963C VA: 0x783963C Slot: 15
	public virtual string EndInvoke(IAsyncResult result);
}
