// Dll : mscorlib.dll
// Namespace: System
[DefaultMember("Item")]
[IsByRefLike]
[DebuggerDisplay("{ToString(),raw}")]
[NonVersionable]
[DebuggerTypeProxy]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
public struct ReadOnlySpan<T> // TypeDefIndex: 40056
{

	// Fields
	internal readonly ByReference<T> _pointer; // 0x0
	private readonly int _length; // 0x0

	// Properties
	[IsReadOnly]
	public T Item { get; }
	public int Length { get; }
	public bool IsEmpty { get; }
	public static ReadOnlySpan<T> Empty { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ADDB8 Offset: 0x85ADDB8 VA: 0x85ADDB8
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x85AE6C0 Offset: 0x85AE6C0 VA: 0x85AE6C0
	|-ReadOnlySpan<BoneWeight>..ctor
	|
	|-RVA: 0x85AEFC4 Offset: 0x85AEFC4 VA: 0x85AEFC4
	|-ReadOnlySpan<BoneWeight1>..ctor
	|
	|-RVA: 0x85AF8E4 Offset: 0x85AF8E4 VA: 0x85AF8E4
	|-ReadOnlySpan<BoneWeight2>..ctor
	|
	|-RVA: 0x85B0204 Offset: 0x85B0204 VA: 0x85B0204
	|-ReadOnlySpan<byte>..ctor
	|
	|-RVA: 0x85B0B24 Offset: 0x85B0B24 VA: 0x85B0B24
	|-ReadOnlySpan<char>..ctor
	|
	|-RVA: 0x85B1444 Offset: 0x85B1444 VA: 0x85B1444
	|-ReadOnlySpan<Color32>..ctor
	|
	|-RVA: 0x85B1D64 Offset: 0x85B1D64 VA: 0x85B1D64
	|-ReadOnlySpan<ContactPairHeader>..ctor
	|
	|-RVA: 0x85B266C Offset: 0x85B266C VA: 0x85B266C
	|-ReadOnlySpan<CullingSplit>..ctor
	|
	|-RVA: 0x85B2F74 Offset: 0x85B2F74 VA: 0x85B2F74
	|-ReadOnlySpan<int>..ctor
	|
	|-RVA: 0x85B3894 Offset: 0x85B3894 VA: 0x85B3894
	|-ReadOnlySpan<LightDataGI>..ctor
	|
	|-RVA: 0x85B419C Offset: 0x85B419C VA: 0x85B419C
	|-ReadOnlySpan<Matrix4x4>..ctor
	|
	|-RVA: 0x85B4AA0 Offset: 0x85B4AA0 VA: 0x85B4AA0
	|-ReadOnlySpan<ModifiableContactPair>..ctor
	|
	|-RVA: 0x85B53A8 Offset: 0x85B53A8 VA: 0x85B53A8
	|-ReadOnlySpan<Plane>..ctor
	|
	|-RVA: 0x85B5CC8 Offset: 0x85B5CC8 VA: 0x85B5CC8
	|-ReadOnlySpan<Quaternion>..ctor
	|
	|-RVA: 0x85B65E8 Offset: 0x85B65E8 VA: 0x85B65E8
	|-ReadOnlySpan<ushort>..ctor
	|
	|-RVA: 0x85B6F08 Offset: 0x85B6F08 VA: 0x85B6F08
	|-ReadOnlySpan<uint>..ctor
	|
	|-RVA: 0x85B8520 Offset: 0x85B8520 VA: 0x85B8520
	|-ReadOnlySpan<Vector2>..ctor
	|
	|-RVA: 0x85B8E40 Offset: 0x85B8E40 VA: 0x85B8E40
	|-ReadOnlySpan<Vector3>..ctor
	|
	|-RVA: 0x85B9748 Offset: 0x85B9748 VA: 0x85B9748
	|-ReadOnlySpan<Vector4>..ctor
	|
	|-RVA: 0x85BA068 Offset: 0x85BA068 VA: 0x85BA068
	|-ReadOnlySpan<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x85BA988 Offset: 0x85BA988 VA: 0x85BA988
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x85BB890 Offset: 0x85BB890 VA: 0x85BB890
	|-ReadOnlySpan<jvalue>..ctor
	|
	|-RVA: 0x85BC1B0 Offset: 0x85BC1B0 VA: 0x85BC1B0
	|-ReadOnlySpan<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x85BCAB8 Offset: 0x85BCAB8 VA: 0x85BCAB8
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x85BD3C0 Offset: 0x85BD3C0 VA: 0x85BD3C0
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T[] array, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ADDD8 Offset: 0x85ADDD8 VA: 0x85ADDD8
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x85AE6E0 Offset: 0x85AE6E0 VA: 0x85AE6E0
	|-ReadOnlySpan<BoneWeight>..ctor
	|
	|-RVA: 0x85AEFE4 Offset: 0x85AEFE4 VA: 0x85AEFE4
	|-ReadOnlySpan<BoneWeight1>..ctor
	|
	|-RVA: 0x85AF904 Offset: 0x85AF904 VA: 0x85AF904
	|-ReadOnlySpan<BoneWeight2>..ctor
	|
	|-RVA: 0x85B0224 Offset: 0x85B0224 VA: 0x85B0224
	|-ReadOnlySpan<byte>..ctor
	|
	|-RVA: 0x85B0B44 Offset: 0x85B0B44 VA: 0x85B0B44
	|-ReadOnlySpan<char>..ctor
	|
	|-RVA: 0x85B1464 Offset: 0x85B1464 VA: 0x85B1464
	|-ReadOnlySpan<Color32>..ctor
	|
	|-RVA: 0x85B1D84 Offset: 0x85B1D84 VA: 0x85B1D84
	|-ReadOnlySpan<ContactPairHeader>..ctor
	|
	|-RVA: 0x85B268C Offset: 0x85B268C VA: 0x85B268C
	|-ReadOnlySpan<CullingSplit>..ctor
	|
	|-RVA: 0x85B2F94 Offset: 0x85B2F94 VA: 0x85B2F94
	|-ReadOnlySpan<int>..ctor
	|
	|-RVA: 0x85B38B4 Offset: 0x85B38B4 VA: 0x85B38B4
	|-ReadOnlySpan<LightDataGI>..ctor
	|
	|-RVA: 0x85B41BC Offset: 0x85B41BC VA: 0x85B41BC
	|-ReadOnlySpan<Matrix4x4>..ctor
	|
	|-RVA: 0x85B4AC0 Offset: 0x85B4AC0 VA: 0x85B4AC0
	|-ReadOnlySpan<ModifiableContactPair>..ctor
	|
	|-RVA: 0x85B53C8 Offset: 0x85B53C8 VA: 0x85B53C8
	|-ReadOnlySpan<Plane>..ctor
	|
	|-RVA: 0x85B5CE8 Offset: 0x85B5CE8 VA: 0x85B5CE8
	|-ReadOnlySpan<Quaternion>..ctor
	|
	|-RVA: 0x85B6608 Offset: 0x85B6608 VA: 0x85B6608
	|-ReadOnlySpan<ushort>..ctor
	|
	|-RVA: 0x85B6F28 Offset: 0x85B6F28 VA: 0x85B6F28
	|-ReadOnlySpan<uint>..ctor
	|
	|-RVA: 0x85B8540 Offset: 0x85B8540 VA: 0x85B8540
	|-ReadOnlySpan<Vector2>..ctor
	|
	|-RVA: 0x85B8E60 Offset: 0x85B8E60 VA: 0x85B8E60
	|-ReadOnlySpan<Vector3>..ctor
	|
	|-RVA: 0x85B9768 Offset: 0x85B9768 VA: 0x85B9768
	|-ReadOnlySpan<Vector4>..ctor
	|
	|-RVA: 0x85BA088 Offset: 0x85BA088 VA: 0x85BA088
	|-ReadOnlySpan<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x85BA9A8 Offset: 0x85BA9A8 VA: 0x85BA9A8
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x85BB8B0 Offset: 0x85BB8B0 VA: 0x85BB8B0
	|-ReadOnlySpan<jvalue>..ctor
	|
	|-RVA: 0x85BC1D0 Offset: 0x85BC1D0 VA: 0x85BC1D0
	|-ReadOnlySpan<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x85BCAD8 Offset: 0x85BCAD8 VA: 0x85BCAD8
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x85BD3E0 Offset: 0x85BD3E0 VA: 0x85BD3E0
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	[CLSCompliant(false)]
	// RVA: -1 Offset: -1
	public void .ctor(void* pointer, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ADE68 Offset: 0x85ADE68 VA: 0x85ADE68
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x85AE76C Offset: 0x85AE76C VA: 0x85AE76C
	|-ReadOnlySpan<BoneWeight>..ctor
	|
	|-RVA: 0x85AF070 Offset: 0x85AF070 VA: 0x85AF070
	|-ReadOnlySpan<BoneWeight1>..ctor
	|
	|-RVA: 0x85AF990 Offset: 0x85AF990 VA: 0x85AF990
	|-ReadOnlySpan<BoneWeight2>..ctor
	|
	|-RVA: 0x85B02B0 Offset: 0x85B02B0 VA: 0x85B02B0
	|-ReadOnlySpan<byte>..ctor
	|
	|-RVA: 0x85B0BD0 Offset: 0x85B0BD0 VA: 0x85B0BD0
	|-ReadOnlySpan<char>..ctor
	|
	|-RVA: 0x85B14F0 Offset: 0x85B14F0 VA: 0x85B14F0
	|-ReadOnlySpan<Color32>..ctor
	|
	|-RVA: 0x85B1E14 Offset: 0x85B1E14 VA: 0x85B1E14
	|-ReadOnlySpan<ContactPairHeader>..ctor
	|
	|-RVA: 0x85B271C Offset: 0x85B271C VA: 0x85B271C
	|-ReadOnlySpan<CullingSplit>..ctor
	|
	|-RVA: 0x85B3020 Offset: 0x85B3020 VA: 0x85B3020
	|-ReadOnlySpan<int>..ctor
	|
	|-RVA: 0x85B3944 Offset: 0x85B3944 VA: 0x85B3944
	|-ReadOnlySpan<LightDataGI>..ctor
	|
	|-RVA: 0x85B4248 Offset: 0x85B4248 VA: 0x85B4248
	|-ReadOnlySpan<Matrix4x4>..ctor
	|
	|-RVA: 0x85B4B50 Offset: 0x85B4B50 VA: 0x85B4B50
	|-ReadOnlySpan<ModifiableContactPair>..ctor
	|
	|-RVA: 0x85B5454 Offset: 0x85B5454 VA: 0x85B5454
	|-ReadOnlySpan<Plane>..ctor
	|
	|-RVA: 0x85B5D74 Offset: 0x85B5D74 VA: 0x85B5D74
	|-ReadOnlySpan<Quaternion>..ctor
	|
	|-RVA: 0x85B6694 Offset: 0x85B6694 VA: 0x85B6694
	|-ReadOnlySpan<ushort>..ctor
	|
	|-RVA: 0x85B6FB4 Offset: 0x85B6FB4 VA: 0x85B6FB4
	|-ReadOnlySpan<uint>..ctor
	|
	|-RVA: 0x85B85CC Offset: 0x85B85CC VA: 0x85B85CC
	|-ReadOnlySpan<Vector2>..ctor
	|
	|-RVA: 0x85B8EF0 Offset: 0x85B8EF0 VA: 0x85B8EF0
	|-ReadOnlySpan<Vector3>..ctor
	|
	|-RVA: 0x85B97F4 Offset: 0x85B97F4 VA: 0x85B97F4
	|-ReadOnlySpan<Vector4>..ctor
	|
	|-RVA: 0x85BA114 Offset: 0x85BA114 VA: 0x85BA114
	|-ReadOnlySpan<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x85BAAD8 Offset: 0x85BAAD8 VA: 0x85BAAD8
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x85BB93C Offset: 0x85BB93C VA: 0x85BB93C
	|-ReadOnlySpan<jvalue>..ctor
	|
	|-RVA: 0x85BC260 Offset: 0x85BC260 VA: 0x85BC260
	|-ReadOnlySpan<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x85BCB68 Offset: 0x85BCB68 VA: 0x85BCB68
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x85BD470 Offset: 0x85BD470 VA: 0x85BD470
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(ref T ptr, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ADEC0 Offset: 0x85ADEC0 VA: 0x85ADEC0
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x85AE7C4 Offset: 0x85AE7C4 VA: 0x85AE7C4
	|-ReadOnlySpan<BoneWeight>..ctor
	|
	|-RVA: 0x85AF0C8 Offset: 0x85AF0C8 VA: 0x85AF0C8
	|-ReadOnlySpan<BoneWeight1>..ctor
	|
	|-RVA: 0x85AF9E8 Offset: 0x85AF9E8 VA: 0x85AF9E8
	|-ReadOnlySpan<BoneWeight2>..ctor
	|
	|-RVA: 0x85B0308 Offset: 0x85B0308 VA: 0x85B0308
	|-ReadOnlySpan<byte>..ctor
	|
	|-RVA: 0x85B0C28 Offset: 0x85B0C28 VA: 0x85B0C28
	|-ReadOnlySpan<char>..ctor
	|
	|-RVA: 0x85B1548 Offset: 0x85B1548 VA: 0x85B1548
	|-ReadOnlySpan<Color32>..ctor
	|
	|-RVA: 0x85B1E6C Offset: 0x85B1E6C VA: 0x85B1E6C
	|-ReadOnlySpan<ContactPairHeader>..ctor
	|
	|-RVA: 0x85B2774 Offset: 0x85B2774 VA: 0x85B2774
	|-ReadOnlySpan<CullingSplit>..ctor
	|
	|-RVA: 0x85B3078 Offset: 0x85B3078 VA: 0x85B3078
	|-ReadOnlySpan<int>..ctor
	|
	|-RVA: 0x85B399C Offset: 0x85B399C VA: 0x85B399C
	|-ReadOnlySpan<LightDataGI>..ctor
	|
	|-RVA: 0x85B42A0 Offset: 0x85B42A0 VA: 0x85B42A0
	|-ReadOnlySpan<Matrix4x4>..ctor
	|
	|-RVA: 0x85B4BA8 Offset: 0x85B4BA8 VA: 0x85B4BA8
	|-ReadOnlySpan<ModifiableContactPair>..ctor
	|
	|-RVA: 0x85B54AC Offset: 0x85B54AC VA: 0x85B54AC
	|-ReadOnlySpan<Plane>..ctor
	|
	|-RVA: 0x85B5DCC Offset: 0x85B5DCC VA: 0x85B5DCC
	|-ReadOnlySpan<Quaternion>..ctor
	|
	|-RVA: 0x85B66EC Offset: 0x85B66EC VA: 0x85B66EC
	|-ReadOnlySpan<ushort>..ctor
	|
	|-RVA: 0x85B700C Offset: 0x85B700C VA: 0x85B700C
	|-ReadOnlySpan<uint>..ctor
	|
	|-RVA: 0x85B8624 Offset: 0x85B8624 VA: 0x85B8624
	|-ReadOnlySpan<Vector2>..ctor
	|
	|-RVA: 0x85B8F48 Offset: 0x85B8F48 VA: 0x85B8F48
	|-ReadOnlySpan<Vector3>..ctor
	|
	|-RVA: 0x85B984C Offset: 0x85B984C VA: 0x85B984C
	|-ReadOnlySpan<Vector4>..ctor
	|
	|-RVA: 0x85BA16C Offset: 0x85BA16C VA: 0x85BA16C
	|-ReadOnlySpan<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x85BAC3C Offset: 0x85BAC3C VA: 0x85BAC3C
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x85BB994 Offset: 0x85BB994 VA: 0x85BB994
	|-ReadOnlySpan<jvalue>..ctor
	|
	|-RVA: 0x85BC2B8 Offset: 0x85BC2B8 VA: 0x85BC2B8
	|-ReadOnlySpan<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x85BCBC0 Offset: 0x85BCBC0 VA: 0x85BCBC0
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x85BD4C8 Offset: 0x85BD4C8 VA: 0x85BD4C8
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	[NonVersionable]
	[Intrinsic]
	// RVA: -1 Offset: -1
	public ref T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ADECC Offset: 0x85ADECC VA: 0x85ADECC
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.get_Item
	|
	|-RVA: 0x85AE7D0 Offset: 0x85AE7D0 VA: 0x85AE7D0
	|-ReadOnlySpan<BoneWeight>.get_Item
	|
	|-RVA: 0x85AF0D4 Offset: 0x85AF0D4 VA: 0x85AF0D4
	|-ReadOnlySpan<BoneWeight1>.get_Item
	|
	|-RVA: 0x85AF9F4 Offset: 0x85AF9F4 VA: 0x85AF9F4
	|-ReadOnlySpan<BoneWeight2>.get_Item
	|
	|-RVA: 0x85B0314 Offset: 0x85B0314 VA: 0x85B0314
	|-ReadOnlySpan<byte>.get_Item
	|
	|-RVA: 0x85B0C34 Offset: 0x85B0C34 VA: 0x85B0C34
	|-ReadOnlySpan<char>.get_Item
	|
	|-RVA: 0x85B1554 Offset: 0x85B1554 VA: 0x85B1554
	|-ReadOnlySpan<Color32>.get_Item
	|
	|-RVA: 0x85B1E78 Offset: 0x85B1E78 VA: 0x85B1E78
	|-ReadOnlySpan<ContactPairHeader>.get_Item
	|
	|-RVA: 0x85B2780 Offset: 0x85B2780 VA: 0x85B2780
	|-ReadOnlySpan<CullingSplit>.get_Item
	|
	|-RVA: 0x85B3084 Offset: 0x85B3084 VA: 0x85B3084
	|-ReadOnlySpan<int>.get_Item
	|
	|-RVA: 0x85B39A8 Offset: 0x85B39A8 VA: 0x85B39A8
	|-ReadOnlySpan<LightDataGI>.get_Item
	|
	|-RVA: 0x85B42AC Offset: 0x85B42AC VA: 0x85B42AC
	|-ReadOnlySpan<Matrix4x4>.get_Item
	|
	|-RVA: 0x85B4BB4 Offset: 0x85B4BB4 VA: 0x85B4BB4
	|-ReadOnlySpan<ModifiableContactPair>.get_Item
	|
	|-RVA: 0x85B54B8 Offset: 0x85B54B8 VA: 0x85B54B8
	|-ReadOnlySpan<Plane>.get_Item
	|
	|-RVA: 0x85B5DD8 Offset: 0x85B5DD8 VA: 0x85B5DD8
	|-ReadOnlySpan<Quaternion>.get_Item
	|
	|-RVA: 0x85B66F8 Offset: 0x85B66F8 VA: 0x85B66F8
	|-ReadOnlySpan<ushort>.get_Item
	|
	|-RVA: 0x85B7018 Offset: 0x85B7018 VA: 0x85B7018
	|-ReadOnlySpan<uint>.get_Item
	|
	|-RVA: 0x85B8630 Offset: 0x85B8630 VA: 0x85B8630
	|-ReadOnlySpan<Vector2>.get_Item
	|
	|-RVA: 0x85B8F54 Offset: 0x85B8F54 VA: 0x85B8F54
	|-ReadOnlySpan<Vector3>.get_Item
	|
	|-RVA: 0x85B9858 Offset: 0x85B9858 VA: 0x85B9858
	|-ReadOnlySpan<Vector4>.get_Item
	|
	|-RVA: 0x85BA178 Offset: 0x85BA178 VA: 0x85BA178
	|-ReadOnlySpan<VertexAttributeDescriptor>.get_Item
	|
	|-RVA: 0x85BAC48 Offset: 0x85BAC48 VA: 0x85BAC48
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.get_Item
	|
	|-RVA: 0x85BB9A0 Offset: 0x85BB9A0 VA: 0x85BB9A0
	|-ReadOnlySpan<jvalue>.get_Item
	|
	|-RVA: 0x85BC2C4 Offset: 0x85BC2C4 VA: 0x85BC2C4
	|-ReadOnlySpan<ParticleSystem.Particle>.get_Item
	|
	|-RVA: 0x85BCBCC Offset: 0x85BCBCC VA: 0x85BCBCC
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.get_Item
	|
	|-RVA: 0x85BD4D4 Offset: 0x85BD4D4 VA: 0x85BD4D4
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.get_Item
	*/

	// RVA: -1 Offset: -1
	public ref T GetPinnableReference() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ADF0C Offset: 0x85ADF0C VA: 0x85ADF0C
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.GetPinnableReference
	|
	|-RVA: 0x85AE810 Offset: 0x85AE810 VA: 0x85AE810
	|-ReadOnlySpan<BoneWeight>.GetPinnableReference
	|
	|-RVA: 0x85AF110 Offset: 0x85AF110 VA: 0x85AF110
	|-ReadOnlySpan<BoneWeight1>.GetPinnableReference
	|
	|-RVA: 0x85AFA30 Offset: 0x85AFA30 VA: 0x85AFA30
	|-ReadOnlySpan<BoneWeight2>.GetPinnableReference
	|
	|-RVA: 0x85B0350 Offset: 0x85B0350 VA: 0x85B0350
	|-ReadOnlySpan<byte>.GetPinnableReference
	|
	|-RVA: 0x85B0C70 Offset: 0x85B0C70 VA: 0x85B0C70
	|-ReadOnlySpan<char>.GetPinnableReference
	|
	|-RVA: 0x85B1590 Offset: 0x85B1590 VA: 0x85B1590
	|-ReadOnlySpan<Color32>.GetPinnableReference
	|
	|-RVA: 0x85B1EB8 Offset: 0x85B1EB8 VA: 0x85B1EB8
	|-ReadOnlySpan<ContactPairHeader>.GetPinnableReference
	|
	|-RVA: 0x85B27C0 Offset: 0x85B27C0 VA: 0x85B27C0
	|-ReadOnlySpan<CullingSplit>.GetPinnableReference
	|
	|-RVA: 0x85B30C0 Offset: 0x85B30C0 VA: 0x85B30C0
	|-ReadOnlySpan<int>.GetPinnableReference
	|
	|-RVA: 0x85B39E8 Offset: 0x85B39E8 VA: 0x85B39E8
	|-ReadOnlySpan<LightDataGI>.GetPinnableReference
	|
	|-RVA: 0x85B42EC Offset: 0x85B42EC VA: 0x85B42EC
	|-ReadOnlySpan<Matrix4x4>.GetPinnableReference
	|
	|-RVA: 0x85B4BF4 Offset: 0x85B4BF4 VA: 0x85B4BF4
	|-ReadOnlySpan<ModifiableContactPair>.GetPinnableReference
	|
	|-RVA: 0x85B54F4 Offset: 0x85B54F4 VA: 0x85B54F4
	|-ReadOnlySpan<Plane>.GetPinnableReference
	|
	|-RVA: 0x85B5E14 Offset: 0x85B5E14 VA: 0x85B5E14
	|-ReadOnlySpan<Quaternion>.GetPinnableReference
	|
	|-RVA: 0x85B6734 Offset: 0x85B6734 VA: 0x85B6734
	|-ReadOnlySpan<ushort>.GetPinnableReference
	|
	|-RVA: 0x85B7054 Offset: 0x85B7054 VA: 0x85B7054
	|-ReadOnlySpan<uint>.GetPinnableReference
	|
	|-RVA: 0x85B866C Offset: 0x85B866C VA: 0x85B866C
	|-ReadOnlySpan<Vector2>.GetPinnableReference
	|
	|-RVA: 0x85B8F94 Offset: 0x85B8F94 VA: 0x85B8F94
	|-ReadOnlySpan<Vector3>.GetPinnableReference
	|
	|-RVA: 0x85B9894 Offset: 0x85B9894 VA: 0x85B9894
	|-ReadOnlySpan<Vector4>.GetPinnableReference
	|
	|-RVA: 0x85BA1B4 Offset: 0x85BA1B4 VA: 0x85BA1B4
	|-ReadOnlySpan<VertexAttributeDescriptor>.GetPinnableReference
	|
	|-RVA: 0x85BAD48 Offset: 0x85BAD48 VA: 0x85BAD48
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.GetPinnableReference
	|
	|-RVA: 0x85BB9DC Offset: 0x85BB9DC VA: 0x85BB9DC
	|-ReadOnlySpan<jvalue>.GetPinnableReference
	|
	|-RVA: 0x85BC304 Offset: 0x85BC304 VA: 0x85BC304
	|-ReadOnlySpan<ParticleSystem.Particle>.GetPinnableReference
	|
	|-RVA: 0x85BCC0C Offset: 0x85BCC0C VA: 0x85BCC0C
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.GetPinnableReference
	|
	|-RVA: 0x85BD514 Offset: 0x85BD514 VA: 0x85BD514
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.GetPinnableReference
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(Span<T> destination) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ADF24 Offset: 0x85ADF24 VA: 0x85ADF24
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.CopyTo
	|
	|-RVA: 0x85AE828 Offset: 0x85AE828 VA: 0x85AE828
	|-ReadOnlySpan<BoneWeight>.CopyTo
	|
	|-RVA: 0x85AF128 Offset: 0x85AF128 VA: 0x85AF128
	|-ReadOnlySpan<BoneWeight1>.CopyTo
	|
	|-RVA: 0x85AFA48 Offset: 0x85AFA48 VA: 0x85AFA48
	|-ReadOnlySpan<BoneWeight2>.CopyTo
	|
	|-RVA: 0x85B0368 Offset: 0x85B0368 VA: 0x85B0368
	|-ReadOnlySpan<byte>.CopyTo
	|
	|-RVA: 0x85B0C88 Offset: 0x85B0C88 VA: 0x85B0C88
	|-ReadOnlySpan<char>.CopyTo
	|
	|-RVA: 0x85B15A8 Offset: 0x85B15A8 VA: 0x85B15A8
	|-ReadOnlySpan<Color32>.CopyTo
	|
	|-RVA: 0x85B1ED0 Offset: 0x85B1ED0 VA: 0x85B1ED0
	|-ReadOnlySpan<ContactPairHeader>.CopyTo
	|
	|-RVA: 0x85B27D8 Offset: 0x85B27D8 VA: 0x85B27D8
	|-ReadOnlySpan<CullingSplit>.CopyTo
	|
	|-RVA: 0x85B30D8 Offset: 0x85B30D8 VA: 0x85B30D8
	|-ReadOnlySpan<int>.CopyTo
	|
	|-RVA: 0x85B3A00 Offset: 0x85B3A00 VA: 0x85B3A00
	|-ReadOnlySpan<LightDataGI>.CopyTo
	|
	|-RVA: 0x85B4304 Offset: 0x85B4304 VA: 0x85B4304
	|-ReadOnlySpan<Matrix4x4>.CopyTo
	|
	|-RVA: 0x85B4C0C Offset: 0x85B4C0C VA: 0x85B4C0C
	|-ReadOnlySpan<ModifiableContactPair>.CopyTo
	|
	|-RVA: 0x85B550C Offset: 0x85B550C VA: 0x85B550C
	|-ReadOnlySpan<Plane>.CopyTo
	|
	|-RVA: 0x85B5E2C Offset: 0x85B5E2C VA: 0x85B5E2C
	|-ReadOnlySpan<Quaternion>.CopyTo
	|
	|-RVA: 0x85B674C Offset: 0x85B674C VA: 0x85B674C
	|-ReadOnlySpan<ushort>.CopyTo
	|
	|-RVA: 0x85B706C Offset: 0x85B706C VA: 0x85B706C
	|-ReadOnlySpan<uint>.CopyTo
	|
	|-RVA: 0x85B8684 Offset: 0x85B8684 VA: 0x85B8684
	|-ReadOnlySpan<Vector2>.CopyTo
	|
	|-RVA: 0x85B8FAC Offset: 0x85B8FAC VA: 0x85B8FAC
	|-ReadOnlySpan<Vector3>.CopyTo
	|
	|-RVA: 0x85B98AC Offset: 0x85B98AC VA: 0x85B98AC
	|-ReadOnlySpan<Vector4>.CopyTo
	|
	|-RVA: 0x85BA1CC Offset: 0x85BA1CC VA: 0x85BA1CC
	|-ReadOnlySpan<VertexAttributeDescriptor>.CopyTo
	|
	|-RVA: 0x85BAD60 Offset: 0x85BAD60 VA: 0x85BAD60
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x85BB9F4 Offset: 0x85BB9F4 VA: 0x85BB9F4
	|-ReadOnlySpan<jvalue>.CopyTo
	|
	|-RVA: 0x85BC31C Offset: 0x85BC31C VA: 0x85BC31C
	|-ReadOnlySpan<ParticleSystem.Particle>.CopyTo
	|
	|-RVA: 0x85BCC24 Offset: 0x85BCC24 VA: 0x85BCC24
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.CopyTo
	|
	|-RVA: 0x85BD52C Offset: 0x85BD52C VA: 0x85BD52C
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public bool TryCopyTo(Span<T> destination) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ADFFC Offset: 0x85ADFFC VA: 0x85ADFFC
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.TryCopyTo
	|
	|-RVA: 0x85AE900 Offset: 0x85AE900 VA: 0x85AE900
	|-ReadOnlySpan<BoneWeight>.TryCopyTo
	|
	|-RVA: 0x85AF200 Offset: 0x85AF200 VA: 0x85AF200
	|-ReadOnlySpan<BoneWeight1>.TryCopyTo
	|
	|-RVA: 0x85AFB20 Offset: 0x85AFB20 VA: 0x85AFB20
	|-ReadOnlySpan<BoneWeight2>.TryCopyTo
	|
	|-RVA: 0x85B0440 Offset: 0x85B0440 VA: 0x85B0440
	|-ReadOnlySpan<byte>.TryCopyTo
	|
	|-RVA: 0x85B0D60 Offset: 0x85B0D60 VA: 0x85B0D60
	|-ReadOnlySpan<char>.TryCopyTo
	|
	|-RVA: 0x85B1680 Offset: 0x85B1680 VA: 0x85B1680
	|-ReadOnlySpan<Color32>.TryCopyTo
	|
	|-RVA: 0x85B1FA8 Offset: 0x85B1FA8 VA: 0x85B1FA8
	|-ReadOnlySpan<ContactPairHeader>.TryCopyTo
	|
	|-RVA: 0x85B28B0 Offset: 0x85B28B0 VA: 0x85B28B0
	|-ReadOnlySpan<CullingSplit>.TryCopyTo
	|
	|-RVA: 0x85B31B0 Offset: 0x85B31B0 VA: 0x85B31B0
	|-ReadOnlySpan<int>.TryCopyTo
	|
	|-RVA: 0x85B3AD8 Offset: 0x85B3AD8 VA: 0x85B3AD8
	|-ReadOnlySpan<LightDataGI>.TryCopyTo
	|
	|-RVA: 0x85B43DC Offset: 0x85B43DC VA: 0x85B43DC
	|-ReadOnlySpan<Matrix4x4>.TryCopyTo
	|
	|-RVA: 0x85B4CE4 Offset: 0x85B4CE4 VA: 0x85B4CE4
	|-ReadOnlySpan<ModifiableContactPair>.TryCopyTo
	|
	|-RVA: 0x85B55E4 Offset: 0x85B55E4 VA: 0x85B55E4
	|-ReadOnlySpan<Plane>.TryCopyTo
	|
	|-RVA: 0x85B5F04 Offset: 0x85B5F04 VA: 0x85B5F04
	|-ReadOnlySpan<Quaternion>.TryCopyTo
	|
	|-RVA: 0x85B6824 Offset: 0x85B6824 VA: 0x85B6824
	|-ReadOnlySpan<ushort>.TryCopyTo
	|
	|-RVA: 0x85B7144 Offset: 0x85B7144 VA: 0x85B7144
	|-ReadOnlySpan<uint>.TryCopyTo
	|
	|-RVA: 0x85B875C Offset: 0x85B875C VA: 0x85B875C
	|-ReadOnlySpan<Vector2>.TryCopyTo
	|
	|-RVA: 0x85B9084 Offset: 0x85B9084 VA: 0x85B9084
	|-ReadOnlySpan<Vector3>.TryCopyTo
	|
	|-RVA: 0x85B9984 Offset: 0x85B9984 VA: 0x85B9984
	|-ReadOnlySpan<Vector4>.TryCopyTo
	|
	|-RVA: 0x85BA2A4 Offset: 0x85BA2A4 VA: 0x85BA2A4
	|-ReadOnlySpan<VertexAttributeDescriptor>.TryCopyTo
	|
	|-RVA: 0x85BAF0C Offset: 0x85BAF0C VA: 0x85BAF0C
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.TryCopyTo
	|
	|-RVA: 0x85BBACC Offset: 0x85BBACC VA: 0x85BBACC
	|-ReadOnlySpan<jvalue>.TryCopyTo
	|
	|-RVA: 0x85BC3F4 Offset: 0x85BC3F4 VA: 0x85BC3F4
	|-ReadOnlySpan<ParticleSystem.Particle>.TryCopyTo
	|
	|-RVA: 0x85BCCFC Offset: 0x85BCCFC VA: 0x85BCCFC
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.TryCopyTo
	|
	|-RVA: 0x85BD604 Offset: 0x85BD604 VA: 0x85BD604
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.TryCopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE0CC Offset: 0x85AE0CC VA: 0x85AE0CC
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.ToString
	|
	|-RVA: 0x85AE9D0 Offset: 0x85AE9D0 VA: 0x85AE9D0
	|-ReadOnlySpan<BoneWeight>.ToString
	|
	|-RVA: 0x85AF2D0 Offset: 0x85AF2D0 VA: 0x85AF2D0
	|-ReadOnlySpan<BoneWeight1>.ToString
	|
	|-RVA: 0x85AFBF0 Offset: 0x85AFBF0 VA: 0x85AFBF0
	|-ReadOnlySpan<BoneWeight2>.ToString
	|
	|-RVA: 0x85B0510 Offset: 0x85B0510 VA: 0x85B0510
	|-ReadOnlySpan<byte>.ToString
	|
	|-RVA: 0x85B0E30 Offset: 0x85B0E30 VA: 0x85B0E30
	|-ReadOnlySpan<char>.ToString
	|
	|-RVA: 0x85B1750 Offset: 0x85B1750 VA: 0x85B1750
	|-ReadOnlySpan<Color32>.ToString
	|
	|-RVA: 0x85B2078 Offset: 0x85B2078 VA: 0x85B2078
	|-ReadOnlySpan<ContactPairHeader>.ToString
	|
	|-RVA: 0x85B2980 Offset: 0x85B2980 VA: 0x85B2980
	|-ReadOnlySpan<CullingSplit>.ToString
	|
	|-RVA: 0x85B3280 Offset: 0x85B3280 VA: 0x85B3280
	|-ReadOnlySpan<int>.ToString
	|
	|-RVA: 0x85B3BA8 Offset: 0x85B3BA8 VA: 0x85B3BA8
	|-ReadOnlySpan<LightDataGI>.ToString
	|
	|-RVA: 0x85B44AC Offset: 0x85B44AC VA: 0x85B44AC
	|-ReadOnlySpan<Matrix4x4>.ToString
	|
	|-RVA: 0x85B4DB4 Offset: 0x85B4DB4 VA: 0x85B4DB4
	|-ReadOnlySpan<ModifiableContactPair>.ToString
	|
	|-RVA: 0x85B56B4 Offset: 0x85B56B4 VA: 0x85B56B4
	|-ReadOnlySpan<Plane>.ToString
	|
	|-RVA: 0x85B5FD4 Offset: 0x85B5FD4 VA: 0x85B5FD4
	|-ReadOnlySpan<Quaternion>.ToString
	|
	|-RVA: 0x85B68F4 Offset: 0x85B68F4 VA: 0x85B68F4
	|-ReadOnlySpan<ushort>.ToString
	|
	|-RVA: 0x85B7214 Offset: 0x85B7214 VA: 0x85B7214
	|-ReadOnlySpan<uint>.ToString
	|
	|-RVA: 0x85B882C Offset: 0x85B882C VA: 0x85B882C
	|-ReadOnlySpan<Vector2>.ToString
	|
	|-RVA: 0x85B9154 Offset: 0x85B9154 VA: 0x85B9154
	|-ReadOnlySpan<Vector3>.ToString
	|
	|-RVA: 0x85B9A54 Offset: 0x85B9A54 VA: 0x85B9A54
	|-ReadOnlySpan<Vector4>.ToString
	|
	|-RVA: 0x85BA374 Offset: 0x85BA374 VA: 0x85BA374
	|-ReadOnlySpan<VertexAttributeDescriptor>.ToString
	|
	|-RVA: 0x85BB0B4 Offset: 0x85BB0B4 VA: 0x85BB0B4
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.ToString
	|
	|-RVA: 0x85BBB9C Offset: 0x85BBB9C VA: 0x85BBB9C
	|-ReadOnlySpan<jvalue>.ToString
	|
	|-RVA: 0x85BC4C4 Offset: 0x85BC4C4 VA: 0x85BC4C4
	|-ReadOnlySpan<ParticleSystem.Particle>.ToString
	|
	|-RVA: 0x85BCDCC Offset: 0x85BCDCC VA: 0x85BCDCC
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.ToString
	|
	|-RVA: 0x85BD6D4 Offset: 0x85BD6D4 VA: 0x85BD6D4
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.ToString
	*/

	// RVA: -1 Offset: -1
	public ReadOnlySpan<T> Slice(int start) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE310 Offset: 0x85AE310 VA: 0x85AE310
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.Slice
	|
	|-RVA: 0x85AEC14 Offset: 0x85AEC14 VA: 0x85AEC14
	|-ReadOnlySpan<BoneWeight>.Slice
	|
	|-RVA: 0x85AF514 Offset: 0x85AF514 VA: 0x85AF514
	|-ReadOnlySpan<BoneWeight1>.Slice
	|
	|-RVA: 0x85AFE34 Offset: 0x85AFE34 VA: 0x85AFE34
	|-ReadOnlySpan<BoneWeight2>.Slice
	|
	|-RVA: 0x85B0754 Offset: 0x85B0754 VA: 0x85B0754
	|-ReadOnlySpan<byte>.Slice
	|
	|-RVA: 0x85B1074 Offset: 0x85B1074 VA: 0x85B1074
	|-ReadOnlySpan<char>.Slice
	|
	|-RVA: 0x85B1994 Offset: 0x85B1994 VA: 0x85B1994
	|-ReadOnlySpan<Color32>.Slice
	|
	|-RVA: 0x85B22BC Offset: 0x85B22BC VA: 0x85B22BC
	|-ReadOnlySpan<ContactPairHeader>.Slice
	|
	|-RVA: 0x85B2BC4 Offset: 0x85B2BC4 VA: 0x85B2BC4
	|-ReadOnlySpan<CullingSplit>.Slice
	|
	|-RVA: 0x85B34C4 Offset: 0x85B34C4 VA: 0x85B34C4
	|-ReadOnlySpan<int>.Slice
	|
	|-RVA: 0x85B3DEC Offset: 0x85B3DEC VA: 0x85B3DEC
	|-ReadOnlySpan<LightDataGI>.Slice
	|
	|-RVA: 0x85B46F0 Offset: 0x85B46F0 VA: 0x85B46F0
	|-ReadOnlySpan<Matrix4x4>.Slice
	|
	|-RVA: 0x85B4FF8 Offset: 0x85B4FF8 VA: 0x85B4FF8
	|-ReadOnlySpan<ModifiableContactPair>.Slice
	|
	|-RVA: 0x85B58F8 Offset: 0x85B58F8 VA: 0x85B58F8
	|-ReadOnlySpan<Plane>.Slice
	|
	|-RVA: 0x85B6218 Offset: 0x85B6218 VA: 0x85B6218
	|-ReadOnlySpan<Quaternion>.Slice
	|
	|-RVA: 0x85B6B38 Offset: 0x85B6B38 VA: 0x85B6B38
	|-ReadOnlySpan<ushort>.Slice
	|
	|-RVA: 0x85B7458 Offset: 0x85B7458 VA: 0x85B7458
	|-ReadOnlySpan<uint>.Slice
	|
	|-RVA: 0x85B8A70 Offset: 0x85B8A70 VA: 0x85B8A70
	|-ReadOnlySpan<Vector2>.Slice
	|
	|-RVA: 0x85B9398 Offset: 0x85B9398 VA: 0x85B9398
	|-ReadOnlySpan<Vector3>.Slice
	|
	|-RVA: 0x85B9C98 Offset: 0x85B9C98 VA: 0x85B9C98
	|-ReadOnlySpan<Vector4>.Slice
	|
	|-RVA: 0x85BA5B8 Offset: 0x85BA5B8 VA: 0x85BA5B8
	|-ReadOnlySpan<VertexAttributeDescriptor>.Slice
	|
	|-RVA: 0x85BB2F8 Offset: 0x85BB2F8 VA: 0x85BB2F8
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.Slice
	|
	|-RVA: 0x85BBDE0 Offset: 0x85BBDE0 VA: 0x85BBDE0
	|-ReadOnlySpan<jvalue>.Slice
	|
	|-RVA: 0x85BC708 Offset: 0x85BC708 VA: 0x85BC708
	|-ReadOnlySpan<ParticleSystem.Particle>.Slice
	|
	|-RVA: 0x85BD010 Offset: 0x85BD010 VA: 0x85BD010
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.Slice
	|
	|-RVA: 0x85BD918 Offset: 0x85BD918 VA: 0x85BD918
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.Slice
	*/

	// RVA: -1 Offset: -1
	public ReadOnlySpan<T> Slice(int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE3B0 Offset: 0x85AE3B0 VA: 0x85AE3B0
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.Slice
	|
	|-RVA: 0x85AECB4 Offset: 0x85AECB4 VA: 0x85AECB4
	|-ReadOnlySpan<BoneWeight>.Slice
	|
	|-RVA: 0x85AF5C4 Offset: 0x85AF5C4 VA: 0x85AF5C4
	|-ReadOnlySpan<BoneWeight1>.Slice
	|
	|-RVA: 0x85AFEE4 Offset: 0x85AFEE4 VA: 0x85AFEE4
	|-ReadOnlySpan<BoneWeight2>.Slice
	|
	|-RVA: 0x85B0804 Offset: 0x85B0804 VA: 0x85B0804
	|-ReadOnlySpan<byte>.Slice
	|
	|-RVA: 0x85B1124 Offset: 0x85B1124 VA: 0x85B1124
	|-ReadOnlySpan<char>.Slice
	|
	|-RVA: 0x85B1A44 Offset: 0x85B1A44 VA: 0x85B1A44
	|-ReadOnlySpan<Color32>.Slice
	|
	|-RVA: 0x85B235C Offset: 0x85B235C VA: 0x85B235C
	|-ReadOnlySpan<ContactPairHeader>.Slice
	|
	|-RVA: 0x85B2C64 Offset: 0x85B2C64 VA: 0x85B2C64
	|-ReadOnlySpan<CullingSplit>.Slice
	|
	|-RVA: 0x85B3574 Offset: 0x85B3574 VA: 0x85B3574
	|-ReadOnlySpan<int>.Slice
	|
	|-RVA: 0x85B3E8C Offset: 0x85B3E8C VA: 0x85B3E8C
	|-ReadOnlySpan<LightDataGI>.Slice
	|
	|-RVA: 0x85B4790 Offset: 0x85B4790 VA: 0x85B4790
	|-ReadOnlySpan<Matrix4x4>.Slice
	|
	|-RVA: 0x85B5098 Offset: 0x85B5098 VA: 0x85B5098
	|-ReadOnlySpan<ModifiableContactPair>.Slice
	|
	|-RVA: 0x85B59A8 Offset: 0x85B59A8 VA: 0x85B59A8
	|-ReadOnlySpan<Plane>.Slice
	|
	|-RVA: 0x85B62C8 Offset: 0x85B62C8 VA: 0x85B62C8
	|-ReadOnlySpan<Quaternion>.Slice
	|
	|-RVA: 0x85B6BE8 Offset: 0x85B6BE8 VA: 0x85B6BE8
	|-ReadOnlySpan<ushort>.Slice
	|
	|-RVA: 0x85B7508 Offset: 0x85B7508 VA: 0x85B7508
	|-ReadOnlySpan<uint>.Slice
	|
	|-RVA: 0x85B8B20 Offset: 0x85B8B20 VA: 0x85B8B20
	|-ReadOnlySpan<Vector2>.Slice
	|
	|-RVA: 0x85B9438 Offset: 0x85B9438 VA: 0x85B9438
	|-ReadOnlySpan<Vector3>.Slice
	|
	|-RVA: 0x85B9D48 Offset: 0x85B9D48 VA: 0x85B9D48
	|-ReadOnlySpan<Vector4>.Slice
	|
	|-RVA: 0x85BA668 Offset: 0x85BA668 VA: 0x85BA668
	|-ReadOnlySpan<VertexAttributeDescriptor>.Slice
	|
	|-RVA: 0x85BB428 Offset: 0x85BB428 VA: 0x85BB428
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.Slice
	|
	|-RVA: 0x85BBE90 Offset: 0x85BBE90 VA: 0x85BBE90
	|-ReadOnlySpan<jvalue>.Slice
	|
	|-RVA: 0x85BC7A8 Offset: 0x85BC7A8 VA: 0x85BC7A8
	|-ReadOnlySpan<ParticleSystem.Particle>.Slice
	|
	|-RVA: 0x85BD0B0 Offset: 0x85BD0B0 VA: 0x85BD0B0
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.Slice
	|
	|-RVA: 0x85BD9B8 Offset: 0x85BD9B8 VA: 0x85BD9B8
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.Slice
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE454 Offset: 0x85AE454 VA: 0x85AE454
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.ToArray
	|
	|-RVA: 0x85AED58 Offset: 0x85AED58 VA: 0x85AED58
	|-ReadOnlySpan<BoneWeight>.ToArray
	|
	|-RVA: 0x85AF678 Offset: 0x85AF678 VA: 0x85AF678
	|-ReadOnlySpan<BoneWeight1>.ToArray
	|
	|-RVA: 0x85AFF98 Offset: 0x85AFF98 VA: 0x85AFF98
	|-ReadOnlySpan<BoneWeight2>.ToArray
	|
	|-RVA: 0x85B08B8 Offset: 0x85B08B8 VA: 0x85B08B8
	|-ReadOnlySpan<byte>.ToArray
	|
	|-RVA: 0x85B11D8 Offset: 0x85B11D8 VA: 0x85B11D8
	|-ReadOnlySpan<char>.ToArray
	|
	|-RVA: 0x85B1AF8 Offset: 0x85B1AF8 VA: 0x85B1AF8
	|-ReadOnlySpan<Color32>.ToArray
	|
	|-RVA: 0x85B2400 Offset: 0x85B2400 VA: 0x85B2400
	|-ReadOnlySpan<ContactPairHeader>.ToArray
	|
	|-RVA: 0x85B2D08 Offset: 0x85B2D08 VA: 0x85B2D08
	|-ReadOnlySpan<CullingSplit>.ToArray
	|
	|-RVA: 0x85B3628 Offset: 0x85B3628 VA: 0x85B3628
	|-ReadOnlySpan<int>.ToArray
	|
	|-RVA: 0x85B3F30 Offset: 0x85B3F30 VA: 0x85B3F30
	|-ReadOnlySpan<LightDataGI>.ToArray
	|
	|-RVA: 0x85B4834 Offset: 0x85B4834 VA: 0x85B4834
	|-ReadOnlySpan<Matrix4x4>.ToArray
	|
	|-RVA: 0x85B513C Offset: 0x85B513C VA: 0x85B513C
	|-ReadOnlySpan<ModifiableContactPair>.ToArray
	|
	|-RVA: 0x85B5A5C Offset: 0x85B5A5C VA: 0x85B5A5C
	|-ReadOnlySpan<Plane>.ToArray
	|
	|-RVA: 0x85B637C Offset: 0x85B637C VA: 0x85B637C
	|-ReadOnlySpan<Quaternion>.ToArray
	|
	|-RVA: 0x85B6C9C Offset: 0x85B6C9C VA: 0x85B6C9C
	|-ReadOnlySpan<ushort>.ToArray
	|
	|-RVA: 0x85B75BC Offset: 0x85B75BC VA: 0x85B75BC
	|-ReadOnlySpan<uint>.ToArray
	|
	|-RVA: 0x85B8BD4 Offset: 0x85B8BD4 VA: 0x85B8BD4
	|-ReadOnlySpan<Vector2>.ToArray
	|
	|-RVA: 0x85B94DC Offset: 0x85B94DC VA: 0x85B94DC
	|-ReadOnlySpan<Vector3>.ToArray
	|
	|-RVA: 0x85B9DFC Offset: 0x85B9DFC VA: 0x85B9DFC
	|-ReadOnlySpan<Vector4>.ToArray
	|
	|-RVA: 0x85BA71C Offset: 0x85BA71C VA: 0x85BA71C
	|-ReadOnlySpan<VertexAttributeDescriptor>.ToArray
	|
	|-RVA: 0x85BB55C Offset: 0x85BB55C VA: 0x85BB55C
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.ToArray
	|
	|-RVA: 0x85BBF44 Offset: 0x85BBF44 VA: 0x85BBF44
	|-ReadOnlySpan<jvalue>.ToArray
	|
	|-RVA: 0x85BC84C Offset: 0x85BC84C VA: 0x85BC84C
	|-ReadOnlySpan<ParticleSystem.Particle>.ToArray
	|
	|-RVA: 0x85BD154 Offset: 0x85BD154 VA: 0x85BD154
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.ToArray
	|
	|-RVA: 0x85BDA5C Offset: 0x85BDA5C VA: 0x85BDA5C
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.ToArray
	*/

	[NonVersionable]
	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE590 Offset: 0x85AE590 VA: 0x85AE590
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.get_Length
	|
	|-RVA: 0x85AEE94 Offset: 0x85AEE94 VA: 0x85AEE94
	|-ReadOnlySpan<BoneWeight>.get_Length
	|
	|-RVA: 0x85AF7B4 Offset: 0x85AF7B4 VA: 0x85AF7B4
	|-ReadOnlySpan<BoneWeight1>.get_Length
	|
	|-RVA: 0x85B00D4 Offset: 0x85B00D4 VA: 0x85B00D4
	|-ReadOnlySpan<BoneWeight2>.get_Length
	|
	|-RVA: 0x85B09F4 Offset: 0x85B09F4 VA: 0x85B09F4
	|-ReadOnlySpan<byte>.get_Length
	|
	|-RVA: 0x85B1314 Offset: 0x85B1314 VA: 0x85B1314
	|-ReadOnlySpan<char>.get_Length
	|
	|-RVA: 0x85B1C34 Offset: 0x85B1C34 VA: 0x85B1C34
	|-ReadOnlySpan<Color32>.get_Length
	|
	|-RVA: 0x85B253C Offset: 0x85B253C VA: 0x85B253C
	|-ReadOnlySpan<ContactPairHeader>.get_Length
	|
	|-RVA: 0x85B2E44 Offset: 0x85B2E44 VA: 0x85B2E44
	|-ReadOnlySpan<CullingSplit>.get_Length
	|
	|-RVA: 0x85B3764 Offset: 0x85B3764 VA: 0x85B3764
	|-ReadOnlySpan<int>.get_Length
	|
	|-RVA: 0x85B406C Offset: 0x85B406C VA: 0x85B406C
	|-ReadOnlySpan<LightDataGI>.get_Length
	|
	|-RVA: 0x85B4970 Offset: 0x85B4970 VA: 0x85B4970
	|-ReadOnlySpan<Matrix4x4>.get_Length
	|
	|-RVA: 0x85B5278 Offset: 0x85B5278 VA: 0x85B5278
	|-ReadOnlySpan<ModifiableContactPair>.get_Length
	|
	|-RVA: 0x85B5B98 Offset: 0x85B5B98 VA: 0x85B5B98
	|-ReadOnlySpan<Plane>.get_Length
	|
	|-RVA: 0x85B64B8 Offset: 0x85B64B8 VA: 0x85B64B8
	|-ReadOnlySpan<Quaternion>.get_Length
	|
	|-RVA: 0x85B6DD8 Offset: 0x85B6DD8 VA: 0x85B6DD8
	|-ReadOnlySpan<ushort>.get_Length
	|
	|-RVA: 0x85B76F8 Offset: 0x85B76F8 VA: 0x85B76F8
	|-ReadOnlySpan<uint>.get_Length
	|
	|-RVA: 0x85B8D10 Offset: 0x85B8D10 VA: 0x85B8D10
	|-ReadOnlySpan<Vector2>.get_Length
	|
	|-RVA: 0x85B9618 Offset: 0x85B9618 VA: 0x85B9618
	|-ReadOnlySpan<Vector3>.get_Length
	|
	|-RVA: 0x85B9F38 Offset: 0x85B9F38 VA: 0x85B9F38
	|-ReadOnlySpan<Vector4>.get_Length
	|
	|-RVA: 0x85BA858 Offset: 0x85BA858 VA: 0x85BA858
	|-ReadOnlySpan<VertexAttributeDescriptor>.get_Length
	|
	|-RVA: 0x85BB760 Offset: 0x85BB760 VA: 0x85BB760
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.get_Length
	|
	|-RVA: 0x85BC080 Offset: 0x85BC080 VA: 0x85BC080
	|-ReadOnlySpan<jvalue>.get_Length
	|
	|-RVA: 0x85BC988 Offset: 0x85BC988 VA: 0x85BC988
	|-ReadOnlySpan<ParticleSystem.Particle>.get_Length
	|
	|-RVA: 0x85BD290 Offset: 0x85BD290 VA: 0x85BD290
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.get_Length
	|
	|-RVA: 0x85BDB98 Offset: 0x85BDB98 VA: 0x85BDB98
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.get_Length
	*/

	[NonVersionable]
	// RVA: -1 Offset: -1
	public bool get_IsEmpty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE598 Offset: 0x85AE598 VA: 0x85AE598
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.get_IsEmpty
	|
	|-RVA: 0x85AEE9C Offset: 0x85AEE9C VA: 0x85AEE9C
	|-ReadOnlySpan<BoneWeight>.get_IsEmpty
	|
	|-RVA: 0x85AF7BC Offset: 0x85AF7BC VA: 0x85AF7BC
	|-ReadOnlySpan<BoneWeight1>.get_IsEmpty
	|
	|-RVA: 0x85B00DC Offset: 0x85B00DC VA: 0x85B00DC
	|-ReadOnlySpan<BoneWeight2>.get_IsEmpty
	|
	|-RVA: 0x85B09FC Offset: 0x85B09FC VA: 0x85B09FC
	|-ReadOnlySpan<byte>.get_IsEmpty
	|
	|-RVA: 0x85B131C Offset: 0x85B131C VA: 0x85B131C
	|-ReadOnlySpan<char>.get_IsEmpty
	|
	|-RVA: 0x85B1C3C Offset: 0x85B1C3C VA: 0x85B1C3C
	|-ReadOnlySpan<Color32>.get_IsEmpty
	|
	|-RVA: 0x85B2544 Offset: 0x85B2544 VA: 0x85B2544
	|-ReadOnlySpan<ContactPairHeader>.get_IsEmpty
	|
	|-RVA: 0x85B2E4C Offset: 0x85B2E4C VA: 0x85B2E4C
	|-ReadOnlySpan<CullingSplit>.get_IsEmpty
	|
	|-RVA: 0x85B376C Offset: 0x85B376C VA: 0x85B376C
	|-ReadOnlySpan<int>.get_IsEmpty
	|
	|-RVA: 0x85B4074 Offset: 0x85B4074 VA: 0x85B4074
	|-ReadOnlySpan<LightDataGI>.get_IsEmpty
	|
	|-RVA: 0x85B4978 Offset: 0x85B4978 VA: 0x85B4978
	|-ReadOnlySpan<Matrix4x4>.get_IsEmpty
	|
	|-RVA: 0x85B5280 Offset: 0x85B5280 VA: 0x85B5280
	|-ReadOnlySpan<ModifiableContactPair>.get_IsEmpty
	|
	|-RVA: 0x85B5BA0 Offset: 0x85B5BA0 VA: 0x85B5BA0
	|-ReadOnlySpan<Plane>.get_IsEmpty
	|
	|-RVA: 0x85B64C0 Offset: 0x85B64C0 VA: 0x85B64C0
	|-ReadOnlySpan<Quaternion>.get_IsEmpty
	|
	|-RVA: 0x85B6DE0 Offset: 0x85B6DE0 VA: 0x85B6DE0
	|-ReadOnlySpan<ushort>.get_IsEmpty
	|
	|-RVA: 0x85B7700 Offset: 0x85B7700 VA: 0x85B7700
	|-ReadOnlySpan<uint>.get_IsEmpty
	|
	|-RVA: 0x85B8D18 Offset: 0x85B8D18 VA: 0x85B8D18
	|-ReadOnlySpan<Vector2>.get_IsEmpty
	|
	|-RVA: 0x85B9620 Offset: 0x85B9620 VA: 0x85B9620
	|-ReadOnlySpan<Vector3>.get_IsEmpty
	|
	|-RVA: 0x85B9F40 Offset: 0x85B9F40 VA: 0x85B9F40
	|-ReadOnlySpan<Vector4>.get_IsEmpty
	|
	|-RVA: 0x85BA860 Offset: 0x85BA860 VA: 0x85BA860
	|-ReadOnlySpan<VertexAttributeDescriptor>.get_IsEmpty
	|
	|-RVA: 0x85BB768 Offset: 0x85BB768 VA: 0x85BB768
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.get_IsEmpty
	|
	|-RVA: 0x85BC088 Offset: 0x85BC088 VA: 0x85BC088
	|-ReadOnlySpan<jvalue>.get_IsEmpty
	|
	|-RVA: 0x85BC990 Offset: 0x85BC990 VA: 0x85BC990
	|-ReadOnlySpan<ParticleSystem.Particle>.get_IsEmpty
	|
	|-RVA: 0x85BD298 Offset: 0x85BD298 VA: 0x85BD298
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.get_IsEmpty
	|
	|-RVA: 0x85BDBA0 Offset: 0x85BDBA0 VA: 0x85BDBA0
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.get_IsEmpty
	*/

	[Obsolete("Equals() on ReadOnlySpan will always throw an exception. Use == instead.")]
	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE5A8 Offset: 0x85AE5A8 VA: 0x85AE5A8
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.Equals
	|
	|-RVA: 0x85AEEAC Offset: 0x85AEEAC VA: 0x85AEEAC
	|-ReadOnlySpan<BoneWeight>.Equals
	|
	|-RVA: 0x85AF7CC Offset: 0x85AF7CC VA: 0x85AF7CC
	|-ReadOnlySpan<BoneWeight1>.Equals
	|
	|-RVA: 0x85B00EC Offset: 0x85B00EC VA: 0x85B00EC
	|-ReadOnlySpan<BoneWeight2>.Equals
	|
	|-RVA: 0x85B0A0C Offset: 0x85B0A0C VA: 0x85B0A0C
	|-ReadOnlySpan<byte>.Equals
	|
	|-RVA: 0x85B132C Offset: 0x85B132C VA: 0x85B132C
	|-ReadOnlySpan<char>.Equals
	|
	|-RVA: 0x85B1C4C Offset: 0x85B1C4C VA: 0x85B1C4C
	|-ReadOnlySpan<Color32>.Equals
	|
	|-RVA: 0x85B2554 Offset: 0x85B2554 VA: 0x85B2554
	|-ReadOnlySpan<ContactPairHeader>.Equals
	|
	|-RVA: 0x85B2E5C Offset: 0x85B2E5C VA: 0x85B2E5C
	|-ReadOnlySpan<CullingSplit>.Equals
	|
	|-RVA: 0x85B377C Offset: 0x85B377C VA: 0x85B377C
	|-ReadOnlySpan<int>.Equals
	|
	|-RVA: 0x85B4084 Offset: 0x85B4084 VA: 0x85B4084
	|-ReadOnlySpan<LightDataGI>.Equals
	|
	|-RVA: 0x85B4988 Offset: 0x85B4988 VA: 0x85B4988
	|-ReadOnlySpan<Matrix4x4>.Equals
	|
	|-RVA: 0x85B5290 Offset: 0x85B5290 VA: 0x85B5290
	|-ReadOnlySpan<ModifiableContactPair>.Equals
	|
	|-RVA: 0x85B5BB0 Offset: 0x85B5BB0 VA: 0x85B5BB0
	|-ReadOnlySpan<Plane>.Equals
	|
	|-RVA: 0x85B64D0 Offset: 0x85B64D0 VA: 0x85B64D0
	|-ReadOnlySpan<Quaternion>.Equals
	|
	|-RVA: 0x85B6DF0 Offset: 0x85B6DF0 VA: 0x85B6DF0
	|-ReadOnlySpan<ushort>.Equals
	|
	|-RVA: 0x85B7710 Offset: 0x85B7710 VA: 0x85B7710
	|-ReadOnlySpan<uint>.Equals
	|
	|-RVA: 0x85B8D28 Offset: 0x85B8D28 VA: 0x85B8D28
	|-ReadOnlySpan<Vector2>.Equals
	|
	|-RVA: 0x85B9630 Offset: 0x85B9630 VA: 0x85B9630
	|-ReadOnlySpan<Vector3>.Equals
	|
	|-RVA: 0x85B9F50 Offset: 0x85B9F50 VA: 0x85B9F50
	|-ReadOnlySpan<Vector4>.Equals
	|
	|-RVA: 0x85BA870 Offset: 0x85BA870 VA: 0x85BA870
	|-ReadOnlySpan<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x85BB778 Offset: 0x85BB778 VA: 0x85BB778
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.Equals
	|
	|-RVA: 0x85BC098 Offset: 0x85BC098 VA: 0x85BC098
	|-ReadOnlySpan<jvalue>.Equals
	|
	|-RVA: 0x85BC9A0 Offset: 0x85BC9A0 VA: 0x85BC9A0
	|-ReadOnlySpan<ParticleSystem.Particle>.Equals
	|
	|-RVA: 0x85BD2A8 Offset: 0x85BD2A8 VA: 0x85BD2A8
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.Equals
	|
	|-RVA: 0x85BDBB0 Offset: 0x85BDBB0 VA: 0x85BDBB0
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.Equals
	*/

	[Obsolete("GetHashCode() on ReadOnlySpan will always throw an exception.")]
	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE5F4 Offset: 0x85AE5F4 VA: 0x85AE5F4
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.GetHashCode
	|
	|-RVA: 0x85AEEF8 Offset: 0x85AEEF8 VA: 0x85AEEF8
	|-ReadOnlySpan<BoneWeight>.GetHashCode
	|
	|-RVA: 0x85AF818 Offset: 0x85AF818 VA: 0x85AF818
	|-ReadOnlySpan<BoneWeight1>.GetHashCode
	|
	|-RVA: 0x85B0138 Offset: 0x85B0138 VA: 0x85B0138
	|-ReadOnlySpan<BoneWeight2>.GetHashCode
	|
	|-RVA: 0x85B0A58 Offset: 0x85B0A58 VA: 0x85B0A58
	|-ReadOnlySpan<byte>.GetHashCode
	|
	|-RVA: 0x85B1378 Offset: 0x85B1378 VA: 0x85B1378
	|-ReadOnlySpan<char>.GetHashCode
	|
	|-RVA: 0x85B1C98 Offset: 0x85B1C98 VA: 0x85B1C98
	|-ReadOnlySpan<Color32>.GetHashCode
	|
	|-RVA: 0x85B25A0 Offset: 0x85B25A0 VA: 0x85B25A0
	|-ReadOnlySpan<ContactPairHeader>.GetHashCode
	|
	|-RVA: 0x85B2EA8 Offset: 0x85B2EA8 VA: 0x85B2EA8
	|-ReadOnlySpan<CullingSplit>.GetHashCode
	|
	|-RVA: 0x85B37C8 Offset: 0x85B37C8 VA: 0x85B37C8
	|-ReadOnlySpan<int>.GetHashCode
	|
	|-RVA: 0x85B40D0 Offset: 0x85B40D0 VA: 0x85B40D0
	|-ReadOnlySpan<LightDataGI>.GetHashCode
	|
	|-RVA: 0x85B49D4 Offset: 0x85B49D4 VA: 0x85B49D4
	|-ReadOnlySpan<Matrix4x4>.GetHashCode
	|
	|-RVA: 0x85B52DC Offset: 0x85B52DC VA: 0x85B52DC
	|-ReadOnlySpan<ModifiableContactPair>.GetHashCode
	|
	|-RVA: 0x85B5BFC Offset: 0x85B5BFC VA: 0x85B5BFC
	|-ReadOnlySpan<Plane>.GetHashCode
	|
	|-RVA: 0x85B651C Offset: 0x85B651C VA: 0x85B651C
	|-ReadOnlySpan<Quaternion>.GetHashCode
	|
	|-RVA: 0x85B6E3C Offset: 0x85B6E3C VA: 0x85B6E3C
	|-ReadOnlySpan<ushort>.GetHashCode
	|
	|-RVA: 0x85B775C Offset: 0x85B775C VA: 0x85B775C
	|-ReadOnlySpan<uint>.GetHashCode
	|
	|-RVA: 0x85B8D74 Offset: 0x85B8D74 VA: 0x85B8D74
	|-ReadOnlySpan<Vector2>.GetHashCode
	|
	|-RVA: 0x85B967C Offset: 0x85B967C VA: 0x85B967C
	|-ReadOnlySpan<Vector3>.GetHashCode
	|
	|-RVA: 0x85B9F9C Offset: 0x85B9F9C VA: 0x85B9F9C
	|-ReadOnlySpan<Vector4>.GetHashCode
	|
	|-RVA: 0x85BA8BC Offset: 0x85BA8BC VA: 0x85BA8BC
	|-ReadOnlySpan<VertexAttributeDescriptor>.GetHashCode
	|
	|-RVA: 0x85BB7C4 Offset: 0x85BB7C4 VA: 0x85BB7C4
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.GetHashCode
	|
	|-RVA: 0x85BC0E4 Offset: 0x85BC0E4 VA: 0x85BC0E4
	|-ReadOnlySpan<jvalue>.GetHashCode
	|
	|-RVA: 0x85BC9EC Offset: 0x85BC9EC VA: 0x85BC9EC
	|-ReadOnlySpan<ParticleSystem.Particle>.GetHashCode
	|
	|-RVA: 0x85BD2F4 Offset: 0x85BD2F4 VA: 0x85BD2F4
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.GetHashCode
	|
	|-RVA: 0x85BDBFC Offset: 0x85BDBFC VA: 0x85BDBFC
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public static ReadOnlySpan<T> op_Implicit(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE640 Offset: 0x85AE640 VA: 0x85AE640
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.op_Implicit
	|
	|-RVA: 0x85AEF44 Offset: 0x85AEF44 VA: 0x85AEF44
	|-ReadOnlySpan<BoneWeight>.op_Implicit
	|
	|-RVA: 0x85AF864 Offset: 0x85AF864 VA: 0x85AF864
	|-ReadOnlySpan<BoneWeight1>.op_Implicit
	|
	|-RVA: 0x85B0184 Offset: 0x85B0184 VA: 0x85B0184
	|-ReadOnlySpan<BoneWeight2>.op_Implicit
	|
	|-RVA: 0x85B0AA4 Offset: 0x85B0AA4 VA: 0x85B0AA4
	|-ReadOnlySpan<byte>.op_Implicit
	|
	|-RVA: 0x85B13C4 Offset: 0x85B13C4 VA: 0x85B13C4
	|-ReadOnlySpan<char>.op_Implicit
	|
	|-RVA: 0x85B1CE4 Offset: 0x85B1CE4 VA: 0x85B1CE4
	|-ReadOnlySpan<Color32>.op_Implicit
	|
	|-RVA: 0x85B25EC Offset: 0x85B25EC VA: 0x85B25EC
	|-ReadOnlySpan<ContactPairHeader>.op_Implicit
	|
	|-RVA: 0x85B2EF4 Offset: 0x85B2EF4 VA: 0x85B2EF4
	|-ReadOnlySpan<CullingSplit>.op_Implicit
	|
	|-RVA: 0x85B3814 Offset: 0x85B3814 VA: 0x85B3814
	|-ReadOnlySpan<int>.op_Implicit
	|
	|-RVA: 0x85B411C Offset: 0x85B411C VA: 0x85B411C
	|-ReadOnlySpan<LightDataGI>.op_Implicit
	|
	|-RVA: 0x85B4A20 Offset: 0x85B4A20 VA: 0x85B4A20
	|-ReadOnlySpan<Matrix4x4>.op_Implicit
	|
	|-RVA: 0x85B5328 Offset: 0x85B5328 VA: 0x85B5328
	|-ReadOnlySpan<ModifiableContactPair>.op_Implicit
	|
	|-RVA: 0x85B5C48 Offset: 0x85B5C48 VA: 0x85B5C48
	|-ReadOnlySpan<Plane>.op_Implicit
	|
	|-RVA: 0x85B6568 Offset: 0x85B6568 VA: 0x85B6568
	|-ReadOnlySpan<Quaternion>.op_Implicit
	|
	|-RVA: 0x85B6E88 Offset: 0x85B6E88 VA: 0x85B6E88
	|-ReadOnlySpan<ushort>.op_Implicit
	|
	|-RVA: 0x85B77A8 Offset: 0x85B77A8 VA: 0x85B77A8
	|-ReadOnlySpan<uint>.op_Implicit
	|
	|-RVA: 0x85B8DC0 Offset: 0x85B8DC0 VA: 0x85B8DC0
	|-ReadOnlySpan<Vector2>.op_Implicit
	|
	|-RVA: 0x85B96C8 Offset: 0x85B96C8 VA: 0x85B96C8
	|-ReadOnlySpan<Vector3>.op_Implicit
	|
	|-RVA: 0x85B9FE8 Offset: 0x85B9FE8 VA: 0x85B9FE8
	|-ReadOnlySpan<Vector4>.op_Implicit
	|
	|-RVA: 0x85BA908 Offset: 0x85BA908 VA: 0x85BA908
	|-ReadOnlySpan<VertexAttributeDescriptor>.op_Implicit
	|
	|-RVA: 0x85BB810 Offset: 0x85BB810 VA: 0x85BB810
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.op_Implicit
	|
	|-RVA: 0x85BC130 Offset: 0x85BC130 VA: 0x85BC130
	|-ReadOnlySpan<jvalue>.op_Implicit
	|
	|-RVA: 0x85BCA38 Offset: 0x85BCA38 VA: 0x85BCA38
	|-ReadOnlySpan<ParticleSystem.Particle>.op_Implicit
	|
	|-RVA: 0x85BD340 Offset: 0x85BD340 VA: 0x85BD340
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.op_Implicit
	|
	|-RVA: 0x85BDC48 Offset: 0x85BDC48 VA: 0x85BDC48
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.op_Implicit
	*/

	// RVA: -1 Offset: -1
	public static ReadOnlySpan<T> get_Empty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AE6B4 Offset: 0x85AE6B4 VA: 0x85AE6B4
	|-ReadOnlySpan<BatchCullingOutputDrawCommands>.get_Empty
	|
	|-RVA: 0x85AEFB8 Offset: 0x85AEFB8 VA: 0x85AEFB8
	|-ReadOnlySpan<BoneWeight>.get_Empty
	|
	|-RVA: 0x85AF8D8 Offset: 0x85AF8D8 VA: 0x85AF8D8
	|-ReadOnlySpan<BoneWeight1>.get_Empty
	|
	|-RVA: 0x85B01F8 Offset: 0x85B01F8 VA: 0x85B01F8
	|-ReadOnlySpan<BoneWeight2>.get_Empty
	|
	|-RVA: 0x85B0B18 Offset: 0x85B0B18 VA: 0x85B0B18
	|-ReadOnlySpan<byte>.get_Empty
	|
	|-RVA: 0x85B1438 Offset: 0x85B1438 VA: 0x85B1438
	|-ReadOnlySpan<char>.get_Empty
	|
	|-RVA: 0x85B1D58 Offset: 0x85B1D58 VA: 0x85B1D58
	|-ReadOnlySpan<Color32>.get_Empty
	|
	|-RVA: 0x85B2660 Offset: 0x85B2660 VA: 0x85B2660
	|-ReadOnlySpan<ContactPairHeader>.get_Empty
	|
	|-RVA: 0x85B2F68 Offset: 0x85B2F68 VA: 0x85B2F68
	|-ReadOnlySpan<CullingSplit>.get_Empty
	|
	|-RVA: 0x85B3888 Offset: 0x85B3888 VA: 0x85B3888
	|-ReadOnlySpan<int>.get_Empty
	|
	|-RVA: 0x85B4190 Offset: 0x85B4190 VA: 0x85B4190
	|-ReadOnlySpan<LightDataGI>.get_Empty
	|
	|-RVA: 0x85B4A94 Offset: 0x85B4A94 VA: 0x85B4A94
	|-ReadOnlySpan<Matrix4x4>.get_Empty
	|
	|-RVA: 0x85B539C Offset: 0x85B539C VA: 0x85B539C
	|-ReadOnlySpan<ModifiableContactPair>.get_Empty
	|
	|-RVA: 0x85B5CBC Offset: 0x85B5CBC VA: 0x85B5CBC
	|-ReadOnlySpan<Plane>.get_Empty
	|
	|-RVA: 0x85B65DC Offset: 0x85B65DC VA: 0x85B65DC
	|-ReadOnlySpan<Quaternion>.get_Empty
	|
	|-RVA: 0x85B6EFC Offset: 0x85B6EFC VA: 0x85B6EFC
	|-ReadOnlySpan<ushort>.get_Empty
	|
	|-RVA: 0x85B781C Offset: 0x85B781C VA: 0x85B781C
	|-ReadOnlySpan<uint>.get_Empty
	|
	|-RVA: 0x85B8E34 Offset: 0x85B8E34 VA: 0x85B8E34
	|-ReadOnlySpan<Vector2>.get_Empty
	|
	|-RVA: 0x85B973C Offset: 0x85B973C VA: 0x85B973C
	|-ReadOnlySpan<Vector3>.get_Empty
	|
	|-RVA: 0x85BA05C Offset: 0x85BA05C VA: 0x85BA05C
	|-ReadOnlySpan<Vector4>.get_Empty
	|
	|-RVA: 0x85BA97C Offset: 0x85BA97C VA: 0x85BA97C
	|-ReadOnlySpan<VertexAttributeDescriptor>.get_Empty
	|
	|-RVA: 0x85BB884 Offset: 0x85BB884 VA: 0x85BB884
	|-ReadOnlySpan<__Il2CppFullySharedGenericType>.get_Empty
	|
	|-RVA: 0x85BC1A4 Offset: 0x85BC1A4 VA: 0x85BC1A4
	|-ReadOnlySpan<jvalue>.get_Empty
	|
	|-RVA: 0x85BCAAC Offset: 0x85BCAAC VA: 0x85BCAAC
	|-ReadOnlySpan<ParticleSystem.Particle>.get_Empty
	|
	|-RVA: 0x85BD3B4 Offset: 0x85BD3B4 VA: 0x85BD3B4
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertex>.get_Empty
	|
	|-RVA: 0x85BDCBC Offset: 0x85BDCBC VA: 0x85BDCBC
	|-ReadOnlySpan<SkinnedMeshCombiner.HotVertexNoTangent>.get_Empty
	*/
}
