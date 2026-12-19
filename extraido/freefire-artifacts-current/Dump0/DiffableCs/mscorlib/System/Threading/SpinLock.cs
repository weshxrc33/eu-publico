// Dll : mscorlib.dll
// Namespace: System.Threading
[ComVisible(false)]
[DebuggerTypeProxy]
[DebuggerDisplay("IsHeld = {IsHeld}")]
public struct SpinLock // TypeDefIndex: 40289
{

	// Fields
	private int m_owner; // 0x0
	private static int MAXIMUM_WAITERS; // 0x0

	// Properties
	public bool IsHeldByCurrentThread { get; }
	public bool IsThreadOwnerTrackingEnabled { get; }

	// Methods

	// RVA: 0x8BEE97C Offset: 0x8BEE97C VA: 0x8BEE97C
	public void .ctor(bool enableThreadOwnerTracking) { }

	// RVA: 0x8BEE9F4 Offset: 0x8BEE9F4 VA: 0x8BEE9F4
	public void Enter(ref bool lockTaken) { }

	// RVA: 0x8BEF07C Offset: 0x8BEF07C VA: 0x8BEF07C
	public void TryEnter(int millisecondsTimeout, ref bool lockTaken) { }

	// RVA: 0x8BEEB54 Offset: 0x8BEEB54 VA: 0x8BEEB54
	private void ContinueTryEnter(int millisecondsTimeout, ref bool lockTaken) { }

	// RVA: 0x8BEF4F4 Offset: 0x8BEF4F4 VA: 0x8BEF4F4
	private void DecrementWaiters() { }

	// RVA: 0x8BEF21C Offset: 0x8BEF21C VA: 0x8BEF21C
	private void ContinueTryEnterWithThreadTracking(int millisecondsTimeout, uint startTime, ref bool lockTaken) { }

	[ReliabilityContract]
	// RVA: 0x8BEF780 Offset: 0x8BEF780 VA: 0x8BEF780
	public void Exit(bool useMemoryBarrier) { }

	// RVA: 0x8BEF820 Offset: 0x8BEF820 VA: 0x8BEF820
	private void ExitSlowPath(bool useMemoryBarrier) { }

	[ReliabilityContract]
	// RVA: 0x8BEF958 Offset: 0x8BEF958 VA: 0x8BEF958
	public bool get_IsHeldByCurrentThread() { }

	[ReliabilityContract]
	// RVA: 0x8BEF1F4 Offset: 0x8BEF1F4 VA: 0x8BEF1F4
	public bool get_IsThreadOwnerTrackingEnabled() { }

	// RVA: 0x8BEFAE8 Offset: 0x8BEFAE8 VA: 0x8BEFAE8
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class SystemThreading_SpinLockDebugView // TypeDefIndex: 40288
{
}
