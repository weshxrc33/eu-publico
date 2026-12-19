// Dll : mscorlib.dll
// Namespace: System
[NonVersionable]
[IsReadOnly]
[DebuggerTypeProxy]
[DebuggerDisplay("{ToString(),raw}")]
[DefaultMember(Property = , , <MemberName>k__BackingField = , <MemberName>k__BackingField = false, value__ = "Types with embedded references are not supported in this version of your compiler.", )]
public struct Span<T> // TypeDefIndex: 40062
{

	// Fields
	internal readonly ByReference<T> _pointer; // 0x0
	private readonly int _length; // 0x0

	// Properties
	public T Item { get; }
	public int Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F3EB8 Offset: 0x85F3EB8 VA: 0x85F3EB8
	|-Span<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x85F4830 Offset: 0x85F4830 VA: 0x85F4830
	|-Span<BoneWeight>..ctor
	|
	|-RVA: 0x85F51A0 Offset: 0x85F51A0 VA: 0x85F51A0
	|-Span<BoneWeight1>..ctor
	|
	|-RVA: 0x85F5B2C Offset: 0x85F5B2C VA: 0x85F5B2C
	|-Span<BoneWeight2>..ctor
	|
	|-RVA: 0x85F64B8 Offset: 0x85F64B8 VA: 0x85F64B8
	|-Span<byte>..ctor
	|
	|-RVA: 0x85F6E40 Offset: 0x85F6E40 VA: 0x85F6E40
	|-Span<char>..ctor
	|
	|-RVA: 0x85F77CC Offset: 0x85F77CC VA: 0x85F77CC
	|-Span<Color32>..ctor
	|
	|-RVA: 0x85F8158 Offset: 0x85F8158 VA: 0x85F8158
	|-Span<ContactPairHeader>..ctor
	|
	|-RVA: 0x85F8AD0 Offset: 0x85F8AD0 VA: 0x85F8AD0
	|-Span<CullingSplit>..ctor
	|
	|-RVA: 0x85F9448 Offset: 0x85F9448 VA: 0x85F9448
	|-Span<int>..ctor
	|
	|-RVA: 0x85F9DD4 Offset: 0x85F9DD4 VA: 0x85F9DD4
	|-Span<LightDataGI>..ctor
	|
	|-RVA: 0x85FA74C Offset: 0x85FA74C VA: 0x85FA74C
	|-Span<Matrix4x4>..ctor
	|
	|-RVA: 0x85FB0BC Offset: 0x85FB0BC VA: 0x85FB0BC
	|-Span<ModifiableContactPair>..ctor
	|
	|-RVA: 0x85FBA34 Offset: 0x85FBA34 VA: 0x85FBA34
	|-Span<Plane>..ctor
	|
	|-RVA: 0x85FC3C0 Offset: 0x85FC3C0 VA: 0x85FC3C0
	|-Span<Quaternion>..ctor
	|
	|-RVA: 0x85FCD4C Offset: 0x85FCD4C VA: 0x85FCD4C
	|-Span<ushort>..ctor
	|
	|-RVA: 0x85FD6D8 Offset: 0x85FD6D8 VA: 0x85FD6D8
	|-Span<uint>..ctor
	|
	|-RVA: 0x85FE064 Offset: 0x85FE064 VA: 0x85FE064
	|-Span<Vector2>..ctor
	|
	|-RVA: 0x85FE9F0 Offset: 0x85FE9F0 VA: 0x85FE9F0
	|-Span<Vector3>..ctor
	|
	|-RVA: 0x85FF368 Offset: 0x85FF368 VA: 0x85FF368
	|-Span<Vector4>..ctor
	|
	|-RVA: 0x85FFCF4 Offset: 0x85FFCF4 VA: 0x85FFCF4
	|-Span<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x8600680 Offset: 0x8600680 VA: 0x8600680
	|-Span<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8601B30 Offset: 0x8601B30 VA: 0x8601B30
	|-Span<jvalue>..ctor
	|
	|-RVA: 0x86024BC Offset: 0x86024BC VA: 0x86024BC
	|-Span<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x8602E34 Offset: 0x8602E34 VA: 0x8602E34
	|-Span<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x86037AC Offset: 0x86037AC VA: 0x86037AC
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T[] array, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F3ED8 Offset: 0x85F3ED8 VA: 0x85F3ED8
	|-Span<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x85F4850 Offset: 0x85F4850 VA: 0x85F4850
	|-Span<BoneWeight>..ctor
	|
	|-RVA: 0x85F51C0 Offset: 0x85F51C0 VA: 0x85F51C0
	|-Span<BoneWeight1>..ctor
	|
	|-RVA: 0x85F5B4C Offset: 0x85F5B4C VA: 0x85F5B4C
	|-Span<BoneWeight2>..ctor
	|
	|-RVA: 0x85F64D8 Offset: 0x85F64D8 VA: 0x85F64D8
	|-Span<byte>..ctor
	|
	|-RVA: 0x85F6E60 Offset: 0x85F6E60 VA: 0x85F6E60
	|-Span<char>..ctor
	|
	|-RVA: 0x85F77EC Offset: 0x85F77EC VA: 0x85F77EC
	|-Span<Color32>..ctor
	|
	|-RVA: 0x85F8178 Offset: 0x85F8178 VA: 0x85F8178
	|-Span<ContactPairHeader>..ctor
	|
	|-RVA: 0x85F8AF0 Offset: 0x85F8AF0 VA: 0x85F8AF0
	|-Span<CullingSplit>..ctor
	|
	|-RVA: 0x85F9468 Offset: 0x85F9468 VA: 0x85F9468
	|-Span<int>..ctor
	|
	|-RVA: 0x85F9DF4 Offset: 0x85F9DF4 VA: 0x85F9DF4
	|-Span<LightDataGI>..ctor
	|
	|-RVA: 0x85FA76C Offset: 0x85FA76C VA: 0x85FA76C
	|-Span<Matrix4x4>..ctor
	|
	|-RVA: 0x85FB0DC Offset: 0x85FB0DC VA: 0x85FB0DC
	|-Span<ModifiableContactPair>..ctor
	|
	|-RVA: 0x85FBA54 Offset: 0x85FBA54 VA: 0x85FBA54
	|-Span<Plane>..ctor
	|
	|-RVA: 0x85FC3E0 Offset: 0x85FC3E0 VA: 0x85FC3E0
	|-Span<Quaternion>..ctor
	|
	|-RVA: 0x85FCD6C Offset: 0x85FCD6C VA: 0x85FCD6C
	|-Span<ushort>..ctor
	|
	|-RVA: 0x85FD6F8 Offset: 0x85FD6F8 VA: 0x85FD6F8
	|-Span<uint>..ctor
	|
	|-RVA: 0x85FE084 Offset: 0x85FE084 VA: 0x85FE084
	|-Span<Vector2>..ctor
	|
	|-RVA: 0x85FEA10 Offset: 0x85FEA10 VA: 0x85FEA10
	|-Span<Vector3>..ctor
	|
	|-RVA: 0x85FF388 Offset: 0x85FF388 VA: 0x85FF388
	|-Span<Vector4>..ctor
	|
	|-RVA: 0x85FFD14 Offset: 0x85FFD14 VA: 0x85FFD14
	|-Span<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x8600894 Offset: 0x8600894 VA: 0x8600894
	|-Span<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8601B50 Offset: 0x8601B50 VA: 0x8601B50
	|-Span<jvalue>..ctor
	|
	|-RVA: 0x86024DC Offset: 0x86024DC VA: 0x86024DC
	|-Span<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x8602E54 Offset: 0x8602E54 VA: 0x8602E54
	|-Span<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x86037CC Offset: 0x86037CC VA: 0x86037CC
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	[CLSCompliant(false)]
	// RVA: -1 Offset: -1
	public void .ctor(void* pointer, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F3F68 Offset: 0x85F3F68 VA: 0x85F3F68
	|-Span<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x85F48DC Offset: 0x85F48DC VA: 0x85F48DC
	|-Span<BoneWeight>..ctor
	|
	|-RVA: 0x85F524C Offset: 0x85F524C VA: 0x85F524C
	|-Span<BoneWeight1>..ctor
	|
	|-RVA: 0x85F5BD8 Offset: 0x85F5BD8 VA: 0x85F5BD8
	|-Span<BoneWeight2>..ctor
	|
	|-RVA: 0x85F6564 Offset: 0x85F6564 VA: 0x85F6564
	|-Span<byte>..ctor
	|
	|-RVA: 0x85F6EEC Offset: 0x85F6EEC VA: 0x85F6EEC
	|-Span<char>..ctor
	|
	|-RVA: 0x85F7878 Offset: 0x85F7878 VA: 0x85F7878
	|-Span<Color32>..ctor
	|
	|-RVA: 0x85F8208 Offset: 0x85F8208 VA: 0x85F8208
	|-Span<ContactPairHeader>..ctor
	|
	|-RVA: 0x85F8B80 Offset: 0x85F8B80 VA: 0x85F8B80
	|-Span<CullingSplit>..ctor
	|
	|-RVA: 0x85F94F4 Offset: 0x85F94F4 VA: 0x85F94F4
	|-Span<int>..ctor
	|
	|-RVA: 0x85F9E84 Offset: 0x85F9E84 VA: 0x85F9E84
	|-Span<LightDataGI>..ctor
	|
	|-RVA: 0x85FA7F8 Offset: 0x85FA7F8 VA: 0x85FA7F8
	|-Span<Matrix4x4>..ctor
	|
	|-RVA: 0x85FB16C Offset: 0x85FB16C VA: 0x85FB16C
	|-Span<ModifiableContactPair>..ctor
	|
	|-RVA: 0x85FBAE0 Offset: 0x85FBAE0 VA: 0x85FBAE0
	|-Span<Plane>..ctor
	|
	|-RVA: 0x85FC46C Offset: 0x85FC46C VA: 0x85FC46C
	|-Span<Quaternion>..ctor
	|
	|-RVA: 0x85FCDF8 Offset: 0x85FCDF8 VA: 0x85FCDF8
	|-Span<ushort>..ctor
	|
	|-RVA: 0x85FD784 Offset: 0x85FD784 VA: 0x85FD784
	|-Span<uint>..ctor
	|
	|-RVA: 0x85FE110 Offset: 0x85FE110 VA: 0x85FE110
	|-Span<Vector2>..ctor
	|
	|-RVA: 0x85FEAA0 Offset: 0x85FEAA0 VA: 0x85FEAA0
	|-Span<Vector3>..ctor
	|
	|-RVA: 0x85FF414 Offset: 0x85FF414 VA: 0x85FF414
	|-Span<Vector4>..ctor
	|
	|-RVA: 0x85FFDA0 Offset: 0x85FFDA0 VA: 0x85FFDA0
	|-Span<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x8600B84 Offset: 0x8600B84 VA: 0x8600B84
	|-Span<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8601BDC Offset: 0x8601BDC VA: 0x8601BDC
	|-Span<jvalue>..ctor
	|
	|-RVA: 0x860256C Offset: 0x860256C VA: 0x860256C
	|-Span<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x8602EE4 Offset: 0x8602EE4 VA: 0x8602EE4
	|-Span<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x860385C Offset: 0x860385C VA: 0x860385C
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(ref T ptr, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F3FC0 Offset: 0x85F3FC0 VA: 0x85F3FC0
	|-Span<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x85F4934 Offset: 0x85F4934 VA: 0x85F4934
	|-Span<BoneWeight>..ctor
	|
	|-RVA: 0x85F52A4 Offset: 0x85F52A4 VA: 0x85F52A4
	|-Span<BoneWeight1>..ctor
	|
	|-RVA: 0x85F5C30 Offset: 0x85F5C30 VA: 0x85F5C30
	|-Span<BoneWeight2>..ctor
	|
	|-RVA: 0x85F65BC Offset: 0x85F65BC VA: 0x85F65BC
	|-Span<byte>..ctor
	|
	|-RVA: 0x85F6F44 Offset: 0x85F6F44 VA: 0x85F6F44
	|-Span<char>..ctor
	|
	|-RVA: 0x85F78D0 Offset: 0x85F78D0 VA: 0x85F78D0
	|-Span<Color32>..ctor
	|
	|-RVA: 0x85F8260 Offset: 0x85F8260 VA: 0x85F8260
	|-Span<ContactPairHeader>..ctor
	|
	|-RVA: 0x85F8BD8 Offset: 0x85F8BD8 VA: 0x85F8BD8
	|-Span<CullingSplit>..ctor
	|
	|-RVA: 0x85F954C Offset: 0x85F954C VA: 0x85F954C
	|-Span<int>..ctor
	|
	|-RVA: 0x85F9EDC Offset: 0x85F9EDC VA: 0x85F9EDC
	|-Span<LightDataGI>..ctor
	|
	|-RVA: 0x85FA850 Offset: 0x85FA850 VA: 0x85FA850
	|-Span<Matrix4x4>..ctor
	|
	|-RVA: 0x85FB1C4 Offset: 0x85FB1C4 VA: 0x85FB1C4
	|-Span<ModifiableContactPair>..ctor
	|
	|-RVA: 0x85FBB38 Offset: 0x85FBB38 VA: 0x85FBB38
	|-Span<Plane>..ctor
	|
	|-RVA: 0x85FC4C4 Offset: 0x85FC4C4 VA: 0x85FC4C4
	|-Span<Quaternion>..ctor
	|
	|-RVA: 0x85FCE50 Offset: 0x85FCE50 VA: 0x85FCE50
	|-Span<ushort>..ctor
	|
	|-RVA: 0x85FD7DC Offset: 0x85FD7DC VA: 0x85FD7DC
	|-Span<uint>..ctor
	|
	|-RVA: 0x85FE168 Offset: 0x85FE168 VA: 0x85FE168
	|-Span<Vector2>..ctor
	|
	|-RVA: 0x85FEAF8 Offset: 0x85FEAF8 VA: 0x85FEAF8
	|-Span<Vector3>..ctor
	|
	|-RVA: 0x85FF46C Offset: 0x85FF46C VA: 0x85FF46C
	|-Span<Vector4>..ctor
	|
	|-RVA: 0x85FFDF8 Offset: 0x85FFDF8 VA: 0x85FFDF8
	|-Span<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x8600CE8 Offset: 0x8600CE8 VA: 0x8600CE8
	|-Span<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8601C34 Offset: 0x8601C34 VA: 0x8601C34
	|-Span<jvalue>..ctor
	|
	|-RVA: 0x86025C4 Offset: 0x86025C4 VA: 0x86025C4
	|-Span<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x8602F3C Offset: 0x8602F3C VA: 0x8602F3C
	|-Span<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x86038B4 Offset: 0x86038B4 VA: 0x86038B4
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	[NonVersionable]
	[Intrinsic]
	// RVA: -1 Offset: -1
	public ref T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F3FCC Offset: 0x85F3FCC VA: 0x85F3FCC
	|-Span<BatchCullingOutputDrawCommands>.get_Item
	|
	|-RVA: 0x85F4940 Offset: 0x85F4940 VA: 0x85F4940
	|-Span<BoneWeight>.get_Item
	|
	|-RVA: 0x85F52B0 Offset: 0x85F52B0 VA: 0x85F52B0
	|-Span<BoneWeight1>.get_Item
	|
	|-RVA: 0x85F5C3C Offset: 0x85F5C3C VA: 0x85F5C3C
	|-Span<BoneWeight2>.get_Item
	|
	|-RVA: 0x85F65C8 Offset: 0x85F65C8 VA: 0x85F65C8
	|-Span<byte>.get_Item
	|
	|-RVA: 0x85F6F50 Offset: 0x85F6F50 VA: 0x85F6F50
	|-Span<char>.get_Item
	|
	|-RVA: 0x85F78DC Offset: 0x85F78DC VA: 0x85F78DC
	|-Span<Color32>.get_Item
	|
	|-RVA: 0x85F826C Offset: 0x85F826C VA: 0x85F826C
	|-Span<ContactPairHeader>.get_Item
	|
	|-RVA: 0x85F8BE4 Offset: 0x85F8BE4 VA: 0x85F8BE4
	|-Span<CullingSplit>.get_Item
	|
	|-RVA: 0x85F9558 Offset: 0x85F9558 VA: 0x85F9558
	|-Span<int>.get_Item
	|
	|-RVA: 0x85F9EE8 Offset: 0x85F9EE8 VA: 0x85F9EE8
	|-Span<LightDataGI>.get_Item
	|
	|-RVA: 0x85FA85C Offset: 0x85FA85C VA: 0x85FA85C
	|-Span<Matrix4x4>.get_Item
	|
	|-RVA: 0x85FB1D0 Offset: 0x85FB1D0 VA: 0x85FB1D0
	|-Span<ModifiableContactPair>.get_Item
	|
	|-RVA: 0x85FBB44 Offset: 0x85FBB44 VA: 0x85FBB44
	|-Span<Plane>.get_Item
	|
	|-RVA: 0x85FC4D0 Offset: 0x85FC4D0 VA: 0x85FC4D0
	|-Span<Quaternion>.get_Item
	|
	|-RVA: 0x85FCE5C Offset: 0x85FCE5C VA: 0x85FCE5C
	|-Span<ushort>.get_Item
	|
	|-RVA: 0x85FD7E8 Offset: 0x85FD7E8 VA: 0x85FD7E8
	|-Span<uint>.get_Item
	|
	|-RVA: 0x85FE174 Offset: 0x85FE174 VA: 0x85FE174
	|-Span<Vector2>.get_Item
	|
	|-RVA: 0x85FEB04 Offset: 0x85FEB04 VA: 0x85FEB04
	|-Span<Vector3>.get_Item
	|
	|-RVA: 0x85FF478 Offset: 0x85FF478 VA: 0x85FF478
	|-Span<Vector4>.get_Item
	|
	|-RVA: 0x85FFE04 Offset: 0x85FFE04 VA: 0x85FFE04
	|-Span<VertexAttributeDescriptor>.get_Item
	|
	|-RVA: 0x8600CF4 Offset: 0x8600CF4 VA: 0x8600CF4
	|-Span<__Il2CppFullySharedGenericType>.get_Item
	|
	|-RVA: 0x8601C40 Offset: 0x8601C40 VA: 0x8601C40
	|-Span<jvalue>.get_Item
	|
	|-RVA: 0x86025D0 Offset: 0x86025D0 VA: 0x86025D0
	|-Span<ParticleSystem.Particle>.get_Item
	|
	|-RVA: 0x8602F48 Offset: 0x8602F48 VA: 0x8602F48
	|-Span<SkinnedMeshCombiner.HotVertex>.get_Item
	|
	|-RVA: 0x86038C0 Offset: 0x86038C0 VA: 0x86038C0
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.get_Item
	*/

	// RVA: -1 Offset: -1
	public ref T GetPinnableReference() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F400C Offset: 0x85F400C VA: 0x85F400C
	|-Span<BatchCullingOutputDrawCommands>.GetPinnableReference
	|
	|-RVA: 0x85F4980 Offset: 0x85F4980 VA: 0x85F4980
	|-Span<BoneWeight>.GetPinnableReference
	|
	|-RVA: 0x85F52EC Offset: 0x85F52EC VA: 0x85F52EC
	|-Span<BoneWeight1>.GetPinnableReference
	|
	|-RVA: 0x85F5C78 Offset: 0x85F5C78 VA: 0x85F5C78
	|-Span<BoneWeight2>.GetPinnableReference
	|
	|-RVA: 0x85F6604 Offset: 0x85F6604 VA: 0x85F6604
	|-Span<byte>.GetPinnableReference
	|
	|-RVA: 0x85F6F8C Offset: 0x85F6F8C VA: 0x85F6F8C
	|-Span<char>.GetPinnableReference
	|
	|-RVA: 0x85F7918 Offset: 0x85F7918 VA: 0x85F7918
	|-Span<Color32>.GetPinnableReference
	|
	|-RVA: 0x85F82AC Offset: 0x85F82AC VA: 0x85F82AC
	|-Span<ContactPairHeader>.GetPinnableReference
	|
	|-RVA: 0x85F8C24 Offset: 0x85F8C24 VA: 0x85F8C24
	|-Span<CullingSplit>.GetPinnableReference
	|
	|-RVA: 0x85F9594 Offset: 0x85F9594 VA: 0x85F9594
	|-Span<int>.GetPinnableReference
	|
	|-RVA: 0x85F9F28 Offset: 0x85F9F28 VA: 0x85F9F28
	|-Span<LightDataGI>.GetPinnableReference
	|
	|-RVA: 0x85FA89C Offset: 0x85FA89C VA: 0x85FA89C
	|-Span<Matrix4x4>.GetPinnableReference
	|
	|-RVA: 0x85FB210 Offset: 0x85FB210 VA: 0x85FB210
	|-Span<ModifiableContactPair>.GetPinnableReference
	|
	|-RVA: 0x85FBB80 Offset: 0x85FBB80 VA: 0x85FBB80
	|-Span<Plane>.GetPinnableReference
	|
	|-RVA: 0x85FC50C Offset: 0x85FC50C VA: 0x85FC50C
	|-Span<Quaternion>.GetPinnableReference
	|
	|-RVA: 0x85FCE98 Offset: 0x85FCE98 VA: 0x85FCE98
	|-Span<ushort>.GetPinnableReference
	|
	|-RVA: 0x85FD824 Offset: 0x85FD824 VA: 0x85FD824
	|-Span<uint>.GetPinnableReference
	|
	|-RVA: 0x85FE1B0 Offset: 0x85FE1B0 VA: 0x85FE1B0
	|-Span<Vector2>.GetPinnableReference
	|
	|-RVA: 0x85FEB44 Offset: 0x85FEB44 VA: 0x85FEB44
	|-Span<Vector3>.GetPinnableReference
	|
	|-RVA: 0x85FF4B4 Offset: 0x85FF4B4 VA: 0x85FF4B4
	|-Span<Vector4>.GetPinnableReference
	|
	|-RVA: 0x85FFE40 Offset: 0x85FFE40 VA: 0x85FFE40
	|-Span<VertexAttributeDescriptor>.GetPinnableReference
	|
	|-RVA: 0x8600DF4 Offset: 0x8600DF4 VA: 0x8600DF4
	|-Span<__Il2CppFullySharedGenericType>.GetPinnableReference
	|
	|-RVA: 0x8601C7C Offset: 0x8601C7C VA: 0x8601C7C
	|-Span<jvalue>.GetPinnableReference
	|
	|-RVA: 0x8602610 Offset: 0x8602610 VA: 0x8602610
	|-Span<ParticleSystem.Particle>.GetPinnableReference
	|
	|-RVA: 0x8602F88 Offset: 0x8602F88 VA: 0x8602F88
	|-Span<SkinnedMeshCombiner.HotVertex>.GetPinnableReference
	|
	|-RVA: 0x8603900 Offset: 0x8603900 VA: 0x8603900
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.GetPinnableReference
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F4024 Offset: 0x85F4024 VA: 0x85F4024
	|-Span<BatchCullingOutputDrawCommands>.Clear
	|
	|-RVA: 0x85F4998 Offset: 0x85F4998 VA: 0x85F4998
	|-Span<BoneWeight>.Clear
	|
	|-RVA: 0x85F5304 Offset: 0x85F5304 VA: 0x85F5304
	|-Span<BoneWeight1>.Clear
	|
	|-RVA: 0x85F5C90 Offset: 0x85F5C90 VA: 0x85F5C90
	|-Span<BoneWeight2>.Clear
	|
	|-RVA: 0x85F661C Offset: 0x85F661C VA: 0x85F661C
	|-Span<byte>.Clear
	|
	|-RVA: 0x85F6FA4 Offset: 0x85F6FA4 VA: 0x85F6FA4
	|-Span<char>.Clear
	|
	|-RVA: 0x85F7930 Offset: 0x85F7930 VA: 0x85F7930
	|-Span<Color32>.Clear
	|
	|-RVA: 0x85F82C4 Offset: 0x85F82C4 VA: 0x85F82C4
	|-Span<ContactPairHeader>.Clear
	|
	|-RVA: 0x85F8C3C Offset: 0x85F8C3C VA: 0x85F8C3C
	|-Span<CullingSplit>.Clear
	|
	|-RVA: 0x85F95AC Offset: 0x85F95AC VA: 0x85F95AC
	|-Span<int>.Clear
	|
	|-RVA: 0x85F9F40 Offset: 0x85F9F40 VA: 0x85F9F40
	|-Span<LightDataGI>.Clear
	|
	|-RVA: 0x85FA8B4 Offset: 0x85FA8B4 VA: 0x85FA8B4
	|-Span<Matrix4x4>.Clear
	|
	|-RVA: 0x85FB228 Offset: 0x85FB228 VA: 0x85FB228
	|-Span<ModifiableContactPair>.Clear
	|
	|-RVA: 0x85FBB98 Offset: 0x85FBB98 VA: 0x85FBB98
	|-Span<Plane>.Clear
	|
	|-RVA: 0x85FC524 Offset: 0x85FC524 VA: 0x85FC524
	|-Span<Quaternion>.Clear
	|
	|-RVA: 0x85FCEB0 Offset: 0x85FCEB0 VA: 0x85FCEB0
	|-Span<ushort>.Clear
	|
	|-RVA: 0x85FD83C Offset: 0x85FD83C VA: 0x85FD83C
	|-Span<uint>.Clear
	|
	|-RVA: 0x85FE1C8 Offset: 0x85FE1C8 VA: 0x85FE1C8
	|-Span<Vector2>.Clear
	|
	|-RVA: 0x85FEB5C Offset: 0x85FEB5C VA: 0x85FEB5C
	|-Span<Vector3>.Clear
	|
	|-RVA: 0x85FF4CC Offset: 0x85FF4CC VA: 0x85FF4CC
	|-Span<Vector4>.Clear
	|
	|-RVA: 0x85FFE58 Offset: 0x85FFE58 VA: 0x85FFE58
	|-Span<VertexAttributeDescriptor>.Clear
	|
	|-RVA: 0x8600E0C Offset: 0x8600E0C VA: 0x8600E0C
	|-Span<__Il2CppFullySharedGenericType>.Clear
	|
	|-RVA: 0x8601C94 Offset: 0x8601C94 VA: 0x8601C94
	|-Span<jvalue>.Clear
	|
	|-RVA: 0x8602628 Offset: 0x8602628 VA: 0x8602628
	|-Span<ParticleSystem.Particle>.Clear
	|
	|-RVA: 0x8602FA0 Offset: 0x8602FA0 VA: 0x8602FA0
	|-Span<SkinnedMeshCombiner.HotVertex>.Clear
	|
	|-RVA: 0x8603918 Offset: 0x8603918 VA: 0x8603918
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.Clear
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(Span<T> destination) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F4040 Offset: 0x85F4040 VA: 0x85F4040
	|-Span<BatchCullingOutputDrawCommands>.CopyTo
	|
	|-RVA: 0x85F49B0 Offset: 0x85F49B0 VA: 0x85F49B0
	|-Span<BoneWeight>.CopyTo
	|
	|-RVA: 0x85F531C Offset: 0x85F531C VA: 0x85F531C
	|-Span<BoneWeight1>.CopyTo
	|
	|-RVA: 0x85F5CA8 Offset: 0x85F5CA8 VA: 0x85F5CA8
	|-Span<BoneWeight2>.CopyTo
	|
	|-RVA: 0x85F6630 Offset: 0x85F6630 VA: 0x85F6630
	|-Span<byte>.CopyTo
	|
	|-RVA: 0x85F6FBC Offset: 0x85F6FBC VA: 0x85F6FBC
	|-Span<char>.CopyTo
	|
	|-RVA: 0x85F7948 Offset: 0x85F7948 VA: 0x85F7948
	|-Span<Color32>.CopyTo
	|
	|-RVA: 0x85F82E0 Offset: 0x85F82E0 VA: 0x85F82E0
	|-Span<ContactPairHeader>.CopyTo
	|
	|-RVA: 0x85F8C58 Offset: 0x85F8C58 VA: 0x85F8C58
	|-Span<CullingSplit>.CopyTo
	|
	|-RVA: 0x85F95C4 Offset: 0x85F95C4 VA: 0x85F95C4
	|-Span<int>.CopyTo
	|
	|-RVA: 0x85F9F5C Offset: 0x85F9F5C VA: 0x85F9F5C
	|-Span<LightDataGI>.CopyTo
	|
	|-RVA: 0x85FA8CC Offset: 0x85FA8CC VA: 0x85FA8CC
	|-Span<Matrix4x4>.CopyTo
	|
	|-RVA: 0x85FB244 Offset: 0x85FB244 VA: 0x85FB244
	|-Span<ModifiableContactPair>.CopyTo
	|
	|-RVA: 0x85FBBB0 Offset: 0x85FBBB0 VA: 0x85FBBB0
	|-Span<Plane>.CopyTo
	|
	|-RVA: 0x85FC53C Offset: 0x85FC53C VA: 0x85FC53C
	|-Span<Quaternion>.CopyTo
	|
	|-RVA: 0x85FCEC8 Offset: 0x85FCEC8 VA: 0x85FCEC8
	|-Span<ushort>.CopyTo
	|
	|-RVA: 0x85FD854 Offset: 0x85FD854 VA: 0x85FD854
	|-Span<uint>.CopyTo
	|
	|-RVA: 0x85FE1E0 Offset: 0x85FE1E0 VA: 0x85FE1E0
	|-Span<Vector2>.CopyTo
	|
	|-RVA: 0x85FEB78 Offset: 0x85FEB78 VA: 0x85FEB78
	|-Span<Vector3>.CopyTo
	|
	|-RVA: 0x85FF4E4 Offset: 0x85FF4E4 VA: 0x85FF4E4
	|-Span<Vector4>.CopyTo
	|
	|-RVA: 0x85FFE70 Offset: 0x85FFE70 VA: 0x85FFE70
	|-Span<VertexAttributeDescriptor>.CopyTo
	|
	|-RVA: 0x8600FC0 Offset: 0x8600FC0 VA: 0x8600FC0
	|-Span<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x8601CAC Offset: 0x8601CAC VA: 0x8601CAC
	|-Span<jvalue>.CopyTo
	|
	|-RVA: 0x8602644 Offset: 0x8602644 VA: 0x8602644
	|-Span<ParticleSystem.Particle>.CopyTo
	|
	|-RVA: 0x8602FBC Offset: 0x8602FBC VA: 0x8602FBC
	|-Span<SkinnedMeshCombiner.HotVertex>.CopyTo
	|
	|-RVA: 0x8603934 Offset: 0x8603934 VA: 0x8603934
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public bool TryCopyTo(Span<T> destination) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F4118 Offset: 0x85F4118 VA: 0x85F4118
	|-Span<BatchCullingOutputDrawCommands>.TryCopyTo
	|
	|-RVA: 0x85F4A88 Offset: 0x85F4A88 VA: 0x85F4A88
	|-Span<BoneWeight>.TryCopyTo
	|
	|-RVA: 0x85F53F4 Offset: 0x85F53F4 VA: 0x85F53F4
	|-Span<BoneWeight1>.TryCopyTo
	|
	|-RVA: 0x85F5D80 Offset: 0x85F5D80 VA: 0x85F5D80
	|-Span<BoneWeight2>.TryCopyTo
	|
	|-RVA: 0x85F6708 Offset: 0x85F6708 VA: 0x85F6708
	|-Span<byte>.TryCopyTo
	|
	|-RVA: 0x85F7094 Offset: 0x85F7094 VA: 0x85F7094
	|-Span<char>.TryCopyTo
	|
	|-RVA: 0x85F7A20 Offset: 0x85F7A20 VA: 0x85F7A20
	|-Span<Color32>.TryCopyTo
	|
	|-RVA: 0x85F83B8 Offset: 0x85F83B8 VA: 0x85F83B8
	|-Span<ContactPairHeader>.TryCopyTo
	|
	|-RVA: 0x85F8D30 Offset: 0x85F8D30 VA: 0x85F8D30
	|-Span<CullingSplit>.TryCopyTo
	|
	|-RVA: 0x85F969C Offset: 0x85F969C VA: 0x85F969C
	|-Span<int>.TryCopyTo
	|
	|-RVA: 0x85FA034 Offset: 0x85FA034 VA: 0x85FA034
	|-Span<LightDataGI>.TryCopyTo
	|
	|-RVA: 0x85FA9A4 Offset: 0x85FA9A4 VA: 0x85FA9A4
	|-Span<Matrix4x4>.TryCopyTo
	|
	|-RVA: 0x85FB31C Offset: 0x85FB31C VA: 0x85FB31C
	|-Span<ModifiableContactPair>.TryCopyTo
	|
	|-RVA: 0x85FBC88 Offset: 0x85FBC88 VA: 0x85FBC88
	|-Span<Plane>.TryCopyTo
	|
	|-RVA: 0x85FC614 Offset: 0x85FC614 VA: 0x85FC614
	|-Span<Quaternion>.TryCopyTo
	|
	|-RVA: 0x85FCFA0 Offset: 0x85FCFA0 VA: 0x85FCFA0
	|-Span<ushort>.TryCopyTo
	|
	|-RVA: 0x85FD92C Offset: 0x85FD92C VA: 0x85FD92C
	|-Span<uint>.TryCopyTo
	|
	|-RVA: 0x85FE2B8 Offset: 0x85FE2B8 VA: 0x85FE2B8
	|-Span<Vector2>.TryCopyTo
	|
	|-RVA: 0x85FEC50 Offset: 0x85FEC50 VA: 0x85FEC50
	|-Span<Vector3>.TryCopyTo
	|
	|-RVA: 0x85FF5BC Offset: 0x85FF5BC VA: 0x85FF5BC
	|-Span<Vector4>.TryCopyTo
	|
	|-RVA: 0x85FFF48 Offset: 0x85FFF48 VA: 0x85FFF48
	|-Span<VertexAttributeDescriptor>.TryCopyTo
	|
	|-RVA: 0x860116C Offset: 0x860116C VA: 0x860116C
	|-Span<__Il2CppFullySharedGenericType>.TryCopyTo
	|
	|-RVA: 0x8601D84 Offset: 0x8601D84 VA: 0x8601D84
	|-Span<jvalue>.TryCopyTo
	|
	|-RVA: 0x860271C Offset: 0x860271C VA: 0x860271C
	|-Span<ParticleSystem.Particle>.TryCopyTo
	|
	|-RVA: 0x8603094 Offset: 0x8603094 VA: 0x8603094
	|-Span<SkinnedMeshCombiner.HotVertex>.TryCopyTo
	|
	|-RVA: 0x8603A0C Offset: 0x8603A0C VA: 0x8603A0C
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.TryCopyTo
	*/

	// RVA: -1 Offset: -1
	public static ReadOnlySpan<T> op_Implicit(Span<T> span) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F41E8 Offset: 0x85F41E8 VA: 0x85F41E8
	|-Span<BatchCullingOutputDrawCommands>.op_Implicit
	|
	|-RVA: 0x85F4B58 Offset: 0x85F4B58 VA: 0x85F4B58
	|-Span<BoneWeight>.op_Implicit
	|
	|-RVA: 0x85F54C4 Offset: 0x85F54C4 VA: 0x85F54C4
	|-Span<BoneWeight1>.op_Implicit
	|
	|-RVA: 0x85F5E50 Offset: 0x85F5E50 VA: 0x85F5E50
	|-Span<BoneWeight2>.op_Implicit
	|
	|-RVA: 0x85F67D8 Offset: 0x85F67D8 VA: 0x85F67D8
	|-Span<byte>.op_Implicit
	|
	|-RVA: 0x85F7164 Offset: 0x85F7164 VA: 0x85F7164
	|-Span<char>.op_Implicit
	|
	|-RVA: 0x85F7AF0 Offset: 0x85F7AF0 VA: 0x85F7AF0
	|-Span<Color32>.op_Implicit
	|
	|-RVA: 0x85F8488 Offset: 0x85F8488 VA: 0x85F8488
	|-Span<ContactPairHeader>.op_Implicit
	|
	|-RVA: 0x85F8E00 Offset: 0x85F8E00 VA: 0x85F8E00
	|-Span<CullingSplit>.op_Implicit
	|
	|-RVA: 0x85F976C Offset: 0x85F976C VA: 0x85F976C
	|-Span<int>.op_Implicit
	|
	|-RVA: 0x85FA104 Offset: 0x85FA104 VA: 0x85FA104
	|-Span<LightDataGI>.op_Implicit
	|
	|-RVA: 0x85FAA74 Offset: 0x85FAA74 VA: 0x85FAA74
	|-Span<Matrix4x4>.op_Implicit
	|
	|-RVA: 0x85FB3EC Offset: 0x85FB3EC VA: 0x85FB3EC
	|-Span<ModifiableContactPair>.op_Implicit
	|
	|-RVA: 0x85FBD58 Offset: 0x85FBD58 VA: 0x85FBD58
	|-Span<Plane>.op_Implicit
	|
	|-RVA: 0x85FC6E4 Offset: 0x85FC6E4 VA: 0x85FC6E4
	|-Span<Quaternion>.op_Implicit
	|
	|-RVA: 0x85FD070 Offset: 0x85FD070 VA: 0x85FD070
	|-Span<ushort>.op_Implicit
	|
	|-RVA: 0x85FD9FC Offset: 0x85FD9FC VA: 0x85FD9FC
	|-Span<uint>.op_Implicit
	|
	|-RVA: 0x85FE388 Offset: 0x85FE388 VA: 0x85FE388
	|-Span<Vector2>.op_Implicit
	|
	|-RVA: 0x85FED20 Offset: 0x85FED20 VA: 0x85FED20
	|-Span<Vector3>.op_Implicit
	|
	|-RVA: 0x85FF68C Offset: 0x85FF68C VA: 0x85FF68C
	|-Span<Vector4>.op_Implicit
	|
	|-RVA: 0x8600018 Offset: 0x8600018 VA: 0x8600018
	|-Span<VertexAttributeDescriptor>.op_Implicit
	|
	|-RVA: 0x8601314 Offset: 0x8601314 VA: 0x8601314
	|-Span<__Il2CppFullySharedGenericType>.op_Implicit
	|
	|-RVA: 0x8601E54 Offset: 0x8601E54 VA: 0x8601E54
	|-Span<jvalue>.op_Implicit
	|
	|-RVA: 0x86027EC Offset: 0x86027EC VA: 0x86027EC
	|-Span<ParticleSystem.Particle>.op_Implicit
	|
	|-RVA: 0x8603164 Offset: 0x8603164 VA: 0x8603164
	|-Span<SkinnedMeshCombiner.HotVertex>.op_Implicit
	|
	|-RVA: 0x8603ADC Offset: 0x8603ADC VA: 0x8603ADC
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.op_Implicit
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F4258 Offset: 0x85F4258 VA: 0x85F4258
	|-Span<BatchCullingOutputDrawCommands>.ToString
	|
	|-RVA: 0x85F4BC8 Offset: 0x85F4BC8 VA: 0x85F4BC8
	|-Span<BoneWeight>.ToString
	|
	|-RVA: 0x85F5534 Offset: 0x85F5534 VA: 0x85F5534
	|-Span<BoneWeight1>.ToString
	|
	|-RVA: 0x85F5EC0 Offset: 0x85F5EC0 VA: 0x85F5EC0
	|-Span<BoneWeight2>.ToString
	|
	|-RVA: 0x85F6848 Offset: 0x85F6848 VA: 0x85F6848
	|-Span<byte>.ToString
	|
	|-RVA: 0x85F71D4 Offset: 0x85F71D4 VA: 0x85F71D4
	|-Span<char>.ToString
	|
	|-RVA: 0x85F7B60 Offset: 0x85F7B60 VA: 0x85F7B60
	|-Span<Color32>.ToString
	|
	|-RVA: 0x85F84F8 Offset: 0x85F84F8 VA: 0x85F84F8
	|-Span<ContactPairHeader>.ToString
	|
	|-RVA: 0x85F8E70 Offset: 0x85F8E70 VA: 0x85F8E70
	|-Span<CullingSplit>.ToString
	|
	|-RVA: 0x85F97DC Offset: 0x85F97DC VA: 0x85F97DC
	|-Span<int>.ToString
	|
	|-RVA: 0x85FA174 Offset: 0x85FA174 VA: 0x85FA174
	|-Span<LightDataGI>.ToString
	|
	|-RVA: 0x85FAAE4 Offset: 0x85FAAE4 VA: 0x85FAAE4
	|-Span<Matrix4x4>.ToString
	|
	|-RVA: 0x85FB45C Offset: 0x85FB45C VA: 0x85FB45C
	|-Span<ModifiableContactPair>.ToString
	|
	|-RVA: 0x85FBDC8 Offset: 0x85FBDC8 VA: 0x85FBDC8
	|-Span<Plane>.ToString
	|
	|-RVA: 0x85FC754 Offset: 0x85FC754 VA: 0x85FC754
	|-Span<Quaternion>.ToString
	|
	|-RVA: 0x85FD0E0 Offset: 0x85FD0E0 VA: 0x85FD0E0
	|-Span<ushort>.ToString
	|
	|-RVA: 0x85FDA6C Offset: 0x85FDA6C VA: 0x85FDA6C
	|-Span<uint>.ToString
	|
	|-RVA: 0x85FE3F8 Offset: 0x85FE3F8 VA: 0x85FE3F8
	|-Span<Vector2>.ToString
	|
	|-RVA: 0x85FED90 Offset: 0x85FED90 VA: 0x85FED90
	|-Span<Vector3>.ToString
	|
	|-RVA: 0x85FF6FC Offset: 0x85FF6FC VA: 0x85FF6FC
	|-Span<Vector4>.ToString
	|
	|-RVA: 0x8600088 Offset: 0x8600088 VA: 0x8600088
	|-Span<VertexAttributeDescriptor>.ToString
	|
	|-RVA: 0x8601384 Offset: 0x8601384 VA: 0x8601384
	|-Span<__Il2CppFullySharedGenericType>.ToString
	|
	|-RVA: 0x8601EC4 Offset: 0x8601EC4 VA: 0x8601EC4
	|-Span<jvalue>.ToString
	|
	|-RVA: 0x860285C Offset: 0x860285C VA: 0x860285C
	|-Span<ParticleSystem.Particle>.ToString
	|
	|-RVA: 0x86031D4 Offset: 0x86031D4 VA: 0x86031D4
	|-Span<SkinnedMeshCombiner.HotVertex>.ToString
	|
	|-RVA: 0x8603B4C Offset: 0x8603B4C VA: 0x8603B4C
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.ToString
	*/

	// RVA: -1 Offset: -1
	public Span<T> Slice(int start) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F449C Offset: 0x85F449C VA: 0x85F449C
	|-Span<BatchCullingOutputDrawCommands>.Slice
	|
	|-RVA: 0x85F4E0C Offset: 0x85F4E0C VA: 0x85F4E0C
	|-Span<BoneWeight>.Slice
	|
	|-RVA: 0x85F5778 Offset: 0x85F5778 VA: 0x85F5778
	|-Span<BoneWeight1>.Slice
	|
	|-RVA: 0x85F6104 Offset: 0x85F6104 VA: 0x85F6104
	|-Span<BoneWeight2>.Slice
	|
	|-RVA: 0x85F6A8C Offset: 0x85F6A8C VA: 0x85F6A8C
	|-Span<byte>.Slice
	|
	|-RVA: 0x85F7418 Offset: 0x85F7418 VA: 0x85F7418
	|-Span<char>.Slice
	|
	|-RVA: 0x85F7DA4 Offset: 0x85F7DA4 VA: 0x85F7DA4
	|-Span<Color32>.Slice
	|
	|-RVA: 0x85F873C Offset: 0x85F873C VA: 0x85F873C
	|-Span<ContactPairHeader>.Slice
	|
	|-RVA: 0x85F90B4 Offset: 0x85F90B4 VA: 0x85F90B4
	|-Span<CullingSplit>.Slice
	|
	|-RVA: 0x85F9A20 Offset: 0x85F9A20 VA: 0x85F9A20
	|-Span<int>.Slice
	|
	|-RVA: 0x85FA3B8 Offset: 0x85FA3B8 VA: 0x85FA3B8
	|-Span<LightDataGI>.Slice
	|
	|-RVA: 0x85FAD28 Offset: 0x85FAD28 VA: 0x85FAD28
	|-Span<Matrix4x4>.Slice
	|
	|-RVA: 0x85FB6A0 Offset: 0x85FB6A0 VA: 0x85FB6A0
	|-Span<ModifiableContactPair>.Slice
	|
	|-RVA: 0x85FC00C Offset: 0x85FC00C VA: 0x85FC00C
	|-Span<Plane>.Slice
	|
	|-RVA: 0x85FC998 Offset: 0x85FC998 VA: 0x85FC998
	|-Span<Quaternion>.Slice
	|
	|-RVA: 0x85FD324 Offset: 0x85FD324 VA: 0x85FD324
	|-Span<ushort>.Slice
	|
	|-RVA: 0x85FDCB0 Offset: 0x85FDCB0 VA: 0x85FDCB0
	|-Span<uint>.Slice
	|
	|-RVA: 0x85FE63C Offset: 0x85FE63C VA: 0x85FE63C
	|-Span<Vector2>.Slice
	|
	|-RVA: 0x85FEFD4 Offset: 0x85FEFD4 VA: 0x85FEFD4
	|-Span<Vector3>.Slice
	|
	|-RVA: 0x85FF940 Offset: 0x85FF940 VA: 0x85FF940
	|-Span<Vector4>.Slice
	|
	|-RVA: 0x86002CC Offset: 0x86002CC VA: 0x86002CC
	|-Span<VertexAttributeDescriptor>.Slice
	|
	|-RVA: 0x86015C8 Offset: 0x86015C8 VA: 0x86015C8
	|-Span<__Il2CppFullySharedGenericType>.Slice
	|
	|-RVA: 0x8602108 Offset: 0x8602108 VA: 0x8602108
	|-Span<jvalue>.Slice
	|
	|-RVA: 0x8602AA0 Offset: 0x8602AA0 VA: 0x8602AA0
	|-Span<ParticleSystem.Particle>.Slice
	|
	|-RVA: 0x8603418 Offset: 0x8603418 VA: 0x8603418
	|-Span<SkinnedMeshCombiner.HotVertex>.Slice
	|
	|-RVA: 0x8603D90 Offset: 0x8603D90 VA: 0x8603D90
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.Slice
	*/

	// RVA: -1 Offset: -1
	public Span<T> Slice(int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F453C Offset: 0x85F453C VA: 0x85F453C
	|-Span<BatchCullingOutputDrawCommands>.Slice
	|
	|-RVA: 0x85F4EAC Offset: 0x85F4EAC VA: 0x85F4EAC
	|-Span<BoneWeight>.Slice
	|
	|-RVA: 0x85F5828 Offset: 0x85F5828 VA: 0x85F5828
	|-Span<BoneWeight1>.Slice
	|
	|-RVA: 0x85F61B4 Offset: 0x85F61B4 VA: 0x85F61B4
	|-Span<BoneWeight2>.Slice
	|
	|-RVA: 0x85F6B3C Offset: 0x85F6B3C VA: 0x85F6B3C
	|-Span<byte>.Slice
	|
	|-RVA: 0x85F74C8 Offset: 0x85F74C8 VA: 0x85F74C8
	|-Span<char>.Slice
	|
	|-RVA: 0x85F7E54 Offset: 0x85F7E54 VA: 0x85F7E54
	|-Span<Color32>.Slice
	|
	|-RVA: 0x85F87DC Offset: 0x85F87DC VA: 0x85F87DC
	|-Span<ContactPairHeader>.Slice
	|
	|-RVA: 0x85F9154 Offset: 0x85F9154 VA: 0x85F9154
	|-Span<CullingSplit>.Slice
	|
	|-RVA: 0x85F9AD0 Offset: 0x85F9AD0 VA: 0x85F9AD0
	|-Span<int>.Slice
	|
	|-RVA: 0x85FA458 Offset: 0x85FA458 VA: 0x85FA458
	|-Span<LightDataGI>.Slice
	|
	|-RVA: 0x85FADC8 Offset: 0x85FADC8 VA: 0x85FADC8
	|-Span<Matrix4x4>.Slice
	|
	|-RVA: 0x85FB740 Offset: 0x85FB740 VA: 0x85FB740
	|-Span<ModifiableContactPair>.Slice
	|
	|-RVA: 0x85FC0BC Offset: 0x85FC0BC VA: 0x85FC0BC
	|-Span<Plane>.Slice
	|
	|-RVA: 0x85FCA48 Offset: 0x85FCA48 VA: 0x85FCA48
	|-Span<Quaternion>.Slice
	|
	|-RVA: 0x85FD3D4 Offset: 0x85FD3D4 VA: 0x85FD3D4
	|-Span<ushort>.Slice
	|
	|-RVA: 0x85FDD60 Offset: 0x85FDD60 VA: 0x85FDD60
	|-Span<uint>.Slice
	|
	|-RVA: 0x85FE6EC Offset: 0x85FE6EC VA: 0x85FE6EC
	|-Span<Vector2>.Slice
	|
	|-RVA: 0x85FF074 Offset: 0x85FF074 VA: 0x85FF074
	|-Span<Vector3>.Slice
	|
	|-RVA: 0x85FF9F0 Offset: 0x85FF9F0 VA: 0x85FF9F0
	|-Span<Vector4>.Slice
	|
	|-RVA: 0x860037C Offset: 0x860037C VA: 0x860037C
	|-Span<VertexAttributeDescriptor>.Slice
	|
	|-RVA: 0x86016F8 Offset: 0x86016F8 VA: 0x86016F8
	|-Span<__Il2CppFullySharedGenericType>.Slice
	|
	|-RVA: 0x86021B8 Offset: 0x86021B8 VA: 0x86021B8
	|-Span<jvalue>.Slice
	|
	|-RVA: 0x8602B40 Offset: 0x8602B40 VA: 0x8602B40
	|-Span<ParticleSystem.Particle>.Slice
	|
	|-RVA: 0x86034B8 Offset: 0x86034B8 VA: 0x86034B8
	|-Span<SkinnedMeshCombiner.HotVertex>.Slice
	|
	|-RVA: 0x8603E30 Offset: 0x8603E30 VA: 0x8603E30
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.Slice
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F45E0 Offset: 0x85F45E0 VA: 0x85F45E0
	|-Span<BatchCullingOutputDrawCommands>.ToArray
	|
	|-RVA: 0x85F4F50 Offset: 0x85F4F50 VA: 0x85F4F50
	|-Span<BoneWeight>.ToArray
	|
	|-RVA: 0x85F58DC Offset: 0x85F58DC VA: 0x85F58DC
	|-Span<BoneWeight1>.ToArray
	|
	|-RVA: 0x85F6268 Offset: 0x85F6268 VA: 0x85F6268
	|-Span<BoneWeight2>.ToArray
	|
	|-RVA: 0x85F6BF0 Offset: 0x85F6BF0 VA: 0x85F6BF0
	|-Span<byte>.ToArray
	|
	|-RVA: 0x85F757C Offset: 0x85F757C VA: 0x85F757C
	|-Span<char>.ToArray
	|
	|-RVA: 0x85F7F08 Offset: 0x85F7F08 VA: 0x85F7F08
	|-Span<Color32>.ToArray
	|
	|-RVA: 0x85F8880 Offset: 0x85F8880 VA: 0x85F8880
	|-Span<ContactPairHeader>.ToArray
	|
	|-RVA: 0x85F91F8 Offset: 0x85F91F8 VA: 0x85F91F8
	|-Span<CullingSplit>.ToArray
	|
	|-RVA: 0x85F9B84 Offset: 0x85F9B84 VA: 0x85F9B84
	|-Span<int>.ToArray
	|
	|-RVA: 0x85FA4FC Offset: 0x85FA4FC VA: 0x85FA4FC
	|-Span<LightDataGI>.ToArray
	|
	|-RVA: 0x85FAE6C Offset: 0x85FAE6C VA: 0x85FAE6C
	|-Span<Matrix4x4>.ToArray
	|
	|-RVA: 0x85FB7E4 Offset: 0x85FB7E4 VA: 0x85FB7E4
	|-Span<ModifiableContactPair>.ToArray
	|
	|-RVA: 0x85FC170 Offset: 0x85FC170 VA: 0x85FC170
	|-Span<Plane>.ToArray
	|
	|-RVA: 0x85FCAFC Offset: 0x85FCAFC VA: 0x85FCAFC
	|-Span<Quaternion>.ToArray
	|
	|-RVA: 0x85FD488 Offset: 0x85FD488 VA: 0x85FD488
	|-Span<ushort>.ToArray
	|
	|-RVA: 0x85FDE14 Offset: 0x85FDE14 VA: 0x85FDE14
	|-Span<uint>.ToArray
	|
	|-RVA: 0x85FE7A0 Offset: 0x85FE7A0 VA: 0x85FE7A0
	|-Span<Vector2>.ToArray
	|
	|-RVA: 0x85FF118 Offset: 0x85FF118 VA: 0x85FF118
	|-Span<Vector3>.ToArray
	|
	|-RVA: 0x85FFAA4 Offset: 0x85FFAA4 VA: 0x85FFAA4
	|-Span<Vector4>.ToArray
	|
	|-RVA: 0x8600430 Offset: 0x8600430 VA: 0x8600430
	|-Span<VertexAttributeDescriptor>.ToArray
	|
	|-RVA: 0x860182C Offset: 0x860182C VA: 0x860182C
	|-Span<__Il2CppFullySharedGenericType>.ToArray
	|
	|-RVA: 0x860226C Offset: 0x860226C VA: 0x860226C
	|-Span<jvalue>.ToArray
	|
	|-RVA: 0x8602BE4 Offset: 0x8602BE4 VA: 0x8602BE4
	|-Span<ParticleSystem.Particle>.ToArray
	|
	|-RVA: 0x860355C Offset: 0x860355C VA: 0x860355C
	|-Span<SkinnedMeshCombiner.HotVertex>.ToArray
	|
	|-RVA: 0x8603ED4 Offset: 0x8603ED4 VA: 0x8603ED4
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.ToArray
	*/

	[NonVersionable]
	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F471C Offset: 0x85F471C VA: 0x85F471C
	|-Span<BatchCullingOutputDrawCommands>.get_Length
	|
	|-RVA: 0x85F508C Offset: 0x85F508C VA: 0x85F508C
	|-Span<BoneWeight>.get_Length
	|
	|-RVA: 0x85F5A18 Offset: 0x85F5A18 VA: 0x85F5A18
	|-Span<BoneWeight1>.get_Length
	|
	|-RVA: 0x85F63A4 Offset: 0x85F63A4 VA: 0x85F63A4
	|-Span<BoneWeight2>.get_Length
	|
	|-RVA: 0x85F6D2C Offset: 0x85F6D2C VA: 0x85F6D2C
	|-Span<byte>.get_Length
	|
	|-RVA: 0x85F76B8 Offset: 0x85F76B8 VA: 0x85F76B8
	|-Span<char>.get_Length
	|
	|-RVA: 0x85F8044 Offset: 0x85F8044 VA: 0x85F8044
	|-Span<Color32>.get_Length
	|
	|-RVA: 0x85F89BC Offset: 0x85F89BC VA: 0x85F89BC
	|-Span<ContactPairHeader>.get_Length
	|
	|-RVA: 0x85F9334 Offset: 0x85F9334 VA: 0x85F9334
	|-Span<CullingSplit>.get_Length
	|
	|-RVA: 0x85F9CC0 Offset: 0x85F9CC0 VA: 0x85F9CC0
	|-Span<int>.get_Length
	|
	|-RVA: 0x85FA638 Offset: 0x85FA638 VA: 0x85FA638
	|-Span<LightDataGI>.get_Length
	|
	|-RVA: 0x85FAFA8 Offset: 0x85FAFA8 VA: 0x85FAFA8
	|-Span<Matrix4x4>.get_Length
	|
	|-RVA: 0x85FB920 Offset: 0x85FB920 VA: 0x85FB920
	|-Span<ModifiableContactPair>.get_Length
	|
	|-RVA: 0x85FC2AC Offset: 0x85FC2AC VA: 0x85FC2AC
	|-Span<Plane>.get_Length
	|
	|-RVA: 0x85FCC38 Offset: 0x85FCC38 VA: 0x85FCC38
	|-Span<Quaternion>.get_Length
	|
	|-RVA: 0x85FD5C4 Offset: 0x85FD5C4 VA: 0x85FD5C4
	|-Span<ushort>.get_Length
	|
	|-RVA: 0x85FDF50 Offset: 0x85FDF50 VA: 0x85FDF50
	|-Span<uint>.get_Length
	|
	|-RVA: 0x85FE8DC Offset: 0x85FE8DC VA: 0x85FE8DC
	|-Span<Vector2>.get_Length
	|
	|-RVA: 0x85FF254 Offset: 0x85FF254 VA: 0x85FF254
	|-Span<Vector3>.get_Length
	|
	|-RVA: 0x85FFBE0 Offset: 0x85FFBE0 VA: 0x85FFBE0
	|-Span<Vector4>.get_Length
	|
	|-RVA: 0x860056C Offset: 0x860056C VA: 0x860056C
	|-Span<VertexAttributeDescriptor>.get_Length
	|
	|-RVA: 0x8601A30 Offset: 0x8601A30 VA: 0x8601A30
	|-Span<__Il2CppFullySharedGenericType>.get_Length
	|
	|-RVA: 0x86023A8 Offset: 0x86023A8 VA: 0x86023A8
	|-Span<jvalue>.get_Length
	|
	|-RVA: 0x8602D20 Offset: 0x8602D20 VA: 0x8602D20
	|-Span<ParticleSystem.Particle>.get_Length
	|
	|-RVA: 0x8603698 Offset: 0x8603698 VA: 0x8603698
	|-Span<SkinnedMeshCombiner.HotVertex>.get_Length
	|
	|-RVA: 0x8604010 Offset: 0x8604010 VA: 0x8604010
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.get_Length
	*/

	[Obsolete("Equals() on Span will always throw an exception. Use == instead.")]
	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F4724 Offset: 0x85F4724 VA: 0x85F4724
	|-Span<BatchCullingOutputDrawCommands>.Equals
	|
	|-RVA: 0x85F5094 Offset: 0x85F5094 VA: 0x85F5094
	|-Span<BoneWeight>.Equals
	|
	|-RVA: 0x85F5A20 Offset: 0x85F5A20 VA: 0x85F5A20
	|-Span<BoneWeight1>.Equals
	|
	|-RVA: 0x85F63AC Offset: 0x85F63AC VA: 0x85F63AC
	|-Span<BoneWeight2>.Equals
	|
	|-RVA: 0x85F6D34 Offset: 0x85F6D34 VA: 0x85F6D34
	|-Span<byte>.Equals
	|
	|-RVA: 0x85F76C0 Offset: 0x85F76C0 VA: 0x85F76C0
	|-Span<char>.Equals
	|
	|-RVA: 0x85F804C Offset: 0x85F804C VA: 0x85F804C
	|-Span<Color32>.Equals
	|
	|-RVA: 0x85F89C4 Offset: 0x85F89C4 VA: 0x85F89C4
	|-Span<ContactPairHeader>.Equals
	|
	|-RVA: 0x85F933C Offset: 0x85F933C VA: 0x85F933C
	|-Span<CullingSplit>.Equals
	|
	|-RVA: 0x85F9CC8 Offset: 0x85F9CC8 VA: 0x85F9CC8
	|-Span<int>.Equals
	|
	|-RVA: 0x85FA640 Offset: 0x85FA640 VA: 0x85FA640
	|-Span<LightDataGI>.Equals
	|
	|-RVA: 0x85FAFB0 Offset: 0x85FAFB0 VA: 0x85FAFB0
	|-Span<Matrix4x4>.Equals
	|
	|-RVA: 0x85FB928 Offset: 0x85FB928 VA: 0x85FB928
	|-Span<ModifiableContactPair>.Equals
	|
	|-RVA: 0x85FC2B4 Offset: 0x85FC2B4 VA: 0x85FC2B4
	|-Span<Plane>.Equals
	|
	|-RVA: 0x85FCC40 Offset: 0x85FCC40 VA: 0x85FCC40
	|-Span<Quaternion>.Equals
	|
	|-RVA: 0x85FD5CC Offset: 0x85FD5CC VA: 0x85FD5CC
	|-Span<ushort>.Equals
	|
	|-RVA: 0x85FDF58 Offset: 0x85FDF58 VA: 0x85FDF58
	|-Span<uint>.Equals
	|
	|-RVA: 0x85FE8E4 Offset: 0x85FE8E4 VA: 0x85FE8E4
	|-Span<Vector2>.Equals
	|
	|-RVA: 0x85FF25C Offset: 0x85FF25C VA: 0x85FF25C
	|-Span<Vector3>.Equals
	|
	|-RVA: 0x85FFBE8 Offset: 0x85FFBE8 VA: 0x85FFBE8
	|-Span<Vector4>.Equals
	|
	|-RVA: 0x8600574 Offset: 0x8600574 VA: 0x8600574
	|-Span<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x8601A38 Offset: 0x8601A38 VA: 0x8601A38
	|-Span<__Il2CppFullySharedGenericType>.Equals
	|
	|-RVA: 0x86023B0 Offset: 0x86023B0 VA: 0x86023B0
	|-Span<jvalue>.Equals
	|
	|-RVA: 0x8602D28 Offset: 0x8602D28 VA: 0x8602D28
	|-Span<ParticleSystem.Particle>.Equals
	|
	|-RVA: 0x86036A0 Offset: 0x86036A0 VA: 0x86036A0
	|-Span<SkinnedMeshCombiner.HotVertex>.Equals
	|
	|-RVA: 0x8604018 Offset: 0x8604018 VA: 0x8604018
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.Equals
	*/

	[Obsolete("GetHashCode() on Span will always throw an exception.")]
	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F4770 Offset: 0x85F4770 VA: 0x85F4770
	|-Span<BatchCullingOutputDrawCommands>.GetHashCode
	|
	|-RVA: 0x85F50E0 Offset: 0x85F50E0 VA: 0x85F50E0
	|-Span<BoneWeight>.GetHashCode
	|
	|-RVA: 0x85F5A6C Offset: 0x85F5A6C VA: 0x85F5A6C
	|-Span<BoneWeight1>.GetHashCode
	|
	|-RVA: 0x85F63F8 Offset: 0x85F63F8 VA: 0x85F63F8
	|-Span<BoneWeight2>.GetHashCode
	|
	|-RVA: 0x85F6D80 Offset: 0x85F6D80 VA: 0x85F6D80
	|-Span<byte>.GetHashCode
	|
	|-RVA: 0x85F770C Offset: 0x85F770C VA: 0x85F770C
	|-Span<char>.GetHashCode
	|
	|-RVA: 0x85F8098 Offset: 0x85F8098 VA: 0x85F8098
	|-Span<Color32>.GetHashCode
	|
	|-RVA: 0x85F8A10 Offset: 0x85F8A10 VA: 0x85F8A10
	|-Span<ContactPairHeader>.GetHashCode
	|
	|-RVA: 0x85F9388 Offset: 0x85F9388 VA: 0x85F9388
	|-Span<CullingSplit>.GetHashCode
	|
	|-RVA: 0x85F9D14 Offset: 0x85F9D14 VA: 0x85F9D14
	|-Span<int>.GetHashCode
	|
	|-RVA: 0x85FA68C Offset: 0x85FA68C VA: 0x85FA68C
	|-Span<LightDataGI>.GetHashCode
	|
	|-RVA: 0x85FAFFC Offset: 0x85FAFFC VA: 0x85FAFFC
	|-Span<Matrix4x4>.GetHashCode
	|
	|-RVA: 0x85FB974 Offset: 0x85FB974 VA: 0x85FB974
	|-Span<ModifiableContactPair>.GetHashCode
	|
	|-RVA: 0x85FC300 Offset: 0x85FC300 VA: 0x85FC300
	|-Span<Plane>.GetHashCode
	|
	|-RVA: 0x85FCC8C Offset: 0x85FCC8C VA: 0x85FCC8C
	|-Span<Quaternion>.GetHashCode
	|
	|-RVA: 0x85FD618 Offset: 0x85FD618 VA: 0x85FD618
	|-Span<ushort>.GetHashCode
	|
	|-RVA: 0x85FDFA4 Offset: 0x85FDFA4 VA: 0x85FDFA4
	|-Span<uint>.GetHashCode
	|
	|-RVA: 0x85FE930 Offset: 0x85FE930 VA: 0x85FE930
	|-Span<Vector2>.GetHashCode
	|
	|-RVA: 0x85FF2A8 Offset: 0x85FF2A8 VA: 0x85FF2A8
	|-Span<Vector3>.GetHashCode
	|
	|-RVA: 0x85FFC34 Offset: 0x85FFC34 VA: 0x85FFC34
	|-Span<Vector4>.GetHashCode
	|
	|-RVA: 0x86005C0 Offset: 0x86005C0 VA: 0x86005C0
	|-Span<VertexAttributeDescriptor>.GetHashCode
	|
	|-RVA: 0x8601A84 Offset: 0x8601A84 VA: 0x8601A84
	|-Span<__Il2CppFullySharedGenericType>.GetHashCode
	|
	|-RVA: 0x86023FC Offset: 0x86023FC VA: 0x86023FC
	|-Span<jvalue>.GetHashCode
	|
	|-RVA: 0x8602D74 Offset: 0x8602D74 VA: 0x8602D74
	|-Span<ParticleSystem.Particle>.GetHashCode
	|
	|-RVA: 0x86036EC Offset: 0x86036EC VA: 0x86036EC
	|-Span<SkinnedMeshCombiner.HotVertex>.GetHashCode
	|
	|-RVA: 0x8604064 Offset: 0x8604064 VA: 0x8604064
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public static Span<T> op_Implicit(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85F47BC Offset: 0x85F47BC VA: 0x85F47BC
	|-Span<BatchCullingOutputDrawCommands>.op_Implicit
	|
	|-RVA: 0x85F512C Offset: 0x85F512C VA: 0x85F512C
	|-Span<BoneWeight>.op_Implicit
	|
	|-RVA: 0x85F5AB8 Offset: 0x85F5AB8 VA: 0x85F5AB8
	|-Span<BoneWeight1>.op_Implicit
	|
	|-RVA: 0x85F6444 Offset: 0x85F6444 VA: 0x85F6444
	|-Span<BoneWeight2>.op_Implicit
	|
	|-RVA: 0x85F6DCC Offset: 0x85F6DCC VA: 0x85F6DCC
	|-Span<byte>.op_Implicit
	|
	|-RVA: 0x85F7758 Offset: 0x85F7758 VA: 0x85F7758
	|-Span<char>.op_Implicit
	|
	|-RVA: 0x85F80E4 Offset: 0x85F80E4 VA: 0x85F80E4
	|-Span<Color32>.op_Implicit
	|
	|-RVA: 0x85F8A5C Offset: 0x85F8A5C VA: 0x85F8A5C
	|-Span<ContactPairHeader>.op_Implicit
	|
	|-RVA: 0x85F93D4 Offset: 0x85F93D4 VA: 0x85F93D4
	|-Span<CullingSplit>.op_Implicit
	|
	|-RVA: 0x85F9D60 Offset: 0x85F9D60 VA: 0x85F9D60
	|-Span<int>.op_Implicit
	|
	|-RVA: 0x85FA6D8 Offset: 0x85FA6D8 VA: 0x85FA6D8
	|-Span<LightDataGI>.op_Implicit
	|
	|-RVA: 0x85FB048 Offset: 0x85FB048 VA: 0x85FB048
	|-Span<Matrix4x4>.op_Implicit
	|
	|-RVA: 0x85FB9C0 Offset: 0x85FB9C0 VA: 0x85FB9C0
	|-Span<ModifiableContactPair>.op_Implicit
	|
	|-RVA: 0x85FC34C Offset: 0x85FC34C VA: 0x85FC34C
	|-Span<Plane>.op_Implicit
	|
	|-RVA: 0x85FCCD8 Offset: 0x85FCCD8 VA: 0x85FCCD8
	|-Span<Quaternion>.op_Implicit
	|
	|-RVA: 0x85FD664 Offset: 0x85FD664 VA: 0x85FD664
	|-Span<ushort>.op_Implicit
	|
	|-RVA: 0x85FDFF0 Offset: 0x85FDFF0 VA: 0x85FDFF0
	|-Span<uint>.op_Implicit
	|
	|-RVA: 0x85FE97C Offset: 0x85FE97C VA: 0x85FE97C
	|-Span<Vector2>.op_Implicit
	|
	|-RVA: 0x85FF2F4 Offset: 0x85FF2F4 VA: 0x85FF2F4
	|-Span<Vector3>.op_Implicit
	|
	|-RVA: 0x85FFC80 Offset: 0x85FFC80 VA: 0x85FFC80
	|-Span<Vector4>.op_Implicit
	|
	|-RVA: 0x860060C Offset: 0x860060C VA: 0x860060C
	|-Span<VertexAttributeDescriptor>.op_Implicit
	|
	|-RVA: 0x8601AD0 Offset: 0x8601AD0 VA: 0x8601AD0
	|-Span<__Il2CppFullySharedGenericType>.op_Implicit
	|
	|-RVA: 0x8602448 Offset: 0x8602448 VA: 0x8602448
	|-Span<jvalue>.op_Implicit
	|
	|-RVA: 0x8602DC0 Offset: 0x8602DC0 VA: 0x8602DC0
	|-Span<ParticleSystem.Particle>.op_Implicit
	|
	|-RVA: 0x8603738 Offset: 0x8603738 VA: 0x8603738
	|-Span<SkinnedMeshCombiner.HotVertex>.op_Implicit
	|
	|-RVA: 0x86040B0 Offset: 0x86040B0 VA: 0x86040B0
	|-Span<SkinnedMeshCombiner.HotVertexNoTangent>.op_Implicit
	*/
}
