// Dll : Firebase.App.dll
// Namespace: Firebase
internal class FutureString : FutureBase // TypeDefIndex: 44193
{

	// Fields
	private HandleRef swigCPtr; // 0x28
	private static Dictionary<int, FutureString.Action> Callbacks; // 0x0
	private static int CallbackIndex; // 0x8
	private static object CallbackLock; // 0x10
	private IntPtr callbackData; // 0x38
	private FutureString.SWIG_CompletionDelegate SWIG_CompletionCB; // 0x40

	// Methods

	// RVA: 0x7823568 Offset: 0x7823568 VA: 0x7823568
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x7823668 Offset: 0x7823668 VA: 0x7823668 Slot: 5
	public override void Dispose(bool disposing) { }

	// RVA: 0x78239FC Offset: 0x78239FC VA: 0x78239FC
	public static Task<string> GetTask(FutureString fu) { }

	// RVA: 0x7824198 Offset: 0x7824198 VA: 0x7824198
	private void ThrowIfDisposed() { }

	// RVA: 0x7823E20 Offset: 0x7823E20 VA: 0x7823E20
	public void SetOnCompletionCallback(FutureString.Action userCompletionCallback) { }

	// RVA: 0x7823854 Offset: 0x7823854 VA: 0x7823854
	private void SetCompletionData(IntPtr data) { }

	[MonoPInvokeCallback]
	// RVA: 0x782334C Offset: 0x782334C VA: 0x782334C
	private static void SWIG_CompletionDispatcher(int key) { }

	// RVA: 0x78242B0 Offset: 0x78242B0 VA: 0x78242B0
	internal IntPtr SWIG_OnCompletion(FutureString.SWIG_CompletionDelegate cs_callback, int cs_key) { }

	// RVA: 0x7824420 Offset: 0x7824420 VA: 0x7824420
	public static void SWIG_FreeCompletionData(IntPtr data) { }

	// RVA: 0x78245C4 Offset: 0x78245C4 VA: 0x78245C4
	public string GetResult() { }

	// RVA: 0x782475C Offset: 0x782475C VA: 0x782475C
	private static void .cctor() { }
}

// Dll : Firebase.App.dll
// Namespace: 
public sealed class Action : MulticastDelegate // TypeDefIndex: 44190
{

	// Methods

	// RVA: 0x7823D80 Offset: 0x7823D80 VA: 0x7823D80
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7824840 Offset: 0x7824840 VA: 0x7824840 Slot: 13
	public virtual void Invoke();
}

// Dll : Firebase.App.dll
// Namespace: 
internal sealed class SWIG_CompletionDelegate : MulticastDelegate // TypeDefIndex: 44191
{

	// Methods

	// RVA: 0x782420C Offset: 0x782420C VA: 0x782420C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x78248C4 Offset: 0x78248C4 VA: 0x78248C4 Slot: 13
	public virtual void Invoke(int index);
}

// Dll : Firebase.App.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 44192
{

	// Fields
	public FutureString fu; // 0x10
	public TaskCompletionSource<string> tcs; // 0x18

	// Methods

	// RVA: 0x7823D78 Offset: 0x7823D78 VA: 0x7823D78
	public void .ctor() { }

	// RVA: 0x78248D8 Offset: 0x78248D8 VA: 0x78248D8
	internal void <GetTask>b__0() { }
}
