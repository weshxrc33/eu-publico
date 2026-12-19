// Dll : mscorlib.dll
// Namespace: System.Threading
public class SynchronizationContext // TypeDefIndex: 40299
{

	// Fields
	private SynchronizationContextProperties _props; // 0x10
	private static Type s_cachedPreparedType1; // 0x0
	private static Type s_cachedPreparedType2; // 0x8
	private static Type s_cachedPreparedType3; // 0x10
	private static Type s_cachedPreparedType4; // 0x18
	private static Type s_cachedPreparedType5; // 0x20

	// Properties
	public static SynchronizationContext Current { get; }
	internal static SynchronizationContext CurrentExplicit { get; }

	// Methods

	// RVA: 0x8BF2844 Offset: 0x8BF2844 VA: 0x8BF2844
	public void .ctor() { }

	// RVA: 0x8BF284C Offset: 0x8BF284C VA: 0x8BF284C
	public bool IsWaitNotificationRequired() { }

	// RVA: 0x8BF2858 Offset: 0x8BF2858 VA: 0x8BF2858 Slot: 4
	public virtual void Send(SendOrPostCallback d, object state) { }

	// RVA: 0x8BF2880 Offset: 0x8BF2880 VA: 0x8BF2880 Slot: 5
	public virtual void Post(SendOrPostCallback d, object state) { }

	[PrePrepareMethod]
	[CLSCompliant(false)]
	// RVA: 0x8BF2914 Offset: 0x8BF2914 VA: 0x8BF2914 Slot: 6
	public virtual int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout) { }

	[PrePrepareMethod]
	[ReliabilityContract]
	[CLSCompliant(_compliant = true, m_value = , )]
	// RVA: 0x8BF29F0 Offset: 0x8BF29F0 VA: 0x8BF29F0
	protected static int WaitHelper(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout) { }

	// RVA: 0x8BF2A80 Offset: 0x8BF2A80 VA: 0x8BF2A80
	public static void SetSynchronizationContext(SynchronizationContext syncContext) { }

	// RVA: 0x8BE6A8C Offset: 0x8BE6A8C VA: 0x8BE6A8C
	public static SynchronizationContext get_Current() { }

	// RVA: 0x8BF2BA0 Offset: 0x8BF2BA0 VA: 0x8BF2BA0
	private static SynchronizationContext GetThreadLocalContext() { }

	// RVA: 0x8BF2DAC Offset: 0x8BF2DAC VA: 0x8BF2DAC Slot: 7
	public virtual SynchronizationContext CreateCopy() { }

	// RVA: 0x8BF2E04 Offset: 0x8BF2E04 VA: 0x8BF2E04
	internal static SynchronizationContext get_CurrentExplicit() { }
}
