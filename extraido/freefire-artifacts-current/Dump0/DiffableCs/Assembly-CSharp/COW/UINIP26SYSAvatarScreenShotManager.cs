// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINIP26SYSAvatarScreenShotManager // TypeDefIndex: 15166
{

	// Fields
	private UINIP26SYSAvatarScreenShot m_ActiveScreenShot; // 0x10
	private int width; // 0x18
	private int height; // 0x1C
	[CompilerGenerated]
	private bool <CameraShoting>k__BackingField; // 0x20

	// Properties
	internal bool CameraShoting { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1898048 Offset: 0x1898048 VA: 0x1898048
	internal bool get_CameraShoting() { }

	[CompilerGenerated]
	// RVA: 0x1898050 Offset: 0x1898050 VA: 0x1898050
	private void set_CameraShoting(bool value) { }

	// RVA: 0x1898058 Offset: 0x1898058 VA: 0x1898058
	public void .ctor(int width, int height) { }

	// RVA: 0x1898094 Offset: 0x1898094 VA: 0x1898094
	public void Destroy() { }

	[IteratorStateMachine]
	// RVA: 0x1898254 Offset: 0x1898254 VA: 0x1898254
	public IEnumerator ScreenShot(UINIP26SYSAvatarData avatar, Action<Texture2D> callback, float time) { }

	// RVA: 0x189837C Offset: 0x189837C VA: 0x189837C
	internal void OnScreenShotCompleted(UINIP26SYSAvatarScreenShot screenshot) { }

	// RVA: 0x18983FC Offset: 0x18983FC VA: 0x18983FC
	private UINIP26SYSAvatarScreenShot CreateScreenShotData() { }

	// RVA: 0x18991D8 Offset: 0x18991D8 VA: 0x18991D8
	internal void SetCameraShotStatus(bool result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScreenShot>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15165
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINIP26SYSAvatarScreenShotManager <>4__this; // 0x20
	public UINIP26SYSAvatarData avatar; // 0x28
	public Action<Texture2D> callback; // 0x30
	public float time; // 0x38
	private UINIP26SYSAvatarScreenShot <screenshot>5__2; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1898350 Offset: 0x1898350 VA: 0x1898350
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1899238 Offset: 0x1899238 VA: 0x1899238 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x189923C Offset: 0x189923C VA: 0x189923C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1899464 Offset: 0x1899464 VA: 0x1899464 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x189946C Offset: 0x189946C VA: 0x189946C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x18994AC Offset: 0x18994AC VA: 0x18994AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
