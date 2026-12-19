// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCScreenshotHelper : MonoBehaviour // TypeDefIndex: 38586
{

	// Methods

	// RVA: 0x70CC2D0 Offset: 0x70CC2D0 VA: 0x70CC2D0
	public UGCScreenshotHelper.EErrorCode CaptureScreenshot(string fileName) { }

	[IteratorStateMachine]
	// RVA: 0x70CC524 Offset: 0x70CC524 VA: 0x70CC524
	private IEnumerator CaptureRoutine(string baseName) { }

	// RVA: 0x70CC624 Offset: 0x70CC624 VA: 0x70CC624
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EErrorCode // TypeDefIndex: 38584
{

	// Fields
	public int value__; // 0x0
	public const UGCScreenshotHelper.EErrorCode SUCCESS = 0;
	public const UGCScreenshotHelper.EErrorCode FILE_NAME_EMPTY = -1;
	public const UGCScreenshotHelper.EErrorCode FILE_NAME_INVALID = -2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureRoutine>d__2 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38585
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string baseName; // 0x20
	public UGCScreenshotHelper <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x70CC5F8 Offset: 0x70CC5F8 VA: 0x70CC5F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x70CC62C Offset: 0x70CC62C VA: 0x70CC62C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x70CC630 Offset: 0x70CC630 VA: 0x70CC630 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x70CC920 Offset: 0x70CC920 VA: 0x70CC920 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x70CC928 Offset: 0x70CC928 VA: 0x70CC928 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x70CC968 Offset: 0x70CC968 VA: 0x70CC968 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
