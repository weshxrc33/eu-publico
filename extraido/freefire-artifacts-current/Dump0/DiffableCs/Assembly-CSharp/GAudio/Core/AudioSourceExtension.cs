// Dll : Assembly-CSharp.dll
// Namespace: GAudio.Core
[Extension]
public static class AudioSourceExtension // TypeDefIndex: 977
{

	// Methods

	[IteratorStateMachine]
	[Extension]
	// RVA: 0x16C62AC Offset: 0x16C62AC VA: 0x16C62AC
	public static IEnumerator Play(AudioSource source, float fadeTime, Action onFadeEnd) { }

	[IteratorStateMachine]
	// RVA: 0x16C6374 Offset: 0x16C6374 VA: 0x16C6374
	public static IEnumerator Stop(AudioSource source, float fadeTime, Action onFadeEnd) { }

	[Extension]
	[IteratorStateMachine]
	// RVA: 0x16C643C Offset: 0x16C643C VA: 0x16C643C
	public static IEnumerator Pause(AudioSource source, float fadeTime, Action onFadeEnd) { }

	[Extension]
	[IteratorStateMachine]
	// RVA: 0x16C6504 Offset: 0x16C6504 VA: 0x16C6504
	public static IEnumerator Resume(AudioSource source, float fadeTime, Action onFadeEnd) { }

	[IteratorStateMachine]
	// RVA: 0x16C65CC Offset: 0x16C65CC VA: 0x16C65CC
	public static IEnumerator SetVolume(AudioSource source, float targetVolume, float fadeTime) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Pause>d__2 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 972
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioSource source; // 0x20
	public float fadeTime; // 0x28
	public Action onFadeEnd; // 0x30
	private float <initialVolume>5__2; // 0x38
	private float <elapsedTime>5__3; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16C64D8 Offset: 0x16C64D8 VA: 0x16C64D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16C6684 Offset: 0x16C6684 VA: 0x16C6684 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16C6688 Offset: 0x16C6688 VA: 0x16C6688 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16C6878 Offset: 0x16C6878 VA: 0x16C6878 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16C6880 Offset: 0x16C6880 VA: 0x16C6880 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16C68C0 Offset: 0x16C68C0 VA: 0x16C68C0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Play>d__0 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 973
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioSource source; // 0x20
	public float fadeTime; // 0x28
	public Action onFadeEnd; // 0x30
	private float <targetVolume>5__2; // 0x38
	private float <elapsedTime>5__3; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16C6348 Offset: 0x16C6348 VA: 0x16C6348
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16C68C8 Offset: 0x16C68C8 VA: 0x16C68C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16C68CC Offset: 0x16C68CC VA: 0x16C68CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16C6AE4 Offset: 0x16C6AE4 VA: 0x16C6AE4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16C6AEC Offset: 0x16C6AEC VA: 0x16C6AEC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16C6B2C Offset: 0x16C6B2C VA: 0x16C6B2C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Resume>d__3 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 974
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioSource source; // 0x20
	public float fadeTime; // 0x28
	public Action onFadeEnd; // 0x30
	private float <targetVolume>5__2; // 0x38
	private float <elapsedTime>5__3; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16C65A0 Offset: 0x16C65A0 VA: 0x16C65A0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16C6B34 Offset: 0x16C6B34 VA: 0x16C6B34 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16C6B38 Offset: 0x16C6B38 VA: 0x16C6B38 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16C6D5C Offset: 0x16C6D5C VA: 0x16C6D5C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16C6D64 Offset: 0x16C6D64 VA: 0x16C6D64 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16C6DA4 Offset: 0x16C6DA4 VA: 0x16C6DA4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetVolume>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 975
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioSource source; // 0x20
	public float targetVolume; // 0x28
	public float fadeTime; // 0x2C
	private float <sourceVolume>5__2; // 0x30
	private float <elapsedTime>5__3; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16C6658 Offset: 0x16C6658 VA: 0x16C6658
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16C6DAC Offset: 0x16C6DAC VA: 0x16C6DAC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16C6DB0 Offset: 0x16C6DB0 VA: 0x16C6DB0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16C6F7C Offset: 0x16C6F7C VA: 0x16C6F7C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16C6F84 Offset: 0x16C6F84 VA: 0x16C6F84 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16C6FC4 Offset: 0x16C6FC4 VA: 0x16C6FC4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Stop>d__1 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 976
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioSource source; // 0x20
	public float fadeTime; // 0x28
	public Action onFadeEnd; // 0x30
	private float <initialVolume>5__2; // 0x38
	private float <elapsedTime>5__3; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16C6410 Offset: 0x16C6410 VA: 0x16C6410
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16C6FCC Offset: 0x16C6FCC VA: 0x16C6FCC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16C6FD0 Offset: 0x16C6FD0 VA: 0x16C6FD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16C71C0 Offset: 0x16C71C0 VA: 0x16C71C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16C71C8 Offset: 0x16C71C8 VA: 0x16C71C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16C7208 Offset: 0x16C7208 VA: 0x16C7208 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
