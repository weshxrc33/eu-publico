// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
public static class Buffer // TypeDefIndex: 40136
{

	// Methods

	// RVA: 0x8BA3354 Offset: 0x8BA3354 VA: 0x8BA3354
	internal static bool InternalBlockCopy(Array src, int srcOffsetBytes, Array dst, int dstOffsetBytes, int byteCount) { }

	// RVA: 0x8BA3358 Offset: 0x8BA3358 VA: 0x8BA3358
	internal static int IndexOfByte(byte* src, byte value, int index, int count) { }

	// RVA: 0x8BA34C8 Offset: 0x8BA34C8 VA: 0x8BA34C8
	private static int _ByteLength(Array array) { }

	// RVA: 0x8BA34CC Offset: 0x8BA34CC VA: 0x8BA34CC
	internal static void ZeroMemory(byte* src, long len) { }

	[ReliabilityContract]
	// RVA: 0x8BA3514 Offset: 0x8BA3514 VA: 0x8BA3514
	internal static void Memcpy(byte* pDest, int destIndex, byte[] src, int srcIndex, int len) { }

	// RVA: 0x8BA37FC Offset: 0x8BA37FC VA: 0x8BA37FC
	internal static void InternalMemcpy(byte* dest, byte* src, int count) { }

	// RVA: 0x8BA3800 Offset: 0x8BA3800 VA: 0x8BA3800
	public static int ByteLength(Array array) { }

	// RVA: 0x8BA38B4 Offset: 0x8BA38B4 VA: 0x8BA38B4
	public static void BlockCopy(Array src, int srcOffset, Array dst, int dstOffset, int count) { }

	[CLSCompliant(false)]
	// RVA: 0x8BA3A90 Offset: 0x8BA3A90 VA: 0x8BA3A90
	public static void MemoryCopy(void* source, void* destination, long destinationSizeInBytes, long sourceBytesToCopy) { }

	// RVA: 0x8BA3BE0 Offset: 0x8BA3BE0 VA: 0x8BA3BE0
	internal static void memcpy4(byte* dest, byte* src, int size) { }

	// RVA: 0x8BA3C84 Offset: 0x8BA3C84 VA: 0x8BA3C84
	internal static void memcpy2(byte* dest, byte* src, int size) { }

	// RVA: 0x8BA3D18 Offset: 0x8BA3D18 VA: 0x8BA3D18
	private static void memcpy1(byte* dest, byte* src, int size) { }

	// RVA: 0x8BA3554 Offset: 0x8BA3554 VA: 0x8BA3554
	internal static void Memcpy(byte* dest, byte* src, int len) { }

	// RVA: 0x8BA3BBC Offset: 0x8BA3BBC VA: 0x8BA3BBC
	internal static void Memmove(byte* dest, byte* src, uint len) { }

	// RVA: -1 Offset: -1
	internal static void Memmove<T>(ref T destination, ref T source, ulong elementCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DF45C Offset: 0x78DF45C VA: 0x78DF45C
	|-Buffer.Memmove<BatchCullingOutputDrawCommands>
	|
	|-RVA: 0x78DF46C Offset: 0x78DF46C VA: 0x78DF46C
	|-Buffer.Memmove<BoneWeight>
	|
	|-RVA: 0x78DF478 Offset: 0x78DF478 VA: 0x78DF478
	|-Buffer.Memmove<BoneWeight1>
	|
	|-RVA: 0x78DF484 Offset: 0x78DF484 VA: 0x78DF484
	|-Buffer.Memmove<BoneWeight2>
	|
	|-RVA: 0x78DF490 Offset: 0x78DF490 VA: 0x78DF490
	|-Buffer.Memmove<byte>
	|
	|-RVA: 0x78DF498 Offset: 0x78DF498 VA: 0x78DF498
	|-Buffer.Memmove<char>
	|
	|-RVA: 0x78DF4A4 Offset: 0x78DF4A4 VA: 0x78DF4A4
	|-Buffer.Memmove<Color32>
	|
	|-RVA: 0x78DF4B0 Offset: 0x78DF4B0 VA: 0x78DF4B0
	|-Buffer.Memmove<ContactPairHeader>
	|
	|-RVA: 0x78DF4C0 Offset: 0x78DF4C0 VA: 0x78DF4C0
	|-Buffer.Memmove<CullingSplit>
	|
	|-RVA: 0x78DF4D0 Offset: 0x78DF4D0 VA: 0x78DF4D0
	|-Buffer.Memmove<int>
	|
	|-RVA: 0x78DF4DC Offset: 0x78DF4DC VA: 0x78DF4DC
	|-Buffer.Memmove<LightDataGI>
	|
	|-RVA: 0x78DF4EC Offset: 0x78DF4EC VA: 0x78DF4EC
	|-Buffer.Memmove<Matrix4x4>
	|
	|-RVA: 0x78DF4F8 Offset: 0x78DF4F8 VA: 0x78DF4F8
	|-Buffer.Memmove<ModifiableContactPair>
	|
	|-RVA: 0x78DF508 Offset: 0x78DF508 VA: 0x78DF508
	|-Buffer.Memmove<Plane>
	|
	|-RVA: 0x78DF514 Offset: 0x78DF514 VA: 0x78DF514
	|-Buffer.Memmove<Quaternion>
	|
	|-RVA: 0x78DF520 Offset: 0x78DF520 VA: 0x78DF520
	|-Buffer.Memmove<ushort>
	|
	|-RVA: 0x78DF52C Offset: 0x78DF52C VA: 0x78DF52C
	|-Buffer.Memmove<uint>
	|
	|-RVA: 0x78DF538 Offset: 0x78DF538 VA: 0x78DF538
	|-Buffer.Memmove<Vector2>
	|
	|-RVA: 0x78DF544 Offset: 0x78DF544 VA: 0x78DF544
	|-Buffer.Memmove<Vector3>
	|
	|-RVA: 0x78DF554 Offset: 0x78DF554 VA: 0x78DF554
	|-Buffer.Memmove<Vector4>
	|
	|-RVA: 0x78DF560 Offset: 0x78DF560 VA: 0x78DF560
	|-Buffer.Memmove<VertexAttributeDescriptor>
	|
	|-RVA: 0x78DF56C Offset: 0x78DF56C VA: 0x78DF56C
	|-Buffer.Memmove<__Il2CppFullySharedGenericType>
	|
	|-RVA: 0x78DF6F8 Offset: 0x78DF6F8 VA: 0x78DF6F8
	|-Buffer.Memmove<jvalue>
	|
	|-RVA: 0x78DF704 Offset: 0x78DF704 VA: 0x78DF704
	|-Buffer.Memmove<ParticleSystem.Particle>
	|
	|-RVA: 0x78DF714 Offset: 0x78DF714 VA: 0x78DF714
	|-Buffer.Memmove<SkinnedMeshCombiner.HotVertex>
	|
	|-RVA: 0x78DF724 Offset: 0x78DF724 VA: 0x78DF724
	|-Buffer.Memmove<SkinnedMeshCombiner.HotVertexNoTangent>
	*/
}
