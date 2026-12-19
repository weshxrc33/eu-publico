// Dll : mscorlib.dll
// Namespace: System.Threading
[DebuggerDisplay("Set = {IsSet}")]
public class ManualResetEventSlim : IDisposable // TypeDefIndex: 40266
{

	// Fields
	private const int DEFAULT_SPIN_SP = 1;
	private object m_lock; // 0x10
	private ManualResetEvent m_eventObj; // 0x18
	private int m_combinedState; // 0x20
	private const int SignalledState_BitMask = 262109184;
	private const int SignalledState_ShiftCount = 31;
	private const int Dispose_BitMask = 134217728;
	private const int SpinCountState_BitMask = 134217848;
	private const int SpinCountState_ShiftCount = 19;
	private const int SpinCountState_MaxValue = 2047;
	private const int NumWaitersState_BitMask = 524287;
	private const int NumWaitersState_ShiftCount = 0;
	private const int NumWaitersState_MaxValue = 524287;
	private static Action<object> s_cancellationTokenCallback; // 0x0

	// Properties
	public WaitHandle WaitHandle { get; }
	public bool IsSet { get; set; }
	public int SpinCount { get; set; }
	private int Waiters { get; set; }

	// Methods

	// RVA: 0x8BE76D4 Offset: 0x8BE76D4 VA: 0x8BE76D4
	public WaitHandle get_WaitHandle() { }

	// RVA: 0x8BE7A54 Offset: 0x8BE7A54 VA: 0x8BE7A54
	public bool get_IsSet() { }

	// RVA: 0x8BE7AEC Offset: 0x8BE7AEC VA: 0x8BE7AEC
	private void set_IsSet(bool value) { }

	// RVA: 0x8BE7C3C Offset: 0x8BE7C3C VA: 0x8BE7C3C
	public int get_SpinCount() { }

	// RVA: 0x8BE7CD8 Offset: 0x8BE7CD8 VA: 0x8BE7CD8
	private void set_SpinCount(int value) { }

	// RVA: 0x8BE7D18 Offset: 0x8BE7D18 VA: 0x8BE7D18
	private int get_Waiters() { }

	// RVA: 0x8BE7DA8 Offset: 0x8BE7DA8 VA: 0x8BE7DA8
	private void set_Waiters(int value) { }

	// RVA: 0x8BE7E3C Offset: 0x8BE7E3C VA: 0x8BE7E3C
	public void .ctor(bool initialState) { }

	// RVA: 0x8BE8020 Offset: 0x8BE8020 VA: 0x8BE8020
	public void .ctor(bool initialState, int spinCount) { }

	// RVA: 0x8BE7F6C Offset: 0x8BE7F6C VA: 0x8BE7F6C
	private void Initialize(bool initialState, int spinCount) { }

	// RVA: 0x8BE81C0 Offset: 0x8BE81C0 VA: 0x8BE81C0
	private void EnsureLockObjectCreated() { }

	// RVA: 0x8BE77E8 Offset: 0x8BE77E8 VA: 0x8BE77E8
	private bool LazyInitializeEvent() { }

	// RVA: 0x8BE83D4 Offset: 0x8BE83D4 VA: 0x8BE83D4
	public void Set() { }

	// RVA: 0x8BE83DC Offset: 0x8BE83DC VA: 0x8BE83DC
	private void Set(bool duringCancellation) { }

	// RVA: 0x8BE8714 Offset: 0x8BE8714 VA: 0x8BE8714
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x8BE9284 Offset: 0x8BE9284 VA: 0x8BE9284 Slot: 4
	public void Dispose() { }

	// RVA: 0x8BE931C Offset: 0x8BE931C VA: 0x8BE931C Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8BE777C Offset: 0x8BE777C VA: 0x8BE777C
	private void ThrowIfDisposed() { }

	// RVA: 0x8BE943C Offset: 0x8BE943C VA: 0x8BE943C
	private static void CancellationTokenCallback(object obj) { }

	// RVA: 0x8BE7B10 Offset: 0x8BE7B10 VA: 0x8BE7B10
	private void UpdateStateAtomically(int newBits, int updateBitsMask) { }

	// RVA: 0x8BE7CCC Offset: 0x8BE7CCC VA: 0x8BE7CCC
	private static int ExtractStatePortionAndShiftRight(int state, int mask, int rightBitShiftCount) { }

	// RVA: 0x8BE7AE4 Offset: 0x8BE7AE4 VA: 0x8BE7AE4
	private static int ExtractStatePortion(int state, int mask) { }

	// RVA: 0x8BE964C Offset: 0x8BE964C VA: 0x8BE964C
	private static void .cctor() { }
}
