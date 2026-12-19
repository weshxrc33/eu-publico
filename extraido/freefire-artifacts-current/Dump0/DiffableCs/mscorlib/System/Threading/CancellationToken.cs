// Dll : mscorlib.dll
// Namespace: System.Threading
[DebuggerDisplay("IsCancellationRequested = {IsCancellationRequested}")]
[IsReadOnly]
public struct CancellationToken // TypeDefIndex: 40265
{

	// Fields
	private readonly CancellationTokenSource _source; // 0x0
	private static readonly Action<object> s_actionToActionObjShunt; // 0x0

	// Properties
	public static CancellationToken None { get; }
	public bool IsCancellationRequested { get; }
	public bool CanBeCanceled { get; }

	// Methods

	// RVA: 0x8BE6614 Offset: 0x8BE6614 VA: 0x8BE6614
	public static CancellationToken get_None() { }

	// RVA: 0x8BE661C Offset: 0x8BE661C VA: 0x8BE661C
	public bool get_IsCancellationRequested() { }

	// RVA: 0x8BE66B4 Offset: 0x8BE66B4 VA: 0x8BE66B4
	public bool get_CanBeCanceled() { }

	// RVA: 0x8BE66D4 Offset: 0x8BE66D4 VA: 0x8BE66D4
	internal void .ctor(CancellationTokenSource source) { }

	// RVA: 0x8BE66E4 Offset: 0x8BE66E4 VA: 0x8BE66E4
	public void .ctor(bool canceled) { }

	// RVA: 0x8BE684C Offset: 0x8BE684C VA: 0x8BE684C
	internal CancellationTokenRegistration InternalRegisterWithoutEC(Action<object> callback, object state) { }

	// RVA: 0x8BE68D4 Offset: 0x8BE68D4 VA: 0x8BE68D4
	public CancellationTokenRegistration Register(Action<object> callback, object state, bool useSynchronizationContext, bool useExecutionContext) { }

	// RVA: 0x8BE6FC8 Offset: 0x8BE6FC8 VA: 0x8BE6FC8
	public bool Equals(CancellationToken other) { }

	// RVA: 0x8BE6FE8 Offset: 0x8BE6FE8 VA: 0x8BE6FE8 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8BE7160 Offset: 0x8BE7160 VA: 0x8BE7160 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BE7268 Offset: 0x8BE7268 VA: 0x8BE7268
	public static bool op_Equality(CancellationToken left, CancellationToken right) { }

	// RVA: 0x8BE72F4 Offset: 0x8BE72F4 VA: 0x8BE72F4
	public static bool op_Inequality(CancellationToken left, CancellationToken right) { }

	// RVA: 0x8BE7380 Offset: 0x8BE7380 VA: 0x8BE7380
	public void ThrowIfCancellationRequested() { }

	// RVA: 0x8BE746C Offset: 0x8BE746C VA: 0x8BE746C
	private void ThrowOperationCanceledException() { }

	// RVA: 0x8BE752C Offset: 0x8BE752C VA: 0x8BE752C
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40264
{

	// Fields
	public static readonly CancellationToken.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8BE75F8 Offset: 0x8BE75F8 VA: 0x8BE75F8
	private static void .cctor() { }

	// RVA: 0x8BE765C Offset: 0x8BE765C VA: 0x8BE765C
	public void .ctor() { }

	// RVA: 0x8BE7664 Offset: 0x8BE7664 VA: 0x8BE7664
	internal void <.cctor>b__26_0(object obj) { }
}
