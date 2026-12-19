// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILadderPlayerFullScreenAnimation : MonoBehaviour // TypeDefIndex: 17937
{

	// Fields
	private Animation m_FullScreenAnimationContainer; // 0x20
	private string ANIMATION_RANK_GREATE_UP; // 0x28
	private bool isBr; // 0x30
	private GameObject aniGo; // 0x38
	public UILadderPlayerFullScreenAnimation.PlayNextAni OnPlayNextAni; // 0x40
	public bool beginNext; // 0x48
	public float NextAniStartTime; // 0x4C
	public float TimePlayCrossModeAnim; // 0x50
	public Action PlayCrossModeAnim; // 0x58
	public bool IsPlayCrossModeAnim; // 0x60
	private UILadderAnimationParam animationParam; // 0x68

	// Methods

	// RVA: 0x24F7048 Offset: 0x24F7048 VA: 0x24F7048
	public void InstantiatePrefabAni(Transform aniTrans, ResourceID resID, string clipName, int depth) { }

	// RVA: 0x24F72D4 Offset: 0x24F72D4 VA: 0x24F72D4
	public void InitAniParam(string beforeRankName, string afterRankName, ResourceID beforeRankIcon, ResourceID afterRankIcon, bool isBr = true) { }

	[IteratorStateMachine]
	// RVA: 0x24F7488 Offset: 0x24F7488 VA: 0x24F7488
	public IEnumerator PlayerFullScreenAnimation() { }

	// RVA: 0x24F7564 Offset: 0x24F7564 VA: 0x24F7564
	private void Update() { }

	// RVA: 0x24F75C0 Offset: 0x24F75C0 VA: 0x24F75C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PlayNextAni : MulticastDelegate // TypeDefIndex: 17935
{

	// Methods

	// RVA: 0x24F7690 Offset: 0x24F7690 VA: 0x24F7690
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x24F7730 Offset: 0x24F7730 VA: 0x24F7730 Slot: 13
	public virtual void Invoke();

	// RVA: 0x24F7744 Offset: 0x24F7744 VA: 0x24F7744 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x24F779C Offset: 0x24F779C VA: 0x24F779C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayerFullScreenAnimation>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17936
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILadderPlayerFullScreenAnimation <>4__this; // 0x20
	private float <aniamtionTime>5__2; // 0x28
	private AnimationClip <clip>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24F7538 Offset: 0x24F7538 VA: 0x24F7538
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24F77A8 Offset: 0x24F77A8 VA: 0x24F77A8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24F77AC Offset: 0x24F77AC VA: 0x24F77AC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24F7B0C Offset: 0x24F7B0C VA: 0x24F7B0C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24F7B14 Offset: 0x24F7B14 VA: 0x24F7B14 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24F7B54 Offset: 0x24F7B54 VA: 0x24F7B54 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
