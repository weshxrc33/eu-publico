// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePiggyBankProgressItemController : UIBaseController // TypeDefIndex: 23046
{

	// Fields
	private const float PROGRESS_REACH_FX_LIFETIME = 2;
	private const float UNLOCK_ANIM_TRIGGER_DELAY = 1;
	private const float RECEIVED_FX_LIFETIME = 2;
	private UIPrimePiggyBankProgressItemView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private PiggyBankNodeData m_Data; // 0xC0
	private Coroutine m_UnlockAnim; // 0xC8
	private Coroutine m_ReceivedFx; // 0xD0

	// Properties
	public PiggyBankNodeData Data { get; }

	// Methods

	// RVA: 0x3D92AC0 Offset: 0x3D92AC0 VA: 0x3D92AC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D92B74 Offset: 0x3D92B74 VA: 0x3D92B74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D92F40 Offset: 0x3D92F40 VA: 0x3D92F40 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D8C738 Offset: 0x3D8C738 VA: 0x3D8C738
	public void SetData(PiggyBankNodeData data, bool playUnlockAnim = false) { }

	// RVA: 0x3D92FC4 Offset: 0x3D92FC4 VA: 0x3D92FC4
	private void StopUnlockAnim() { }

	[IteratorStateMachine]
	// RVA: 0x3D93268 Offset: 0x3D93268 VA: 0x3D93268
	private IEnumerator PlayUnlockSequence() { }

	// RVA: 0x3D936F8 Offset: 0x3D936F8 VA: 0x3D936F8
	public PiggyBankNodeData get_Data() { }

	// RVA: 0x3D8DBD8 Offset: 0x3D8DBD8 VA: 0x3D8DBD8
	public void PlayProgressReachFx() { }

	// RVA: 0x3D93318 Offset: 0x3D93318 VA: 0x3D93318
	private void RefreshState() { }

	// RVA: 0x3D93758 Offset: 0x3D93758 VA: 0x3D93758
	private void OnReceiveBtnClick() { }

	// RVA: 0x3D939C4 Offset: 0x3D939C4 VA: 0x3D939C4
	private void PlayReceivedFx() { }

	[IteratorStateMachine]
	// RVA: 0x3D93AC4 Offset: 0x3D93AC4 VA: 0x3D93AC4
	private IEnumerator PlayReceivedFxSequence() { }

	// RVA: 0x3D9312C Offset: 0x3D9312C VA: 0x3D9312C
	private void StopReceivedFx() { }

	// RVA: 0x3D8C87C Offset: 0x3D8C87C VA: 0x3D8C87C
	public void ResetTransientFx() { }

	// RVA: 0x3D93BA0 Offset: 0x3D93BA0 VA: 0x3D93BA0
	private void OnLockedBtnClick() { }

	// RVA: 0x3D93D9C Offset: 0x3D93D9C VA: 0x3D93D9C
	private void OnCannotReceiveBtnClick() { }

	// RVA: 0x3D940FC Offset: 0x3D940FC VA: 0x3D940FC
	public void .ctor() { }

	// RVA: 0x3D94184 Offset: 0x3D94184 VA: 0x3D94184
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D9418C Offset: 0x3D9418C VA: 0x3D9418C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayReceivedFxSequence>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23044
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimePiggyBankProgressItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D93B74 Offset: 0x3D93B74 VA: 0x3D93B74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D94194 Offset: 0x3D94194 VA: 0x3D94194 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D94198 Offset: 0x3D94198 VA: 0x3D94198 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D9430C Offset: 0x3D9430C VA: 0x3D9430C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D94314 Offset: 0x3D94314 VA: 0x3D94314 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D94354 Offset: 0x3D94354 VA: 0x3D94354 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayUnlockSequence>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23045
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimePiggyBankProgressItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D936CC Offset: 0x3D936CC VA: 0x3D936CC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D9435C Offset: 0x3D9435C VA: 0x3D9435C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D94360 Offset: 0x3D94360 VA: 0x3D94360 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D945F4 Offset: 0x3D945F4 VA: 0x3D945F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D945FC Offset: 0x3D945FC VA: 0x3D945FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D9463C Offset: 0x3D9463C VA: 0x3D9463C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
