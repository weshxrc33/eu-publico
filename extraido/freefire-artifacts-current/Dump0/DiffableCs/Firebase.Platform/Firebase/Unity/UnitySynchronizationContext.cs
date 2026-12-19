// Dll : Firebase.Platform.dll
// Namespace: Firebase.Unity
[Preserve]
internal class UnitySynchronizationContext : SynchronizationContext // TypeDefIndex: 44335
{

	// Fields
	private static UnitySynchronizationContext _instance; // 0x0
	private Queue<Tuple<SendOrPostCallback, object>> queue; // 0x18
	private UnitySynchronizationContext.SynchronizationContextBehavoir behavior; // 0x20
	private int mainThreadId; // 0x28
	private static Dictionary<int, ManualResetEvent> signalDictionary; // 0x8

	// Methods

	// RVA: 0x783FFD4 Offset: 0x783FFD4 VA: 0x783FFD4
	private void .ctor(GameObject gameObject) { }

	// RVA: 0x78401A8 Offset: 0x78401A8 VA: 0x78401A8
	public static void Create(GameObject gameObject) { }

	// RVA: 0x784026C Offset: 0x784026C VA: 0x784026C
	public static void Destroy() { }

	// RVA: 0x78402F0 Offset: 0x78402F0 VA: 0x78402F0
	private ManualResetEvent GetThreadEvent() { }

	// RVA: 0x784054C Offset: 0x784054C VA: 0x784054C Slot: 5
	public override void Post(SendOrPostCallback d, object state) { }

	// RVA: 0x78406B4 Offset: 0x78406B4 VA: 0x78406B4 Slot: 4
	public override void Send(SendOrPostCallback d, object state) { }

	// RVA: 0x7840874 Offset: 0x7840874 VA: 0x7840874
	private static void .cctor() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
private class SynchronizationContextBehavoir : MonoBehaviour // TypeDefIndex: 44329
{

	// Fields
	private Queue<Tuple<SendOrPostCallback, object>> callbackQueue; // 0x20

	// Properties
	public Queue<Tuple<SendOrPostCallback, object>> CallbackQueue { get; }

	// Methods

	// RVA: 0x784010C Offset: 0x784010C VA: 0x784010C
	public Queue<Tuple<SendOrPostCallback, object>> get_CallbackQueue() { }

	[IteratorStateMachine]
	[Preserve]
	// RVA: 0x784091C Offset: 0x784091C VA: 0x784091C
	private IEnumerator Start() { }

	// RVA: 0x78409C0 Offset: 0x78409C0 VA: 0x78409C0
	public void .ctor() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Start>d__3 : IEnumerator<object>, IDisposable, IEnumerator // TypeDefIndex: 44328
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UnitySynchronizationContext.SynchronizationContextBehavoir <>4__this; // 0x20
	private Tuple<SendOrPostCallback, object> <entry>5__1; // 0x28
	private Queue<Tuple<SendOrPostCallback, object>> <>s__2; // 0x30
	private bool <>s__3; // 0x38
	private Exception <e>5__4; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7840994 Offset: 0x7840994 VA: 0x7840994
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x78409C8 Offset: 0x78409C8 VA: 0x78409C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x7840A18 Offset: 0x7840A18 VA: 0x7840A18 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7840EF0 Offset: 0x7840EF0 VA: 0x7840EF0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7840EF8 Offset: 0x7840EF8 VA: 0x7840EF8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7840F38 Offset: 0x7840F38 VA: 0x7840F38 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 44330
{

	// Methods

	// RVA: 0x7840F40 Offset: 0x7840F40 VA: 0x7840F40
	public void .ctor() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_1 // TypeDefIndex: 44331
{

	// Methods

	// RVA: 0x7840F48 Offset: 0x7840F48 VA: 0x7840F48
	public void .ctor() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 44332
{

	// Fields
	public SendOrPostCallback d; // 0x10

	// Methods

	// RVA: 0x7840864 Offset: 0x7840864 VA: 0x7840864
	public void .ctor() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_1 // TypeDefIndex: 44333
{

	// Fields
	public ManualResetEvent newSignal; // 0x10
	public UnitySynchronizationContext.<>c__DisplayClass16_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x784086C Offset: 0x784086C VA: 0x784086C
	public void .ctor() { }

	// RVA: 0x7840F50 Offset: 0x7840F50 VA: 0x7840F50
	internal void <Send>b__0(object x) { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SignaledCoroutine>d__13 // TypeDefIndex: 44334
{
}
