// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHighlightPhotoDescController : UIBaseController // TypeDefIndex: 21461
{

	// Fields
	private UIHudHighlightPhotoDescView m_View; // 0xB0
	private Vector3 m_NameInitialPos; // 0xB8
	private bool m_HasCachedInitialPos; // 0xC4

	// Methods

	// RVA: 0x35A9218 Offset: 0x35A9218 VA: 0x35A9218
	public static ResourceID GetResourceID() { }

	// RVA: 0x35A92CC Offset: 0x35A92CC VA: 0x35A92CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35A9468 Offset: 0x35A9468 VA: 0x35A9468
	private void CacheInitialPosition() { }

	[IteratorStateMachine]
	// RVA: 0x35A9578 Offset: 0x35A9578 VA: 0x35A9578
	private IEnumerator DelayEnableNumContainer() { }

	// RVA: 0x35A9654 Offset: 0x35A9654 VA: 0x35A9654 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35A96B8 Offset: 0x35A96B8 VA: 0x35A96B8
	public void SetView(AlbumPhotoInfo photoInfo) { }

	// RVA: 0x35A9B64 Offset: 0x35A9B64 VA: 0x35A9B64
	public void SetPos(Vector3 leftPos, Vector3 rightPos, Vector3 bottomPos) { }

	// RVA: 0x35A9CAC Offset: 0x35A9CAC VA: 0x35A9CAC
	public void .ctor() { }

	// RVA: 0x35A9D34 Offset: 0x35A9D34 VA: 0x35A9D34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35A9D3C Offset: 0x35A9D3C VA: 0x35A9D3C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayEnableNumContainer>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21460
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudHighlightPhotoDescController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35A9628 Offset: 0x35A9628 VA: 0x35A9628
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35A9D44 Offset: 0x35A9D44 VA: 0x35A9D44 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35A9D48 Offset: 0x35A9D48 VA: 0x35A9D48 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35A9DDC Offset: 0x35A9DDC VA: 0x35A9DDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35A9DE4 Offset: 0x35A9DE4 VA: 0x35A9DE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35A9E24 Offset: 0x35A9E24 VA: 0x35A9E24 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
