// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal sealed class ThreadPoolTaskScheduler : TaskScheduler // TypeDefIndex: 40387
{

	// Fields
	private static readonly ParameterizedThreadStart s_longRunningThreadWork; // 0x0

	// Properties
	internal override bool RequiresAtomicStartTransition { get; }

	// Methods

	// RVA: 0x8C0BB64 Offset: 0x8C0BB64 VA: 0x8C0BB64
	internal void .ctor() { }

	// RVA: 0x8C0BBEC Offset: 0x8C0BBEC VA: 0x8C0BBEC Slot: 4
	protected internal override void QueueTask(Task task) { }

	// RVA: 0x8C0BF28 Offset: 0x8C0BF28 VA: 0x8C0BF28 Slot: 5
	protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

	// RVA: 0x8C0C098 Offset: 0x8C0C098 VA: 0x8C0C098 Slot: 6
	protected internal override bool TryDequeue(Task task) { }

	// RVA: 0x8C0C0A0 Offset: 0x8C0C0A0 VA: 0x8C0C0A0 Slot: 7
	internal override void NotifyWorkItemProgress() { }

	// RVA: 0x8C0C0B4 Offset: 0x8C0C0B4 VA: 0x8C0C0B4 Slot: 8
	internal override bool get_RequiresAtomicStartTransition() { }

	// RVA: 0x8C0C0BC Offset: 0x8C0C0BC VA: 0x8C0C0BC
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40386
{

	// Fields
	public static readonly ThreadPoolTaskScheduler.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8C0C188 Offset: 0x8C0C188 VA: 0x8C0C188
	private static void .cctor() { }

	// RVA: 0x8C0C1EC Offset: 0x8C0C1EC VA: 0x8C0C1EC
	public void .ctor() { }

	// RVA: 0x8C0C1F4 Offset: 0x8C0C1F4 VA: 0x8C0C1F4
	internal void <.cctor>b__10_0(object s) { }
}
