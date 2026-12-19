// Dll : Firebase.Messaging.dll
// Namespace: Firebase.Messaging
internal class FirebaseMessagingPINVOKE // TypeDefIndex: 44514
{

	// Fields
	protected static FirebaseMessagingPINVOKE.SWIGExceptionHelper swigExceptionHelper; // 0x0
	protected static FirebaseMessagingPINVOKE.SWIGStringHelper swigStringHelper; // 0x8

	// Methods

	// RVA: 0x783A4C0 Offset: 0x783A4C0 VA: 0x783A4C0
	private static void .cctor() { }

	// RVA: 0x7839B38 Offset: 0x7839B38 VA: 0x7839B38
	public static extern void delete_FirebaseNotification(HandleRef jarg1) { }

	// RVA: 0x7839EB0 Offset: 0x7839EB0 VA: 0x7839EB0
	public static extern void delete_FirebaseMessage(HandleRef jarg1) { }

	// RVA: 0x783A1DC Offset: 0x783A1DC VA: 0x783A1DC
	public static extern IntPtr FirebaseMessage_Data_get(HandleRef jarg1) { }

	// RVA: 0x783A2C8 Offset: 0x783A2C8 VA: 0x783A2C8
	public static extern string FirebaseMessage_MessageId_get(HandleRef jarg1) { }

	// RVA: 0x783A414 Offset: 0x783A414 VA: 0x783A414
	public static extern bool FirebaseMessage_NotificationOpened_get(HandleRef jarg1) { }

	// RVA: 0x783A58C Offset: 0x783A58C VA: 0x783A58C
	internal static extern void SetTokenRegistrationOnInitEnabledInternal(bool jarg1) { }

	// RVA: 0x783A590 Offset: 0x783A590 VA: 0x783A590
	public static extern IntPtr Subscribe(string jarg1) { }

	// RVA: 0x783A5C4 Offset: 0x783A5C4 VA: 0x783A5C4
	public static extern IntPtr Unsubscribe(string jarg1) { }

	// RVA: 0x783A5F8 Offset: 0x783A5F8 VA: 0x783A5F8
	internal static extern IntPtr GetTokenInternalAsync() { }

	// RVA: 0x783A5FC Offset: 0x783A5FC VA: 0x783A5FC
	internal static extern IntPtr DeleteTokenInternalAsync() { }

	// RVA: 0x783A600 Offset: 0x783A600 VA: 0x783A600
	public static extern void SetListenerCallbacks(FirebaseMessaging.Listener.MessageReceivedDelegate jarg1, FirebaseMessaging.Listener.TokenReceivedDelegate jarg2) { }

	// RVA: 0x783A634 Offset: 0x783A634 VA: 0x783A634
	public static extern void SetListenerCallbacksEnabled(bool jarg1, bool jarg2) { }

	// RVA: 0x783A638 Offset: 0x783A638 VA: 0x783A638
	public static extern void SendPendingEvents() { }

	// RVA: 0x783A63C Offset: 0x783A63C VA: 0x783A63C
	public static extern IntPtr MessageCopyNotification(IntPtr jarg1) { }
}

// Dll : Firebase.Messaging.dll
// Namespace: 
protected class SWIGExceptionHelper // TypeDefIndex: 44510
{

	// Fields
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate; // 0x0
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate; // 0x8
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate; // 0x10
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate; // 0x18
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate; // 0x20
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate; // 0x28
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate; // 0x30
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate; // 0x38
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate; // 0x40
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate; // 0x48
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemDelegate; // 0x50
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate; // 0x58
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate; // 0x60
	private static FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate; // 0x68

	// Methods

	// RVA: 0x783B4F4 Offset: 0x783B4F4 VA: 0x783B4F4
	public static extern void SWIGRegisterExceptionCallbacks_FirebaseMessaging(FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate applicationDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate arithmeticDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate divideByZeroDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate indexOutOfRangeDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidCastDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate invalidOperationDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate ioDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate nullReferenceDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate outOfMemoryDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate overflowDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionDelegate systemExceptionDelegate) { }

	// RVA: 0x783B5FC Offset: 0x783B5FC VA: 0x783B5FC
	public static extern void SWIGRegisterExceptionCallbacksArgument_FirebaseMessaging(FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentNullDelegate, FirebaseMessagingPINVOKE.SWIGExceptionHelper.ExceptionArgumentDelegate argumentOutOfRangeDelegate) { }

	[MonoPInvokeCallback]
	// RVA: 0x783A694 Offset: 0x783A694 VA: 0x783A694
	private static void SetPendingApplicationException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783A780 Offset: 0x783A780 VA: 0x783A780
	private static void SetPendingArithmeticException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783A86C Offset: 0x783A86C VA: 0x783A86C
	private static void SetPendingDivideByZeroException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783A958 Offset: 0x783A958 VA: 0x783A958
	private static void SetPendingIndexOutOfRangeException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783AA44 Offset: 0x783AA44 VA: 0x783AA44
	private static void SetPendingInvalidCastException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783AB30 Offset: 0x783AB30 VA: 0x783AB30
	private static void SetPendingInvalidOperationException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783AC1C Offset: 0x783AC1C VA: 0x783AC1C
	private static void SetPendingIOException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783AD08 Offset: 0x783AD08 VA: 0x783AD08
	private static void SetPendingNullReferenceException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783ADF4 Offset: 0x783ADF4 VA: 0x783ADF4
	private static void SetPendingOutOfMemoryException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783AEE0 Offset: 0x783AEE0 VA: 0x783AEE0
	private static void SetPendingOverflowException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783AFCC Offset: 0x783AFCC VA: 0x783AFCC
	private static void SetPendingSystemException(string message) { }

	[MonoPInvokeCallback]
	// RVA: 0x783B0E4 Offset: 0x783B0E4 VA: 0x783B0E4
	private static void SetPendingArgumentException(string message, string paramName) { }

	[MonoPInvokeCallback]
	// RVA: 0x783B204 Offset: 0x783B204 VA: 0x783B204
	private static void SetPendingArgumentNullException(string message, string paramName) { }

	[MonoPInvokeCallback]
	// RVA: 0x783B3BC Offset: 0x783B3BC VA: 0x783B3BC
	private static void SetPendingArgumentOutOfRangeException(string message, string paramName) { }

	// RVA: 0x783BA50 Offset: 0x783BA50 VA: 0x783BA50
	private static void .cctor() { }

	// RVA: 0x783A57C Offset: 0x783A57C VA: 0x783A57C
	public void .ctor() { }
}

// Dll : Firebase.Messaging.dll
// Namespace: 
public sealed class ExceptionDelegate : MulticastDelegate // TypeDefIndex: 44508
{

	// Methods

	// RVA: 0x783C460 Offset: 0x783C460 VA: 0x783C460
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x783C684 Offset: 0x783C684 VA: 0x783C684 Slot: 13
	public virtual void Invoke(string message);
}

// Dll : Firebase.Messaging.dll
// Namespace: 
public sealed class ExceptionArgumentDelegate : MulticastDelegate // TypeDefIndex: 44509
{

	// Methods

	// RVA: 0x783C514 Offset: 0x783C514 VA: 0x783C514
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x783C784 Offset: 0x783C784 VA: 0x783C784 Slot: 13
	public virtual void Invoke(string message, string paramName);
}

// Dll : Firebase.Messaging.dll
// Namespace: 
public class SWIGPendingException // TypeDefIndex: 44511
{

	// Fields
	[ThreadStatic]
	private static Exception pendingException; // 0x0
	private static int numExceptionsPending; // 0x0
	private static object exceptionsLock; // 0x8

	// Methods

	// RVA: 0x783B824 Offset: 0x783B824 VA: 0x783B824
	public static void Set(Exception e) { }

	// RVA: 0x783B64C Offset: 0x783B64C VA: 0x783B64C
	public static Exception Retrieve() { }

	// RVA: 0x783C798 Offset: 0x783C798 VA: 0x783C798
	private static void .cctor() { }
}

// Dll : Firebase.Messaging.dll
// Namespace: 
protected class SWIGStringHelper // TypeDefIndex: 44513
{

	// Fields
	private static FirebaseMessagingPINVOKE.SWIGStringHelper.SWIGStringDelegate stringDelegate; // 0x0

	// Methods

	// RVA: 0x783C8C0 Offset: 0x783C8C0 VA: 0x783C8C0
	public static extern void SWIGRegisterStringCallback_FirebaseMessaging(FirebaseMessagingPINVOKE.SWIGStringHelper.SWIGStringDelegate stringDelegate) { }

	[MonoPInvokeCallback]
	// RVA: 0x783C8BC Offset: 0x783C8BC VA: 0x783C8BC
	private static string CreateString(string cString) { }

	// RVA: 0x783C8D4 Offset: 0x783C8D4 VA: 0x783C8D4
	private static void .cctor() { }

	// RVA: 0x783A584 Offset: 0x783A584 VA: 0x783A584
	public void .ctor() { }
}

// Dll : Firebase.Messaging.dll
// Namespace: 
public sealed class SWIGStringDelegate : MulticastDelegate // TypeDefIndex: 44512
{

	// Methods

	// RVA: 0x783CA04 Offset: 0x783CA04 VA: 0x783CA04
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x783CBA4 Offset: 0x783CBA4 VA: 0x783CBA4 Slot: 13
	public virtual string Invoke(string message);
}
