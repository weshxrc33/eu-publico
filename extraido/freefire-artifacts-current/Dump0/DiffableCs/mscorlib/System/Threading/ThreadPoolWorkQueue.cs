// Dll : mscorlib.dll
// Namespace: System.Threading
internal sealed class ThreadPoolWorkQueue // TypeDefIndex: 40316
{

	// Fields
	internal ThreadPoolWorkQueue.QueueSegment queueHead; // 0x10
	internal ThreadPoolWorkQueue.QueueSegment queueTail; // 0x18
	internal static ThreadPoolWorkQueue.SparseArray<ThreadPoolWorkQueue.WorkStealingQueue> allThreadQueues; // 0x0
	private int numOutstandingThreadRequests; // 0x20

	// Methods

	// RVA: 0x8BF57C0 Offset: 0x8BF57C0 VA: 0x8BF57C0
	public void .ctor() { }

	// RVA: 0x8BF5908 Offset: 0x8BF5908 VA: 0x8BF5908
	public ThreadPoolWorkQueueThreadLocals EnsureCurrentThreadHasQueue() { }

	// RVA: 0x8BF5ADC Offset: 0x8BF5ADC VA: 0x8BF5ADC
	internal void EnsureThreadRequested() { }

	// RVA: 0x8BF5B8C Offset: 0x8BF5B8C VA: 0x8BF5B8C
	internal void MarkThreadRequestSatisfied() { }

	// RVA: 0x8BF5BD8 Offset: 0x8BF5BD8 VA: 0x8BF5BD8
	public void Enqueue(IThreadPoolWorkItem callback, bool forceGlobal) { }

	// RVA: 0x8BF6478 Offset: 0x8BF6478 VA: 0x8BF6478
	internal bool LocalFindAndPop(IThreadPoolWorkItem callback) { }

	// RVA: 0x8BF68AC Offset: 0x8BF68AC VA: 0x8BF68AC
	public void Dequeue(ThreadPoolWorkQueueThreadLocals tl, out IThreadPoolWorkItem callback, out bool missedSteal) { }

	// RVA: 0x8BF6FCC Offset: 0x8BF6FCC VA: 0x8BF6FCC
	internal static bool Dispatch() { }

	// RVA: 0x8BF7600 Offset: 0x8BF7600 VA: 0x8BF7600
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class SparseArray<T> // TypeDefIndex: 40313
{

	// Fields
	private T[] m_array; // 0x0

	// Properties
	internal T[] Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(int initialSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8604124 Offset: 0x8604124 VA: 0x8604124
	|-ThreadPoolWorkQueue.SparseArray<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal T[] get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86041A4 Offset: 0x86041A4 VA: 0x86041A4
	|-ThreadPoolWorkQueue.SparseArray<object>.get_Current
	*/

	// RVA: -1 Offset: -1
	internal int Add(T e) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86041C8 Offset: 0x86041C8 VA: 0x86041C8
	|-ThreadPoolWorkQueue.SparseArray<object>.Add
	*/

	// RVA: -1 Offset: -1
	internal void Remove(T e) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860444C Offset: 0x860444C VA: 0x860444C
	|-ThreadPoolWorkQueue.SparseArray<object>.Remove
	*/
}

// Dll : mscorlib.dll
// Namespace: 
internal class WorkStealingQueue // TypeDefIndex: 40314
{

	// Fields
	internal IThreadPoolWorkItem[] m_array; // 0x10
	private int m_mask; // 0x18
	private int m_headIndex; // 0x1C
	private int m_tailIndex; // 0x20
	private SpinLock m_foreignLock; // 0x24

	// Methods

	// RVA: 0x8BF5DEC Offset: 0x8BF5DEC VA: 0x8BF5DEC
	public void LocalPush(IThreadPoolWorkItem obj) { }

	// RVA: 0x8BF64F8 Offset: 0x8BF64F8 VA: 0x8BF64F8
	public bool LocalFindAndPop(IThreadPoolWorkItem obj) { }

	// RVA: 0x8BF6AA8 Offset: 0x8BF6AA8 VA: 0x8BF6AA8
	public bool LocalPop(out IThreadPoolWorkItem obj) { }

	// RVA: 0x8BF6FC4 Offset: 0x8BF6FC4 VA: 0x8BF6FC4
	public bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal) { }

	// RVA: 0x8BF777C Offset: 0x8BF777C VA: 0x8BF777C
	private bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal, int millisecondsTimeout) { }

	// RVA: 0x8BF7AA4 Offset: 0x8BF7AA4 VA: 0x8BF7AA4
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class QueueSegment // TypeDefIndex: 40315
{

	// Fields
	internal readonly IThreadPoolWorkItem[] nodes; // 0x10
	private int indexes; // 0x18
	public ThreadPoolWorkQueue.QueueSegment Next; // 0x20

	// Methods

	// RVA: 0x8BF7B50 Offset: 0x8BF7B50 VA: 0x8BF7B50
	private void GetIndexes(out int upper, out int lower) { }

	// RVA: 0x8BF7B90 Offset: 0x8BF7B90 VA: 0x8BF7B90
	private bool CompareExchangeIndexes(ref int prevUpper, int newUpper, ref int prevLower, int newLower) { }

	[ReliabilityContract]
	// RVA: 0x8BF5898 Offset: 0x8BF5898 VA: 0x8BF5898
	public void .ctor() { }

	// RVA: 0x8BF6F80 Offset: 0x8BF6F80 VA: 0x8BF6F80
	public bool IsUsedUp() { }

	// RVA: 0x8BF63B4 Offset: 0x8BF63B4 VA: 0x8BF63B4
	public bool TryEnqueue(IThreadPoolWorkItem node) { }

	// RVA: 0x8BF6E20 Offset: 0x8BF6E20 VA: 0x8BF6E20
	public bool TryDequeue(out IThreadPoolWorkItem node) { }
}
