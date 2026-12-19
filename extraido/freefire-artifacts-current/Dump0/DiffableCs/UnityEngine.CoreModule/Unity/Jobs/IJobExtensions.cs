// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Jobs
[Extension]
public static class IJobExtensions // TypeDefIndex: 42129
{

	// Methods

	// RVA: -1 Offset: -1
	public static void EarlyJobInit<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795DC68 Offset: 0x795DC68 VA: 0x795DC68
	|-IJobExtensions.EarlyJobInit<NativeArrayDisposeJob>
	|
	|-RVA: 0x795DD18 Offset: 0x795DD18 VA: 0x795DD18
	|-IJobExtensions.EarlyJobInit<__Il2CppFullySharedGenericStructType>
	*/
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
internal struct JobStruct<T> // TypeDefIndex: 42128
{

	// Fields
	internal static readonly BurstLike.SharedStatic<IntPtr> jobReflectionData; // 0x0

	// Methods

	[BurstDiscard]
	// RVA: -1 Offset: -1
	internal static void Initialize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817A630 Offset: 0x817A630 VA: 0x817A630
	|-IJobExtensions.JobStruct<NativeArrayDisposeJob>.Initialize
	|
	|-RVA: 0x817AB60 Offset: 0x817AB60 VA: 0x817AB60
	|-IJobExtensions.JobStruct<__Il2CppFullySharedGenericStructType>.Initialize
	*/

	// RVA: -1 Offset: -1
	public static void Execute(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817AA30 Offset: 0x817AA30 VA: 0x817AA30
	|-IJobExtensions.JobStruct<NativeArrayDisposeJob>.Execute
	|
	|-RVA: 0x817AFB0 Offset: 0x817AFB0 VA: 0x817AFB0
	|-IJobExtensions.JobStruct<__Il2CppFullySharedGenericStructType>.Execute
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817AA98 Offset: 0x817AA98 VA: 0x817AA98
	|-IJobExtensions.JobStruct<NativeArrayDisposeJob>..cctor
	|
	|-RVA: 0x817B150 Offset: 0x817B150 VA: 0x817B150
	|-IJobExtensions.JobStruct<__Il2CppFullySharedGenericStructType>..cctor
	*/
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
internal sealed class ExecuteJobFunction<T> : MulticastDelegate // TypeDefIndex: 42127
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8075628 Offset: 0x8075628 VA: 0x8075628
	|-IJobExtensions.JobStruct.ExecuteJobFunction<NativeArrayDisposeJob>..ctor
	|
	|-RVA: 0x80757BC Offset: 0x80757BC VA: 0x80757BC
	|-IJobExtensions.JobStruct.ExecuteJobFunction<__Il2CppFullySharedGenericStructType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex);
	/* GenericInstMethod :
	|
	|-RVA: 0x80756E4 Offset: 0x80756E4 VA: 0x80756E4
	|-IJobExtensions.JobStruct.ExecuteJobFunction<NativeArrayDisposeJob>.Invoke
	|
	|-RVA: 0x8075878 Offset: 0x8075878 VA: 0x8075878
	|-IJobExtensions.JobStruct.ExecuteJobFunction<__Il2CppFullySharedGenericStructType>.Invoke
	*/
}
