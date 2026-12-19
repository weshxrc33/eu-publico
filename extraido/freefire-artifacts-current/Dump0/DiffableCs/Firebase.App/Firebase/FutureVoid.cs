// Dll : Firebase.App.dll
// Namespace: Firebase
internal class FutureVoid : FutureBase // TypeDefIndex: 44197
{

	// Fields
	private HandleRef swigCPtr; // 0x28
	private static Dictionary<int, FutureVoid.Action> Callbacks; // 0x0
	private static int CallbackIndex; // 0x8
	private static object CallbackLock; // 0x10
	private IntPtr callbackData; // 0x38
	private FutureVoid.SWIG_CompletionDelegate SWIG_CompletionCB; // 0x40

	// Methods

	// RVA: 0x7824E2C Offset: 0x7824E2C VA: 0x7824E2C
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x7824F2C Offset: 0x7824F2C VA: 0x7824F2C Slot: 5
	public override void Dispose(bool disposing) { }

	// RVA: 0x78252C0 Offset: 0x78252C0 VA: 0x78252C0
	public static Task GetTask(FutureVoid fu) { }

	// RVA: 0x7825A5C Offset: 0x7825A5C VA: 0x7825A5C
	private void ThrowIfDisposed() { }

	// RVA: 0x78256E4 Offset: 0x78256E4 VA: 0x78256E4
	public void SetOnCompletionCallback(FutureVoid.Action userCompletionCallback) { }

	// RVA: 0x7825118 Offset: 0x7825118 VA: 0x7825118
	private void SetCompletionData(IntPtr data) { }

	[MonoPInvokeCallback]
	// RVA: 0x7824C10 Offset: 0x7824C10 VA: 0x7824C10
	private static void SWIG_CompletionDispatcher(int key) { }

	// RVA: 0x7825B74 Offset: 0x7825B74 VA: 0x7825B74
	internal IntPtr SWIG_OnCompletion(FutureVoid.SWIG_CompletionDelegate cs_callback, int cs_key) { }

	// RVA: 0x7825CE4 Offset: 0x7825CE4 VA: 0x7825CE4
	public static void SWIG_FreeCompletionData(IntPtr data) { }

	// RVA: 0x7825E88 Offset: 0x7825E88 VA: 0x7825E88
	private static void .cctor() { }
}

// Dll : Firebase.App.dll
// Namespace: 
public sealed class Action : MulticastDelegate // TypeDefIndex: 44194
{

	// Methods

	// RVA: 0x7825644 Offset: 0x7825644 VA: 0x7825644
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7825F6C Offset: 0x7825F6C VA: 0x7825F6C Slot: 13
	public virtual void Invoke();
}

// Dll : Firebase.App.dll
// Namespace: 
internal sealed class SWIG_CompletionDelegate : MulticastDelegate // TypeDefIndex: 44195
{

	// Methods

	// RVA: 0x7825AD0 Offset: 0x7825AD0 VA: 0x7825AD0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7825FF0 Offset: 0x7825FF0 VA: 0x7825FF0 Slot: 13
	public virtual void Invoke(int index);
}

// Dll : Firebase.App.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 44196
{

	// Fields
	public FutureVoid fu; // 0x10
	public TaskCompletionSource<int> tcs; // 0x18

	// Methods

	// RVA: 0x782563C Offset: 0x782563C VA: 0x782563C
	public void .ctor() { }

	// RVA: 0x7826004 Offset: 0x7826004 VA: 0x7826004
	internal void <GetTask>b__0() { }
}
