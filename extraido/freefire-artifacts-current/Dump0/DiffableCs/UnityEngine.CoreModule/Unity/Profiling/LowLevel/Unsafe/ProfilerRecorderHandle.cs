// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Profiling.LowLevel.Unsafe
[UsedByNativeCode]
[IsReadOnly]
public struct ProfilerRecorderHandle // TypeDefIndex: 42147
{

	// Fields
	internal readonly ulong handle; // 0x0

	// Methods

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D3CA04 Offset: 0x8D3CA04 VA: 0x8D3CA04
	internal static ProfilerRecorderHandle GetByName__Unmanaged(ProfilerCategory category, byte* name, int nameLen) { }

	// RVA: 0x8D3CAF4 Offset: 0x8D3CAF4 VA: 0x8D3CAF4
	internal static ProfilerRecorderHandle GetByName(ProfilerCategory category, char* name, int nameLen) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D3CB64 Offset: 0x8D3CB64 VA: 0x8D3CB64
	private static ProfilerRecorderHandle GetByName_Unsafe(ProfilerCategory category, char* name, int nameLen) { }

	// RVA: 0x8D3CA74 Offset: 0x8D3CA74 VA: 0x8D3CA74
	private static void GetByName__Unmanaged_Injected(ref ProfilerCategory category, byte* name, int nameLen, out ProfilerRecorderHandle ret) { }

	// RVA: 0x8D3CBD4 Offset: 0x8D3CBD4 VA: 0x8D3CBD4
	private static void GetByName_Unsafe_Injected(ref ProfilerCategory category, char* name, int nameLen, out ProfilerRecorderHandle ret) { }
}
