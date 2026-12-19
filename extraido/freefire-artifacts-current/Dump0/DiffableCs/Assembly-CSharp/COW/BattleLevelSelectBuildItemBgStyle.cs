// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BattleLevelSelectBuildItemBgStyle : MonoBehaviour // TypeDefIndex: 16228
{

	// Fields
	public UISprite TopBg; // 0x20
	public UISprite TextureTopBg; // 0x28
	public AnimationCurve TopBgHeightCurve; // 0x30
	public AnimationCurve TextureTopBgPositionYCurve; // 0x38
	public AnimationCurve TextureTopBgFillAmountCurve; // 0x40
	private bool m_ComponentBind; // 0x48
	private bool m_AllCurvesReady; // 0x49
	private float m_Value; // 0x4C
	private float m_Duration; // 0x50
	private Coroutine m_CustomTweenCoroutine; // 0x58

	// Methods

	// RVA: 0x1C8EA94 Offset: 0x1C8EA94 VA: 0x1C8EA94
	private void Awake() { }

	// RVA: 0x1C8EBC8 Offset: 0x1C8EBC8 VA: 0x1C8EBC8
	private void CalculateCurveLength() { }

	[IteratorStateMachine]
	// RVA: 0x1C8EDB8 Offset: 0x1C8EDB8 VA: 0x1C8EDB8
	private IEnumerator PlayCustomTweenForward() { }

	[IteratorStateMachine]
	// RVA: 0x1C8EE8C Offset: 0x1C8EE8C VA: 0x1C8EE8C
	private IEnumerator PlayCustomTweenReverse() { }

	// RVA: 0x1C8EF60 Offset: 0x1C8EF60 VA: 0x1C8EF60
	private void TryStopCustomTweenCoroutine() { }

	// RVA: 0x1C8EFE4 Offset: 0x1C8EFE4 VA: 0x1C8EFE4
	public void Play(bool forward) { }

	// RVA: 0x1C8F188 Offset: 0x1C8F188 VA: 0x1C8F188
	public void SetToBeginning() { }

	// RVA: 0x1C8F3AC Offset: 0x1C8F3AC VA: 0x1C8F3AC
	public void SetToEnd() { }

	// RVA: 0x1C8F5D0 Offset: 0x1C8F5D0 VA: 0x1C8F5D0
	public void SetTo(bool forward) { }

	// RVA: 0x1C8F640 Offset: 0x1C8F640 VA: 0x1C8F640
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayCustomTweenForward>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16226
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BattleLevelSelectBuildItemBgStyle <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C8EE60 Offset: 0x1C8EE60 VA: 0x1C8EE60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C8F654 Offset: 0x1C8F654 VA: 0x1C8F654 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C8F658 Offset: 0x1C8F658 VA: 0x1C8F658 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C8F86C Offset: 0x1C8F86C VA: 0x1C8F86C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C8F874 Offset: 0x1C8F874 VA: 0x1C8F874 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C8F8B4 Offset: 0x1C8F8B4 VA: 0x1C8F8B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayCustomTweenReverse>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16227
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BattleLevelSelectBuildItemBgStyle <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C8EF34 Offset: 0x1C8EF34 VA: 0x1C8EF34
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C8F8BC Offset: 0x1C8F8BC VA: 0x1C8F8BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C8F8C0 Offset: 0x1C8F8C0 VA: 0x1C8F8C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C8FAE8 Offset: 0x1C8FAE8 VA: 0x1C8FAE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C8FAF0 Offset: 0x1C8FAF0 VA: 0x1C8FAF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C8FB30 Offset: 0x1C8FB30 VA: 0x1C8FB30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
