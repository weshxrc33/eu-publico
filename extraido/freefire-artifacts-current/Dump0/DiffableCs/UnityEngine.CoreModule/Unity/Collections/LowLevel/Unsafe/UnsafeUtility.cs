// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Collections.LowLevel.Unsafe
[NativeHeader("Runtime/Export/Unsafe/UnsafeUtility.bindings.h")]
[StaticAccessor("UnsafeUtility")]
public static class UnsafeUtility // TypeDefIndex: 42202
{

	// Methods

	// RVA: 0x8D3E1E4 Offset: 0x8D3E1E4 VA: 0x8D3E1E4
	public static void* PinGCObjectAndGetAddress(object target, out ulong gcHandle) { }

	[ThreadSafe]
	// RVA: 0x8D3E248 Offset: 0x8D3E248 VA: 0x8D3E248
	private static void* PinSystemObjectAndGetAddress(object target, out ulong gcHandle) { }

	[ThreadSafe]
	// RVA: 0x8D3E2AC Offset: 0x8D3E2AC VA: 0x8D3E2AC
	public static void ReleaseGCObject(ulong gcHandle) { }

	// RVA: -1 Offset: -1
	public static bool IsBlittable<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EEB18 Offset: 0x79EEB18 VA: 0x79EEB18
	|-UnsafeUtility.IsBlittable<__Il2CppFullySharedGenericStructType>
	*/

	[BurstAuthorizedExternalMethod]
	[ThreadSafe(ThrowsException = false)]
	// RVA: 0x8D3E2FC Offset: 0x8D3E2FC VA: 0x8D3E2FC
	internal static int LeakRecord(IntPtr handle, LeakCategory category, int callstacksToSkip) { }

	[BurstAuthorizedExternalMethod]
	[ThreadSafe(ThrowsException = false)]
	// RVA: 0x8D3E368 Offset: 0x8D3E368 VA: 0x8D3E368
	internal static int LeakErase(IntPtr handle, LeakCategory category) { }

	[ThreadSafe(ThrowsException = true)]
	// RVA: 0x8D3E3CC Offset: 0x8D3E3CC VA: 0x8D3E3CC
	public static void* MallocTracked(long size, int alignment, Allocator allocator, int callstacksToSkip) { }

	[ThreadSafe(ThrowsException = true)]
	// RVA: 0x8D3DEB0 Offset: 0x8D3DEB0 VA: 0x8D3DEB0
	public static void FreeTracked(void* memory, Allocator allocator) { }

	[ThreadSafe(ThrowsException = true)]
	// RVA: 0x8D3E44C Offset: 0x8D3E44C VA: 0x8D3E44C
	public static void* Malloc(long size, int alignment, Allocator allocator) { }

	[ThreadSafe(ThrowsException = true)]
	// RVA: 0x8D3E4B8 Offset: 0x8D3E4B8 VA: 0x8D3E4B8
	public static void Free(void* memory, Allocator allocator) { }

	[ThreadSafe(ThrowsException = true)]
	// RVA: 0x8D3D33C Offset: 0x8D3D33C VA: 0x8D3D33C
	public static void MemCpy(void* destination, void* source, long size) { }

	[ThreadSafe]
	// RVA: 0x8D3E51C Offset: 0x8D3E51C VA: 0x8D3E51C
	public static bool IsBlittable(Type type) { }

	[ThreadSafe]
	// RVA: 0x8D3E56C Offset: 0x8D3E56C VA: 0x8D3E56C
	public static void SetAsMainThread(bool asMainThread) { }

	[ThreadSafe]
	// RVA: 0x8D3E5BC Offset: 0x8D3E5BC VA: 0x8D3E5BC
	public static void SetAsJobAffinity() { }

	// RVA: 0x8D3E5FC Offset: 0x8D3E5FC VA: 0x8D3E5FC
	private static bool IsBlittableValueType(Type t) { }

	// RVA: 0x8D3E66C Offset: 0x8D3E66C VA: 0x8D3E66C
	private static string GetReasonForTypeNonBlittableImpl(Type t, string name) { }

	// RVA: 0x8D3E8AC Offset: 0x8D3E8AC VA: 0x8D3E8AC
	internal static bool IsArrayBlittable(Array arr) { }

	// RVA: -1 Offset: -1
	internal static bool IsGenericListBlittable<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EEBAC Offset: 0x79EEBAC VA: 0x79EEBAC
	|-UnsafeUtility.IsGenericListBlittable<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8D3E950 Offset: 0x8D3E950 VA: 0x8D3E950
	internal static string GetReasonForArrayNonBlittable(Array arr) { }

	// RVA: -1 Offset: -1
	internal static string GetReasonForGenericListNonBlittable<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EEA30 Offset: 0x79EEA30 VA: 0x79EEA30
	|-UnsafeUtility.GetReasonForGenericListNonBlittable<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public static int AlignOf<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EDE8C Offset: 0x79EDE8C VA: 0x79EDE8C
	|-UnsafeUtility.AlignOf<BatchCullingOutputDrawCommands>
	|
	|-RVA: 0x79EDF04 Offset: 0x79EDF04 VA: 0x79EDF04
	|-UnsafeUtility.AlignOf<BoneWeight>
	|
	|-RVA: 0x79EDF7C Offset: 0x79EDF7C VA: 0x79EDF7C
	|-UnsafeUtility.AlignOf<BoneWeight1>
	|
	|-RVA: 0x79EDFF4 Offset: 0x79EDFF4 VA: 0x79EDFF4
	|-UnsafeUtility.AlignOf<BoneWeight2>
	|
	|-RVA: 0x79EE06C Offset: 0x79EE06C VA: 0x79EE06C
	|-UnsafeUtility.AlignOf<byte>
	|
	|-RVA: 0x79EE0E4 Offset: 0x79EE0E4 VA: 0x79EE0E4
	|-UnsafeUtility.AlignOf<Color32>
	|
	|-RVA: 0x79EE15C Offset: 0x79EE15C VA: 0x79EE15C
	|-UnsafeUtility.AlignOf<ContactPairHeader>
	|
	|-RVA: 0x79EE1D4 Offset: 0x79EE1D4 VA: 0x79EE1D4
	|-UnsafeUtility.AlignOf<CullingSplit>
	|
	|-RVA: 0x79EE24C Offset: 0x79EE24C VA: 0x79EE24C
	|-UnsafeUtility.AlignOf<int>
	|
	|-RVA: 0x79EE2C4 Offset: 0x79EE2C4 VA: 0x79EE2C4
	|-UnsafeUtility.AlignOf<IntPtr>
	|
	|-RVA: 0x79EE33C Offset: 0x79EE33C VA: 0x79EE33C
	|-UnsafeUtility.AlignOf<LightDataGI>
	|
	|-RVA: 0x79EE3B4 Offset: 0x79EE3B4 VA: 0x79EE3B4
	|-UnsafeUtility.AlignOf<Matrix4x4>
	|
	|-RVA: 0x79EE42C Offset: 0x79EE42C VA: 0x79EE42C
	|-UnsafeUtility.AlignOf<ModifiableContactPair>
	|
	|-RVA: 0x79EE4A4 Offset: 0x79EE4A4 VA: 0x79EE4A4
	|-UnsafeUtility.AlignOf<Plane>
	|
	|-RVA: 0x79EE51C Offset: 0x79EE51C VA: 0x79EE51C
	|-UnsafeUtility.AlignOf<Quaternion>
	|
	|-RVA: 0x79EE594 Offset: 0x79EE594 VA: 0x79EE594
	|-UnsafeUtility.AlignOf<ushort>
	|
	|-RVA: 0x79EE60C Offset: 0x79EE60C VA: 0x79EE60C
	|-UnsafeUtility.AlignOf<Vector2>
	|
	|-RVA: 0x79EE684 Offset: 0x79EE684 VA: 0x79EE684
	|-UnsafeUtility.AlignOf<Vector3>
	|
	|-RVA: 0x79EE6FC Offset: 0x79EE6FC VA: 0x79EE6FC
	|-UnsafeUtility.AlignOf<Vector4>
	|
	|-RVA: 0x79EE774 Offset: 0x79EE774 VA: 0x79EE774
	|-UnsafeUtility.AlignOf<VertexAttributeDescriptor>
	|
	|-RVA: 0x79EE7EC Offset: 0x79EE7EC VA: 0x79EE7EC
	|-UnsafeUtility.AlignOf<__Il2CppFullySharedGenericStructType>
	|
	|-RVA: 0x79EE8B8 Offset: 0x79EE8B8 VA: 0x79EE8B8
	|-UnsafeUtility.AlignOf<ParticleSystem.Particle>
	|
	|-RVA: 0x79EE930 Offset: 0x79EE930 VA: 0x79EE930
	|-UnsafeUtility.AlignOf<SkinnedMeshCombiner.HotVertex>
	|
	|-RVA: 0x79EE9A8 Offset: 0x79EE9A8 VA: 0x79EE9A8
	|-UnsafeUtility.AlignOf<SkinnedMeshCombiner.HotVertexNoTangent>
	*/

	// RVA: -1 Offset: -1
	public static T ReadArrayElement<T>(void* source, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EEC34 Offset: 0x79EEC34 VA: 0x79EEC34
	|-UnsafeUtility.ReadArrayElement<BatchCullingOutputDrawCommands>
	|
	|-RVA: 0x79EEC58 Offset: 0x79EEC58 VA: 0x79EEC58
	|-UnsafeUtility.ReadArrayElement<BoneWeight>
	|
	|-RVA: 0x79EEC6C Offset: 0x79EEC6C VA: 0x79EEC6C
	|-UnsafeUtility.ReadArrayElement<BoneWeight1>
	|
	|-RVA: 0x79EEC74 Offset: 0x79EEC74 VA: 0x79EEC74
	|-UnsafeUtility.ReadArrayElement<BoneWeight2>
	|
	|-RVA: 0x79EEC80 Offset: 0x79EEC80 VA: 0x79EEC80
	|-UnsafeUtility.ReadArrayElement<byte>
	|
	|-RVA: 0x79EEC88 Offset: 0x79EEC88 VA: 0x79EEC88
	|-UnsafeUtility.ReadArrayElement<Color32>
	|
	|-RVA: 0x79EEC90 Offset: 0x79EEC90 VA: 0x79EEC90
	|-UnsafeUtility.ReadArrayElement<ContactPairHeader>
	|
	|-RVA: 0x79EECAC Offset: 0x79EECAC VA: 0x79EECAC
	|-UnsafeUtility.ReadArrayElement<CullingSplit>
	|
	|-RVA: 0x79EECD0 Offset: 0x79EECD0 VA: 0x79EECD0
	|-UnsafeUtility.ReadArrayElement<int>
	|
	|-RVA: 0x79EECD8 Offset: 0x79EECD8 VA: 0x79EECD8
	|-UnsafeUtility.ReadArrayElement<LightDataGI>
	|
	|-RVA: 0x79EECFC Offset: 0x79EECFC VA: 0x79EECFC
	|-UnsafeUtility.ReadArrayElement<Matrix4x4>
	|
	|-RVA: 0x79EED18 Offset: 0x79EED18 VA: 0x79EED18
	|-UnsafeUtility.ReadArrayElement<ModifiableContactPair>
	|
	|-RVA: 0x79EED44 Offset: 0x79EED44 VA: 0x79EED44
	|-UnsafeUtility.ReadArrayElement<Plane>
	|
	|-RVA: 0x79EED54 Offset: 0x79EED54 VA: 0x79EED54
	|-UnsafeUtility.ReadArrayElement<Quaternion>
	|
	|-RVA: 0x79EED64 Offset: 0x79EED64 VA: 0x79EED64
	|-UnsafeUtility.ReadArrayElement<ushort>
	|
	|-RVA: 0x79EED6C Offset: 0x79EED6C VA: 0x79EED6C
	|-UnsafeUtility.ReadArrayElement<Vector2>
	|
	|-RVA: 0x79EED78 Offset: 0x79EED78 VA: 0x79EED78
	|-UnsafeUtility.ReadArrayElement<Vector3>
	|
	|-RVA: 0x79EED8C Offset: 0x79EED8C VA: 0x79EED8C
	|-UnsafeUtility.ReadArrayElement<Vector4>
	|
	|-RVA: 0x79EED9C Offset: 0x79EED9C VA: 0x79EED9C
	|-UnsafeUtility.ReadArrayElement<VertexAttributeDescriptor>
	|
	|-RVA: 0x79EEDA8 Offset: 0x79EEDA8 VA: 0x79EEDA8
	|-UnsafeUtility.ReadArrayElement<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0x79EEE20 Offset: 0x79EEE20 VA: 0x79EEE20
	|-UnsafeUtility.ReadArrayElement<ParticleSystem.Particle>
	|
	|-RVA: 0x79EEE54 Offset: 0x79EEE54 VA: 0x79EEE54
	|-UnsafeUtility.ReadArrayElement<SkinnedMeshCombiner.HotVertex>
	|
	|-RVA: 0x79EEE70 Offset: 0x79EEE70 VA: 0x79EEE70
	|-UnsafeUtility.ReadArrayElement<SkinnedMeshCombiner.HotVertexNoTangent>
	*/

	// RVA: -1 Offset: -1
	public static T ReadArrayElementWithStride<T>(void* source, int index, int stride) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EEE8C Offset: 0x79EEE8C VA: 0x79EEE8C
	|-UnsafeUtility.ReadArrayElementWithStride<Vector3>
	|
	|-RVA: 0x79EEE9C Offset: 0x79EEE9C VA: 0x79EEE9C
	|-UnsafeUtility.ReadArrayElementWithStride<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static void WriteArrayElement<T>(void* destination, int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EF0FC Offset: 0x79EF0FC VA: 0x79EF0FC
	|-UnsafeUtility.WriteArrayElement<BatchCullingOutputDrawCommands>
	|
	|-RVA: 0x79EF120 Offset: 0x79EF120 VA: 0x79EF120
	|-UnsafeUtility.WriteArrayElement<BoneWeight>
	|
	|-RVA: 0x79EF134 Offset: 0x79EF134 VA: 0x79EF134
	|-UnsafeUtility.WriteArrayElement<BoneWeight1>
	|
	|-RVA: 0x79EF13C Offset: 0x79EF13C VA: 0x79EF13C
	|-UnsafeUtility.WriteArrayElement<BoneWeight2>
	|
	|-RVA: 0x79EF148 Offset: 0x79EF148 VA: 0x79EF148
	|-UnsafeUtility.WriteArrayElement<byte>
	|
	|-RVA: 0x79EF150 Offset: 0x79EF150 VA: 0x79EF150
	|-UnsafeUtility.WriteArrayElement<Color32>
	|
	|-RVA: 0x79EF158 Offset: 0x79EF158 VA: 0x79EF158
	|-UnsafeUtility.WriteArrayElement<ContactPairHeader>
	|
	|-RVA: 0x79EF174 Offset: 0x79EF174 VA: 0x79EF174
	|-UnsafeUtility.WriteArrayElement<CullingSplit>
	|
	|-RVA: 0x79EF188 Offset: 0x79EF188 VA: 0x79EF188
	|-UnsafeUtility.WriteArrayElement<int>
	|
	|-RVA: 0x79EF190 Offset: 0x79EF190 VA: 0x79EF190
	|-UnsafeUtility.WriteArrayElement<LightDataGI>
	|
	|-RVA: 0x79EF1A4 Offset: 0x79EF1A4 VA: 0x79EF1A4
	|-UnsafeUtility.WriteArrayElement<Matrix4x4>
	|
	|-RVA: 0x79EF1C0 Offset: 0x79EF1C0 VA: 0x79EF1C0
	|-UnsafeUtility.WriteArrayElement<ModifiableContactPair>
	|
	|-RVA: 0x79EF1D4 Offset: 0x79EF1D4 VA: 0x79EF1D4
	|-UnsafeUtility.WriteArrayElement<Plane>
	|
	|-RVA: 0x79EF1E4 Offset: 0x79EF1E4 VA: 0x79EF1E4
	|-UnsafeUtility.WriteArrayElement<Quaternion>
	|
	|-RVA: 0x79EF1F4 Offset: 0x79EF1F4 VA: 0x79EF1F4
	|-UnsafeUtility.WriteArrayElement<ushort>
	|
	|-RVA: 0x79EF1FC Offset: 0x79EF1FC VA: 0x79EF1FC
	|-UnsafeUtility.WriteArrayElement<Vector2>
	|
	|-RVA: 0x79EF208 Offset: 0x79EF208 VA: 0x79EF208
	|-UnsafeUtility.WriteArrayElement<Vector3>
	|
	|-RVA: 0x79EF21C Offset: 0x79EF21C VA: 0x79EF21C
	|-UnsafeUtility.WriteArrayElement<Vector4>
	|
	|-RVA: 0x79EF22C Offset: 0x79EF22C VA: 0x79EF22C
	|-UnsafeUtility.WriteArrayElement<VertexAttributeDescriptor>
	|
	|-RVA: 0x79EF238 Offset: 0x79EF238 VA: 0x79EF238
	|-UnsafeUtility.WriteArrayElement<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0x79EF3A0 Offset: 0x79EF3A0 VA: 0x79EF3A0
	|-UnsafeUtility.WriteArrayElement<ParticleSystem.Particle>
	|
	|-RVA: 0x79EF3B4 Offset: 0x79EF3B4 VA: 0x79EF3B4
	|-UnsafeUtility.WriteArrayElement<SkinnedMeshCombiner.HotVertex>
	|
	|-RVA: 0x79EF3D0 Offset: 0x79EF3D0 VA: 0x79EF3D0
	|-UnsafeUtility.WriteArrayElement<SkinnedMeshCombiner.HotVertexNoTangent>
	*/

	// RVA: -1 Offset: -1
	public static void* AddressOf<T>(ref T output) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EDE80 Offset: 0x79EDE80 VA: 0x79EDE80
	|-UnsafeUtility.AddressOf<Hash128>
	|
	|-RVA: 0x79EDE84 Offset: 0x79EDE84 VA: 0x79EDE84
	|-UnsafeUtility.AddressOf<__Il2CppFullySharedGenericStructType>
	|
	|-RVA: 0x79EDE88 Offset: 0x79EDE88 VA: 0x79EDE88
	|-UnsafeUtility.AddressOf<SceneEditObjectMeshCombiner.CombineTextureKey>
	*/

	// RVA: -1 Offset: -1
	public static int SizeOf<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EEF1C Offset: 0x79EEF1C VA: 0x79EEF1C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<BatchCullingOutputDrawCommands>>
	|
	|-RVA: 0x79EEF24 Offset: 0x79EEF24 VA: 0x79EEF24
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<BoneWeight>>
	|
	|-RVA: 0x79EEF2C Offset: 0x79EEF2C VA: 0x79EEF2C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<BoneWeight1>>
	|
	|-RVA: 0x79EEF34 Offset: 0x79EEF34 VA: 0x79EEF34
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<BoneWeight2>>
	|
	|-RVA: 0x79EEF3C Offset: 0x79EEF3C VA: 0x79EEF3C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<byte>>
	|
	|-RVA: 0x79EEF44 Offset: 0x79EEF44 VA: 0x79EEF44
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Color32>>
	|
	|-RVA: 0x79EEF4C Offset: 0x79EEF4C VA: 0x79EEF4C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<ContactPairHeader>>
	|
	|-RVA: 0x79EEF54 Offset: 0x79EEF54 VA: 0x79EEF54
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<CullingSplit>>
	|
	|-RVA: 0x79EEF5C Offset: 0x79EEF5C VA: 0x79EEF5C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<int>>
	|
	|-RVA: 0x79EEF64 Offset: 0x79EEF64 VA: 0x79EEF64
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<IntPtr>>
	|
	|-RVA: 0x79EEF6C Offset: 0x79EEF6C VA: 0x79EEF6C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<LightDataGI>>
	|
	|-RVA: 0x79EEF74 Offset: 0x79EEF74 VA: 0x79EEF74
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Matrix4x4>>
	|
	|-RVA: 0x79EEF7C Offset: 0x79EEF7C VA: 0x79EEF7C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<ModifiableContactPair>>
	|
	|-RVA: 0x79EEF84 Offset: 0x79EEF84 VA: 0x79EEF84
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Plane>>
	|
	|-RVA: 0x79EEF8C Offset: 0x79EEF8C VA: 0x79EEF8C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Quaternion>>
	|
	|-RVA: 0x79EEF94 Offset: 0x79EEF94 VA: 0x79EEF94
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<ushort>>
	|
	|-RVA: 0x79EEF9C Offset: 0x79EEF9C VA: 0x79EEF9C
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Vector2>>
	|
	|-RVA: 0x79EEFA4 Offset: 0x79EEFA4 VA: 0x79EEFA4
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Vector3>>
	|
	|-RVA: 0x79EEFAC Offset: 0x79EEFAC VA: 0x79EEFAC
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Vector4>>
	|
	|-RVA: 0x79EEFB4 Offset: 0x79EEFB4 VA: 0x79EEFB4
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<VertexAttributeDescriptor>>
	|
	|-RVA: 0x79EEFBC Offset: 0x79EEFBC VA: 0x79EEFBC
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<ParticleSystem.Particle>>
	|
	|-RVA: 0x79EEFC4 Offset: 0x79EEFC4 VA: 0x79EEFC4
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<SkinnedMeshCombiner.HotVertex>>
	|
	|-RVA: 0x79EEFCC Offset: 0x79EEFCC VA: 0x79EEFCC
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<SkinnedMeshCombiner.HotVertexNoTangent>>
	|
	|-RVA: 0x79EEFD4 Offset: 0x79EEFD4 VA: 0x79EEFD4
	|-UnsafeUtility.SizeOf<BatchCullingOutputDrawCommands>
	|
	|-RVA: 0x79EEFDC Offset: 0x79EEFDC VA: 0x79EEFDC
	|-UnsafeUtility.SizeOf<BoneWeight>
	|
	|-RVA: 0x79EEFE4 Offset: 0x79EEFE4 VA: 0x79EEFE4
	|-UnsafeUtility.SizeOf<BoneWeight1>
	|
	|-RVA: 0x79EEFEC Offset: 0x79EEFEC VA: 0x79EEFEC
	|-UnsafeUtility.SizeOf<BoneWeight2>
	|
	|-RVA: 0x79EEFF4 Offset: 0x79EEFF4 VA: 0x79EEFF4
	|-UnsafeUtility.SizeOf<byte>
	|
	|-RVA: 0x79EEFFC Offset: 0x79EEFFC VA: 0x79EEFFC
	|-UnsafeUtility.SizeOf<Color32>
	|
	|-RVA: 0x79EF004 Offset: 0x79EF004 VA: 0x79EF004
	|-UnsafeUtility.SizeOf<ContactPairHeader>
	|
	|-RVA: 0x79EF00C Offset: 0x79EF00C VA: 0x79EF00C
	|-UnsafeUtility.SizeOf<CullingSplit>
	|
	|-RVA: 0x79EF014 Offset: 0x79EF014 VA: 0x79EF014
	|-UnsafeUtility.SizeOf<int>
	|
	|-RVA: 0x79EF01C Offset: 0x79EF01C VA: 0x79EF01C
	|-UnsafeUtility.SizeOf<IntPtr>
	|
	|-RVA: 0x79EF024 Offset: 0x79EF024 VA: 0x79EF024
	|-UnsafeUtility.SizeOf<LightDataGI>
	|
	|-RVA: 0x79EF02C Offset: 0x79EF02C VA: 0x79EF02C
	|-UnsafeUtility.SizeOf<Matrix4x4>
	|
	|-RVA: 0x79EF034 Offset: 0x79EF034 VA: 0x79EF034
	|-UnsafeUtility.SizeOf<ModifiableContactPair>
	|
	|-RVA: 0x79EF03C Offset: 0x79EF03C VA: 0x79EF03C
	|-UnsafeUtility.SizeOf<Plane>
	|
	|-RVA: 0x79EF044 Offset: 0x79EF044 VA: 0x79EF044
	|-UnsafeUtility.SizeOf<Quaternion>
	|
	|-RVA: 0x79EF04C Offset: 0x79EF04C VA: 0x79EF04C
	|-UnsafeUtility.SizeOf<SubMeshDescriptor>
	|
	|-RVA: 0x79EF054 Offset: 0x79EF054 VA: 0x79EF054
	|-UnsafeUtility.SizeOf<ushort>
	|
	|-RVA: 0x79EF05C Offset: 0x79EF05C VA: 0x79EF05C
	|-UnsafeUtility.SizeOf<Vector2>
	|
	|-RVA: 0x79EF064 Offset: 0x79EF064 VA: 0x79EF064
	|-UnsafeUtility.SizeOf<Vector3>
	|
	|-RVA: 0x79EF06C Offset: 0x79EF06C VA: 0x79EF06C
	|-UnsafeUtility.SizeOf<Vector4>
	|
	|-RVA: 0x79EF074 Offset: 0x79EF074 VA: 0x79EF074
	|-UnsafeUtility.SizeOf<VertexAttributeDescriptor>
	|
	|-RVA: 0x79EF07C Offset: 0x79EF07C VA: 0x79EF07C
	|-UnsafeUtility.SizeOf<__Il2CppFullySharedGenericStructType>
	|
	|-RVA: 0x79EF0DC Offset: 0x79EF0DC VA: 0x79EF0DC
	|-UnsafeUtility.SizeOf<ParticleSystem.Particle>
	|
	|-RVA: 0x79EF0E4 Offset: 0x79EF0E4 VA: 0x79EF0E4
	|-UnsafeUtility.SizeOf<SceneEditObjectMeshCombiner.CombineTextureKey>
	|
	|-RVA: 0x79EF0EC Offset: 0x79EF0EC VA: 0x79EF0EC
	|-UnsafeUtility.SizeOf<SkinnedMeshCombiner.HotVertex>
	|
	|-RVA: 0x79EF0F4 Offset: 0x79EF0F4 VA: 0x79EF0F4
	|-UnsafeUtility.SizeOf<SkinnedMeshCombiner.HotVertexNoTangent>
	*/

	// RVA: -1 Offset: -1
	public static ref T As<U, T>(ref U from) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EEA20 Offset: 0x79EEA20 VA: 0x79EEA20
	|-UnsafeUtility.As<object, object>
	|
	|-RVA: 0x79EEA24 Offset: 0x79EEA24 VA: 0x79EEA24
	|-UnsafeUtility.As<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static ref T AsRef<T>(void* ptr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EEA28 Offset: 0x79EEA28 VA: 0x79EEA28
	|-UnsafeUtility.AsRef<IntPtr>
	|
	|-RVA: 0x79EEA2C Offset: 0x79EEA2C VA: 0x79EEA2C
	|-UnsafeUtility.AsRef<__Il2CppFullySharedGenericStructType>
	*/
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
private struct AlignOfHelper<T> // TypeDefIndex: 42201
{

	// Fields
	public byte dummy; // 0x0
	public T data; // 0x0
}
