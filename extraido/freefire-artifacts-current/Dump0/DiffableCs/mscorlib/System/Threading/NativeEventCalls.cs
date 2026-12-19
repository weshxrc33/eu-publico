// Dll : mscorlib.dll
// Namespace: System.Threading
internal static class NativeEventCalls // TypeDefIndex: 40326
{

	// Methods

	// RVA: 0x8BFA024 Offset: 0x8BFA024 VA: 0x8BFA024
	public static IntPtr CreateEvent_internal(bool manual, bool initial, string name, out int errorCode) { }

	// RVA: 0x8BFA090 Offset: 0x8BFA090 VA: 0x8BFA090
	private static IntPtr CreateEvent_icall(bool manual, bool initial, char* name, int name_length, out int errorCode) { }

	// RVA: 0x8BFA094 Offset: 0x8BFA094 VA: 0x8BFA094
	public static bool SetEvent(SafeWaitHandle handle) { }

	// RVA: 0x8BFA194 Offset: 0x8BFA194 VA: 0x8BFA194
	private static bool SetEvent_internal(IntPtr handle) { }

	// RVA: 0x8BFA198 Offset: 0x8BFA198 VA: 0x8BFA198
	public static bool ResetEvent(SafeWaitHandle handle) { }

	// RVA: 0x8BFA298 Offset: 0x8BFA298 VA: 0x8BFA298
	private static bool ResetEvent_internal(IntPtr handle) { }

	// RVA: 0x8BFA29C Offset: 0x8BFA29C VA: 0x8BFA29C
	public static void CloseEvent_internal(IntPtr handle) { }
}
