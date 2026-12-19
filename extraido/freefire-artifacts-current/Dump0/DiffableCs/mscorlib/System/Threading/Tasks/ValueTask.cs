// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[IsReadOnly]
[AsyncMethodBuilder]
public struct ValueTask : IEquatable<ValueTask> // TypeDefIndex: 40343
{

	// Fields
	private static readonly Task s_canceledTask; // 0x0
	internal readonly object _obj; // 0x0
	internal readonly short _token; // 0x8
	internal readonly bool _continueOnCapturedContext; // 0xA

	// Properties
	internal static Task CompletedTask { get; }
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0x8BFCFD4 Offset: 0x8BFCFD4 VA: 0x8BFCFD4
	internal static Task get_CompletedTask() { }

	// RVA: 0x8BFD098 Offset: 0x8BFD098 VA: 0x8BFD098
	public void .ctor(Task task) { }

	// RVA: 0x8BFD128 Offset: 0x8BFD128 VA: 0x8BFD128 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BFD1B0 Offset: 0x8BFD1B0 VA: 0x8BFD1B0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BFD27C Offset: 0x8BFD27C VA: 0x8BFD27C Slot: 4
	public bool Equals(ValueTask other) { }

	// RVA: 0x8BFD390 Offset: 0x8BFD390 VA: 0x8BFD390
	public bool get_IsCompleted() { }

	[StackTraceHidden]
	// RVA: 0x8BFD504 Offset: 0x8BFD504 VA: 0x8BFD504
	internal void ThrowIfCompletedUnsuccessfully() { }

	// RVA: 0x8BFD630 Offset: 0x8BFD630 VA: 0x8BFD630
	public ValueTaskAwaiter GetAwaiter() { }

	// RVA: 0x8BFD690 Offset: 0x8BFD690 VA: 0x8BFD690
	private static void .cctor() { }
}
