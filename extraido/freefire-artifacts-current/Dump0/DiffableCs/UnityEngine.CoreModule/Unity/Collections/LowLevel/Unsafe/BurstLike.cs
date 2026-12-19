// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Collections.LowLevel.Unsafe
[StaticAccessor("BurstLike")]
[NativeHeader(<HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , )]
internal static class BurstLike // TypeDefIndex: 42184
{
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[IsReadOnly]
internal struct SharedStatic<T> // TypeDefIndex: 42182
{

	// Fields
	private readonly void* _buffer; // 0x0

	// Properties
	public T Data { get; }

	// Methods

	// RVA: -1 Offset: -1
	private void .ctor(void* buffer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9304 Offset: 0x85C9304 VA: 0x85C9304
	|-BurstLike.SharedStatic<IntPtr>..ctor
	|
	|-RVA: 0x85C93DC Offset: 0x85C93DC VA: 0x85C93DC
	|-BurstLike.SharedStatic<__Il2CppFullySharedGenericStructType>..ctor
	*/

	// RVA: -1 Offset: -1
	public ref T get_Data() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85C9314 Offset: 0x85C9314 VA: 0x85C9314
	|-BurstLike.SharedStatic<IntPtr>.get_Data
	|
	|-RVA: 0x85C93EC Offset: 0x85C93EC VA: 0x85C93EC
	|-BurstLike.SharedStatic<__Il2CppFullySharedGenericStructType>.get_Data
	*/

	// RVA: -1 Offset: -1
	public static BurstLike.SharedStatic<T> GetOrCreate<TContext>(uint alignment = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784C900 Offset: 0x784C900 VA: 0x784C900
	|-BurstLike.SharedStatic<IntPtr>.GetOrCreate<IJobExtensions.JobStruct<NativeArrayDisposeJob>>
	|
	|-RVA: 0x784C9F8 Offset: 0x784C9F8 VA: 0x784C9F8
	|-BurstLike.SharedStatic<__Il2CppFullySharedGenericStructType>.GetOrCreate<__Il2CppFullySharedGenericType>
	*/
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
internal static class SharedStatic // TypeDefIndex: 42183
{

	// Methods

	// RVA: 0x8D3E030 Offset: 0x8D3E030 VA: 0x8D3E030
	public static void* GetOrCreateSharedStaticInternal(long getHashCode64, long getSubHashCode64, uint sizeOf, uint alignment) { }
}
