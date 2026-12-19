// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Collections.LowLevel.Unsafe
[Extension]
public static class NativeArrayUnsafeUtility // TypeDefIndex: 42199
{

	// Methods

	// RVA: -1 Offset: -1
	public static NativeArray<T> ConvertExistingDataToNativeArray<T>(void* dataPointer, int length, Allocator allocator) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797163C Offset: 0x797163C VA: 0x797163C
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<BatchCullingOutputDrawCommands>
	|
	|-RVA: 0x7971648 Offset: 0x7971648 VA: 0x7971648
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<BoneWeight>
	|
	|-RVA: 0x7971654 Offset: 0x7971654 VA: 0x7971654
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<BoneWeight1>
	|
	|-RVA: 0x7971660 Offset: 0x7971660 VA: 0x7971660
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<BoneWeight2>
	|
	|-RVA: 0x797166C Offset: 0x797166C VA: 0x797166C
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<byte>
	|
	|-RVA: 0x7971678 Offset: 0x7971678 VA: 0x7971678
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<ContactPairHeader>
	|
	|-RVA: 0x7971684 Offset: 0x7971684 VA: 0x7971684
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<CullingSplit>
	|
	|-RVA: 0x7971690 Offset: 0x7971690 VA: 0x7971690
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>
	|
	|-RVA: 0x797169C Offset: 0x797169C VA: 0x797169C
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<LightDataGI>
	|
	|-RVA: 0x79716A8 Offset: 0x79716A8 VA: 0x79716A8
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Matrix4x4>
	|
	|-RVA: 0x79716B4 Offset: 0x79716B4 VA: 0x79716B4
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<ModifiableContactPair>
	|
	|-RVA: 0x79716C0 Offset: 0x79716C0 VA: 0x79716C0
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Plane>
	|
	|-RVA: 0x79716CC Offset: 0x79716CC VA: 0x79716CC
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Quaternion>
	|
	|-RVA: 0x79716D8 Offset: 0x79716D8 VA: 0x79716D8
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<ushort>
	|
	|-RVA: 0x79716E4 Offset: 0x79716E4 VA: 0x79716E4
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector3>
	|
	|-RVA: 0x79716F0 Offset: 0x79716F0 VA: 0x79716F0
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<__Il2CppFullySharedGenericStructType>
	|
	|-RVA: 0x79716FC Offset: 0x79716FC VA: 0x79716FC
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<SkinnedMeshCombiner.HotVertex>
	|
	|-RVA: 0x7971708 Offset: 0x7971708 VA: 0x7971708
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<SkinnedMeshCombiner.HotVertexNoTangent>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static void* GetUnsafePtr<T>(NativeArray<T> nativeArray) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7971714 Offset: 0x7971714 VA: 0x7971714
	|-NativeArrayUnsafeUtility.GetUnsafePtr<byte>
	|
	|-RVA: 0x7971718 Offset: 0x7971718 VA: 0x7971718
	|-NativeArrayUnsafeUtility.GetUnsafePtr<Vector3>
	|
	|-RVA: 0x797171C Offset: 0x797171C VA: 0x797171C
	|-NativeArrayUnsafeUtility.GetUnsafePtr<__Il2CppFullySharedGenericStructType>
	|
	|-RVA: 0x7971720 Offset: 0x7971720 VA: 0x7971720
	|-NativeArrayUnsafeUtility.GetUnsafePtr<ParticleSystem.Particle>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static void* GetUnsafeReadOnlyPtr<T>(NativeArray<T> nativeArray) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7971724 Offset: 0x7971724 VA: 0x7971724
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<BoneWeight1>
	|
	|-RVA: 0x7971728 Offset: 0x7971728 VA: 0x7971728
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<byte>
	|
	|-RVA: 0x797172C Offset: 0x797172C VA: 0x797172C
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Vector3>
	|
	|-RVA: 0x7971730 Offset: 0x7971730 VA: 0x7971730
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<VertexAttributeDescriptor>
	|
	|-RVA: 0x7971734 Offset: 0x7971734 VA: 0x7971734
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<__Il2CppFullySharedGenericStructType>
	|
	|-RVA: 0x7971738 Offset: 0x7971738 VA: 0x7971738
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<ParticleSystem.Particle>
	*/
}
