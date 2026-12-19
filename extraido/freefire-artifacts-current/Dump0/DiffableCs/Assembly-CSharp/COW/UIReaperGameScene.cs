// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIReaperGameScene : UIInGameScene // TypeDefIndex: 27725
{

	// Fields
	private UIHudReaperProgressBarController m_ScoreProgressBar; // 0x1160
	private UIHudReaperTransformController m_ReaperTransformBtn; // 0x1168
	private UIHudReaperHPBarController m_ReaperHPBar; // 0x1170

	// Methods

	// RVA: 0x4F0E3AC Offset: 0x4F0E3AC VA: 0x4F0E3AC Slot: 12
	protected override void OnInit() { }

	[IteratorStateMachine]
	// RVA: 0x4F0E410 Offset: 0x4F0E410 VA: 0x4F0E410 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F0E4EC Offset: 0x4F0E4EC VA: 0x4F0E4EC Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F0E638 Offset: 0x4F0E638 VA: 0x4F0E638 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4F0E784 Offset: 0x4F0E784 VA: 0x4F0E784
	public void OnEnterPregame() { }

	// RVA: 0x4F0EA60 Offset: 0x4F0EA60 VA: 0x4F0EA60
	public void OnEnterFight() { }

	// RVA: 0x4F0EEC0 Offset: 0x4F0EEC0 VA: 0x4F0EEC0
	public void OnIntroEnd() { }

	// RVA: 0x4F0EF1C Offset: 0x4F0EF1C VA: 0x4F0EF1C
	public void OnFirstSecondScoreChange() { }

	// RVA: 0x4F0F0EC Offset: 0x4F0F0EC VA: 0x4F0F0EC
	public void OnSoulChange() { }

	// RVA: 0x4F0F154 Offset: 0x4F0F154 VA: 0x4F0F154
	public void OnReaperHPChange(int oldV, int newV) { }

	// RVA: 0x4F0F254 Offset: 0x4F0F254 VA: 0x4F0F254
	public void OnReaperStateChange(bool toReaper = false, bool toNormal = false) { }

	// RVA: 0x4F0ED90 Offset: 0x4F0ED90 VA: 0x4F0ED90
	public void OpenEquipSetSelection() { }

	// RVA: 0x4F0F478 Offset: 0x4F0F478 VA: 0x4F0F478 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4F0F540 Offset: 0x4F0F540 VA: 0x4F0F540
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4F0F5C8 Offset: 0x4F0F5C8 VA: 0x4F0F5C8
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4F0F5D0 Offset: 0x4F0F5D0 VA: 0x4F0F5D0
	private void <OnEnterPregame>b__7_0() { }

	// RVA: 0x4F0F6AC Offset: 0x4F0F6AC VA: 0x4F0F6AC
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x4F0F6B4 Offset: 0x4F0F6B4 VA: 0x4F0F6B4
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F0F6BC Offset: 0x4F0F6BC VA: 0x4F0F6BC
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F0F6C4 Offset: 0x4F0F6C4 VA: 0x4F0F6C4
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F0F6CC Offset: 0x4F0F6CC VA: 0x4F0F6CC
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27724
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIReaperGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F0E4C0 Offset: 0x4F0E4C0 VA: 0x4F0E4C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F0F6D4 Offset: 0x4F0F6D4 VA: 0x4F0F6D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F0F6D8 Offset: 0x4F0F6D8 VA: 0x4F0F6D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F0F93C Offset: 0x4F0F93C VA: 0x4F0F93C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F0F944 Offset: 0x4F0F944 VA: 0x4F0F944 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F0F984 Offset: 0x4F0F984 VA: 0x4F0F984 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
