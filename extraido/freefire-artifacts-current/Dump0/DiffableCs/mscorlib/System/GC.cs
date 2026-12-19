// Dll : mscorlib.dll
// Namespace: System
public static class GC // TypeDefIndex: 40150
{

	// Fields
	internal static readonly object EPHEMERON_TOMBSTONE; // 0x0

	// Properties
	public static int MaxGeneration { get; }

	// Methods

	// RVA: 0x8BB1834 Offset: 0x8BB1834 VA: 0x8BB1834
	private static int GetCollectionCount(int generation) { }

	// RVA: 0x8BB1838 Offset: 0x8BB1838 VA: 0x8BB1838
	private static int GetMaxGeneration() { }

	// RVA: 0x8BB183C Offset: 0x8BB183C VA: 0x8BB183C
	private static void InternalCollect(int generation) { }

	// RVA: 0x8BB1840 Offset: 0x8BB1840 VA: 0x8BB1840
	internal static void register_ephemeron_array(Ephemeron[] array) { }

	// RVA: 0x8BB1844 Offset: 0x8BB1844 VA: 0x8BB1844
	private static object get_ephemeron_tombstone() { }

	// RVA: 0x8BB1848 Offset: 0x8BB1848 VA: 0x8BB1848
	internal static void GetMemoryInfo(out uint highMemLoadThreshold, out ulong totalPhysicalMem, out uint lastRecordedMemLoad, out UIntPtr lastRecordedHeapSize, out UIntPtr lastRecordedFragmentation) { }

	// RVA: 0x8BB1864 Offset: 0x8BB1864 VA: 0x8BB1864
	public static void Collect() { }

	[ReliabilityContract]
	// RVA: 0x8BB1984 Offset: 0x8BB1984 VA: 0x8BB1984
	public static int CollectionCount(int generation) { }

	[ReliabilityContract]
	// RVA: 0x8BB1A54 Offset: 0x8BB1A54 VA: 0x8BB1A54
	public static void KeepAlive(object obj) { }

	// RVA: 0x8BB191C Offset: 0x8BB191C VA: 0x8BB191C
	public static int get_MaxGeneration() { }

	[ReliabilityContract]
	// RVA: 0x8BB1A58 Offset: 0x8BB1A58 VA: 0x8BB1A58
	private static void _SuppressFinalize(object o) { }

	[ReliabilityContract]
	// RVA: 0x8BB1A5C Offset: 0x8BB1A5C VA: 0x8BB1A5C
	public static void SuppressFinalize(object obj) { }

	// RVA: 0x8BB1B10 Offset: 0x8BB1B10 VA: 0x8BB1B10
	private static void _ReRegisterForFinalize(object o) { }

	// RVA: 0x8BB1B14 Offset: 0x8BB1B14 VA: 0x8BB1B14
	public static void ReRegisterForFinalize(object obj) { }

	// RVA: 0x8BB1BC8 Offset: 0x8BB1BC8 VA: 0x8BB1BC8
	public static long GetTotalMemory(bool forceFullCollection) { }

	// RVA: 0x8BB1BCC Offset: 0x8BB1BCC VA: 0x8BB1BCC
	private static void .cctor() { }
}
