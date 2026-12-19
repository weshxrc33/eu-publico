// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Jobs
[NativeType(Header = "Runtime/Jobs/ScriptBindings/JobsBindings.h")]
public struct JobHandle : IEquatable<JobHandle> // TypeDefIndex: 42130
{

	// Fields
	internal ulong jobGroup; // 0x0
	internal int version; // 0x8

	// Methods

	[NativeMethod("ScheduleBatchedScriptingJobs", IsFreeFunction = true, IsThreadSafe = true)]
	// RVA: 0x8D3B9CC Offset: 0x8D3B9CC VA: 0x8D3B9CC
	public static void ScheduleBatchedJobs() { }

	// RVA: 0x8D3BA0C Offset: 0x8D3BA0C VA: 0x8D3BA0C Slot: 4
	public bool Equals(JobHandle other) { }
}
