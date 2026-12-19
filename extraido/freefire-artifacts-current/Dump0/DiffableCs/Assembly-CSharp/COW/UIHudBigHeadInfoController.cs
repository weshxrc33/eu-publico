// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBigHeadInfoController : UIBaseController // TypeDefIndex: 21137
{

	// Fields
	private UIHudBigHeadInfoView m_View; // 0xB0
	private StringBuilder m_TimeString; // 0xB8
	private StringBuilder m_ScoreString; // 0xC0
	private int m_TotalScore; // 0xC8
	private int m_TotalTime; // 0xCC
	private int m_Secs; // 0xD0

	// Properties
	private int CurrentScore { get; }

	// Methods

	// RVA: 0x3406FDC Offset: 0x3406FDC VA: 0x3406FDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3407088 Offset: 0x3407088 VA: 0x3407088 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3407818 Offset: 0x3407818 VA: 0x3407818 Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x3407888 Offset: 0x3407888 VA: 0x3407888
	private IEnumerator WaitAndShowTutorial() { }

	// RVA: 0x3407964 Offset: 0x3407964 VA: 0x3407964 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3407B28 Offset: 0x3407B28 VA: 0x3407B28
	private void OnScoreChange(PlayerScoreChangedContext ctx) { }

	// RVA: 0x3407CAC Offset: 0x3407CAC VA: 0x3407CAC
	private void OnLeadingScoreChange(int score) { }

	// RVA: 0x3407D4C Offset: 0x3407D4C VA: 0x3407D4C
	private void Update() { }

	// RVA: 0x340741C Offset: 0x340741C VA: 0x340741C
	private void UpdateTime() { }

	// RVA: 0x3407728 Offset: 0x3407728 VA: 0x3407728
	private void UpdateScore(int score) { }

	// RVA: 0x3407608 Offset: 0x3407608 VA: 0x3407608
	private int get_CurrentScore() { }

	// RVA: 0x3407E34 Offset: 0x3407E34 VA: 0x3407E34
	public void .ctor() { }

	// RVA: 0x3407EBC Offset: 0x3407EBC VA: 0x3407EBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3407EC4 Offset: 0x3407EC4 VA: 0x3407EC4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3407ECC Offset: 0x3407ECC VA: 0x3407ECC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitAndShowTutorial>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21136
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBigHeadInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3407938 Offset: 0x3407938 VA: 0x3407938
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3407ED4 Offset: 0x3407ED4 VA: 0x3407ED4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3407ED8 Offset: 0x3407ED8 VA: 0x3407ED8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3408004 Offset: 0x3408004 VA: 0x3408004 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x340800C Offset: 0x340800C VA: 0x340800C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x340804C Offset: 0x340804C VA: 0x340804C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
