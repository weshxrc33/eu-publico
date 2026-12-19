// Dll : mscorlib.dll
// Namespace: System.Threading
internal sealed class ThreadPoolWorkQueueThreadLocals // TypeDefIndex: 40317
{

	// Fields
	[ThreadStatic]
	public static ThreadPoolWorkQueueThreadLocals threadLocals; // 0x0
	public readonly ThreadPoolWorkQueue workQueue; // 0x10
	public readonly ThreadPoolWorkQueue.WorkStealingQueue workStealingQueue; // 0x18
	public readonly Random random; // 0x20

	// Methods

	// RVA: 0x8BF59A0 Offset: 0x8BF59A0 VA: 0x8BF59A0
	public void .ctor(ThreadPoolWorkQueue tpq) { }

	// RVA: 0x8BF7C04 Offset: 0x8BF7C04 VA: 0x8BF7C04
	private void CleanUp() { }

	// RVA: 0x8BF7CE0 Offset: 0x8BF7CE0 VA: 0x8BF7CE0 Slot: 1
	protected override void Finalize() { }
}
