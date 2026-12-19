// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[IsReadOnly]
internal struct ForceAsyncAwaiter : ICriticalNotifyCompletion // TypeDefIndex: 40346
{

	// Fields
	private readonly Task _task; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0x8BFD878 Offset: 0x8BFD878 VA: 0x8BFD878
	internal void .ctor(Task task) { }

	// RVA: 0x8BFD888 Offset: 0x8BFD888 VA: 0x8BFD888
	public ForceAsyncAwaiter GetAwaiter() { }

	// RVA: 0x8BFD898 Offset: 0x8BFD898 VA: 0x8BFD898
	public bool get_IsCompleted() { }

	// RVA: 0x8BFD8A8 Offset: 0x8BFD8A8 VA: 0x8BFD8A8
	public void GetResult() { }

	// RVA: 0x8BFD930 Offset: 0x8BFD930 VA: 0x8BFD930 Slot: 4
	public void UnsafeOnCompleted(Action action) { }
}
