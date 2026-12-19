// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudReplayAchievementCtrlController : UIBaseController // TypeDefIndex: 21885
{

	// Fields
	private UIHudReplayAchievementCtrlView m_View; // 0xB0
	private List<uint> m_HighlightStartDelayCallList; // 0xB8
	private List<uint> m_HighlightEndDelayCallList; // 0xC0
	private Coroutine m_TraceKillMomentCoroutine; // 0xC8
	private Vector3 m_TraceKillMomentCameraStartPos; // 0xD0
	private Quaternion m_TraceKillMomentCameraStartRot; // 0xDC
	private Vector3 m_TraceKillMomentCameraEndPos; // 0xEC
	private Quaternion m_TraceKillMomentCameraEndRot; // 0xF8
	private Vector3 m_StartOffset; // 0x108
	private Vector3 m_EndOffset; // 0x114
	private Coroutine m_SmoothTimeScaleCoroutine; // 0x120
	private float m_InitialTimeScale; // 0x128
	private float m_TargetTimeScale; // 0x12C
	private float m_TransitionDuration; // 0x130
	private float m_TransitionStartTime; // 0x134
	private uint m_AceEffectDelayCall; // 0x138
	private float m_AceEffectShowTime; // 0x13C
	private bool m_HasInitCurve; // 0x140
	private float m_TraceKillMomentDuration; // 0x144
	private float m_CurveLastFrameTime; // 0x148
	private bool m_StartPlayKillEffectAnim; // 0x14C
	private float m_AnimationStartTime; // 0x150
	private int m_CurrentShowPeriodIndex; // 0x154
	private float m_HighlightDefaultShakeTime; // 0x158
	private float m_HighlightDefaultShakeX; // 0x15C
	private float m_HighlightDefaultShakeY; // 0x160
	private uint m_KillCountInAceRound; // 0x164
	private uint m_CurrentAceRound; // 0x168

	// Methods

	// RVA: 0x3832C10 Offset: 0x3832C10 VA: 0x3832C10
	public static ResourceID GetResourceID() { }

	// RVA: 0x3832CBC Offset: 0x3832CBC VA: 0x3832CBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3832F24 Offset: 0x3832F24 VA: 0x3832F24 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38331F0 Offset: 0x38331F0 VA: 0x38331F0
	private bool IsCsAceLastPeriod(ReplayHighlightEvent evt, int index) { }

	// RVA: 0x38333D8 Offset: 0x38333D8 VA: 0x38333D8
	private void RefreshHighlightEffect(ReplayHighlightEvent evt, int index) { }

	// RVA: 0x3834644 Offset: 0x3834644 VA: 0x3834644
	private void Update() { }

	// RVA: 0x383480C Offset: 0x383480C VA: 0x383480C
	private void OnApplicationPause(bool paused) { }

	// RVA: 0x3833E84 Offset: 0x3833E84 VA: 0x3833E84
	private void ShowUIEffect(ReplayHighlightEvent evt, int index) { }

	// RVA: 0x3834C78 Offset: 0x3834C78 VA: 0x3834C78
	private void ShowFlashEffect() { }

	// RVA: 0x3834900 Offset: 0x3834900 VA: 0x3834900
	private void ShowKnockDownEffect(int count) { }

	// RVA: 0x3833588 Offset: 0x3833588 VA: 0x3833588
	private bool CanShowCameraEffect(ReplayHighlightEvent evt, int index) { }

	// RVA: 0x3833938 Offset: 0x3833938 VA: 0x3833938
	private void ShowCameraEffect(ReplayHighlightEvent evt, int index) { }

	[IteratorStateMachine]
	// RVA: 0x3834F5C Offset: 0x3834F5C VA: 0x3834F5C
	private IEnumerator TraceKillMoment(ReplayHighlightEvent evt, int index) { }

	// RVA: 0x3835068 Offset: 0x3835068 VA: 0x3835068
	private void OnGotoHighlightCallback(ReplayHighlightEvent ctx) { }

	// RVA: 0x3834DFC Offset: 0x3834DFC VA: 0x3834DFC
	public void SmoothTimeScaleTransition(float startTimeScale, float duration, bool useEaseIn = true) { }

	[IteratorStateMachine]
	// RVA: 0x3835824 Offset: 0x3835824 VA: 0x3835824
	private IEnumerator SmoothTimeScaleCoroutine(bool useEaseIn) { }

	// RVA: 0x3835918 Offset: 0x3835918 VA: 0x3835918
	public void StopSmoothTimeScaleTransition() { }

	// RVA: 0x38359A0 Offset: 0x38359A0 VA: 0x38359A0
	public bool IsSmoothTimeScaleTransitionActive() { }

	// RVA: 0x3835A08 Offset: 0x3835A08 VA: 0x3835A08
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3835B20 Offset: 0x3835B20 VA: 0x3835B20
	private void <ShowFlashEffect>b__36_0() { }

	// RVA: 0x3835B4C Offset: 0x3835B4C VA: 0x3835B4C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3835B54 Offset: 0x3835B54 VA: 0x3835B54
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 21881
{

	// Fields
	public UIHudReplayAchievementCtrlController <>4__this; // 0x10
	public ReplayHighlightEvent evt; // 0x18

	// Methods

	// RVA: 0x3835814 Offset: 0x3835814 VA: 0x3835814
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_1 // TypeDefIndex: 21882
{

	// Fields
	public int currentIndex; // 0x10
	public UIHudReplayAchievementCtrlController.<>c__DisplayClass41_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x383581C Offset: 0x383581C VA: 0x383581C
	public void .ctor() { }

	// RVA: 0x3835B5C Offset: 0x3835B5C VA: 0x3835B5C
	internal void <OnGotoHighlightCallback>b__0() { }

	// RVA: 0x3835BE4 Offset: 0x3835BE4 VA: 0x3835BE4
	internal void <OnGotoHighlightCallback>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SmoothTimeScaleCoroutine>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21883
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudReplayAchievementCtrlController <>4__this; // 0x20
	public bool useEaseIn; // 0x28
	private float <elapsedTime>5__2; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38358EC Offset: 0x38358EC VA: 0x38358EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3835CD8 Offset: 0x3835CD8 VA: 0x3835CD8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3835CDC Offset: 0x3835CDC VA: 0x3835CDC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3835E74 Offset: 0x3835E74 VA: 0x3835E74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3835E7C Offset: 0x3835E7C VA: 0x3835E7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3835EBC Offset: 0x3835EBC VA: 0x3835EBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TraceKillMoment>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21884
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudReplayAchievementCtrlController <>4__this; // 0x20
	public int index; // 0x28
	public ReplayHighlightEvent evt; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x383503C Offset: 0x383503C VA: 0x383503C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3835EC4 Offset: 0x3835EC4 VA: 0x3835EC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3835EC8 Offset: 0x3835EC8 VA: 0x3835EC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3836504 Offset: 0x3836504 VA: 0x3836504 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x383650C Offset: 0x383650C VA: 0x383650C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x383654C Offset: 0x383654C VA: 0x383654C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
