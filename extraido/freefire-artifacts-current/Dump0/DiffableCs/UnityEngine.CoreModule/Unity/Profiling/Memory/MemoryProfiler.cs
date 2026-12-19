// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Profiling.Memory
[NativeHeader("Modules/Profiler/Runtime/MemorySnapshotManager.h")]
public static class MemoryProfiler // TypeDefIndex: 42151
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<string, bool> m_SnapshotFinished; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<string, bool, DebugScreenCapture> m_SaveScreenshotToDisk; // 0x8
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<MemorySnapshotMetadata> CreatingMetadata; // 0x10

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D3CF0C Offset: 0x8D3CF0C VA: 0x8D3CF0C
	private static byte[] PrepareMetadata() { }

	// RVA: 0x8D3D20C Offset: 0x8D3D20C VA: 0x8D3D20C
	internal static int WriteIntToByteArray(byte[] array, int offset, int value) { }

	// RVA: 0x8D3D294 Offset: 0x8D3D294 VA: 0x8D3D294
	internal static int WriteStringToByteArray(byte[] array, int offset, string value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D3D3A8 Offset: 0x8D3D3A8 VA: 0x8D3D3A8
	private static void FinalizeSnapshot(string path, bool result) { }

	[RequiredByNativeCode]
	// RVA: 0x8D3D438 Offset: 0x8D3D438 VA: 0x8D3D438
	private static void SaveScreenshotToDisk(string path, bool result, IntPtr pixelsPtr, int pixelsCount, TextureFormat format, int width, int height) { }
}
