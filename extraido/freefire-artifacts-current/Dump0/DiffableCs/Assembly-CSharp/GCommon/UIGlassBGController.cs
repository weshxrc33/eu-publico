// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIGlassBGController : MonoBehaviour // TypeDefIndex: 38621
{

	// Fields
	public UITexture Glass; // 0x20
	public UISprite Black; // 0x28
	public bool ShowBlackBG; // 0x30

	// Methods

	// RVA: 0x70EAD0C Offset: 0x70EAD0C VA: 0x70EAD0C
	private void Start() { }

	// RVA: 0x70EAE78 Offset: 0x70EAE78 VA: 0x70EAE78
	public void SetDepth(int depth) { }

	// RVA: 0x70EAF70 Offset: 0x70EAF70 VA: 0x70EAF70
	public void SetBlackAlpha(float alpha) { }

	// RVA: 0x70EB04C Offset: 0x70EB04C VA: 0x70EB04C
	public void SetBlackDepth(int depth) { }

	// RVA: 0x70EB10C Offset: 0x70EB10C VA: 0x70EB10C
	public void SetGlassColor(Color color) { }

	[IteratorStateMachine]
	// RVA: 0x70EB240 Offset: 0x70EB240 VA: 0x70EB240
	private IEnumerator WaitToSetGlassColor(Color color) { }

	// RVA: 0x70EB30C Offset: 0x70EB30C VA: 0x70EB30C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitToSetGlassColor>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38620
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGlassBGController <>4__this; // 0x20
	public Color color; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x70EB2E0 Offset: 0x70EB2E0 VA: 0x70EB2E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x70EB314 Offset: 0x70EB314 VA: 0x70EB314 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x70EB318 Offset: 0x70EB318 VA: 0x70EB318 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x70EB474 Offset: 0x70EB474 VA: 0x70EB474 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x70EB47C Offset: 0x70EB47C VA: 0x70EB47C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x70EB4BC Offset: 0x70EB4BC VA: 0x70EB4BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
