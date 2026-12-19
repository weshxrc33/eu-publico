// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Profiling
[DebuggerDisplay("Count = {Count}")]
[UsedByNativeCode]
[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerRecorder.bindings.h")]
[DebuggerTypeProxy]
public struct ProfilerRecorder : IDisposable // TypeDefIndex: 42143
{

	// Fields
	internal ulong handle; // 0x0

	// Properties
	public bool Valid { get; }
	public long LastValue { get; }

	// Methods

	// RVA: 0x8D3C120 Offset: 0x8D3C120 VA: 0x8D3C120
	public void .ctor(ProfilerCategory category, char* statName, int statNameLen, int capacity = 1, ProfilerRecorderOptions options = 24) { }

	// RVA: 0x8D3C314 Offset: 0x8D3C314 VA: 0x8D3C314
	public static ProfilerRecorder StartNew(ProfilerCategory category, string statName, int capacity = 1, ProfilerRecorderOptions options = 24) { }

	// RVA: 0x8D3C3E8 Offset: 0x8D3C3E8 VA: 0x8D3C3E8
	public bool get_Valid() { }

	// RVA: 0x8D3C534 Offset: 0x8D3C534 VA: 0x8D3C534
	public long get_LastValue() { }

	[NativeMethod(IsThreadSafe = true, ThrowsException = true)]
	// RVA: 0x8D3C1E4 Offset: 0x8D3C1E4 VA: 0x8D3C1E4
	private static ProfilerRecorder Create(ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D3C734 Offset: 0x8D3C734 VA: 0x8D3C734
	private static void Control(ProfilerRecorder handle, ProfilerRecorder.ControlOptions options) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D3C648 Offset: 0x8D3C648 VA: 0x8D3C648
	private static long GetLastValue(ProfilerRecorder handle) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D3C45C Offset: 0x8D3C45C VA: 0x8D3C45C
	private static bool GetValid(ProfilerRecorder handle) { }

	// RVA: 0x8D3C8A4 Offset: 0x8D3C8A4 VA: 0x8D3C8A4 Slot: 4
	public void Dispose() { }

	[BurstDiscard]
	// RVA: 0x8D3C5E8 Offset: 0x8D3C5E8 VA: 0x8D3C5E8
	private void CheckInitializedAndThrow() { }

	// RVA: 0x8D3C6B4 Offset: 0x8D3C6B4 VA: 0x8D3C6B4
	private static void Create_Injected(ref ProfilerRecorderHandle statHandle, int maxSampleCount, ProfilerRecorderOptions options, out ProfilerRecorder ret) { }

	// RVA: 0x8D3C7A0 Offset: 0x8D3C7A0 VA: 0x8D3C7A0
	private static void Control_Injected(ref ProfilerRecorder handle, ProfilerRecorder.ControlOptions options) { }

	// RVA: 0x8D3C804 Offset: 0x8D3C804 VA: 0x8D3C804
	private static long GetLastValue_Injected(ref ProfilerRecorder handle) { }

	// RVA: 0x8D3C854 Offset: 0x8D3C854 VA: 0x8D3C854
	private static bool GetValid_Injected(ref ProfilerRecorder handle) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
internal enum ControlOptions // TypeDefIndex: 42142
{

	// Fields
	public int value__; // 0x0
	public const ProfilerRecorder.ControlOptions Start = 0;
	public const ProfilerRecorder.ControlOptions Stop = 1;
	public const ProfilerRecorder.ControlOptions Reset = 2;
	public const ProfilerRecorder.ControlOptions Release = 4;
	public const ProfilerRecorder.ControlOptions SetFilterToCurrentThread = 5;
	public const ProfilerRecorder.ControlOptions SetToCollectFromAllThreads = 6;
}
