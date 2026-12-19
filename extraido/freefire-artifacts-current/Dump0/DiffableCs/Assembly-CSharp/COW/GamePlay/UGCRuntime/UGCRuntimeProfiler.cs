// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UGCRuntimeProfiler // TypeDefIndex: 38244
{

	// Fields
	private static bool isRecording; // 0x0
	private static Stopwatch stopwatch; // 0x8
	private static int maxFrameCount; // 0x10
	private static int maxCallDepth; // 0x14
	private static ProfilerFrame[] frameBuffer; // 0x18
	private static int frameWriteIndex; // 0x20
	private static int frameCount; // 0x24
	private static int globalFrameIndex; // 0x28
	private static ProfilerFrame currentFrame; // 0x30
	private static Stack<int> parentStack; // 0x38
	private static Stack<long> beginTicks; // 0x40
	private static Stack<long> beginMemory; // 0x48
	private static Stack<int> sampleIdxStack; // 0x50
	private static Dictionary<long, int> mergeLookup; // 0x58
	private static int lastWarningFrame; // 0x60
	private static int skippedDepthCount; // 0x64
	private const int SKIPPED_SAMPLE_IDX = -2;
	private static Dictionary<string, ProfilerEntityInfo> allEntitySnapshot; // 0x68
	private static List<ProfilerEntityInfo> pendingAddEntities; // 0x70
	private static List<ProfilerEntityInfo> pendingRemoveEntities; // 0x78
	private static UGCEntityDataStore registeredDataStore; // 0x80
	private static HashSet<string> effectEntityIds; // 0x88
	private static HashSet<string> particleEntityIds; // 0x90
	private static Dictionary<string, ParticleSystem[]> particleSystemCache; // 0x98
	private static readonly List<ParticleSystem> particleSystemBuffer; // 0xA0
	private static ProfilerRecorder trianglesRecorder; // 0xA8
	private static ProfilerRecorder drawCallsRecorder; // 0xB0
	private static ProfilerRecorder physicsSimulateRecorder; // 0xB8
	private static long lastNonZeroTriangles; // 0xC0
	private static long lastNonZeroDrawCalls; // 0xC8
	private const float NANOSEC_TO_MILLISEC = 0.000001;
	public static Action SegmentCompleted; // 0xD0
	public static Func<int, ProfilerFrame[]> AcquireSegmentBuffer; // 0xD8
	public static Action SegmentBufferUnavailable; // 0xE0
	public static Action SegmentBufferAttached; // 0xE8
	public static Action CaptureSessionShutdown; // 0xF0

	// Properties
	public static bool IsRecording { get; }
	public static int MaxFrameCount { get; set; }
	public static int MaxCallDepth { get; set; }

	// Methods

	// RVA: 0x6EE93CC Offset: 0x6EE93CC VA: 0x6EE93CC
	public static bool get_IsRecording() { }

	// RVA: 0x6EE9478 Offset: 0x6EE9478 VA: 0x6EE9478
	public static int get_MaxFrameCount() { }

	// RVA: 0x6EE9524 Offset: 0x6EE9524 VA: 0x6EE9524
	public static void set_MaxFrameCount(int value) { }

	// RVA: 0x6EE95CC Offset: 0x6EE95CC VA: 0x6EE95CC
	public static int get_MaxCallDepth() { }

	// RVA: 0x6EE9678 Offset: 0x6EE9678 VA: 0x6EE9678
	public static void set_MaxCallDepth(int value) { }

	// RVA: 0x6EE9720 Offset: 0x6EE9720 VA: 0x6EE9720
	private static int GetFrameBufferCapacity() { }

	// RVA: 0x6EE987C Offset: 0x6EE987C VA: 0x6EE987C
	public static void Init(UGCEntityDataStore dataStore, IModeConfig modeConfig) { }

	// RVA: 0x6EE98E0 Offset: 0x6EE98E0 VA: 0x6EE98E0
	public static void Shutdown() { }

	// RVA: 0x6EE9928 Offset: 0x6EE9928 VA: 0x6EE9928
	public static void AttachProfilerEntity(UGCLogicEntity entity, string sourceID, string codeID) { }

	// RVA: 0x6EE99A0 Offset: 0x6EE99A0 VA: 0x6EE99A0
	public static void StartRecording() { }

	// RVA: 0x6EEA7D8 Offset: 0x6EEA7D8 VA: 0x6EEA7D8
	public static void StopRecording() { }

	// RVA: 0x6EEA528 Offset: 0x6EEA528 VA: 0x6EEA528
	private static void StartRenderRecorders() { }

	// RVA: 0x6EEABA0 Offset: 0x6EEABA0 VA: 0x6EEABA0
	private static void StopRenderRecorders() { }

	// RVA: 0x6EEAD90 Offset: 0x6EEAD90 VA: 0x6EEAD90
	public static void EndFrame() { }

	// RVA: 0x6EEADD8 Offset: 0x6EEADD8 VA: 0x6EEADD8
	public static void BeginSample(string name) { }

	// RVA: 0x6EEAE34 Offset: 0x6EEAE34 VA: 0x6EEAE34
	public static void EndSample() { }

	[IDTag(1)]
	// RVA: 0x6EEAE7C Offset: 0x6EEAE7C VA: 0x6EEAE7C
	public static List<ProfilerFrame> GetFrameData() { }

	[IDTag(0)]
	// RVA: 0x6EEAF1C Offset: 0x6EEAF1C VA: 0x6EEAF1C
	public static List<ProfilerFrame> GetFrameData(bool includeCurrent) { }

	// RVA: 0x6EEB400 Offset: 0x6EEB400 VA: 0x6EEB400
	public static ProfilerFrame[] DetachSegmentBuffer(out int filledCount) { }

	// RVA: 0x6EEB5D0 Offset: 0x6EEB5D0 VA: 0x6EEB5D0
	public static void BeginNewSegment() { }

	// RVA: 0x6EEB618 Offset: 0x6EEB618 VA: 0x6EEB618
	public static void ClearData() { }

	// RVA: 0x6EEB87C Offset: 0x6EEB87C VA: 0x6EEB87C
	private static void OnEntityCreatedByDataStore(string archTypeID, string entityID) { }

	// RVA: 0x6EEBF88 Offset: 0x6EEBF88 VA: 0x6EEBF88
	private static void OnEntityRemovedByDataStore(string archTypeID, string entityID) { }

	// RVA: 0x6EEBCB0 Offset: 0x6EEBCB0 VA: 0x6EEBCB0
	private static void TryRegisterEffectEntity(string archTypeID, string entityID) { }

	// RVA: 0x6EEC2B8 Offset: 0x6EEC2B8 VA: 0x6EEC2B8
	private static void FillExtraData(ProfilerFrame frame) { }

	// RVA: 0x6EEC6B0 Offset: 0x6EEC6B0 VA: 0x6EEC6B0
	private static void FillMemoryUsage(UGCProfilerFrameExtraData extra) { }

	// RVA: 0x6EEC71C Offset: 0x6EEC71C VA: 0x6EEC71C
	private static void FillRenderUsage(UGCProfilerFrameExtraData extra) { }

	// RVA: 0x6EEC978 Offset: 0x6EEC978 VA: 0x6EEC978
	private static void FillEffectUsage(UGCProfilerFrameExtraData extra) { }

	// RVA: 0x6EECEFC Offset: 0x6EECEFC VA: 0x6EECEFC
	private static void RebuildOldestEntitySnapshot(int oldestIndex) { }

	// RVA: 0x6EED3C4 Offset: 0x6EED3C4 VA: 0x6EED3C4
	private static void .cctor() { }
}
