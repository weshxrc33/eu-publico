// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
public abstract class GAudioEmitterBase : GAudioComponentBase // TypeDefIndex: 32675
{

	// Fields
	public string soundID; // 0x20
	[CompilerGenerated]
	private ResourceID <SoundID>k__BackingField; // 0x28
	private Coroutine m_DelayPlayCoroutine; // 0x30

	// Properties
	public ResourceID SoundID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x56D2B18 Offset: 0x56D2B18 VA: 0x56D2B18
	public ResourceID get_SoundID() { }

	[CompilerGenerated]
	// RVA: 0x56D2B20 Offset: 0x56D2B20 VA: 0x56D2B20
	protected void set_SoundID(ResourceID value) { }

	// RVA: 0x56D2B28 Offset: 0x56D2B28 VA: 0x56D2B28 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x56D2C30 Offset: 0x56D2C30 VA: 0x56D2C30 Slot: 5
	protected virtual void OnEnable() { }

	[IteratorStateMachine]
	// RVA: 0x56D2CC8 Offset: 0x56D2CC8 VA: 0x56D2CC8
	private IEnumerator DelayPlaySound() { }

	//  Slot: 6
	public abstract void PlaySound();

	// RVA: 0x56D2DA4 Offset: 0x56D2DA4 VA: 0x56D2DA4 Slot: 7
	protected virtual void OnDisable() { }

	// RVA: 0x56D2E30 Offset: 0x56D2E30 VA: 0x56D2E30
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayPlaySound>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32674
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GAudioEmitterBase <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x56D2D78 Offset: 0x56D2D78 VA: 0x56D2D78
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x56D2E38 Offset: 0x56D2E38 VA: 0x56D2E38 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x56D2E3C Offset: 0x56D2E3C VA: 0x56D2E3C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x56D2EEC Offset: 0x56D2EEC VA: 0x56D2EEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x56D2EF4 Offset: 0x56D2EF4 VA: 0x56D2EF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x56D2F34 Offset: 0x56D2F34 VA: 0x56D2F34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
