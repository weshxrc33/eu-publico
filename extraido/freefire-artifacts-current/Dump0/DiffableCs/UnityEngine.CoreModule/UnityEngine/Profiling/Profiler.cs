// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Profiling
[NativeHeader("Runtime/ScriptingBackend/ScriptingApi.h")]
[NativeHeader("Runtime/Utilities/MemoryUtilities.h")]
[MovedFrom("UnityEngine")]
[UsedByNativeCode]
[NativeHeader("Runtime/Profiler/MemoryProfiler.h")]
[NativeHeader("Runtime/Allocator/MemoryManager.h")]
[NativeHeader("Runtime/Profiler/ScriptBindings/Profiler.bindings.h")]
[NativeHeader("Runtime/Profiler/Profiler.h")]
public sealed class Profiler // TypeDefIndex: 42507
{

	// Methods

	[NativeMethod(Name = "scripting_gc_get_heap_size", IsFreeFunction = true)]
	// RVA: 0x8DB07AC Offset: 0x8DB07AC VA: 0x8DB07AC
	public static long GetMonoHeapSizeLong() { }

	[NativeMethod(Name = "scripting_gc_get_used_size", IsFreeFunction = true)]
	// RVA: 0x8DB07EC Offset: 0x8DB07EC VA: 0x8DB07EC
	public static long GetMonoUsedSizeLong() { }

	[StaticAccessor("GetMemoryManager()")]
	[NativeConditional(IsFreeFunction = )]
	[NativeMethod(swigCPtr = , TargetFlyPostion = , doorLightRed = , , Circles = , OwnerNameLabel = , <Name>k__BackingField = , ID = , HitFlySpeedXZ = , UnixEpochUtc = , argumentOutOfRangeDelegate = , overflowDelegate = , overflowDelegate = , AISpawnPoint = , argumentOutOfRangeDelegate = , invalidOperationDelegate = , mAreaOccupied = , argumentNullDelegate = , <Name>k__BackingField = )]
	// RVA: 0x8DB082C Offset: 0x8DB082C VA: 0x8DB082C
	public static long GetTotalAllocatedMemoryLong() { }

	[NativeConditional("ENABLE_MEMORY_MANAGER")]
	[StaticAccessor("GetMemoryManager()")]
	[NativeMethod]
	// RVA: 0x8DB086C Offset: 0x8DB086C VA: 0x8DB086C
	public static long GetTotalUnusedReservedMemoryLong() { }

	[StaticAccessor("GetMemoryManager()")]
	[NativeConditional(IsFreeFunction = )]
	[NativeMethod(swigCPtr = , TargetFlyPostion = , doorLightRed = , , Circles = , OwnerNameLabel = , <Name>k__BackingField = , ID = , HitFlySpeedXZ = , UnixEpochUtc = , argumentOutOfRangeDelegate = , overflowDelegate = , , argumentNullDelegate = , AIGroup = , mAreaOccupied = , argumentNullDelegate = , <Name>k__BackingField = )]
	// RVA: 0x8DB08AC Offset: 0x8DB08AC VA: 0x8DB08AC
	public static long GetTotalReservedMemoryLong() { }
}
