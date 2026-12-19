// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Jobs.LowLevel.Unsafe
[NativeType(Header = "Runtime/Jobs/ScriptBindings/JobsBindings.h")]
[NativeHeader("Runtime/Jobs/JobSystem.h")]
public static class JobsUtility // TypeDefIndex: 42135
{

	// Fields
	internal static JobsUtility.PanicFunction_ PanicFunction; // 0x0

	// Properties
	public static int JobWorkerMaximumCount { get; }

	// Methods

	[FreeFunction(ThrowsException = true, IsThreadSafe = true)]
	// RVA: 0x8D3BA60 Offset: 0x8D3BA60 VA: 0x8D3BA60
	private static IntPtr CreateJobReflectionData(Type wrapperJobType, Type userJobType, object managedJobFunction0, object managedJobFunction1, object managedJobFunction2) { }

	// RVA: 0x8D3BAE8 Offset: 0x8D3BAE8 VA: 0x8D3BAE8
	public static IntPtr CreateJobReflectionData(Type type, object managedJobFunction0, object managedJobFunction1, object managedJobFunction2) { }

	[FreeFunction("JobSystem::GetJobQueueMaximumThreadCount")]
	// RVA: 0x8D3BB54 Offset: 0x8D3BB54 VA: 0x8D3BB54
	public static int get_JobWorkerMaximumCount() { }

	[RequiredByNativeCode]
	// RVA: 0x8D3BB94 Offset: 0x8D3BB94 VA: 0x8D3BB94
	private static void InvokePanicFunction() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public struct JobScheduleParameters // TypeDefIndex: 42133
{

	// Fields
	public JobHandle Dependency; // 0x0
	public int ScheduleMode; // 0x10
	public IntPtr ReflectionData; // 0x18
	public IntPtr JobDataPtr; // 0x20
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
internal sealed class PanicFunction_ : MulticastDelegate // TypeDefIndex: 42134
{

	// Methods

	// RVA: 0x8D3BC54 Offset: 0x8D3BC54 VA: 0x8D3BC54
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D3BCF4 Offset: 0x8D3BCF4 VA: 0x8D3BCF4 Slot: 13
	public virtual void Invoke();
}
