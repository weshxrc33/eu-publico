// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIZombiePlusGameScene : UIInGameScene, IAIHPRecycler // TypeDefIndex: 27769
{

	// Fields
	private UIHudBigHintController m_BigHintController; // 0x1160
	private Dictionary<HMGPJFPFGNN, UIBaseController> m_AIHPControllers; // 0x1168

	// Methods

	// RVA: 0x4F5DE94 Offset: 0x4F5DE94 VA: 0x4F5DE94 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F5E058 Offset: 0x4F5E058 VA: 0x4F5E058 Slot: 13
	protected override void OnDestory() { }

	[IteratorStateMachine]
	// RVA: 0x4F5E21C Offset: 0x4F5E21C VA: 0x4F5E21C Slot: 25
	public override IEnumerator OpenHud() { }

	// RVA: 0x4F5E2F8 Offset: 0x4F5E2F8 VA: 0x4F5E2F8 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4F5E3C0 Offset: 0x4F5E3C0 VA: 0x4F5E3C0
	public void OnOpenBigHintTips(string message, float duration) { }

	// RVA: 0x4F5E534 Offset: 0x4F5E534 VA: 0x4F5E534
	private void OnAIHPChanged(AiHpChangedContext ctx) { }

	// RVA: 0x4F5E7DC Offset: 0x4F5E7DC VA: 0x4F5E7DC Slot: 89
	public void RecycleAIHPHud(HMGPJFPFGNN id) { }

	// RVA: 0x4F5EA0C Offset: 0x4F5EA0C VA: 0x4F5EA0C
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4F5EAC8 Offset: 0x4F5EAC8 VA: 0x4F5EAC8
	private IEnumerator <>n__0() { }

	// RVA: 0x4F5EAD0 Offset: 0x4F5EAD0 VA: 0x4F5EAD0
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F5EAD8 Offset: 0x4F5EAD8 VA: 0x4F5EAD8
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F5EAE0 Offset: 0x4F5EAE0 VA: 0x4F5EAE0
	public IEnumerator <>iFixBaseProxy_OpenHud() { }

	// RVA: 0x4F5EAE8 Offset: 0x4F5EAE8 VA: 0x4F5EAE8
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27768
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIZombiePlusGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F5E2CC Offset: 0x4F5E2CC VA: 0x4F5E2CC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F5EAF0 Offset: 0x4F5EAF0 VA: 0x4F5EAF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F5EAF4 Offset: 0x4F5EAF4 VA: 0x4F5EAF4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F5EC80 Offset: 0x4F5EC80 VA: 0x4F5EC80 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F5EC88 Offset: 0x4F5EC88 VA: 0x4F5EC88 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F5ECC8 Offset: 0x4F5ECC8 VA: 0x4F5ECC8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
