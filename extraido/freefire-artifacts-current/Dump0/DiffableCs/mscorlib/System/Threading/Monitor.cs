// Dll : mscorlib.dll
// Namespace: System.Threading
public static class Monitor // TypeDefIndex: 40297
{

	// Methods

	// RVA: 0x8BEC1E0 Offset: 0x8BEC1E0 VA: 0x8BEC1E0
	public static void Enter(object obj) { }

	// RVA: 0x8BE8244 Offset: 0x8BE8244 VA: 0x8BE8244
	public static void Enter(object obj, ref bool lockTaken) { }

	// RVA: 0x8BF2400 Offset: 0x8BF2400 VA: 0x8BF2400
	private static void ThrowLockTakenException() { }

	[ReliabilityContract]
	// RVA: 0x8BEC1E4 Offset: 0x8BEC1E4 VA: 0x8BEC1E4
	public static void Exit(object obj) { }

	// RVA: 0x8BF24D4 Offset: 0x8BF24D4 VA: 0x8BF24D4
	public static bool TryEnter(object obj, int millisecondsTimeout) { }

	// RVA: 0x8BF24FC Offset: 0x8BF24FC VA: 0x8BF24FC
	public static void TryEnter(object obj, int millisecondsTimeout, ref bool lockTaken) { }

	// RVA: 0x8BF262C Offset: 0x8BF262C VA: 0x8BF262C
	public static bool Wait(object obj, int millisecondsTimeout, bool exitContext) { }

	// RVA: 0x8BE915C Offset: 0x8BE915C VA: 0x8BE915C
	public static bool Wait(object obj, int millisecondsTimeout) { }

	// RVA: 0x8BED958 Offset: 0x8BED958 VA: 0x8BED958
	public static void Pulse(object obj) { }

	// RVA: 0x8BE86B8 Offset: 0x8BE86B8 VA: 0x8BE86B8
	public static void PulseAll(object obj) { }

	// RVA: 0x8BF2830 Offset: 0x8BF2830 VA: 0x8BF2830
	private static bool Monitor_test_synchronised(object obj) { }

	// RVA: 0x8BF2834 Offset: 0x8BF2834 VA: 0x8BF2834
	private static void Monitor_pulse(object obj) { }

	// RVA: 0x8BF2758 Offset: 0x8BF2758 VA: 0x8BF2758
	private static void ObjPulse(object obj) { }

	// RVA: 0x8BF2838 Offset: 0x8BF2838 VA: 0x8BF2838
	private static void Monitor_pulse_all(object obj) { }

	// RVA: 0x8BF27C4 Offset: 0x8BF27C4 VA: 0x8BF27C4
	private static void ObjPulseAll(object obj) { }

	// RVA: 0x8BF283C Offset: 0x8BF283C VA: 0x8BF283C
	private static bool Monitor_wait(object obj, int ms) { }

	// RVA: 0x8BF2690 Offset: 0x8BF2690 VA: 0x8BF2690
	private static bool ObjWait(bool exitContext, int millisecondsTimeout, object obj) { }

	// RVA: 0x8BF2840 Offset: 0x8BF2840 VA: 0x8BF2840
	private static void try_enter_with_atomic_var(object obj, int millisecondsTimeout, ref bool lockTaken) { }

	// RVA: 0x8BF2578 Offset: 0x8BF2578 VA: 0x8BF2578
	private static void ReliableEnterTimeout(object obj, int timeout, ref bool lockTaken) { }

	// RVA: 0x8BF2470 Offset: 0x8BF2470 VA: 0x8BF2470
	private static void ReliableEnter(object obj, ref bool lockTaken) { }
}
