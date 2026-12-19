// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIForceTutorialSkillIntroduceController : UIPopupWindowController // TypeDefIndex: 20471
{

	// Fields
	private float m_UIExistTime; // 0xF0
	private float m_TimeScale; // 0xF4
	private UIForceTutorialSkillIntroduceView m_View; // 0xF8
	private Action<bool, float> m_StartCallBack; // 0x100
	private Action<uint> m_CloseCallBack; // 0x108
	private FKKLCDOFBID m_ForcetutorialSkillCameraType; // 0x110
	private Coroutine m_AnimSequenceCoroutine; // 0x118

	// Methods

	// RVA: 0x30AF890 Offset: 0x30AF890 VA: 0x30AF890
	public static ResourceID GetResourceID() { }

	// RVA: 0x30AF944 Offset: 0x30AF944 VA: 0x30AF944 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30AFB38 Offset: 0x30AFB38 VA: 0x30AFB38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x30AFB9C Offset: 0x30AFB9C VA: 0x30AFB9C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x30AFC30 Offset: 0x30AFC30 VA: 0x30AFC30 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x30AFC94 Offset: 0x30AFC94 VA: 0x30AFC94
	private void SetSkillLabel(FKKLCDOFBID type) { }

	// RVA: 0x30AFFD4 Offset: 0x30AFFD4 VA: 0x30AFFD4
	private void SetCDN(FKKLCDOFBID type) { }

	// RVA: 0x30B00E0 Offset: 0x30B00E0 VA: 0x30B00E0
	public void SetViewData(FKKLCDOFBID type, Action<bool, float> startCallBack, Action<uint> closeCallBack, float existTime, float timeScale) { }

	// RVA: 0x30B02B4 Offset: 0x30B02B4 VA: 0x30B02B4
	public void SetViewDataWithPause(FKKLCDOFBID type, Action<bool, float> startCallBack, Action<uint> closeCallBack, float existTime, float timeScale) { }

	[IteratorStateMachine]
	// RVA: 0x30B0204 Offset: 0x30B0204 VA: 0x30B0204
	private IEnumerator AnimationSequenceNoPause() { }

	[IteratorStateMachine]
	// RVA: 0x30B03F4 Offset: 0x30B03F4 VA: 0x30B03F4
	private IEnumerator AnimatorSequenceWithPause() { }

	// RVA: 0x30B04FC Offset: 0x30B04FC VA: 0x30B04FC
	public void .ctor() { }

	// RVA: 0x30B050C Offset: 0x30B050C VA: 0x30B050C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30B0514 Offset: 0x30B0514 VA: 0x30B0514
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x30B051C Offset: 0x30B051C VA: 0x30B051C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x30B0524 Offset: 0x30B0524 VA: 0x30B0524
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AnimationSequenceNoPause>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20469
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIForceTutorialSkillIntroduceController <>4__this; // 0x20
	private float <animOutTime>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x30B04A4 Offset: 0x30B04A4 VA: 0x30B04A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x30B052C Offset: 0x30B052C VA: 0x30B052C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x30B0530 Offset: 0x30B0530 VA: 0x30B0530 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30B07B4 Offset: 0x30B07B4 VA: 0x30B07B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30B07BC Offset: 0x30B07BC VA: 0x30B07BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x30B07FC Offset: 0x30B07FC VA: 0x30B07FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AnimatorSequenceWithPause>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20470
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIForceTutorialSkillIntroduceController <>4__this; // 0x20
	private float <animOutTime>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x30B04D0 Offset: 0x30B04D0 VA: 0x30B04D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x30B0804 Offset: 0x30B0804 VA: 0x30B0804 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x30B0808 Offset: 0x30B0808 VA: 0x30B0808 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30B0AB4 Offset: 0x30B0AB4 VA: 0x30B0AB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30B0ABC Offset: 0x30B0ABC VA: 0x30B0ABC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x30B0AFC Offset: 0x30B0AFC VA: 0x30B0AFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
