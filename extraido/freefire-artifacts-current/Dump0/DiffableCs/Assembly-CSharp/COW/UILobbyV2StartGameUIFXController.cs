// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2StartGameUIFXController : MonoBehaviour // TypeDefIndex: 17582
{

	// Fields
	public Animation StartGameUIFX; // 0x20
	public GameObject FlyUIFX; // 0x28
	public int DelayFrame; // 0x30
	private UILobbyV2StartGameUIFXController.EAnimationType m_AnimationType; // 0x34

	// Methods

	[IDTag(1)]
	// RVA: 0x235E550 Offset: 0x235E550 VA: 0x235E550
	public void PlayUIFX(UILobbyV2StartGameUIFXController.EAnimationType type) { }

	[IteratorStateMachine]
	// RVA: 0x235E8BC Offset: 0x235E8BC VA: 0x235E8BC
	private IEnumerator PlayUIFXCoroutine() { }

	[IDTag(0)]
	// RVA: 0x235E700 Offset: 0x235E700 VA: 0x235E700
	private void PlayUIFX() { }

	// RVA: 0x235E998 Offset: 0x235E998 VA: 0x235E998
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAnimationType // TypeDefIndex: 17580
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2StartGameUIFXController.EAnimationType UIFX_UILobbyV2StartGame_1 = 0;
	public const UILobbyV2StartGameUIFXController.EAnimationType UIFX_UILobbyV2StartGame_2 = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayUIFXCoroutine>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17581
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2StartGameUIFXController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x235E96C Offset: 0x235E96C VA: 0x235E96C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x235E9A0 Offset: 0x235E9A0 VA: 0x235E9A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x235E9A4 Offset: 0x235E9A4 VA: 0x235E9A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x235EA38 Offset: 0x235EA38 VA: 0x235EA38 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x235EA40 Offset: 0x235EA40 VA: 0x235EA40 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x235EA80 Offset: 0x235EA80 VA: 0x235EA80 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
