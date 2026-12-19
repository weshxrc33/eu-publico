// Dll : mscorlib.dll
// Namespace: System.Threading
[ComVisible(true)]
public sealed class ReaderWriterLock : CriticalFinalizerObject // TypeDefIndex: 40327
{

	// Fields
	private int seq_num; // 0x10
	private int state; // 0x14
	private int readers; // 0x18
	private int writer_lock_owner; // 0x1C
	private LockQueue writer_queue; // 0x20
	private Hashtable reader_locks; // 0x28
}
