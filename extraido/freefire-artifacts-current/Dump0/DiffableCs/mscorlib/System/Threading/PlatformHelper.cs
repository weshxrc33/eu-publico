// Dll : mscorlib.dll
// Namespace: System.Threading
internal static class PlatformHelper // TypeDefIndex: 40269
{

	// Fields
	private static int s_processorCount; // 0x0
	private static int s_lastProcessorCountRefreshTicks; // 0x4
	internal static readonly bool IsSingleProcessor; // 0x8

	// Properties
	internal static int ProcessorCount { get; }

	// Methods

	// RVA: 0x8BE9B20 Offset: 0x8BE9B20 VA: 0x8BE9B20
	internal static int get_ProcessorCount() { }

	// RVA: 0x8BE9C34 Offset: 0x8BE9C34 VA: 0x8BE9C34
	private static void .cctor() { }
}
