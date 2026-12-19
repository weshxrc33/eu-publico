// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMatchEndShowTimeControllerBase : UIBaseController // TypeDefIndex: 21643
{

	// Fields
	protected Action m_callBack; // 0xB0
	protected float m_timeShowing; // 0xB8
	protected int m_lastShowTime; // 0xBC
	protected const string showFormat = "({0}s)";
	protected UILabel m_TimeLabel; // 0xC0
	protected VisualInstanceHolder m_CSPeakBooyahVFX; // 0xC8
	private uint m_PlayCSPeakBooyahSoundDelayCallID; // 0xD0

	// Properties
	protected float DurationForEatingChicken { get; }

	// Methods

	// RVA: 0x36DDDAC Offset: 0x36DDDAC VA: 0x36DDDAC
	protected float get_DurationForEatingChicken() { }

	// RVA: 0x36DDECC Offset: 0x36DDECC VA: 0x36DDECC
	public void SetDelayCloseTimeAndShowUI(Action callback, bool showLoserAudio = false, int rank = 0) { }

	// RVA: 0x36DDF74 Offset: 0x36DDF74 VA: 0x36DDF74 Slot: 56
	protected virtual bool NeedPlayGameEndSound() { }

	// RVA: 0x36DDFCC Offset: 0x36DDFCC VA: 0x36DDFCC Slot: 57
	protected virtual void ShowUI(bool showLoserAudio = false, int rank = 0) { }

	[IteratorStateMachine]
	// RVA: 0x36DE718 Offset: 0x36DE718 VA: 0x36DE718
	private IEnumerator ProcessUpdateCloseTime() { }

	// RVA: 0x36DE7EC Offset: 0x36DE7EC VA: 0x36DE7EC Slot: 58
	protected virtual void SendGameEnd() { }

	// RVA: 0x36DE8F0 Offset: 0x36DE8F0 VA: 0x36DE8F0
	public void OnShowResultClick() { }

	// RVA: 0x36DEAC8 Offset: 0x36DEAC8 VA: 0x36DEAC8
	public void HandleMatch() { }

	// RVA: 0x36DEB94 Offset: 0x36DEB94 VA: 0x36DEB94 Slot: 59
	public virtual void OnHandleInvalidTimeMatch() { }

	// RVA: 0x36DEBE8 Offset: 0x36DEBE8 VA: 0x36DEBE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36DECB0 Offset: 0x36DECB0 VA: 0x36DECB0
	public void .ctor() { }

	// RVA: 0x36DED48 Offset: 0x36DED48 VA: 0x36DED48
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21641
{

	// Fields
	public static readonly UIHudMatchEndShowTimeControllerBase.<>c <>9; // 0x0
	public static Action <>9__11_0; // 0x8

	// Methods

	// RVA: 0x36DED50 Offset: 0x36DED50 VA: 0x36DED50
	private static void .cctor() { }

	// RVA: 0x36DEDB4 Offset: 0x36DEDB4 VA: 0x36DEDB4
	public void .ctor() { }

	// RVA: 0x36DEDBC Offset: 0x36DEDBC VA: 0x36DEDBC
	internal void <ShowUI>b__11_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ProcessUpdateCloseTime>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21642
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMatchEndShowTimeControllerBase <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x36DE7C0 Offset: 0x36DE7C0 VA: 0x36DE7C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x36DEEA0 Offset: 0x36DEEA0 VA: 0x36DEEA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x36DEEA4 Offset: 0x36DEEA4 VA: 0x36DEEA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x36DF0CC Offset: 0x36DF0CC VA: 0x36DF0CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x36DF0D4 Offset: 0x36DF0D4 VA: 0x36DF0D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x36DF114 Offset: 0x36DF114 VA: 0x36DF114 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
