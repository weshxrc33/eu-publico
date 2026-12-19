// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_CSRoundResultController : UIHUDUGC_InternalHudController // TypeDefIndex: 19575
{

	// Fields
	private UIHUDUGC_CSRoundResultView m_View; // 0xC8
	private UGCCSRoundResultHudRepItem m_RepItem; // 0xD0
	private UGCEntityRepItem m_EntityRepItem; // 0xD8

	// Methods

	// RVA: 0x2C43DD0 Offset: 0x2C43DD0 VA: 0x2C43DD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C43E7C Offset: 0x2C43E7C VA: 0x2C43E7C Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C44194 Offset: 0x2C44194 VA: 0x2C44194 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C44248 Offset: 0x2C44248 VA: 0x2C44248 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C445D0 Offset: 0x2C445D0 VA: 0x2C445D0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2C443D8 Offset: 0x2C443D8 VA: 0x2C443D8
	private void ResetUI() { }

	[IteratorStateMachine]
	// RVA: 0x2C44668 Offset: 0x2C44668 VA: 0x2C44668
	private IEnumerator DelayHide(float seconds) { }

	[IteratorStateMachine]
	// RVA: 0x2C4475C Offset: 0x2C4475C VA: 0x2C4475C
	private IEnumerator DelayShowScore(float waitSeconds, GameObject[] objs) { }

	// RVA: 0x2C44864 Offset: 0x2C44864 VA: 0x2C44864
	private void OnActiveSelfChanged(bool value) { }

	// RVA: 0x2C44A2C Offset: 0x2C44A2C VA: 0x2C44A2C
	private void OnLeftColorChanged(int value) { }

	// RVA: 0x2C44AC4 Offset: 0x2C44AC4 VA: 0x2C44AC4
	private void OnRightColorChanged(int value) { }

	// RVA: 0x2C44B5C Offset: 0x2C44B5C VA: 0x2C44B5C
	private void OnLeftScoreChanged(string value) { }

	// RVA: 0x2C44D60 Offset: 0x2C44D60 VA: 0x2C44D60
	private void OnRightScoreChanged(string value) { }

	// RVA: 0x2C44F64 Offset: 0x2C44F64 VA: 0x2C44F64
	private void OnLeftScoreAfterChanged(string value) { }

	// RVA: 0x2C44FE0 Offset: 0x2C44FE0 VA: 0x2C44FE0
	private void OnRightScoreAfterChanged(string value) { }

	// RVA: 0x2C4505C Offset: 0x2C4505C VA: 0x2C4505C
	public void .ctor() { }

	// RVA: 0x2C45064 Offset: 0x2C45064 VA: 0x2C45064
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C4506C Offset: 0x2C4506C VA: 0x2C4506C
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2C45074 Offset: 0x2C45074 VA: 0x2C45074
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C4507C Offset: 0x2C4507C VA: 0x2C4507C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHide>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19573
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	public UIHUDUGC_CSRoundResultController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2C44730 Offset: 0x2C44730 VA: 0x2C44730
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2C45084 Offset: 0x2C45084 VA: 0x2C45084 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2C45088 Offset: 0x2C45088 VA: 0x2C45088 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2C45154 Offset: 0x2C45154 VA: 0x2C45154 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2C4515C Offset: 0x2C4515C VA: 0x2C4515C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2C4519C Offset: 0x2C4519C VA: 0x2C4519C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowScore>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19574
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float waitSeconds; // 0x20
	public GameObject[] objs; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2C44838 Offset: 0x2C44838 VA: 0x2C44838
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2C451A4 Offset: 0x2C451A4 VA: 0x2C451A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2C451A8 Offset: 0x2C451A8 VA: 0x2C451A8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2C452A0 Offset: 0x2C452A0 VA: 0x2C452A0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2C452A8 Offset: 0x2C452A8 VA: 0x2C452A8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2C452E8 Offset: 0x2C452E8 VA: 0x2C452E8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
