// Dll : mscorlib.dll
// Namespace: System.Threading
public static class Interlocked // TypeDefIndex: 40323
{

	// Methods

	[ReliabilityContract]
	// RVA: 0x8BF5B84 Offset: 0x8BF5B84 VA: 0x8BF5B84
	public static int CompareExchange(ref int location1, int value, int comparand) { }

	[ReliabilityContract]
	// RVA: 0x8BF9F7C Offset: 0x8BF9F7C VA: 0x8BF9F7C
	internal static int CompareExchange(ref int location1, int value, int comparand, ref bool succeeded) { }

	[ReliabilityContract]
	// RVA: 0x8BF9F80 Offset: 0x8BF9F80 VA: 0x8BF9F80
	private static void CompareExchange(ref object location1, ref object value, ref object comparand, ref object result) { }

	[ReliabilityContract]
	// RVA: 0x8BF9F84 Offset: 0x8BF9F84 VA: 0x8BF9F84
	public static object CompareExchange(ref object location1, object value, object comparand) { }

	// RVA: 0x8BF9FB8 Offset: 0x8BF9FB8 VA: 0x8BF9FB8
	public static float CompareExchange(ref float location1, float value, float comparand) { }

	[ReliabilityContract]
	// RVA: 0x8BF9FBC Offset: 0x8BF9FBC VA: 0x8BF9FBC
	public static int Decrement(ref int location) { }

	[ReliabilityContract]
	// RVA: 0x8BF9FC0 Offset: 0x8BF9FC0 VA: 0x8BF9FC0
	public static int Increment(ref int location) { }

	[ReliabilityContract]
	// RVA: 0x8BF9FC4 Offset: 0x8BF9FC4 VA: 0x8BF9FC4
	public static long Increment(ref long location) { }

	[ReliabilityContract]
	// RVA: 0x8BF7778 Offset: 0x8BF7778 VA: 0x8BF7778
	public static int Exchange(ref int location1, int value) { }

	[ReliabilityContract]
	// RVA: 0x8BF9FC8 Offset: 0x8BF9FC8 VA: 0x8BF9FC8
	private static void Exchange(ref object location1, ref object value, ref object result) { }

	[ReliabilityContract]
	// RVA: 0x8BF9FCC Offset: 0x8BF9FCC VA: 0x8BF9FCC
	public static object Exchange(ref object location1, object value) { }

	// RVA: 0x8BF9FF8 Offset: 0x8BF9FF8 VA: 0x8BF9FF8
	public static float Exchange(ref float location1, float value) { }

	// RVA: 0x8BF9FFC Offset: 0x8BF9FFC VA: 0x8BF9FFC
	public static long CompareExchange(ref long location1, long value, long comparand) { }

	[ReliabilityContract]
	// RVA: 0x8BFA000 Offset: 0x8BFA000 VA: 0x8BFA000
	public static IntPtr CompareExchange(ref IntPtr location1, IntPtr value, IntPtr comparand) { }

	// RVA: 0x8BFA004 Offset: 0x8BFA004 VA: 0x8BFA004
	public static double CompareExchange(ref double location1, double value, double comparand) { }

	[ReliabilityContract]
	[Intrinsic(0, , , )]
	// RVA: -1 Offset: -1
	public static T CompareExchange<T>(ref T location1, T value, T comparand) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Interlocked.CompareExchange<object>
	*/

	// RVA: 0x8BFA008 Offset: 0x8BFA008 VA: 0x8BFA008
	public static long Exchange(ref long location1, long value) { }

	[ReliabilityContract]
	// RVA: 0x8BFA00C Offset: 0x8BFA00C VA: 0x8BFA00C
	public static IntPtr Exchange(ref IntPtr location1, IntPtr value) { }

	// RVA: 0x8BFA010 Offset: 0x8BFA010 VA: 0x8BFA010
	public static double Exchange(ref double location1, double value) { }

	[ReliabilityContract]
	[Intrinsic(0, , , )]
	// RVA: -1 Offset: -1
	public static T Exchange<T>(ref T location1, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-Interlocked.Exchange<object>
	*/

	// RVA: 0x8BFA014 Offset: 0x8BFA014 VA: 0x8BFA014
	public static long Read(ref long location) { }

	[ReliabilityContract]
	// RVA: 0x8BFA018 Offset: 0x8BFA018 VA: 0x8BFA018
	public static int Add(ref int location1, int value) { }

	// RVA: 0x8BFA01C Offset: 0x8BFA01C VA: 0x8BFA01C
	public static void MemoryBarrier() { }
}
