// Dll : mscorlib.dll
// Namespace: System
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[IsByRefLike]
internal struct ByReference<T> // TypeDefIndex: 40125
{

	// Fields
	private IntPtr _value; // 0x0

	// Properties
	public T Value { get; }

	// Methods

	[Intrinsic]
	// RVA: -1 Offset: -1
	public void .ctor(ref T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8350DF0 Offset: 0x8350DF0 VA: 0x8350DF0
	|-ByReference<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x8350E60 Offset: 0x8350E60 VA: 0x8350E60
	|-ByReference<BoneWeight>..ctor
	|
	|-RVA: 0x8350ED0 Offset: 0x8350ED0 VA: 0x8350ED0
	|-ByReference<BoneWeight1>..ctor
	|
	|-RVA: 0x8350F40 Offset: 0x8350F40 VA: 0x8350F40
	|-ByReference<BoneWeight2>..ctor
	|
	|-RVA: 0x8350FB0 Offset: 0x8350FB0 VA: 0x8350FB0
	|-ByReference<byte>..ctor
	|
	|-RVA: 0x8351020 Offset: 0x8351020 VA: 0x8351020
	|-ByReference<char>..ctor
	|
	|-RVA: 0x8351090 Offset: 0x8351090 VA: 0x8351090
	|-ByReference<Color32>..ctor
	|
	|-RVA: 0x8351100 Offset: 0x8351100 VA: 0x8351100
	|-ByReference<ContactPairHeader>..ctor
	|
	|-RVA: 0x8351170 Offset: 0x8351170 VA: 0x8351170
	|-ByReference<CullingSplit>..ctor
	|
	|-RVA: 0x83511E0 Offset: 0x83511E0 VA: 0x83511E0
	|-ByReference<int>..ctor
	|
	|-RVA: 0x8351250 Offset: 0x8351250 VA: 0x8351250
	|-ByReference<LightDataGI>..ctor
	|
	|-RVA: 0x83512C0 Offset: 0x83512C0 VA: 0x83512C0
	|-ByReference<Matrix4x4>..ctor
	|
	|-RVA: 0x8351330 Offset: 0x8351330 VA: 0x8351330
	|-ByReference<ModifiableContactPair>..ctor
	|
	|-RVA: 0x83513A0 Offset: 0x83513A0 VA: 0x83513A0
	|-ByReference<Plane>..ctor
	|
	|-RVA: 0x8351410 Offset: 0x8351410 VA: 0x8351410
	|-ByReference<Quaternion>..ctor
	|
	|-RVA: 0x8351480 Offset: 0x8351480 VA: 0x8351480
	|-ByReference<ushort>..ctor
	|
	|-RVA: 0x83514F0 Offset: 0x83514F0 VA: 0x83514F0
	|-ByReference<uint>..ctor
	|
	|-RVA: 0x8351560 Offset: 0x8351560 VA: 0x8351560
	|-ByReference<Vector2>..ctor
	|
	|-RVA: 0x83515D0 Offset: 0x83515D0 VA: 0x83515D0
	|-ByReference<Vector3>..ctor
	|
	|-RVA: 0x8351640 Offset: 0x8351640 VA: 0x8351640
	|-ByReference<Vector4>..ctor
	|
	|-RVA: 0x83516B0 Offset: 0x83516B0 VA: 0x83516B0
	|-ByReference<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x8351720 Offset: 0x8351720 VA: 0x8351720
	|-ByReference<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8351790 Offset: 0x8351790 VA: 0x8351790
	|-ByReference<jvalue>..ctor
	|
	|-RVA: 0x8351800 Offset: 0x8351800 VA: 0x8351800
	|-ByReference<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x8351870 Offset: 0x8351870 VA: 0x8351870
	|-ByReference<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x83518E0 Offset: 0x83518E0 VA: 0x83518E0
	|-ByReference<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	[Intrinsic]
	// RVA: -1 Offset: -1
	public ref T get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8350E28 Offset: 0x8350E28 VA: 0x8350E28
	|-ByReference<BatchCullingOutputDrawCommands>.get_Value
	|
	|-RVA: 0x8350E98 Offset: 0x8350E98 VA: 0x8350E98
	|-ByReference<BoneWeight>.get_Value
	|
	|-RVA: 0x8350F08 Offset: 0x8350F08 VA: 0x8350F08
	|-ByReference<BoneWeight1>.get_Value
	|
	|-RVA: 0x8350F78 Offset: 0x8350F78 VA: 0x8350F78
	|-ByReference<BoneWeight2>.get_Value
	|
	|-RVA: 0x8350FE8 Offset: 0x8350FE8 VA: 0x8350FE8
	|-ByReference<byte>.get_Value
	|
	|-RVA: 0x8351058 Offset: 0x8351058 VA: 0x8351058
	|-ByReference<char>.get_Value
	|
	|-RVA: 0x83510C8 Offset: 0x83510C8 VA: 0x83510C8
	|-ByReference<Color32>.get_Value
	|
	|-RVA: 0x8351138 Offset: 0x8351138 VA: 0x8351138
	|-ByReference<ContactPairHeader>.get_Value
	|
	|-RVA: 0x83511A8 Offset: 0x83511A8 VA: 0x83511A8
	|-ByReference<CullingSplit>.get_Value
	|
	|-RVA: 0x8351218 Offset: 0x8351218 VA: 0x8351218
	|-ByReference<int>.get_Value
	|
	|-RVA: 0x8351288 Offset: 0x8351288 VA: 0x8351288
	|-ByReference<LightDataGI>.get_Value
	|
	|-RVA: 0x83512F8 Offset: 0x83512F8 VA: 0x83512F8
	|-ByReference<Matrix4x4>.get_Value
	|
	|-RVA: 0x8351368 Offset: 0x8351368 VA: 0x8351368
	|-ByReference<ModifiableContactPair>.get_Value
	|
	|-RVA: 0x83513D8 Offset: 0x83513D8 VA: 0x83513D8
	|-ByReference<Plane>.get_Value
	|
	|-RVA: 0x8351448 Offset: 0x8351448 VA: 0x8351448
	|-ByReference<Quaternion>.get_Value
	|
	|-RVA: 0x83514B8 Offset: 0x83514B8 VA: 0x83514B8
	|-ByReference<ushort>.get_Value
	|
	|-RVA: 0x8351528 Offset: 0x8351528 VA: 0x8351528
	|-ByReference<uint>.get_Value
	|
	|-RVA: 0x8351598 Offset: 0x8351598 VA: 0x8351598
	|-ByReference<Vector2>.get_Value
	|
	|-RVA: 0x8351608 Offset: 0x8351608 VA: 0x8351608
	|-ByReference<Vector3>.get_Value
	|
	|-RVA: 0x8351678 Offset: 0x8351678 VA: 0x8351678
	|-ByReference<Vector4>.get_Value
	|
	|-RVA: 0x83516E8 Offset: 0x83516E8 VA: 0x83516E8
	|-ByReference<VertexAttributeDescriptor>.get_Value
	|
	|-RVA: 0x8351758 Offset: 0x8351758 VA: 0x8351758
	|-ByReference<__Il2CppFullySharedGenericType>.get_Value
	|
	|-RVA: 0x83517C8 Offset: 0x83517C8 VA: 0x83517C8
	|-ByReference<jvalue>.get_Value
	|
	|-RVA: 0x8351838 Offset: 0x8351838 VA: 0x8351838
	|-ByReference<ParticleSystem.Particle>.get_Value
	|
	|-RVA: 0x83518A8 Offset: 0x83518A8 VA: 0x83518A8
	|-ByReference<SkinnedMeshCombiner.HotVertex>.get_Value
	|
	|-RVA: 0x8351918 Offset: 0x8351918 VA: 0x8351918
	|-ByReference<SkinnedMeshCombiner.HotVertexNoTangent>.get_Value
	*/
}
