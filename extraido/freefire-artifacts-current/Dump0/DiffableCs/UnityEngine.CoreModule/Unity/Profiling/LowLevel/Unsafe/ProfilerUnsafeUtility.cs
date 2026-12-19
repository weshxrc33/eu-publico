// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Profiling.LowLevel.Unsafe
[UsedByNativeCode]
[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerUnsafeUtility.bindings.h")]
[IgnoredByDeepProfiler]
public static class ProfilerUnsafeUtility // TypeDefIndex: 42149
{

	// Methods

	[ThreadSafe]
	// RVA: 0x8D3CC54 Offset: 0x8D3CC54 VA: 0x8D3CC54
	internal static ushort CreateCategory__Unmanaged(byte* name, int nameLen, ProfilerCategoryColor colorIndex) { }

	[ThreadSafe]
	// RVA: 0x8D3BDB8 Offset: 0x8D3BDB8 VA: 0x8D3BDB8
	public static ProfilerCategoryDescription GetCategoryDescription(ushort categoryId) { }

	[ThreadSafe]
	// RVA: 0x8D3CD24 Offset: 0x8D3CD24 VA: 0x8D3CD24
	internal static IntPtr CreateMarker__Unmanaged(byte* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[ThreadSafe]
	// RVA: 0x8D3CDAC Offset: 0x8D3CDAC VA: 0x8D3CDAC
	internal static void SetMarkerMetadata__Unmanaged(IntPtr markerPtr, int index, byte* name, int nameLen, byte type, byte unit) { }

	[ThreadSafe]
	// RVA: 0x8D3CE48 Offset: 0x8D3CE48 VA: 0x8D3CE48
	internal static void* CreateCounterValue__Unmanaged(out IntPtr counterPtr, byte* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	// RVA: 0x8D3BE5C Offset: 0x8D3BE5C VA: 0x8D3BE5C
	internal static string Utf8ToString(byte* chars, int charsLen) { }

	// RVA: 0x8D3CCC0 Offset: 0x8D3CCC0 VA: 0x8D3CCC0
	private static void GetCategoryDescription_Injected(ushort categoryId, out ProfilerCategoryDescription ret) { }
}
