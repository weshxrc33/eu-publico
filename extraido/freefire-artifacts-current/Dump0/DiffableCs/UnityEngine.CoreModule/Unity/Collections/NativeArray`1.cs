// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Collections
[NativeContainerSupportsMinMaxWriteRestriction]
[NativeContainer]
[DefaultMember("Item")]
[DebuggerTypeProxy]
[DebuggerDisplay(name = "Length = {m_Length}")]
[NativeContainerSupportsDeallocateOnJobCompletion]
public struct NativeArray<T> : IDisposable, IEnumerable<T>, IEnumerable, IEquatable<NativeArray<T>> // TypeDefIndex: 42174
{

	// Fields
	[NativeDisableUnsafePtrRestriction]
	internal void* m_Buffer; // 0x0
	internal int m_Length; // 0x0
	internal Allocator m_AllocatorLabel; // 0x0

	// Properties
	public int Length { get; }
	public int Item { set; }
	public bool IsCreated { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T[] array, Allocator allocator) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8433C4C Offset: 0x8433C4C VA: 0x8433C4C
	|-NativeArray<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x8434C88 Offset: 0x8434C88 VA: 0x8434C88
	|-NativeArray<BoneWeight>..ctor
	|
	|-RVA: 0x8435C78 Offset: 0x8435C78 VA: 0x8435C78
	|-NativeArray<BoneWeight1>..ctor
	|
	|-RVA: 0x8436C38 Offset: 0x8436C38 VA: 0x8436C38
	|-NativeArray<BoneWeight2>..ctor
	|
	|-RVA: 0x8437C40 Offset: 0x8437C40 VA: 0x8437C40
	|-NativeArray<byte>..ctor
	|
	|-RVA: 0x8438C0C Offset: 0x8438C0C VA: 0x8438C0C
	|-NativeArray<Color32>..ctor
	|
	|-RVA: 0x8439BF0 Offset: 0x8439BF0 VA: 0x8439BF0
	|-NativeArray<ContactPairHeader>..ctor
	|
	|-RVA: 0x843AC14 Offset: 0x843AC14 VA: 0x843AC14
	|-NativeArray<CullingSplit>..ctor
	|
	|-RVA: 0x843BC8C Offset: 0x843BC8C VA: 0x843BC8C
	|-NativeArray<int>..ctor
	|
	|-RVA: 0x843CC70 Offset: 0x843CC70 VA: 0x843CC70
	|-NativeArray<LightDataGI>..ctor
	|
	|-RVA: 0x843DCE8 Offset: 0x843DCE8 VA: 0x843DCE8
	|-NativeArray<Matrix4x4>..ctor
	|
	|-RVA: 0x843ED24 Offset: 0x843ED24 VA: 0x843ED24
	|-NativeArray<ModifiableContactPair>..ctor
	|
	|-RVA: 0x843FD78 Offset: 0x843FD78 VA: 0x843FD78
	|-NativeArray<Plane>..ctor
	|
	|-RVA: 0x8440D74 Offset: 0x8440D74 VA: 0x8440D74
	|-NativeArray<Quaternion>..ctor
	|
	|-RVA: 0x8441D70 Offset: 0x8441D70 VA: 0x8441D70
	|-NativeArray<ushort>..ctor
	|
	|-RVA: 0x8442D54 Offset: 0x8442D54 VA: 0x8442D54
	|-NativeArray<Vector2>..ctor
	|
	|-RVA: 0x8443D24 Offset: 0x8443D24 VA: 0x8443D24
	|-NativeArray<Vector3>..ctor
	|
	|-RVA: 0x8444D08 Offset: 0x8444D08 VA: 0x8444D08
	|-NativeArray<Vector4>..ctor
	|
	|-RVA: 0x8445D04 Offset: 0x8445D04 VA: 0x8445D04
	|-NativeArray<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x8446D0C Offset: 0x8446D0C VA: 0x8446D0C
	|-NativeArray<__Il2CppFullySharedGenericStructType>..ctor
	|
	|-RVA: 0x8448540 Offset: 0x8448540 VA: 0x8448540
	|-NativeArray<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x844963C Offset: 0x844963C VA: 0x844963C
	|-NativeArray<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x844A660 Offset: 0x844A660 VA: 0x844A660
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void Allocate(int length, Allocator allocator, out NativeArray<T> array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8433D7C Offset: 0x8433D7C VA: 0x8433D7C
	|-NativeArray<BatchCullingOutputDrawCommands>.Allocate
	|
	|-RVA: 0x8434DB8 Offset: 0x8434DB8 VA: 0x8434DB8
	|-NativeArray<BoneWeight>.Allocate
	|
	|-RVA: 0x8435DA8 Offset: 0x8435DA8 VA: 0x8435DA8
	|-NativeArray<BoneWeight1>.Allocate
	|
	|-RVA: 0x8436D68 Offset: 0x8436D68 VA: 0x8436D68
	|-NativeArray<BoneWeight2>.Allocate
	|
	|-RVA: 0x8437D70 Offset: 0x8437D70 VA: 0x8437D70
	|-NativeArray<byte>.Allocate
	|
	|-RVA: 0x8438D3C Offset: 0x8438D3C VA: 0x8438D3C
	|-NativeArray<Color32>.Allocate
	|
	|-RVA: 0x8439D20 Offset: 0x8439D20 VA: 0x8439D20
	|-NativeArray<ContactPairHeader>.Allocate
	|
	|-RVA: 0x843AD44 Offset: 0x843AD44 VA: 0x843AD44
	|-NativeArray<CullingSplit>.Allocate
	|
	|-RVA: 0x843BDBC Offset: 0x843BDBC VA: 0x843BDBC
	|-NativeArray<int>.Allocate
	|
	|-RVA: 0x843CDA0 Offset: 0x843CDA0 VA: 0x843CDA0
	|-NativeArray<LightDataGI>.Allocate
	|
	|-RVA: 0x843DE18 Offset: 0x843DE18 VA: 0x843DE18
	|-NativeArray<Matrix4x4>.Allocate
	|
	|-RVA: 0x843EE54 Offset: 0x843EE54 VA: 0x843EE54
	|-NativeArray<ModifiableContactPair>.Allocate
	|
	|-RVA: 0x843FEA8 Offset: 0x843FEA8 VA: 0x843FEA8
	|-NativeArray<Plane>.Allocate
	|
	|-RVA: 0x8440EA4 Offset: 0x8440EA4 VA: 0x8440EA4
	|-NativeArray<Quaternion>.Allocate
	|
	|-RVA: 0x8441EA0 Offset: 0x8441EA0 VA: 0x8441EA0
	|-NativeArray<ushort>.Allocate
	|
	|-RVA: 0x8442E84 Offset: 0x8442E84 VA: 0x8442E84
	|-NativeArray<Vector2>.Allocate
	|
	|-RVA: 0x8443E54 Offset: 0x8443E54 VA: 0x8443E54
	|-NativeArray<Vector3>.Allocate
	|
	|-RVA: 0x8444E38 Offset: 0x8444E38 VA: 0x8444E38
	|-NativeArray<Vector4>.Allocate
	|
	|-RVA: 0x8445E34 Offset: 0x8445E34 VA: 0x8445E34
	|-NativeArray<VertexAttributeDescriptor>.Allocate
	|
	|-RVA: 0x8446EA8 Offset: 0x8446EA8 VA: 0x8446EA8
	|-NativeArray<__Il2CppFullySharedGenericStructType>.Allocate
	|
	|-RVA: 0x8448670 Offset: 0x8448670 VA: 0x8448670
	|-NativeArray<ParticleSystem.Particle>.Allocate
	|
	|-RVA: 0x844976C Offset: 0x844976C VA: 0x844976C
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.Allocate
	|
	|-RVA: 0x844A790 Offset: 0x844A790 VA: 0x844A790
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.Allocate
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8433E60 Offset: 0x8433E60 VA: 0x8433E60
	|-NativeArray<BatchCullingOutputDrawCommands>.get_Length
	|
	|-RVA: 0x8434E98 Offset: 0x8434E98 VA: 0x8434E98
	|-NativeArray<BoneWeight>.get_Length
	|
	|-RVA: 0x8435E88 Offset: 0x8435E88 VA: 0x8435E88
	|-NativeArray<BoneWeight1>.get_Length
	|
	|-RVA: 0x8436E48 Offset: 0x8436E48 VA: 0x8436E48
	|-NativeArray<BoneWeight2>.get_Length
	|
	|-RVA: 0x8437E50 Offset: 0x8437E50 VA: 0x8437E50
	|-NativeArray<byte>.get_Length
	|
	|-RVA: 0x8438E1C Offset: 0x8438E1C VA: 0x8438E1C
	|-NativeArray<Color32>.get_Length
	|
	|-RVA: 0x8439E04 Offset: 0x8439E04 VA: 0x8439E04
	|-NativeArray<ContactPairHeader>.get_Length
	|
	|-RVA: 0x843AE28 Offset: 0x843AE28 VA: 0x843AE28
	|-NativeArray<CullingSplit>.get_Length
	|
	|-RVA: 0x843BE9C Offset: 0x843BE9C VA: 0x843BE9C
	|-NativeArray<int>.get_Length
	|
	|-RVA: 0x843CE84 Offset: 0x843CE84 VA: 0x843CE84
	|-NativeArray<LightDataGI>.get_Length
	|
	|-RVA: 0x843DEF8 Offset: 0x843DEF8 VA: 0x843DEF8
	|-NativeArray<Matrix4x4>.get_Length
	|
	|-RVA: 0x843EF38 Offset: 0x843EF38 VA: 0x843EF38
	|-NativeArray<ModifiableContactPair>.get_Length
	|
	|-RVA: 0x843FF88 Offset: 0x843FF88 VA: 0x843FF88
	|-NativeArray<Plane>.get_Length
	|
	|-RVA: 0x8440F84 Offset: 0x8440F84 VA: 0x8440F84
	|-NativeArray<Quaternion>.get_Length
	|
	|-RVA: 0x8441F80 Offset: 0x8441F80 VA: 0x8441F80
	|-NativeArray<ushort>.get_Length
	|
	|-RVA: 0x8442F64 Offset: 0x8442F64 VA: 0x8442F64
	|-NativeArray<Vector2>.get_Length
	|
	|-RVA: 0x8443F38 Offset: 0x8443F38 VA: 0x8443F38
	|-NativeArray<Vector3>.get_Length
	|
	|-RVA: 0x8444F18 Offset: 0x8444F18 VA: 0x8444F18
	|-NativeArray<Vector4>.get_Length
	|
	|-RVA: 0x8445F14 Offset: 0x8445F14 VA: 0x8445F14
	|-NativeArray<VertexAttributeDescriptor>.get_Length
	|
	|-RVA: 0x844703C Offset: 0x844703C VA: 0x844703C
	|-NativeArray<__Il2CppFullySharedGenericStructType>.get_Length
	|
	|-RVA: 0x8448754 Offset: 0x8448754 VA: 0x8448754
	|-NativeArray<ParticleSystem.Particle>.get_Length
	|
	|-RVA: 0x8449850 Offset: 0x8449850 VA: 0x8449850
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.get_Length
	|
	|-RVA: 0x844A874 Offset: 0x844A874 VA: 0x844A874
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.get_Length
	*/

	[WriteAccessRequired]
	// RVA: -1 Offset: -1
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8433E70 Offset: 0x8433E70 VA: 0x8433E70
	|-NativeArray<BatchCullingOutputDrawCommands>.set_Item
	|
	|-RVA: 0x8434EA8 Offset: 0x8434EA8 VA: 0x8434EA8
	|-NativeArray<BoneWeight>.set_Item
	|
	|-RVA: 0x8435E98 Offset: 0x8435E98 VA: 0x8435E98
	|-NativeArray<BoneWeight1>.set_Item
	|
	|-RVA: 0x8436E58 Offset: 0x8436E58 VA: 0x8436E58
	|-NativeArray<BoneWeight2>.set_Item
	|
	|-RVA: 0x8437E60 Offset: 0x8437E60 VA: 0x8437E60
	|-NativeArray<byte>.set_Item
	|
	|-RVA: 0x8438E2C Offset: 0x8438E2C VA: 0x8438E2C
	|-NativeArray<Color32>.set_Item
	|
	|-RVA: 0x8439E14 Offset: 0x8439E14 VA: 0x8439E14
	|-NativeArray<ContactPairHeader>.set_Item
	|
	|-RVA: 0x843AE38 Offset: 0x843AE38 VA: 0x843AE38
	|-NativeArray<CullingSplit>.set_Item
	|
	|-RVA: 0x843BEAC Offset: 0x843BEAC VA: 0x843BEAC
	|-NativeArray<int>.set_Item
	|
	|-RVA: 0x843CE94 Offset: 0x843CE94 VA: 0x843CE94
	|-NativeArray<LightDataGI>.set_Item
	|
	|-RVA: 0x843DF08 Offset: 0x843DF08 VA: 0x843DF08
	|-NativeArray<Matrix4x4>.set_Item
	|
	|-RVA: 0x843EF48 Offset: 0x843EF48 VA: 0x843EF48
	|-NativeArray<ModifiableContactPair>.set_Item
	|
	|-RVA: 0x843FF98 Offset: 0x843FF98 VA: 0x843FF98
	|-NativeArray<Plane>.set_Item
	|
	|-RVA: 0x8440F94 Offset: 0x8440F94 VA: 0x8440F94
	|-NativeArray<Quaternion>.set_Item
	|
	|-RVA: 0x8441F90 Offset: 0x8441F90 VA: 0x8441F90
	|-NativeArray<ushort>.set_Item
	|
	|-RVA: 0x8442F74 Offset: 0x8442F74 VA: 0x8442F74
	|-NativeArray<Vector2>.set_Item
	|
	|-RVA: 0x8443F48 Offset: 0x8443F48 VA: 0x8443F48
	|-NativeArray<Vector3>.set_Item
	|
	|-RVA: 0x8444F28 Offset: 0x8444F28 VA: 0x8444F28
	|-NativeArray<Vector4>.set_Item
	|
	|-RVA: 0x8445F24 Offset: 0x8445F24 VA: 0x8445F24
	|-NativeArray<VertexAttributeDescriptor>.set_Item
	|
	|-RVA: 0x844704C Offset: 0x844704C VA: 0x844704C
	|-NativeArray<__Il2CppFullySharedGenericStructType>.set_Item
	|
	|-RVA: 0x8448764 Offset: 0x8448764 VA: 0x8448764
	|-NativeArray<ParticleSystem.Particle>.set_Item
	|
	|-RVA: 0x8449860 Offset: 0x8449860 VA: 0x8449860
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.set_Item
	|
	|-RVA: 0x844A884 Offset: 0x844A884 VA: 0x844A884
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.set_Item
	*/

	// RVA: -1 Offset: -1
	public bool get_IsCreated() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8433F1C Offset: 0x8433F1C VA: 0x8433F1C
	|-NativeArray<BatchCullingOutputDrawCommands>.get_IsCreated
	|
	|-RVA: 0x8434F24 Offset: 0x8434F24 VA: 0x8434F24
	|-NativeArray<BoneWeight>.get_IsCreated
	|
	|-RVA: 0x8435F1C Offset: 0x8435F1C VA: 0x8435F1C
	|-NativeArray<BoneWeight1>.get_IsCreated
	|
	|-RVA: 0x8436EEC Offset: 0x8436EEC VA: 0x8436EEC
	|-NativeArray<BoneWeight2>.get_IsCreated
	|
	|-RVA: 0x8437EE4 Offset: 0x8437EE4 VA: 0x8437EE4
	|-NativeArray<byte>.get_IsCreated
	|
	|-RVA: 0x8438EB0 Offset: 0x8438EB0 VA: 0x8438EB0
	|-NativeArray<Color32>.get_IsCreated
	|
	|-RVA: 0x8439EA8 Offset: 0x8439EA8 VA: 0x8439EA8
	|-NativeArray<ContactPairHeader>.get_IsCreated
	|
	|-RVA: 0x843AEE4 Offset: 0x843AEE4 VA: 0x843AEE4
	|-NativeArray<CullingSplit>.get_IsCreated
	|
	|-RVA: 0x843BF30 Offset: 0x843BF30 VA: 0x843BF30
	|-NativeArray<int>.get_IsCreated
	|
	|-RVA: 0x843CF40 Offset: 0x843CF40 VA: 0x843CF40
	|-NativeArray<LightDataGI>.get_IsCreated
	|
	|-RVA: 0x843DF9C Offset: 0x843DF9C VA: 0x843DF9C
	|-NativeArray<Matrix4x4>.get_IsCreated
	|
	|-RVA: 0x843F014 Offset: 0x843F014 VA: 0x843F014
	|-NativeArray<ModifiableContactPair>.get_IsCreated
	|
	|-RVA: 0x8440020 Offset: 0x8440020 VA: 0x8440020
	|-NativeArray<Plane>.get_IsCreated
	|
	|-RVA: 0x844101C Offset: 0x844101C VA: 0x844101C
	|-NativeArray<Quaternion>.get_IsCreated
	|
	|-RVA: 0x8442014 Offset: 0x8442014 VA: 0x8442014
	|-NativeArray<ushort>.get_IsCreated
	|
	|-RVA: 0x8443008 Offset: 0x8443008 VA: 0x8443008
	|-NativeArray<Vector2>.get_IsCreated
	|
	|-RVA: 0x8443FD4 Offset: 0x8443FD4 VA: 0x8443FD4
	|-NativeArray<Vector3>.get_IsCreated
	|
	|-RVA: 0x8444FB0 Offset: 0x8444FB0 VA: 0x8444FB0
	|-NativeArray<Vector4>.get_IsCreated
	|
	|-RVA: 0x8445FB8 Offset: 0x8445FB8 VA: 0x8445FB8
	|-NativeArray<VertexAttributeDescriptor>.get_IsCreated
	|
	|-RVA: 0x84471CC Offset: 0x84471CC VA: 0x84471CC
	|-NativeArray<__Il2CppFullySharedGenericStructType>.get_IsCreated
	|
	|-RVA: 0x844884C Offset: 0x844884C VA: 0x844884C
	|-NativeArray<ParticleSystem.Particle>.get_IsCreated
	|
	|-RVA: 0x84498F4 Offset: 0x84498F4 VA: 0x84498F4
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.get_IsCreated
	|
	|-RVA: 0x844A918 Offset: 0x844A918 VA: 0x844A918
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.get_IsCreated
	*/

	[WriteAccessRequired]
	// RVA: -1 Offset: -1 Slot: 4
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8433F3C Offset: 0x8433F3C VA: 0x8433F3C
	|-NativeArray<BatchCullingOutputDrawCommands>.Dispose
	|
	|-RVA: 0x8434F44 Offset: 0x8434F44 VA: 0x8434F44
	|-NativeArray<BoneWeight>.Dispose
	|
	|-RVA: 0x8435F3C Offset: 0x8435F3C VA: 0x8435F3C
	|-NativeArray<BoneWeight1>.Dispose
	|
	|-RVA: 0x8436F0C Offset: 0x8436F0C VA: 0x8436F0C
	|-NativeArray<BoneWeight2>.Dispose
	|
	|-RVA: 0x8437F04 Offset: 0x8437F04 VA: 0x8437F04
	|-NativeArray<byte>.Dispose
	|
	|-RVA: 0x8438ED0 Offset: 0x8438ED0 VA: 0x8438ED0
	|-NativeArray<Color32>.Dispose
	|
	|-RVA: 0x8439EC8 Offset: 0x8439EC8 VA: 0x8439EC8
	|-NativeArray<ContactPairHeader>.Dispose
	|
	|-RVA: 0x843AF04 Offset: 0x843AF04 VA: 0x843AF04
	|-NativeArray<CullingSplit>.Dispose
	|
	|-RVA: 0x843BF50 Offset: 0x843BF50 VA: 0x843BF50
	|-NativeArray<int>.Dispose
	|
	|-RVA: 0x843CF60 Offset: 0x843CF60 VA: 0x843CF60
	|-NativeArray<LightDataGI>.Dispose
	|
	|-RVA: 0x843DFBC Offset: 0x843DFBC VA: 0x843DFBC
	|-NativeArray<Matrix4x4>.Dispose
	|
	|-RVA: 0x843F034 Offset: 0x843F034 VA: 0x843F034
	|-NativeArray<ModifiableContactPair>.Dispose
	|
	|-RVA: 0x8440040 Offset: 0x8440040 VA: 0x8440040
	|-NativeArray<Plane>.Dispose
	|
	|-RVA: 0x844103C Offset: 0x844103C VA: 0x844103C
	|-NativeArray<Quaternion>.Dispose
	|
	|-RVA: 0x8442034 Offset: 0x8442034 VA: 0x8442034
	|-NativeArray<ushort>.Dispose
	|
	|-RVA: 0x8443028 Offset: 0x8443028 VA: 0x8443028
	|-NativeArray<Vector2>.Dispose
	|
	|-RVA: 0x8443FF4 Offset: 0x8443FF4 VA: 0x8443FF4
	|-NativeArray<Vector3>.Dispose
	|
	|-RVA: 0x8444FD0 Offset: 0x8444FD0 VA: 0x8444FD0
	|-NativeArray<Vector4>.Dispose
	|
	|-RVA: 0x8445FD8 Offset: 0x8445FD8 VA: 0x8445FD8
	|-NativeArray<VertexAttributeDescriptor>.Dispose
	|
	|-RVA: 0x84471EC Offset: 0x84471EC VA: 0x84471EC
	|-NativeArray<__Il2CppFullySharedGenericStructType>.Dispose
	|
	|-RVA: 0x844886C Offset: 0x844886C VA: 0x844886C
	|-NativeArray<ParticleSystem.Particle>.Dispose
	|
	|-RVA: 0x8449914 Offset: 0x8449914 VA: 0x8449914
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.Dispose
	|
	|-RVA: 0x844A938 Offset: 0x844A938 VA: 0x844A938
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.Dispose
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434010 Offset: 0x8434010 VA: 0x8434010
	|-NativeArray<BatchCullingOutputDrawCommands>.ToArray
	|
	|-RVA: 0x8435018 Offset: 0x8435018 VA: 0x8435018
	|-NativeArray<BoneWeight>.ToArray
	|
	|-RVA: 0x8436010 Offset: 0x8436010 VA: 0x8436010
	|-NativeArray<BoneWeight1>.ToArray
	|
	|-RVA: 0x8436FE0 Offset: 0x8436FE0 VA: 0x8436FE0
	|-NativeArray<BoneWeight2>.ToArray
	|
	|-RVA: 0x8437FD8 Offset: 0x8437FD8 VA: 0x8437FD8
	|-NativeArray<byte>.ToArray
	|
	|-RVA: 0x8438FA4 Offset: 0x8438FA4 VA: 0x8438FA4
	|-NativeArray<Color32>.ToArray
	|
	|-RVA: 0x8439F9C Offset: 0x8439F9C VA: 0x8439F9C
	|-NativeArray<ContactPairHeader>.ToArray
	|
	|-RVA: 0x843AFD8 Offset: 0x843AFD8 VA: 0x843AFD8
	|-NativeArray<CullingSplit>.ToArray
	|
	|-RVA: 0x843C024 Offset: 0x843C024 VA: 0x843C024
	|-NativeArray<int>.ToArray
	|
	|-RVA: 0x843D034 Offset: 0x843D034 VA: 0x843D034
	|-NativeArray<LightDataGI>.ToArray
	|
	|-RVA: 0x843E090 Offset: 0x843E090 VA: 0x843E090
	|-NativeArray<Matrix4x4>.ToArray
	|
	|-RVA: 0x843F108 Offset: 0x843F108 VA: 0x843F108
	|-NativeArray<ModifiableContactPair>.ToArray
	|
	|-RVA: 0x8440114 Offset: 0x8440114 VA: 0x8440114
	|-NativeArray<Plane>.ToArray
	|
	|-RVA: 0x8441110 Offset: 0x8441110 VA: 0x8441110
	|-NativeArray<Quaternion>.ToArray
	|
	|-RVA: 0x8442108 Offset: 0x8442108 VA: 0x8442108
	|-NativeArray<ushort>.ToArray
	|
	|-RVA: 0x84430FC Offset: 0x84430FC VA: 0x84430FC
	|-NativeArray<Vector2>.ToArray
	|
	|-RVA: 0x84440C8 Offset: 0x84440C8 VA: 0x84440C8
	|-NativeArray<Vector3>.ToArray
	|
	|-RVA: 0x84450A4 Offset: 0x84450A4 VA: 0x84450A4
	|-NativeArray<Vector4>.ToArray
	|
	|-RVA: 0x84460AC Offset: 0x84460AC VA: 0x84460AC
	|-NativeArray<VertexAttributeDescriptor>.ToArray
	|
	|-RVA: 0x844732C Offset: 0x844732C VA: 0x844732C
	|-NativeArray<__Il2CppFullySharedGenericStructType>.ToArray
	|
	|-RVA: 0x8448940 Offset: 0x8448940 VA: 0x8448940
	|-NativeArray<ParticleSystem.Particle>.ToArray
	|
	|-RVA: 0x84499E8 Offset: 0x84499E8 VA: 0x84499E8
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.ToArray
	|
	|-RVA: 0x844AA0C Offset: 0x844AA0C VA: 0x844AA0C
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.ToArray
	*/

	// RVA: -1 Offset: -1
	public NativeArray.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434154 Offset: 0x8434154 VA: 0x8434154
	|-NativeArray<BatchCullingOutputDrawCommands>.GetEnumerator
	|
	|-RVA: 0x843515C Offset: 0x843515C VA: 0x843515C
	|-NativeArray<BoneWeight>.GetEnumerator
	|
	|-RVA: 0x8436154 Offset: 0x8436154 VA: 0x8436154
	|-NativeArray<BoneWeight1>.GetEnumerator
	|
	|-RVA: 0x8437124 Offset: 0x8437124 VA: 0x8437124
	|-NativeArray<BoneWeight2>.GetEnumerator
	|
	|-RVA: 0x843811C Offset: 0x843811C VA: 0x843811C
	|-NativeArray<byte>.GetEnumerator
	|
	|-RVA: 0x84390E8 Offset: 0x84390E8 VA: 0x84390E8
	|-NativeArray<Color32>.GetEnumerator
	|
	|-RVA: 0x843A0E0 Offset: 0x843A0E0 VA: 0x843A0E0
	|-NativeArray<ContactPairHeader>.GetEnumerator
	|
	|-RVA: 0x843B11C Offset: 0x843B11C VA: 0x843B11C
	|-NativeArray<CullingSplit>.GetEnumerator
	|
	|-RVA: 0x843C168 Offset: 0x843C168 VA: 0x843C168
	|-NativeArray<int>.GetEnumerator
	|
	|-RVA: 0x843D178 Offset: 0x843D178 VA: 0x843D178
	|-NativeArray<LightDataGI>.GetEnumerator
	|
	|-RVA: 0x843E1D4 Offset: 0x843E1D4 VA: 0x843E1D4
	|-NativeArray<Matrix4x4>.GetEnumerator
	|
	|-RVA: 0x843F24C Offset: 0x843F24C VA: 0x843F24C
	|-NativeArray<ModifiableContactPair>.GetEnumerator
	|
	|-RVA: 0x8440258 Offset: 0x8440258 VA: 0x8440258
	|-NativeArray<Plane>.GetEnumerator
	|
	|-RVA: 0x8441254 Offset: 0x8441254 VA: 0x8441254
	|-NativeArray<Quaternion>.GetEnumerator
	|
	|-RVA: 0x844224C Offset: 0x844224C VA: 0x844224C
	|-NativeArray<ushort>.GetEnumerator
	|
	|-RVA: 0x8443240 Offset: 0x8443240 VA: 0x8443240
	|-NativeArray<Vector2>.GetEnumerator
	|
	|-RVA: 0x844420C Offset: 0x844420C VA: 0x844420C
	|-NativeArray<Vector3>.GetEnumerator
	|
	|-RVA: 0x84451E8 Offset: 0x84451E8 VA: 0x84451E8
	|-NativeArray<Vector4>.GetEnumerator
	|
	|-RVA: 0x84461F0 Offset: 0x84461F0 VA: 0x84461F0
	|-NativeArray<VertexAttributeDescriptor>.GetEnumerator
	|
	|-RVA: 0x84475A4 Offset: 0x84475A4 VA: 0x84475A4
	|-NativeArray<__Il2CppFullySharedGenericStructType>.GetEnumerator
	|
	|-RVA: 0x8448A84 Offset: 0x8448A84 VA: 0x8448A84
	|-NativeArray<ParticleSystem.Particle>.GetEnumerator
	|
	|-RVA: 0x8449B2C Offset: 0x8449B2C VA: 0x8449B2C
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.GetEnumerator
	|
	|-RVA: 0x844AB50 Offset: 0x844AB50 VA: 0x844AB50
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434268 Offset: 0x8434268 VA: 0x8434268
	|-NativeArray<BatchCullingOutputDrawCommands>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8435270 Offset: 0x8435270 VA: 0x8435270
	|-NativeArray<BoneWeight>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8436230 Offset: 0x8436230 VA: 0x8436230
	|-NativeArray<BoneWeight1>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x843721C Offset: 0x843721C VA: 0x843721C
	|-NativeArray<BoneWeight2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x843820C Offset: 0x843820C VA: 0x843820C
	|-NativeArray<byte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84391D8 Offset: 0x84391D8 VA: 0x84391D8
	|-NativeArray<Color32>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x843A1D8 Offset: 0x843A1D8 VA: 0x843A1D8
	|-NativeArray<ContactPairHeader>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x843B274 Offset: 0x843B274 VA: 0x843B274
	|-NativeArray<CullingSplit>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x843C258 Offset: 0x843C258 VA: 0x843C258
	|-NativeArray<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x843D2D0 Offset: 0x843D2D0 VA: 0x843D2D0
	|-NativeArray<LightDataGI>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x843E304 Offset: 0x843E304 VA: 0x843E304
	|-NativeArray<Matrix4x4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x843F388 Offset: 0x843F388 VA: 0x843F388
	|-NativeArray<ModifiableContactPair>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8440350 Offset: 0x8440350 VA: 0x8440350
	|-NativeArray<Plane>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x844134C Offset: 0x844134C VA: 0x844134C
	|-NativeArray<Quaternion>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x844233C Offset: 0x844233C VA: 0x844233C
	|-NativeArray<ushort>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x844331C Offset: 0x844331C VA: 0x844331C
	|-NativeArray<Vector2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84442E8 Offset: 0x84442E8 VA: 0x84442E8
	|-NativeArray<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84452E0 Offset: 0x84452E0 VA: 0x84452E0
	|-NativeArray<Vector4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84462E8 Offset: 0x84462E8 VA: 0x84462E8
	|-NativeArray<VertexAttributeDescriptor>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84476B0 Offset: 0x84476B0 VA: 0x84476B0
	|-NativeArray<__Il2CppFullySharedGenericStructType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8448C08 Offset: 0x8448C08 VA: 0x8448C08
	|-NativeArray<ParticleSystem.Particle>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8449C24 Offset: 0x8449C24 VA: 0x8449C24
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x844AC48 Offset: 0x844AC48 VA: 0x844AC48
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x843434C Offset: 0x843434C VA: 0x843434C
	|-NativeArray<BatchCullingOutputDrawCommands>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8435354 Offset: 0x8435354 VA: 0x8435354
	|-NativeArray<BoneWeight>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84362FC Offset: 0x84362FC VA: 0x84362FC
	|-NativeArray<BoneWeight1>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84372F4 Offset: 0x84372F4 VA: 0x84372F4
	|-NativeArray<BoneWeight2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84382E0 Offset: 0x84382E0 VA: 0x84382E0
	|-NativeArray<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84392AC Offset: 0x84392AC VA: 0x84392AC
	|-NativeArray<Color32>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x843A2B0 Offset: 0x843A2B0 VA: 0x843A2B0
	|-NativeArray<ContactPairHeader>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x843B354 Offset: 0x843B354 VA: 0x843B354
	|-NativeArray<CullingSplit>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x843C32C Offset: 0x843C32C VA: 0x843C32C
	|-NativeArray<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x843D3B0 Offset: 0x843D3B0 VA: 0x843D3B0
	|-NativeArray<LightDataGI>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x843E3F4 Offset: 0x843E3F4 VA: 0x843E3F4
	|-NativeArray<Matrix4x4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x843F45C Offset: 0x843F45C VA: 0x843F45C
	|-NativeArray<ModifiableContactPair>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8440428 Offset: 0x8440428 VA: 0x8440428
	|-NativeArray<Plane>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8441424 Offset: 0x8441424 VA: 0x8441424
	|-NativeArray<Quaternion>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8442410 Offset: 0x8442410 VA: 0x8442410
	|-NativeArray<ushort>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84433E8 Offset: 0x84433E8 VA: 0x84433E8
	|-NativeArray<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84443B4 Offset: 0x84443B4 VA: 0x84443B4
	|-NativeArray<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84453B8 Offset: 0x84453B8 VA: 0x84453B8
	|-NativeArray<Vector4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84463C0 Offset: 0x84463C0 VA: 0x84463C0
	|-NativeArray<VertexAttributeDescriptor>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84477D4 Offset: 0x84477D4 VA: 0x84477D4
	|-NativeArray<__Il2CppFullySharedGenericStructType>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8448CF8 Offset: 0x8448CF8 VA: 0x8448CF8
	|-NativeArray<ParticleSystem.Particle>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8449CFC Offset: 0x8449CFC VA: 0x8449CFC
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x844AD20 Offset: 0x844AD20 VA: 0x844AD20
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public bool Equals(NativeArray<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434460 Offset: 0x8434460 VA: 0x8434460
	|-NativeArray<BatchCullingOutputDrawCommands>.Equals
	|
	|-RVA: 0x8435468 Offset: 0x8435468 VA: 0x8435468
	|-NativeArray<BoneWeight>.Equals
	|
	|-RVA: 0x8436428 Offset: 0x8436428 VA: 0x8436428
	|-NativeArray<BoneWeight1>.Equals
	|
	|-RVA: 0x8437430 Offset: 0x8437430 VA: 0x8437430
	|-NativeArray<BoneWeight2>.Equals
	|
	|-RVA: 0x8438414 Offset: 0x8438414 VA: 0x8438414
	|-NativeArray<byte>.Equals
	|
	|-RVA: 0x84393E0 Offset: 0x84393E0 VA: 0x84393E0
	|-NativeArray<Color32>.Equals
	|
	|-RVA: 0x843A3EC Offset: 0x843A3EC VA: 0x843A3EC
	|-NativeArray<ContactPairHeader>.Equals
	|
	|-RVA: 0x843B464 Offset: 0x843B464 VA: 0x843B464
	|-NativeArray<CullingSplit>.Equals
	|
	|-RVA: 0x843C460 Offset: 0x843C460 VA: 0x843C460
	|-NativeArray<int>.Equals
	|
	|-RVA: 0x843D4C0 Offset: 0x843D4C0 VA: 0x843D4C0
	|-NativeArray<LightDataGI>.Equals
	|
	|-RVA: 0x843E514 Offset: 0x843E514 VA: 0x843E514
	|-NativeArray<Matrix4x4>.Equals
	|
	|-RVA: 0x843F560 Offset: 0x843F560 VA: 0x843F560
	|-NativeArray<ModifiableContactPair>.Equals
	|
	|-RVA: 0x8440564 Offset: 0x8440564 VA: 0x8440564
	|-NativeArray<Plane>.Equals
	|
	|-RVA: 0x8441560 Offset: 0x8441560 VA: 0x8441560
	|-NativeArray<Quaternion>.Equals
	|
	|-RVA: 0x8442544 Offset: 0x8442544 VA: 0x8442544
	|-NativeArray<ushort>.Equals
	|
	|-RVA: 0x8443514 Offset: 0x8443514 VA: 0x8443514
	|-NativeArray<Vector2>.Equals
	|
	|-RVA: 0x84444E0 Offset: 0x84444E0 VA: 0x84444E0
	|-NativeArray<Vector3>.Equals
	|
	|-RVA: 0x84454F4 Offset: 0x84454F4 VA: 0x84454F4
	|-NativeArray<Vector4>.Equals
	|
	|-RVA: 0x84464FC Offset: 0x84464FC VA: 0x84464FC
	|-NativeArray<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x8447960 Offset: 0x8447960 VA: 0x8447960
	|-NativeArray<__Il2CppFullySharedGenericStructType>.Equals
	|
	|-RVA: 0x8448E14 Offset: 0x8448E14 VA: 0x8448E14
	|-NativeArray<ParticleSystem.Particle>.Equals
	|
	|-RVA: 0x8449E38 Offset: 0x8449E38 VA: 0x8449E38
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.Equals
	|
	|-RVA: 0x844AE5C Offset: 0x844AE5C VA: 0x844AE5C
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84344A8 Offset: 0x84344A8 VA: 0x84344A8
	|-NativeArray<BatchCullingOutputDrawCommands>.Equals
	|
	|-RVA: 0x84354B0 Offset: 0x84354B0 VA: 0x84354B0
	|-NativeArray<BoneWeight>.Equals
	|
	|-RVA: 0x8436470 Offset: 0x8436470 VA: 0x8436470
	|-NativeArray<BoneWeight1>.Equals
	|
	|-RVA: 0x8437478 Offset: 0x8437478 VA: 0x8437478
	|-NativeArray<BoneWeight2>.Equals
	|
	|-RVA: 0x843845C Offset: 0x843845C VA: 0x843845C
	|-NativeArray<byte>.Equals
	|
	|-RVA: 0x8439428 Offset: 0x8439428 VA: 0x8439428
	|-NativeArray<Color32>.Equals
	|
	|-RVA: 0x843A434 Offset: 0x843A434 VA: 0x843A434
	|-NativeArray<ContactPairHeader>.Equals
	|
	|-RVA: 0x843B4AC Offset: 0x843B4AC VA: 0x843B4AC
	|-NativeArray<CullingSplit>.Equals
	|
	|-RVA: 0x843C4A8 Offset: 0x843C4A8 VA: 0x843C4A8
	|-NativeArray<int>.Equals
	|
	|-RVA: 0x843D508 Offset: 0x843D508 VA: 0x843D508
	|-NativeArray<LightDataGI>.Equals
	|
	|-RVA: 0x843E55C Offset: 0x843E55C VA: 0x843E55C
	|-NativeArray<Matrix4x4>.Equals
	|
	|-RVA: 0x843F5A8 Offset: 0x843F5A8 VA: 0x843F5A8
	|-NativeArray<ModifiableContactPair>.Equals
	|
	|-RVA: 0x84405AC Offset: 0x84405AC VA: 0x84405AC
	|-NativeArray<Plane>.Equals
	|
	|-RVA: 0x84415A8 Offset: 0x84415A8 VA: 0x84415A8
	|-NativeArray<Quaternion>.Equals
	|
	|-RVA: 0x844258C Offset: 0x844258C VA: 0x844258C
	|-NativeArray<ushort>.Equals
	|
	|-RVA: 0x844355C Offset: 0x844355C VA: 0x844355C
	|-NativeArray<Vector2>.Equals
	|
	|-RVA: 0x8444528 Offset: 0x8444528 VA: 0x8444528
	|-NativeArray<Vector3>.Equals
	|
	|-RVA: 0x844553C Offset: 0x844553C VA: 0x844553C
	|-NativeArray<Vector4>.Equals
	|
	|-RVA: 0x8446544 Offset: 0x8446544 VA: 0x8446544
	|-NativeArray<VertexAttributeDescriptor>.Equals
	|
	|-RVA: 0x84479A8 Offset: 0x84479A8 VA: 0x84479A8
	|-NativeArray<__Il2CppFullySharedGenericStructType>.Equals
	|
	|-RVA: 0x8448E5C Offset: 0x8448E5C VA: 0x8448E5C
	|-NativeArray<ParticleSystem.Particle>.Equals
	|
	|-RVA: 0x8449E80 Offset: 0x8449E80 VA: 0x8449E80
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.Equals
	|
	|-RVA: 0x844AEA4 Offset: 0x844AEA4 VA: 0x844AEA4
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x843465C Offset: 0x843465C VA: 0x843465C
	|-NativeArray<BatchCullingOutputDrawCommands>.GetHashCode
	|
	|-RVA: 0x8435664 Offset: 0x8435664 VA: 0x8435664
	|-NativeArray<BoneWeight>.GetHashCode
	|
	|-RVA: 0x8436624 Offset: 0x8436624 VA: 0x8436624
	|-NativeArray<BoneWeight1>.GetHashCode
	|
	|-RVA: 0x843762C Offset: 0x843762C VA: 0x843762C
	|-NativeArray<BoneWeight2>.GetHashCode
	|
	|-RVA: 0x8438610 Offset: 0x8438610 VA: 0x8438610
	|-NativeArray<byte>.GetHashCode
	|
	|-RVA: 0x84395DC Offset: 0x84395DC VA: 0x84395DC
	|-NativeArray<Color32>.GetHashCode
	|
	|-RVA: 0x843A5E8 Offset: 0x843A5E8 VA: 0x843A5E8
	|-NativeArray<ContactPairHeader>.GetHashCode
	|
	|-RVA: 0x843B660 Offset: 0x843B660 VA: 0x843B660
	|-NativeArray<CullingSplit>.GetHashCode
	|
	|-RVA: 0x843C65C Offset: 0x843C65C VA: 0x843C65C
	|-NativeArray<int>.GetHashCode
	|
	|-RVA: 0x843D6BC Offset: 0x843D6BC VA: 0x843D6BC
	|-NativeArray<LightDataGI>.GetHashCode
	|
	|-RVA: 0x843E710 Offset: 0x843E710 VA: 0x843E710
	|-NativeArray<Matrix4x4>.GetHashCode
	|
	|-RVA: 0x843F75C Offset: 0x843F75C VA: 0x843F75C
	|-NativeArray<ModifiableContactPair>.GetHashCode
	|
	|-RVA: 0x8440760 Offset: 0x8440760 VA: 0x8440760
	|-NativeArray<Plane>.GetHashCode
	|
	|-RVA: 0x844175C Offset: 0x844175C VA: 0x844175C
	|-NativeArray<Quaternion>.GetHashCode
	|
	|-RVA: 0x8442740 Offset: 0x8442740 VA: 0x8442740
	|-NativeArray<ushort>.GetHashCode
	|
	|-RVA: 0x8443710 Offset: 0x8443710 VA: 0x8443710
	|-NativeArray<Vector2>.GetHashCode
	|
	|-RVA: 0x84446DC Offset: 0x84446DC VA: 0x84446DC
	|-NativeArray<Vector3>.GetHashCode
	|
	|-RVA: 0x84456F0 Offset: 0x84456F0 VA: 0x84456F0
	|-NativeArray<Vector4>.GetHashCode
	|
	|-RVA: 0x84466F8 Offset: 0x84466F8 VA: 0x84466F8
	|-NativeArray<VertexAttributeDescriptor>.GetHashCode
	|
	|-RVA: 0x8447BA0 Offset: 0x8447BA0 VA: 0x8447BA0
	|-NativeArray<__Il2CppFullySharedGenericStructType>.GetHashCode
	|
	|-RVA: 0x8449010 Offset: 0x8449010 VA: 0x8449010
	|-NativeArray<ParticleSystem.Particle>.GetHashCode
	|
	|-RVA: 0x844A034 Offset: 0x844A034 VA: 0x844A034
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.GetHashCode
	|
	|-RVA: 0x844B058 Offset: 0x844B058 VA: 0x844B058
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public static void Copy(T[] src, NativeArray<T> dst) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x843468C Offset: 0x843468C VA: 0x843468C
	|-NativeArray<BatchCullingOutputDrawCommands>.Copy
	|
	|-RVA: 0x8435694 Offset: 0x8435694 VA: 0x8435694
	|-NativeArray<BoneWeight>.Copy
	|
	|-RVA: 0x8436654 Offset: 0x8436654 VA: 0x8436654
	|-NativeArray<BoneWeight1>.Copy
	|
	|-RVA: 0x843765C Offset: 0x843765C VA: 0x843765C
	|-NativeArray<BoneWeight2>.Copy
	|
	|-RVA: 0x8438640 Offset: 0x8438640 VA: 0x8438640
	|-NativeArray<byte>.Copy
	|
	|-RVA: 0x843960C Offset: 0x843960C VA: 0x843960C
	|-NativeArray<Color32>.Copy
	|
	|-RVA: 0x843A618 Offset: 0x843A618 VA: 0x843A618
	|-NativeArray<ContactPairHeader>.Copy
	|
	|-RVA: 0x843B690 Offset: 0x843B690 VA: 0x843B690
	|-NativeArray<CullingSplit>.Copy
	|
	|-RVA: 0x843C68C Offset: 0x843C68C VA: 0x843C68C
	|-NativeArray<int>.Copy
	|
	|-RVA: 0x843D6EC Offset: 0x843D6EC VA: 0x843D6EC
	|-NativeArray<LightDataGI>.Copy
	|
	|-RVA: 0x843E740 Offset: 0x843E740 VA: 0x843E740
	|-NativeArray<Matrix4x4>.Copy
	|
	|-RVA: 0x843F78C Offset: 0x843F78C VA: 0x843F78C
	|-NativeArray<ModifiableContactPair>.Copy
	|
	|-RVA: 0x8440790 Offset: 0x8440790 VA: 0x8440790
	|-NativeArray<Plane>.Copy
	|
	|-RVA: 0x844178C Offset: 0x844178C VA: 0x844178C
	|-NativeArray<Quaternion>.Copy
	|
	|-RVA: 0x8442770 Offset: 0x8442770 VA: 0x8442770
	|-NativeArray<ushort>.Copy
	|
	|-RVA: 0x8443740 Offset: 0x8443740 VA: 0x8443740
	|-NativeArray<Vector2>.Copy
	|
	|-RVA: 0x844470C Offset: 0x844470C VA: 0x844470C
	|-NativeArray<Vector3>.Copy
	|
	|-RVA: 0x8445720 Offset: 0x8445720 VA: 0x8445720
	|-NativeArray<Vector4>.Copy
	|
	|-RVA: 0x8446728 Offset: 0x8446728 VA: 0x8446728
	|-NativeArray<VertexAttributeDescriptor>.Copy
	|
	|-RVA: 0x8447BD0 Offset: 0x8447BD0 VA: 0x8447BD0
	|-NativeArray<__Il2CppFullySharedGenericStructType>.Copy
	|
	|-RVA: 0x8449040 Offset: 0x8449040 VA: 0x8449040
	|-NativeArray<ParticleSystem.Particle>.Copy
	|
	|-RVA: 0x844A064 Offset: 0x844A064 VA: 0x844A064
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.Copy
	|
	|-RVA: 0x844B088 Offset: 0x844B088 VA: 0x844B088
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.Copy
	*/

	// RVA: -1 Offset: -1
	public static void Copy(NativeArray<T> src, T[] dst, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434708 Offset: 0x8434708 VA: 0x8434708
	|-NativeArray<BatchCullingOutputDrawCommands>.Copy
	|
	|-RVA: 0x8435710 Offset: 0x8435710 VA: 0x8435710
	|-NativeArray<BoneWeight>.Copy
	|
	|-RVA: 0x84366D0 Offset: 0x84366D0 VA: 0x84366D0
	|-NativeArray<BoneWeight1>.Copy
	|
	|-RVA: 0x84376D8 Offset: 0x84376D8 VA: 0x84376D8
	|-NativeArray<BoneWeight2>.Copy
	|
	|-RVA: 0x84386BC Offset: 0x84386BC VA: 0x84386BC
	|-NativeArray<byte>.Copy
	|
	|-RVA: 0x8439688 Offset: 0x8439688 VA: 0x8439688
	|-NativeArray<Color32>.Copy
	|
	|-RVA: 0x843A694 Offset: 0x843A694 VA: 0x843A694
	|-NativeArray<ContactPairHeader>.Copy
	|
	|-RVA: 0x843B70C Offset: 0x843B70C VA: 0x843B70C
	|-NativeArray<CullingSplit>.Copy
	|
	|-RVA: 0x843C708 Offset: 0x843C708 VA: 0x843C708
	|-NativeArray<int>.Copy
	|
	|-RVA: 0x843D768 Offset: 0x843D768 VA: 0x843D768
	|-NativeArray<LightDataGI>.Copy
	|
	|-RVA: 0x843E7BC Offset: 0x843E7BC VA: 0x843E7BC
	|-NativeArray<Matrix4x4>.Copy
	|
	|-RVA: 0x843F808 Offset: 0x843F808 VA: 0x843F808
	|-NativeArray<ModifiableContactPair>.Copy
	|
	|-RVA: 0x844080C Offset: 0x844080C VA: 0x844080C
	|-NativeArray<Plane>.Copy
	|
	|-RVA: 0x8441808 Offset: 0x8441808 VA: 0x8441808
	|-NativeArray<Quaternion>.Copy
	|
	|-RVA: 0x84427EC Offset: 0x84427EC VA: 0x84427EC
	|-NativeArray<ushort>.Copy
	|
	|-RVA: 0x84437BC Offset: 0x84437BC VA: 0x84437BC
	|-NativeArray<Vector2>.Copy
	|
	|-RVA: 0x8444788 Offset: 0x8444788 VA: 0x8444788
	|-NativeArray<Vector3>.Copy
	|
	|-RVA: 0x844579C Offset: 0x844579C VA: 0x844579C
	|-NativeArray<Vector4>.Copy
	|
	|-RVA: 0x84467A4 Offset: 0x84467A4 VA: 0x84467A4
	|-NativeArray<VertexAttributeDescriptor>.Copy
	|
	|-RVA: 0x8447C98 Offset: 0x8447C98 VA: 0x8447C98
	|-NativeArray<__Il2CppFullySharedGenericStructType>.Copy
	|
	|-RVA: 0x84490BC Offset: 0x84490BC VA: 0x84490BC
	|-NativeArray<ParticleSystem.Particle>.Copy
	|
	|-RVA: 0x844A0E0 Offset: 0x844A0E0 VA: 0x844A0E0
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.Copy
	|
	|-RVA: 0x844B104 Offset: 0x844B104 VA: 0x844B104
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.Copy
	*/

	// RVA: -1 Offset: -1
	public static void Copy(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x843477C Offset: 0x843477C VA: 0x843477C
	|-NativeArray<BatchCullingOutputDrawCommands>.Copy
	|
	|-RVA: 0x8435784 Offset: 0x8435784 VA: 0x8435784
	|-NativeArray<BoneWeight>.Copy
	|
	|-RVA: 0x8436744 Offset: 0x8436744 VA: 0x8436744
	|-NativeArray<BoneWeight1>.Copy
	|
	|-RVA: 0x843774C Offset: 0x843774C VA: 0x843774C
	|-NativeArray<BoneWeight2>.Copy
	|
	|-RVA: 0x8438730 Offset: 0x8438730 VA: 0x8438730
	|-NativeArray<byte>.Copy
	|
	|-RVA: 0x84396FC Offset: 0x84396FC VA: 0x84396FC
	|-NativeArray<Color32>.Copy
	|
	|-RVA: 0x843A708 Offset: 0x843A708 VA: 0x843A708
	|-NativeArray<ContactPairHeader>.Copy
	|
	|-RVA: 0x843B780 Offset: 0x843B780 VA: 0x843B780
	|-NativeArray<CullingSplit>.Copy
	|
	|-RVA: 0x843C77C Offset: 0x843C77C VA: 0x843C77C
	|-NativeArray<int>.Copy
	|
	|-RVA: 0x843D7DC Offset: 0x843D7DC VA: 0x843D7DC
	|-NativeArray<LightDataGI>.Copy
	|
	|-RVA: 0x843E830 Offset: 0x843E830 VA: 0x843E830
	|-NativeArray<Matrix4x4>.Copy
	|
	|-RVA: 0x843F87C Offset: 0x843F87C VA: 0x843F87C
	|-NativeArray<ModifiableContactPair>.Copy
	|
	|-RVA: 0x8440880 Offset: 0x8440880 VA: 0x8440880
	|-NativeArray<Plane>.Copy
	|
	|-RVA: 0x844187C Offset: 0x844187C VA: 0x844187C
	|-NativeArray<Quaternion>.Copy
	|
	|-RVA: 0x8442860 Offset: 0x8442860 VA: 0x8442860
	|-NativeArray<ushort>.Copy
	|
	|-RVA: 0x8443830 Offset: 0x8443830 VA: 0x8443830
	|-NativeArray<Vector2>.Copy
	|
	|-RVA: 0x84447FC Offset: 0x84447FC VA: 0x84447FC
	|-NativeArray<Vector3>.Copy
	|
	|-RVA: 0x8445810 Offset: 0x8445810 VA: 0x8445810
	|-NativeArray<Vector4>.Copy
	|
	|-RVA: 0x8446818 Offset: 0x8446818 VA: 0x8446818
	|-NativeArray<VertexAttributeDescriptor>.Copy
	|
	|-RVA: 0x8447D8C Offset: 0x8447D8C VA: 0x8447D8C
	|-NativeArray<__Il2CppFullySharedGenericStructType>.Copy
	|
	|-RVA: 0x8449130 Offset: 0x8449130 VA: 0x8449130
	|-NativeArray<ParticleSystem.Particle>.Copy
	|
	|-RVA: 0x844A154 Offset: 0x844A154 VA: 0x844A154
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.Copy
	|
	|-RVA: 0x844B178 Offset: 0x844B178 VA: 0x844B178
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.Copy
	*/

	// RVA: -1 Offset: -1
	private static void CopySafe(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434800 Offset: 0x8434800 VA: 0x8434800
	|-NativeArray<BatchCullingOutputDrawCommands>.CopySafe
	|
	|-RVA: 0x8435808 Offset: 0x8435808 VA: 0x8435808
	|-NativeArray<BoneWeight>.CopySafe
	|
	|-RVA: 0x84367C8 Offset: 0x84367C8 VA: 0x84367C8
	|-NativeArray<BoneWeight1>.CopySafe
	|
	|-RVA: 0x84377D0 Offset: 0x84377D0 VA: 0x84377D0
	|-NativeArray<BoneWeight2>.CopySafe
	|
	|-RVA: 0x84387B4 Offset: 0x84387B4 VA: 0x84387B4
	|-NativeArray<byte>.CopySafe
	|
	|-RVA: 0x8439780 Offset: 0x8439780 VA: 0x8439780
	|-NativeArray<Color32>.CopySafe
	|
	|-RVA: 0x843A78C Offset: 0x843A78C VA: 0x843A78C
	|-NativeArray<ContactPairHeader>.CopySafe
	|
	|-RVA: 0x843B804 Offset: 0x843B804 VA: 0x843B804
	|-NativeArray<CullingSplit>.CopySafe
	|
	|-RVA: 0x843C800 Offset: 0x843C800 VA: 0x843C800
	|-NativeArray<int>.CopySafe
	|
	|-RVA: 0x843D860 Offset: 0x843D860 VA: 0x843D860
	|-NativeArray<LightDataGI>.CopySafe
	|
	|-RVA: 0x843E8B4 Offset: 0x843E8B4 VA: 0x843E8B4
	|-NativeArray<Matrix4x4>.CopySafe
	|
	|-RVA: 0x843F900 Offset: 0x843F900 VA: 0x843F900
	|-NativeArray<ModifiableContactPair>.CopySafe
	|
	|-RVA: 0x8440904 Offset: 0x8440904 VA: 0x8440904
	|-NativeArray<Plane>.CopySafe
	|
	|-RVA: 0x8441900 Offset: 0x8441900 VA: 0x8441900
	|-NativeArray<Quaternion>.CopySafe
	|
	|-RVA: 0x84428E4 Offset: 0x84428E4 VA: 0x84428E4
	|-NativeArray<ushort>.CopySafe
	|
	|-RVA: 0x84438B4 Offset: 0x84438B4 VA: 0x84438B4
	|-NativeArray<Vector2>.CopySafe
	|
	|-RVA: 0x8444880 Offset: 0x8444880 VA: 0x8444880
	|-NativeArray<Vector3>.CopySafe
	|
	|-RVA: 0x8445894 Offset: 0x8445894 VA: 0x8445894
	|-NativeArray<Vector4>.CopySafe
	|
	|-RVA: 0x844689C Offset: 0x844689C VA: 0x844689C
	|-NativeArray<VertexAttributeDescriptor>.CopySafe
	|
	|-RVA: 0x8447E90 Offset: 0x8447E90 VA: 0x8447E90
	|-NativeArray<__Il2CppFullySharedGenericStructType>.CopySafe
	|
	|-RVA: 0x84491B4 Offset: 0x84491B4 VA: 0x84491B4
	|-NativeArray<ParticleSystem.Particle>.CopySafe
	|
	|-RVA: 0x844A1D8 Offset: 0x844A1D8 VA: 0x844A1D8
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.CopySafe
	|
	|-RVA: 0x844B1FC Offset: 0x844B1FC VA: 0x844B1FC
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.CopySafe
	*/

	// RVA: -1 Offset: -1
	private static void CopySafe(NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434950 Offset: 0x8434950 VA: 0x8434950
	|-NativeArray<BatchCullingOutputDrawCommands>.CopySafe
	|
	|-RVA: 0x843594C Offset: 0x843594C VA: 0x843594C
	|-NativeArray<BoneWeight>.CopySafe
	|
	|-RVA: 0x843690C Offset: 0x843690C VA: 0x843690C
	|-NativeArray<BoneWeight1>.CopySafe
	|
	|-RVA: 0x8437914 Offset: 0x8437914 VA: 0x8437914
	|-NativeArray<BoneWeight2>.CopySafe
	|
	|-RVA: 0x84388EC Offset: 0x84388EC VA: 0x84388EC
	|-NativeArray<byte>.CopySafe
	|
	|-RVA: 0x84398C4 Offset: 0x84398C4 VA: 0x84398C4
	|-NativeArray<Color32>.CopySafe
	|
	|-RVA: 0x843A8DC Offset: 0x843A8DC VA: 0x843A8DC
	|-NativeArray<ContactPairHeader>.CopySafe
	|
	|-RVA: 0x843B954 Offset: 0x843B954 VA: 0x843B954
	|-NativeArray<CullingSplit>.CopySafe
	|
	|-RVA: 0x843C944 Offset: 0x843C944 VA: 0x843C944
	|-NativeArray<int>.CopySafe
	|
	|-RVA: 0x843D9B0 Offset: 0x843D9B0 VA: 0x843D9B0
	|-NativeArray<LightDataGI>.CopySafe
	|
	|-RVA: 0x843E9F8 Offset: 0x843E9F8 VA: 0x843E9F8
	|-NativeArray<Matrix4x4>.CopySafe
	|
	|-RVA: 0x843FA48 Offset: 0x843FA48 VA: 0x843FA48
	|-NativeArray<ModifiableContactPair>.CopySafe
	|
	|-RVA: 0x8440A48 Offset: 0x8440A48 VA: 0x8440A48
	|-NativeArray<Plane>.CopySafe
	|
	|-RVA: 0x8441A44 Offset: 0x8441A44 VA: 0x8441A44
	|-NativeArray<Quaternion>.CopySafe
	|
	|-RVA: 0x8442A28 Offset: 0x8442A28 VA: 0x8442A28
	|-NativeArray<ushort>.CopySafe
	|
	|-RVA: 0x84439F8 Offset: 0x84439F8 VA: 0x84439F8
	|-NativeArray<Vector2>.CopySafe
	|
	|-RVA: 0x84449D0 Offset: 0x84449D0 VA: 0x84449D0
	|-NativeArray<Vector3>.CopySafe
	|
	|-RVA: 0x84459D8 Offset: 0x84459D8 VA: 0x84459D8
	|-NativeArray<Vector4>.CopySafe
	|
	|-RVA: 0x84469E0 Offset: 0x84469E0 VA: 0x84469E0
	|-NativeArray<VertexAttributeDescriptor>.CopySafe
	|
	|-RVA: 0x8448110 Offset: 0x8448110 VA: 0x8448110
	|-NativeArray<__Il2CppFullySharedGenericStructType>.CopySafe
	|
	|-RVA: 0x8449304 Offset: 0x8449304 VA: 0x8449304
	|-NativeArray<ParticleSystem.Particle>.CopySafe
	|
	|-RVA: 0x844A328 Offset: 0x844A328 VA: 0x844A328
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.CopySafe
	|
	|-RVA: 0x844B34C Offset: 0x844B34C VA: 0x844B34C
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.CopySafe
	*/

	// RVA: -1 Offset: -1
	public NativeArray.ReadOnly<T> AsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434AB8 Offset: 0x8434AB8 VA: 0x8434AB8
	|-NativeArray<BatchCullingOutputDrawCommands>.AsReadOnly
	|
	|-RVA: 0x8435AA8 Offset: 0x8435AA8 VA: 0x8435AA8
	|-NativeArray<BoneWeight>.AsReadOnly
	|
	|-RVA: 0x8436A68 Offset: 0x8436A68 VA: 0x8436A68
	|-NativeArray<BoneWeight1>.AsReadOnly
	|
	|-RVA: 0x8437A70 Offset: 0x8437A70 VA: 0x8437A70
	|-NativeArray<BoneWeight2>.AsReadOnly
	|
	|-RVA: 0x8438A3C Offset: 0x8438A3C VA: 0x8438A3C
	|-NativeArray<byte>.AsReadOnly
	|
	|-RVA: 0x8439A20 Offset: 0x8439A20 VA: 0x8439A20
	|-NativeArray<Color32>.AsReadOnly
	|
	|-RVA: 0x843AA44 Offset: 0x843AA44 VA: 0x843AA44
	|-NativeArray<ContactPairHeader>.AsReadOnly
	|
	|-RVA: 0x843BABC Offset: 0x843BABC VA: 0x843BABC
	|-NativeArray<CullingSplit>.AsReadOnly
	|
	|-RVA: 0x843CAA0 Offset: 0x843CAA0 VA: 0x843CAA0
	|-NativeArray<int>.AsReadOnly
	|
	|-RVA: 0x843DB18 Offset: 0x843DB18 VA: 0x843DB18
	|-NativeArray<LightDataGI>.AsReadOnly
	|
	|-RVA: 0x843EB54 Offset: 0x843EB54 VA: 0x843EB54
	|-NativeArray<Matrix4x4>.AsReadOnly
	|
	|-RVA: 0x843FBA8 Offset: 0x843FBA8 VA: 0x843FBA8
	|-NativeArray<ModifiableContactPair>.AsReadOnly
	|
	|-RVA: 0x8440BA4 Offset: 0x8440BA4 VA: 0x8440BA4
	|-NativeArray<Plane>.AsReadOnly
	|
	|-RVA: 0x8441BA0 Offset: 0x8441BA0 VA: 0x8441BA0
	|-NativeArray<Quaternion>.AsReadOnly
	|
	|-RVA: 0x8442B84 Offset: 0x8442B84 VA: 0x8442B84
	|-NativeArray<ushort>.AsReadOnly
	|
	|-RVA: 0x8443B54 Offset: 0x8443B54 VA: 0x8443B54
	|-NativeArray<Vector2>.AsReadOnly
	|
	|-RVA: 0x8444B38 Offset: 0x8444B38 VA: 0x8444B38
	|-NativeArray<Vector3>.AsReadOnly
	|
	|-RVA: 0x8445B34 Offset: 0x8445B34 VA: 0x8445B34
	|-NativeArray<Vector4>.AsReadOnly
	|
	|-RVA: 0x8446B3C Offset: 0x8446B3C VA: 0x8446B3C
	|-NativeArray<VertexAttributeDescriptor>.AsReadOnly
	|
	|-RVA: 0x84483A0 Offset: 0x84483A0 VA: 0x84483A0
	|-NativeArray<__Il2CppFullySharedGenericStructType>.AsReadOnly
	|
	|-RVA: 0x844946C Offset: 0x844946C VA: 0x844946C
	|-NativeArray<ParticleSystem.Particle>.AsReadOnly
	|
	|-RVA: 0x844A490 Offset: 0x844A490 VA: 0x844A490
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.AsReadOnly
	|
	|-RVA: 0x844B4B4 Offset: 0x844B4B4 VA: 0x844B4B4
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.AsReadOnly
	*/

	[IsReadOnly]
	// RVA: -1 Offset: -1
	public ReadOnlySpan<T> AsReadOnlySpan() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8434B88 Offset: 0x8434B88 VA: 0x8434B88
	|-NativeArray<BatchCullingOutputDrawCommands>.AsReadOnlySpan
	|
	|-RVA: 0x8435B78 Offset: 0x8435B78 VA: 0x8435B78
	|-NativeArray<BoneWeight>.AsReadOnlySpan
	|
	|-RVA: 0x8436B38 Offset: 0x8436B38 VA: 0x8436B38
	|-NativeArray<BoneWeight1>.AsReadOnlySpan
	|
	|-RVA: 0x8437B40 Offset: 0x8437B40 VA: 0x8437B40
	|-NativeArray<BoneWeight2>.AsReadOnlySpan
	|
	|-RVA: 0x8438B0C Offset: 0x8438B0C VA: 0x8438B0C
	|-NativeArray<byte>.AsReadOnlySpan
	|
	|-RVA: 0x8439AF0 Offset: 0x8439AF0 VA: 0x8439AF0
	|-NativeArray<Color32>.AsReadOnlySpan
	|
	|-RVA: 0x843AB14 Offset: 0x843AB14 VA: 0x843AB14
	|-NativeArray<ContactPairHeader>.AsReadOnlySpan
	|
	|-RVA: 0x843BB8C Offset: 0x843BB8C VA: 0x843BB8C
	|-NativeArray<CullingSplit>.AsReadOnlySpan
	|
	|-RVA: 0x843CB70 Offset: 0x843CB70 VA: 0x843CB70
	|-NativeArray<int>.AsReadOnlySpan
	|
	|-RVA: 0x843DBE8 Offset: 0x843DBE8 VA: 0x843DBE8
	|-NativeArray<LightDataGI>.AsReadOnlySpan
	|
	|-RVA: 0x843EC24 Offset: 0x843EC24 VA: 0x843EC24
	|-NativeArray<Matrix4x4>.AsReadOnlySpan
	|
	|-RVA: 0x843FC78 Offset: 0x843FC78 VA: 0x843FC78
	|-NativeArray<ModifiableContactPair>.AsReadOnlySpan
	|
	|-RVA: 0x8440C74 Offset: 0x8440C74 VA: 0x8440C74
	|-NativeArray<Plane>.AsReadOnlySpan
	|
	|-RVA: 0x8441C70 Offset: 0x8441C70 VA: 0x8441C70
	|-NativeArray<Quaternion>.AsReadOnlySpan
	|
	|-RVA: 0x8442C54 Offset: 0x8442C54 VA: 0x8442C54
	|-NativeArray<ushort>.AsReadOnlySpan
	|
	|-RVA: 0x8443C24 Offset: 0x8443C24 VA: 0x8443C24
	|-NativeArray<Vector2>.AsReadOnlySpan
	|
	|-RVA: 0x8444C08 Offset: 0x8444C08 VA: 0x8444C08
	|-NativeArray<Vector3>.AsReadOnlySpan
	|
	|-RVA: 0x8445C04 Offset: 0x8445C04 VA: 0x8445C04
	|-NativeArray<Vector4>.AsReadOnlySpan
	|
	|-RVA: 0x8446C0C Offset: 0x8446C0C VA: 0x8446C0C
	|-NativeArray<VertexAttributeDescriptor>.AsReadOnlySpan
	|
	|-RVA: 0x8448470 Offset: 0x8448470 VA: 0x8448470
	|-NativeArray<__Il2CppFullySharedGenericStructType>.AsReadOnlySpan
	|
	|-RVA: 0x844953C Offset: 0x844953C VA: 0x844953C
	|-NativeArray<ParticleSystem.Particle>.AsReadOnlySpan
	|
	|-RVA: 0x844A560 Offset: 0x844A560 VA: 0x844A560
	|-NativeArray<SkinnedMeshCombiner.HotVertex>.AsReadOnlySpan
	|
	|-RVA: 0x844B584 Offset: 0x844B584 VA: 0x844B584
	|-NativeArray<SkinnedMeshCombiner.HotVertexNoTangent>.AsReadOnlySpan
	*/
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[ExcludeFromDocs]
public struct Enumerator<T> : IEnumerator<T>, IEnumerator, IDisposable // TypeDefIndex: 42171
{

	// Fields
	private NativeArray<T> m_Array; // 0x0
	private int m_Index; // 0x0
	private T value; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(ref NativeArray<T> array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD1E4 Offset: 0x7EDD1E4 VA: 0x7EDD1E4
	|-NativeArray.Enumerator<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x7EDDC68 Offset: 0x7EDDC68 VA: 0x7EDDC68
	|-NativeArray.Enumerator<BoneWeight>..ctor
	|
	|-RVA: 0x7EDE238 Offset: 0x7EDE238 VA: 0x7EDE238
	|-NativeArray.Enumerator<BoneWeight1>..ctor
	|
	|-RVA: 0x7EDE7D8 Offset: 0x7EDE7D8 VA: 0x7EDE7D8
	|-NativeArray.Enumerator<BoneWeight2>..ctor
	|
	|-RVA: 0x7EE0C70 Offset: 0x7EE0C70 VA: 0x7EE0C70
	|-NativeArray.Enumerator<byte>..ctor
	|
	|-RVA: 0x7EE2798 Offset: 0x7EE2798 VA: 0x7EE2798
	|-NativeArray.Enumerator<Color32>..ctor
	|
	|-RVA: 0x7EE3614 Offset: 0x7EE3614 VA: 0x7EE3614
	|-NativeArray.Enumerator<ContactPairHeader>..ctor
	|
	|-RVA: 0x7EE3BF0 Offset: 0x7EE3BF0 VA: 0x7EE3BF0
	|-NativeArray.Enumerator<CullingSplit>..ctor
	|
	|-RVA: 0x7EE7708 Offset: 0x7EE7708 VA: 0x7EE7708
	|-NativeArray.Enumerator<int>..ctor
	|
	|-RVA: 0x7EEAC38 Offset: 0x7EEAC38 VA: 0x7EEAC38
	|-NativeArray.Enumerator<LightDataGI>..ctor
	|
	|-RVA: 0x7EEB780 Offset: 0x7EEB780 VA: 0x7EEB780
	|-NativeArray.Enumerator<Matrix4x4>..ctor
	|
	|-RVA: 0x7EEBDA8 Offset: 0x7EEBDA8 VA: 0x7EEBDA8
	|-NativeArray.Enumerator<ModifiableContactPair>..ctor
	|
	|-RVA: 0x7EEEC28 Offset: 0x7EEEC28 VA: 0x7EEEC28
	|-NativeArray.Enumerator<Plane>..ctor
	|
	|-RVA: 0x7EF06F0 Offset: 0x7EF06F0 VA: 0x7EF06F0
	|-NativeArray.Enumerator<Quaternion>..ctor
	|
	|-RVA: 0x7EF6370 Offset: 0x7EF6370 VA: 0x7EF6370
	|-NativeArray.Enumerator<ushort>..ctor
	|
	|-RVA: 0x7EF9E64 Offset: 0x7EF9E64 VA: 0x7EF9E64
	|-NativeArray.Enumerator<Vector2>..ctor
	|
	|-RVA: 0x7EFB0E4 Offset: 0x7EFB0E4 VA: 0x7EFB0E4
	|-NativeArray.Enumerator<Vector3>..ctor
	|
	|-RVA: 0x7EFC2B0 Offset: 0x7EFC2B0 VA: 0x7EFC2B0
	|-NativeArray.Enumerator<Vector4>..ctor
	|
	|-RVA: 0x7EFCC7C Offset: 0x7EFCC7C VA: 0x7EFCC7C
	|-NativeArray.Enumerator<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x7EFD244 Offset: 0x7EFD244 VA: 0x7EFD244
	|-NativeArray.Enumerator<__Il2CppFullySharedGenericStructType>..ctor
	|
	|-RVA: 0x7F0BD1C Offset: 0x7F0BD1C VA: 0x7F0BD1C
	|-NativeArray.Enumerator<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x7F0D188 Offset: 0x7F0D188 VA: 0x7F0D188
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x7F0D764 Offset: 0x7F0D764 VA: 0x7F0D764
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD234 Offset: 0x7EDD234 VA: 0x7EDD234
	|-NativeArray.Enumerator<BatchCullingOutputDrawCommands>.Dispose
	|
	|-RVA: 0x7EDDCA8 Offset: 0x7EDDCA8 VA: 0x7EDDCA8
	|-NativeArray.Enumerator<BoneWeight>.Dispose
	|
	|-RVA: 0x7EDE268 Offset: 0x7EDE268 VA: 0x7EDE268
	|-NativeArray.Enumerator<BoneWeight1>.Dispose
	|
	|-RVA: 0x7EDE810 Offset: 0x7EDE810 VA: 0x7EDE810
	|-NativeArray.Enumerator<BoneWeight2>.Dispose
	|
	|-RVA: 0x7EE0CA0 Offset: 0x7EE0CA0 VA: 0x7EE0CA0
	|-NativeArray.Enumerator<byte>.Dispose
	|
	|-RVA: 0x7EE27C0 Offset: 0x7EE27C0 VA: 0x7EE27C0
	|-NativeArray.Enumerator<Color32>.Dispose
	|
	|-RVA: 0x7EE365C Offset: 0x7EE365C VA: 0x7EE365C
	|-NativeArray.Enumerator<ContactPairHeader>.Dispose
	|
	|-RVA: 0x7EE3C50 Offset: 0x7EE3C50 VA: 0x7EE3C50
	|-NativeArray.Enumerator<CullingSplit>.Dispose
	|
	|-RVA: 0x7EE7730 Offset: 0x7EE7730 VA: 0x7EE7730
	|-NativeArray.Enumerator<int>.Dispose
	|
	|-RVA: 0x7EEAC98 Offset: 0x7EEAC98 VA: 0x7EEAC98
	|-NativeArray.Enumerator<LightDataGI>.Dispose
	|
	|-RVA: 0x7EEB7D0 Offset: 0x7EEB7D0 VA: 0x7EEB7D0
	|-NativeArray.Enumerator<Matrix4x4>.Dispose
	|
	|-RVA: 0x7EEBE10 Offset: 0x7EEBE10 VA: 0x7EEBE10
	|-NativeArray.Enumerator<ModifiableContactPair>.Dispose
	|
	|-RVA: 0x7EEEC60 Offset: 0x7EEEC60 VA: 0x7EEEC60
	|-NativeArray.Enumerator<Plane>.Dispose
	|
	|-RVA: 0x7EF0728 Offset: 0x7EF0728 VA: 0x7EF0728
	|-NativeArray.Enumerator<Quaternion>.Dispose
	|
	|-RVA: 0x7EF63A0 Offset: 0x7EF63A0 VA: 0x7EF63A0
	|-NativeArray.Enumerator<ushort>.Dispose
	|
	|-RVA: 0x7EF9E94 Offset: 0x7EF9E94 VA: 0x7EF9E94
	|-NativeArray.Enumerator<Vector2>.Dispose
	|
	|-RVA: 0x7EFB11C Offset: 0x7EFB11C VA: 0x7EFB11C
	|-NativeArray.Enumerator<Vector3>.Dispose
	|
	|-RVA: 0x7EFC2E8 Offset: 0x7EFC2E8 VA: 0x7EFC2E8
	|-NativeArray.Enumerator<Vector4>.Dispose
	|
	|-RVA: 0x7EFCCB4 Offset: 0x7EFCCB4 VA: 0x7EFCCB4
	|-NativeArray.Enumerator<VertexAttributeDescriptor>.Dispose
	|
	|-RVA: 0x7EFD3F4 Offset: 0x7EFD3F4 VA: 0x7EFD3F4
	|-NativeArray.Enumerator<__Il2CppFullySharedGenericStructType>.Dispose
	|
	|-RVA: 0x7F0BD94 Offset: 0x7F0BD94 VA: 0x7F0BD94
	|-NativeArray.Enumerator<ParticleSystem.Particle>.Dispose
	|
	|-RVA: 0x7F0D1D0 Offset: 0x7F0D1D0 VA: 0x7F0D1D0
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertex>.Dispose
	|
	|-RVA: 0x7F0D7A4 Offset: 0x7F0D7A4 VA: 0x7F0D7A4
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD23C Offset: 0x7EDD23C VA: 0x7EDD23C
	|-NativeArray.Enumerator<BatchCullingOutputDrawCommands>.MoveNext
	|
	|-RVA: 0x7EDDCB0 Offset: 0x7EDDCB0 VA: 0x7EDDCB0
	|-NativeArray.Enumerator<BoneWeight>.MoveNext
	|
	|-RVA: 0x7EDE270 Offset: 0x7EDE270 VA: 0x7EDE270
	|-NativeArray.Enumerator<BoneWeight1>.MoveNext
	|
	|-RVA: 0x7EDE818 Offset: 0x7EDE818 VA: 0x7EDE818
	|-NativeArray.Enumerator<BoneWeight2>.MoveNext
	|
	|-RVA: 0x7EE0CA8 Offset: 0x7EE0CA8 VA: 0x7EE0CA8
	|-NativeArray.Enumerator<byte>.MoveNext
	|
	|-RVA: 0x7EE27C8 Offset: 0x7EE27C8 VA: 0x7EE27C8
	|-NativeArray.Enumerator<Color32>.MoveNext
	|
	|-RVA: 0x7EE3664 Offset: 0x7EE3664 VA: 0x7EE3664
	|-NativeArray.Enumerator<ContactPairHeader>.MoveNext
	|
	|-RVA: 0x7EE3C58 Offset: 0x7EE3C58 VA: 0x7EE3C58
	|-NativeArray.Enumerator<CullingSplit>.MoveNext
	|
	|-RVA: 0x7EE7738 Offset: 0x7EE7738 VA: 0x7EE7738
	|-NativeArray.Enumerator<int>.MoveNext
	|
	|-RVA: 0x7EEACA0 Offset: 0x7EEACA0 VA: 0x7EEACA0
	|-NativeArray.Enumerator<LightDataGI>.MoveNext
	|
	|-RVA: 0x7EEB7D8 Offset: 0x7EEB7D8 VA: 0x7EEB7D8
	|-NativeArray.Enumerator<Matrix4x4>.MoveNext
	|
	|-RVA: 0x7EEBE18 Offset: 0x7EEBE18 VA: 0x7EEBE18
	|-NativeArray.Enumerator<ModifiableContactPair>.MoveNext
	|
	|-RVA: 0x7EEEC68 Offset: 0x7EEEC68 VA: 0x7EEEC68
	|-NativeArray.Enumerator<Plane>.MoveNext
	|
	|-RVA: 0x7EF0730 Offset: 0x7EF0730 VA: 0x7EF0730
	|-NativeArray.Enumerator<Quaternion>.MoveNext
	|
	|-RVA: 0x7EF63A8 Offset: 0x7EF63A8 VA: 0x7EF63A8
	|-NativeArray.Enumerator<ushort>.MoveNext
	|
	|-RVA: 0x7EF9E9C Offset: 0x7EF9E9C VA: 0x7EF9E9C
	|-NativeArray.Enumerator<Vector2>.MoveNext
	|
	|-RVA: 0x7EFB124 Offset: 0x7EFB124 VA: 0x7EFB124
	|-NativeArray.Enumerator<Vector3>.MoveNext
	|
	|-RVA: 0x7EFC2F0 Offset: 0x7EFC2F0 VA: 0x7EFC2F0
	|-NativeArray.Enumerator<Vector4>.MoveNext
	|
	|-RVA: 0x7EFCCBC Offset: 0x7EFCCBC VA: 0x7EFCCBC
	|-NativeArray.Enumerator<VertexAttributeDescriptor>.MoveNext
	|
	|-RVA: 0x7EFD3FC Offset: 0x7EFD3FC VA: 0x7EFD3FC
	|-NativeArray.Enumerator<__Il2CppFullySharedGenericStructType>.MoveNext
	|
	|-RVA: 0x7F0BD9C Offset: 0x7F0BD9C VA: 0x7F0BD9C
	|-NativeArray.Enumerator<ParticleSystem.Particle>.MoveNext
	|
	|-RVA: 0x7F0D1D8 Offset: 0x7F0D1D8 VA: 0x7F0D1D8
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertex>.MoveNext
	|
	|-RVA: 0x7F0D7AC Offset: 0x7F0D7AC VA: 0x7F0D7AC
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD38C Offset: 0x7EDD38C VA: 0x7EDD38C
	|-NativeArray.Enumerator<BatchCullingOutputDrawCommands>.Reset
	|
	|-RVA: 0x7EDDDD0 Offset: 0x7EDDDD0 VA: 0x7EDDDD0
	|-NativeArray.Enumerator<BoneWeight>.Reset
	|
	|-RVA: 0x7EDE398 Offset: 0x7EDE398 VA: 0x7EDE398
	|-NativeArray.Enumerator<BoneWeight1>.Reset
	|
	|-RVA: 0x7EDE948 Offset: 0x7EDE948 VA: 0x7EDE948
	|-NativeArray.Enumerator<BoneWeight2>.Reset
	|
	|-RVA: 0x7EE0DD0 Offset: 0x7EE0DD0 VA: 0x7EE0DD0
	|-NativeArray.Enumerator<byte>.Reset
	|
	|-RVA: 0x7EE28F0 Offset: 0x7EE28F0 VA: 0x7EE28F0
	|-NativeArray.Enumerator<Color32>.Reset
	|
	|-RVA: 0x7EE379C Offset: 0x7EE379C VA: 0x7EE379C
	|-NativeArray.Enumerator<ContactPairHeader>.Reset
	|
	|-RVA: 0x7EE3DC8 Offset: 0x7EE3DC8 VA: 0x7EE3DC8
	|-NativeArray.Enumerator<CullingSplit>.Reset
	|
	|-RVA: 0x7EE7860 Offset: 0x7EE7860 VA: 0x7EE7860
	|-NativeArray.Enumerator<int>.Reset
	|
	|-RVA: 0x7EEAE10 Offset: 0x7EEAE10 VA: 0x7EEAE10
	|-NativeArray.Enumerator<LightDataGI>.Reset
	|
	|-RVA: 0x7EEB920 Offset: 0x7EEB920 VA: 0x7EEB920
	|-NativeArray.Enumerator<Matrix4x4>.Reset
	|
	|-RVA: 0x7EEBF90 Offset: 0x7EEBF90 VA: 0x7EEBF90
	|-NativeArray.Enumerator<ModifiableContactPair>.Reset
	|
	|-RVA: 0x7EEED98 Offset: 0x7EEED98 VA: 0x7EEED98
	|-NativeArray.Enumerator<Plane>.Reset
	|
	|-RVA: 0x7EF0860 Offset: 0x7EF0860 VA: 0x7EF0860
	|-NativeArray.Enumerator<Quaternion>.Reset
	|
	|-RVA: 0x7EF64D0 Offset: 0x7EF64D0 VA: 0x7EF64D0
	|-NativeArray.Enumerator<ushort>.Reset
	|
	|-RVA: 0x7EF9FC4 Offset: 0x7EF9FC4 VA: 0x7EF9FC4
	|-NativeArray.Enumerator<Vector2>.Reset
	|
	|-RVA: 0x7EFB274 Offset: 0x7EFB274 VA: 0x7EFB274
	|-NativeArray.Enumerator<Vector3>.Reset
	|
	|-RVA: 0x7EFC420 Offset: 0x7EFC420 VA: 0x7EFC420
	|-NativeArray.Enumerator<Vector4>.Reset
	|
	|-RVA: 0x7EFCDEC Offset: 0x7EFCDEC VA: 0x7EFCDEC
	|-NativeArray.Enumerator<VertexAttributeDescriptor>.Reset
	|
	|-RVA: 0x7EFD7BC Offset: 0x7EFD7BC VA: 0x7EFD7BC
	|-NativeArray.Enumerator<__Il2CppFullySharedGenericStructType>.Reset
	|
	|-RVA: 0x7F0BF24 Offset: 0x7F0BF24 VA: 0x7F0BF24
	|-NativeArray.Enumerator<ParticleSystem.Particle>.Reset
	|
	|-RVA: 0x7F0D310 Offset: 0x7F0D310 VA: 0x7F0D310
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertex>.Reset
	|
	|-RVA: 0x7F0D904 Offset: 0x7F0D904 VA: 0x7F0D904
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD3A4 Offset: 0x7EDD3A4 VA: 0x7EDD3A4
	|-NativeArray.Enumerator<BatchCullingOutputDrawCommands>.get_Current
	|
	|-RVA: 0x7EDDDE8 Offset: 0x7EDDDE8 VA: 0x7EDDDE8
	|-NativeArray.Enumerator<BoneWeight>.get_Current
	|
	|-RVA: 0x7EDE3B0 Offset: 0x7EDE3B0 VA: 0x7EDE3B0
	|-NativeArray.Enumerator<BoneWeight1>.get_Current
	|
	|-RVA: 0x7EDE960 Offset: 0x7EDE960 VA: 0x7EDE960
	|-NativeArray.Enumerator<BoneWeight2>.get_Current
	|
	|-RVA: 0x7EE0DE8 Offset: 0x7EE0DE8 VA: 0x7EE0DE8
	|-NativeArray.Enumerator<byte>.get_Current
	|
	|-RVA: 0x7EE2908 Offset: 0x7EE2908 VA: 0x7EE2908
	|-NativeArray.Enumerator<Color32>.get_Current
	|
	|-RVA: 0x7EE37B4 Offset: 0x7EE37B4 VA: 0x7EE37B4
	|-NativeArray.Enumerator<ContactPairHeader>.get_Current
	|
	|-RVA: 0x7EE3DE0 Offset: 0x7EE3DE0 VA: 0x7EE3DE0
	|-NativeArray.Enumerator<CullingSplit>.get_Current
	|
	|-RVA: 0x7EE7878 Offset: 0x7EE7878 VA: 0x7EE7878
	|-NativeArray.Enumerator<int>.get_Current
	|
	|-RVA: 0x7EEAE28 Offset: 0x7EEAE28 VA: 0x7EEAE28
	|-NativeArray.Enumerator<LightDataGI>.get_Current
	|
	|-RVA: 0x7EEB938 Offset: 0x7EEB938 VA: 0x7EEB938
	|-NativeArray.Enumerator<Matrix4x4>.get_Current
	|
	|-RVA: 0x7EEBFA8 Offset: 0x7EEBFA8 VA: 0x7EEBFA8
	|-NativeArray.Enumerator<ModifiableContactPair>.get_Current
	|
	|-RVA: 0x7EEEDB0 Offset: 0x7EEEDB0 VA: 0x7EEEDB0
	|-NativeArray.Enumerator<Plane>.get_Current
	|
	|-RVA: 0x7EF0878 Offset: 0x7EF0878 VA: 0x7EF0878
	|-NativeArray.Enumerator<Quaternion>.get_Current
	|
	|-RVA: 0x7EF64E8 Offset: 0x7EF64E8 VA: 0x7EF64E8
	|-NativeArray.Enumerator<ushort>.get_Current
	|
	|-RVA: 0x7EF9FDC Offset: 0x7EF9FDC VA: 0x7EF9FDC
	|-NativeArray.Enumerator<Vector2>.get_Current
	|
	|-RVA: 0x7EFB28C Offset: 0x7EFB28C VA: 0x7EFB28C
	|-NativeArray.Enumerator<Vector3>.get_Current
	|
	|-RVA: 0x7EFC438 Offset: 0x7EFC438 VA: 0x7EFC438
	|-NativeArray.Enumerator<Vector4>.get_Current
	|
	|-RVA: 0x7EFCE04 Offset: 0x7EFCE04 VA: 0x7EFCE04
	|-NativeArray.Enumerator<VertexAttributeDescriptor>.get_Current
	|
	|-RVA: 0x7EFD8B4 Offset: 0x7EFD8B4 VA: 0x7EFD8B4
	|-NativeArray.Enumerator<__Il2CppFullySharedGenericStructType>.get_Current
	|
	|-RVA: 0x7F0BF3C Offset: 0x7F0BF3C VA: 0x7F0BF3C
	|-NativeArray.Enumerator<ParticleSystem.Particle>.get_Current
	|
	|-RVA: 0x7F0D328 Offset: 0x7F0D328 VA: 0x7F0D328
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertex>.get_Current
	|
	|-RVA: 0x7F0D91C Offset: 0x7F0D91C VA: 0x7F0D91C
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD3E4 Offset: 0x7EDD3E4 VA: 0x7EDD3E4
	|-NativeArray.Enumerator<BatchCullingOutputDrawCommands>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDDE08 Offset: 0x7EDDE08 VA: 0x7EDDE08
	|-NativeArray.Enumerator<BoneWeight>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDE3C0 Offset: 0x7EDE3C0 VA: 0x7EDE3C0
	|-NativeArray.Enumerator<BoneWeight1>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDE980 Offset: 0x7EDE980 VA: 0x7EDE980
	|-NativeArray.Enumerator<BoneWeight2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE0DF8 Offset: 0x7EE0DF8 VA: 0x7EE0DF8
	|-NativeArray.Enumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE2918 Offset: 0x7EE2918 VA: 0x7EE2918
	|-NativeArray.Enumerator<Color32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE37E4 Offset: 0x7EE37E4 VA: 0x7EE37E4
	|-NativeArray.Enumerator<ContactPairHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE3E30 Offset: 0x7EE3E30 VA: 0x7EE3E30
	|-NativeArray.Enumerator<CullingSplit>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE7888 Offset: 0x7EE7888 VA: 0x7EE7888
	|-NativeArray.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEAE78 Offset: 0x7EEAE78 VA: 0x7EEAE78
	|-NativeArray.Enumerator<LightDataGI>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEB970 Offset: 0x7EEB970 VA: 0x7EEB970
	|-NativeArray.Enumerator<Matrix4x4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEC008 Offset: 0x7EEC008 VA: 0x7EEC008
	|-NativeArray.Enumerator<ModifiableContactPair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEEDC8 Offset: 0x7EEEDC8 VA: 0x7EEEDC8
	|-NativeArray.Enumerator<Plane>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF0890 Offset: 0x7EF0890 VA: 0x7EF0890
	|-NativeArray.Enumerator<Quaternion>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF64F8 Offset: 0x7EF64F8 VA: 0x7EF64F8
	|-NativeArray.Enumerator<ushort>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF9FEC Offset: 0x7EF9FEC VA: 0x7EF9FEC
	|-NativeArray.Enumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFB2A4 Offset: 0x7EFB2A4 VA: 0x7EFB2A4
	|-NativeArray.Enumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFC450 Offset: 0x7EFC450 VA: 0x7EFC450
	|-NativeArray.Enumerator<Vector4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFCE24 Offset: 0x7EFCE24 VA: 0x7EFCE24
	|-NativeArray.Enumerator<VertexAttributeDescriptor>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFDA6C Offset: 0x7EFDA6C VA: 0x7EFDA6C
	|-NativeArray.Enumerator<__Il2CppFullySharedGenericStructType>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0BFB4 Offset: 0x7F0BFB4 VA: 0x7F0BFB4
	|-NativeArray.Enumerator<ParticleSystem.Particle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0D358 Offset: 0x7F0D358 VA: 0x7F0D358
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0D944 Offset: 0x7F0D944 VA: 0x7F0D944
	|-NativeArray.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.System.Collections.IEnumerator.get_Current
	*/
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[NativeContainerIsReadOnly]
[DebuggerDisplay("Length = {Length}")]
[DebuggerTypeProxy]
[NativeContainer]
[DefaultMember("Item")]
public struct ReadOnly<T> : IEnumerable<T>, IEnumerable // TypeDefIndex: 42173
{

	// Fields
	[NativeDisableUnsafePtrRestriction]
	internal void* m_Buffer; // 0x0
	internal int m_Length; // 0x0

	// Properties
	public int Length { get; }
	public T Item { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(void* buffer, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84E3A3C Offset: 0x84E3A3C VA: 0x84E3A3C
	|-NativeArray.ReadOnly<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x84E3E88 Offset: 0x84E3E88 VA: 0x84E3E88
	|-NativeArray.ReadOnly<BoneWeight>..ctor
	|
	|-RVA: 0x84E42B4 Offset: 0x84E42B4 VA: 0x84E42B4
	|-NativeArray.ReadOnly<BoneWeight1>..ctor
	|
	|-RVA: 0x84E46E0 Offset: 0x84E46E0 VA: 0x84E46E0
	|-NativeArray.ReadOnly<BoneWeight2>..ctor
	|
	|-RVA: 0x84E4B58 Offset: 0x84E4B58 VA: 0x84E4B58
	|-NativeArray.ReadOnly<byte>..ctor
	|
	|-RVA: 0x84E4FA8 Offset: 0x84E4FA8 VA: 0x84E4FA8
	|-NativeArray.ReadOnly<Color32>..ctor
	|
	|-RVA: 0x84E53F8 Offset: 0x84E53F8 VA: 0x84E53F8
	|-NativeArray.ReadOnly<ContactPairHeader>..ctor
	|
	|-RVA: 0x84E5868 Offset: 0x84E5868 VA: 0x84E5868
	|-NativeArray.ReadOnly<CullingSplit>..ctor
	|
	|-RVA: 0x84E5CF0 Offset: 0x84E5CF0 VA: 0x84E5CF0
	|-NativeArray.ReadOnly<int>..ctor
	|
	|-RVA: 0x84E6140 Offset: 0x84E6140 VA: 0x84E6140
	|-NativeArray.ReadOnly<LightDataGI>..ctor
	|
	|-RVA: 0x84E65C8 Offset: 0x84E65C8 VA: 0x84E65C8
	|-NativeArray.ReadOnly<Matrix4x4>..ctor
	|
	|-RVA: 0x84E6A38 Offset: 0x84E6A38 VA: 0x84E6A38
	|-NativeArray.ReadOnly<ModifiableContactPair>..ctor
	|
	|-RVA: 0x84E6E9C Offset: 0x84E6E9C VA: 0x84E6E9C
	|-NativeArray.ReadOnly<Plane>..ctor
	|
	|-RVA: 0x84E7324 Offset: 0x84E7324 VA: 0x84E7324
	|-NativeArray.ReadOnly<Quaternion>..ctor
	|
	|-RVA: 0x84E77AC Offset: 0x84E77AC VA: 0x84E77AC
	|-NativeArray.ReadOnly<ushort>..ctor
	|
	|-RVA: 0x84E7BFC Offset: 0x84E7BFC VA: 0x84E7BFC
	|-NativeArray.ReadOnly<Vector2>..ctor
	|
	|-RVA: 0x84E8038 Offset: 0x84E8038 VA: 0x84E8038
	|-NativeArray.ReadOnly<Vector3>..ctor
	|
	|-RVA: 0x84E8444 Offset: 0x84E8444 VA: 0x84E8444
	|-NativeArray.ReadOnly<Vector4>..ctor
	|
	|-RVA: 0x84E88CC Offset: 0x84E88CC VA: 0x84E88CC
	|-NativeArray.ReadOnly<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x84E8D44 Offset: 0x84E8D44 VA: 0x84E8D44
	|-NativeArray.ReadOnly<__Il2CppFullySharedGenericStructType>..ctor
	|
	|-RVA: 0x84E931C Offset: 0x84E931C VA: 0x84E931C
	|-NativeArray.ReadOnly<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x84E9808 Offset: 0x84E9808 VA: 0x84E9808
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x84E9C78 Offset: 0x84E9C78 VA: 0x84E9C78
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84E3A54 Offset: 0x84E3A54 VA: 0x84E3A54
	|-NativeArray.ReadOnly<BatchCullingOutputDrawCommands>.get_Length
	|
	|-RVA: 0x84E3EA0 Offset: 0x84E3EA0 VA: 0x84E3EA0
	|-NativeArray.ReadOnly<BoneWeight>.get_Length
	|
	|-RVA: 0x84E42CC Offset: 0x84E42CC VA: 0x84E42CC
	|-NativeArray.ReadOnly<BoneWeight1>.get_Length
	|
	|-RVA: 0x84E46F8 Offset: 0x84E46F8 VA: 0x84E46F8
	|-NativeArray.ReadOnly<BoneWeight2>.get_Length
	|
	|-RVA: 0x84E4B70 Offset: 0x84E4B70 VA: 0x84E4B70
	|-NativeArray.ReadOnly<byte>.get_Length
	|
	|-RVA: 0x84E4FC0 Offset: 0x84E4FC0 VA: 0x84E4FC0
	|-NativeArray.ReadOnly<Color32>.get_Length
	|
	|-RVA: 0x84E5410 Offset: 0x84E5410 VA: 0x84E5410
	|-NativeArray.ReadOnly<ContactPairHeader>.get_Length
	|
	|-RVA: 0x84E5880 Offset: 0x84E5880 VA: 0x84E5880
	|-NativeArray.ReadOnly<CullingSplit>.get_Length
	|
	|-RVA: 0x84E5D08 Offset: 0x84E5D08 VA: 0x84E5D08
	|-NativeArray.ReadOnly<int>.get_Length
	|
	|-RVA: 0x84E6158 Offset: 0x84E6158 VA: 0x84E6158
	|-NativeArray.ReadOnly<LightDataGI>.get_Length
	|
	|-RVA: 0x84E65E0 Offset: 0x84E65E0 VA: 0x84E65E0
	|-NativeArray.ReadOnly<Matrix4x4>.get_Length
	|
	|-RVA: 0x84E6A50 Offset: 0x84E6A50 VA: 0x84E6A50
	|-NativeArray.ReadOnly<ModifiableContactPair>.get_Length
	|
	|-RVA: 0x84E6EB4 Offset: 0x84E6EB4 VA: 0x84E6EB4
	|-NativeArray.ReadOnly<Plane>.get_Length
	|
	|-RVA: 0x84E733C Offset: 0x84E733C VA: 0x84E733C
	|-NativeArray.ReadOnly<Quaternion>.get_Length
	|
	|-RVA: 0x84E77C4 Offset: 0x84E77C4 VA: 0x84E77C4
	|-NativeArray.ReadOnly<ushort>.get_Length
	|
	|-RVA: 0x84E7C14 Offset: 0x84E7C14 VA: 0x84E7C14
	|-NativeArray.ReadOnly<Vector2>.get_Length
	|
	|-RVA: 0x84E8050 Offset: 0x84E8050 VA: 0x84E8050
	|-NativeArray.ReadOnly<Vector3>.get_Length
	|
	|-RVA: 0x84E845C Offset: 0x84E845C VA: 0x84E845C
	|-NativeArray.ReadOnly<Vector4>.get_Length
	|
	|-RVA: 0x84E88E4 Offset: 0x84E88E4 VA: 0x84E88E4
	|-NativeArray.ReadOnly<VertexAttributeDescriptor>.get_Length
	|
	|-RVA: 0x84E8D5C Offset: 0x84E8D5C VA: 0x84E8D5C
	|-NativeArray.ReadOnly<__Il2CppFullySharedGenericStructType>.get_Length
	|
	|-RVA: 0x84E9334 Offset: 0x84E9334 VA: 0x84E9334
	|-NativeArray.ReadOnly<ParticleSystem.Particle>.get_Length
	|
	|-RVA: 0x84E9820 Offset: 0x84E9820 VA: 0x84E9820
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertex>.get_Length
	|
	|-RVA: 0x84E9C90 Offset: 0x84E9C90 VA: 0x84E9C90
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertexNoTangent>.get_Length
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84E3A64 Offset: 0x84E3A64 VA: 0x84E3A64
	|-NativeArray.ReadOnly<BatchCullingOutputDrawCommands>.get_Item
	|
	|-RVA: 0x84E3EB0 Offset: 0x84E3EB0 VA: 0x84E3EB0
	|-NativeArray.ReadOnly<BoneWeight>.get_Item
	|
	|-RVA: 0x84E42DC Offset: 0x84E42DC VA: 0x84E42DC
	|-NativeArray.ReadOnly<BoneWeight1>.get_Item
	|
	|-RVA: 0x84E4708 Offset: 0x84E4708 VA: 0x84E4708
	|-NativeArray.ReadOnly<BoneWeight2>.get_Item
	|
	|-RVA: 0x84E4B80 Offset: 0x84E4B80 VA: 0x84E4B80
	|-NativeArray.ReadOnly<byte>.get_Item
	|
	|-RVA: 0x84E4FD0 Offset: 0x84E4FD0 VA: 0x84E4FD0
	|-NativeArray.ReadOnly<Color32>.get_Item
	|
	|-RVA: 0x84E5420 Offset: 0x84E5420 VA: 0x84E5420
	|-NativeArray.ReadOnly<ContactPairHeader>.get_Item
	|
	|-RVA: 0x84E5890 Offset: 0x84E5890 VA: 0x84E5890
	|-NativeArray.ReadOnly<CullingSplit>.get_Item
	|
	|-RVA: 0x84E5D18 Offset: 0x84E5D18 VA: 0x84E5D18
	|-NativeArray.ReadOnly<int>.get_Item
	|
	|-RVA: 0x84E6168 Offset: 0x84E6168 VA: 0x84E6168
	|-NativeArray.ReadOnly<LightDataGI>.get_Item
	|
	|-RVA: 0x84E65F0 Offset: 0x84E65F0 VA: 0x84E65F0
	|-NativeArray.ReadOnly<Matrix4x4>.get_Item
	|
	|-RVA: 0x84E6A60 Offset: 0x84E6A60 VA: 0x84E6A60
	|-NativeArray.ReadOnly<ModifiableContactPair>.get_Item
	|
	|-RVA: 0x84E6EC4 Offset: 0x84E6EC4 VA: 0x84E6EC4
	|-NativeArray.ReadOnly<Plane>.get_Item
	|
	|-RVA: 0x84E734C Offset: 0x84E734C VA: 0x84E734C
	|-NativeArray.ReadOnly<Quaternion>.get_Item
	|
	|-RVA: 0x84E77D4 Offset: 0x84E77D4 VA: 0x84E77D4
	|-NativeArray.ReadOnly<ushort>.get_Item
	|
	|-RVA: 0x84E7C24 Offset: 0x84E7C24 VA: 0x84E7C24
	|-NativeArray.ReadOnly<Vector2>.get_Item
	|
	|-RVA: 0x84E8060 Offset: 0x84E8060 VA: 0x84E8060
	|-NativeArray.ReadOnly<Vector3>.get_Item
	|
	|-RVA: 0x84E846C Offset: 0x84E846C VA: 0x84E846C
	|-NativeArray.ReadOnly<Vector4>.get_Item
	|
	|-RVA: 0x84E88F4 Offset: 0x84E88F4 VA: 0x84E88F4
	|-NativeArray.ReadOnly<VertexAttributeDescriptor>.get_Item
	|
	|-RVA: 0x84E8D6C Offset: 0x84E8D6C VA: 0x84E8D6C
	|-NativeArray.ReadOnly<__Il2CppFullySharedGenericStructType>.get_Item
	|
	|-RVA: 0x84E9344 Offset: 0x84E9344 VA: 0x84E9344
	|-NativeArray.ReadOnly<ParticleSystem.Particle>.get_Item
	|
	|-RVA: 0x84E9830 Offset: 0x84E9830 VA: 0x84E9830
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertex>.get_Item
	|
	|-RVA: 0x84E9CA0 Offset: 0x84E9CA0 VA: 0x84E9CA0
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertexNoTangent>.get_Item
	*/

	// RVA: -1 Offset: -1
	public NativeArray.ReadOnly.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84E3B4C Offset: 0x84E3B4C VA: 0x84E3B4C
	|-NativeArray.ReadOnly<BatchCullingOutputDrawCommands>.GetEnumerator
	|
	|-RVA: 0x84E3F78 Offset: 0x84E3F78 VA: 0x84E3F78
	|-NativeArray.ReadOnly<BoneWeight>.GetEnumerator
	|
	|-RVA: 0x84E43AC Offset: 0x84E43AC VA: 0x84E43AC
	|-NativeArray.ReadOnly<BoneWeight1>.GetEnumerator
	|
	|-RVA: 0x84E47E8 Offset: 0x84E47E8 VA: 0x84E47E8
	|-NativeArray.ReadOnly<BoneWeight2>.GetEnumerator
	|
	|-RVA: 0x84E4C50 Offset: 0x84E4C50 VA: 0x84E4C50
	|-NativeArray.ReadOnly<byte>.GetEnumerator
	|
	|-RVA: 0x84E50A0 Offset: 0x84E50A0 VA: 0x84E50A0
	|-NativeArray.ReadOnly<Color32>.GetEnumerator
	|
	|-RVA: 0x84E54F8 Offset: 0x84E54F8 VA: 0x84E54F8
	|-NativeArray.ReadOnly<ContactPairHeader>.GetEnumerator
	|
	|-RVA: 0x84E5978 Offset: 0x84E5978 VA: 0x84E5978
	|-NativeArray.ReadOnly<CullingSplit>.GetEnumerator
	|
	|-RVA: 0x84E5DE8 Offset: 0x84E5DE8 VA: 0x84E5DE8
	|-NativeArray.ReadOnly<int>.GetEnumerator
	|
	|-RVA: 0x84E6250 Offset: 0x84E6250 VA: 0x84E6250
	|-NativeArray.ReadOnly<LightDataGI>.GetEnumerator
	|
	|-RVA: 0x84E66C8 Offset: 0x84E66C8 VA: 0x84E66C8
	|-NativeArray.ReadOnly<Matrix4x4>.GetEnumerator
	|
	|-RVA: 0x84E6B58 Offset: 0x84E6B58 VA: 0x84E6B58
	|-NativeArray.ReadOnly<ModifiableContactPair>.GetEnumerator
	|
	|-RVA: 0x84E6FB4 Offset: 0x84E6FB4 VA: 0x84E6FB4
	|-NativeArray.ReadOnly<Plane>.GetEnumerator
	|
	|-RVA: 0x84E743C Offset: 0x84E743C VA: 0x84E743C
	|-NativeArray.ReadOnly<Quaternion>.GetEnumerator
	|
	|-RVA: 0x84E78A4 Offset: 0x84E78A4 VA: 0x84E78A4
	|-NativeArray.ReadOnly<ushort>.GetEnumerator
	|
	|-RVA: 0x84E7D04 Offset: 0x84E7D04 VA: 0x84E7D04
	|-NativeArray.ReadOnly<Vector2>.GetEnumerator
	|
	|-RVA: 0x84E8110 Offset: 0x84E8110 VA: 0x84E8110
	|-NativeArray.ReadOnly<Vector3>.GetEnumerator
	|
	|-RVA: 0x84E855C Offset: 0x84E855C VA: 0x84E855C
	|-NativeArray.ReadOnly<Vector4>.GetEnumerator
	|
	|-RVA: 0x84E89D4 Offset: 0x84E89D4 VA: 0x84E89D4
	|-NativeArray.ReadOnly<VertexAttributeDescriptor>.GetEnumerator
	|
	|-RVA: 0x84E8EF8 Offset: 0x84E8EF8 VA: 0x84E8EF8
	|-NativeArray.ReadOnly<__Il2CppFullySharedGenericStructType>.GetEnumerator
	|
	|-RVA: 0x84E944C Offset: 0x84E944C VA: 0x84E944C
	|-NativeArray.ReadOnly<ParticleSystem.Particle>.GetEnumerator
	|
	|-RVA: 0x84E9908 Offset: 0x84E9908 VA: 0x84E9908
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertex>.GetEnumerator
	|
	|-RVA: 0x84E9D78 Offset: 0x84E9D78 VA: 0x84E9D78
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertexNoTangent>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84E3C60 Offset: 0x84E3C60 VA: 0x84E3C60
	|-NativeArray.ReadOnly<BatchCullingOutputDrawCommands>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E408C Offset: 0x84E408C VA: 0x84E408C
	|-NativeArray.ReadOnly<BoneWeight>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E4488 Offset: 0x84E4488 VA: 0x84E4488
	|-NativeArray.ReadOnly<BoneWeight1>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E48E0 Offset: 0x84E48E0 VA: 0x84E48E0
	|-NativeArray.ReadOnly<BoneWeight2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E4D40 Offset: 0x84E4D40 VA: 0x84E4D40
	|-NativeArray.ReadOnly<byte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E5190 Offset: 0x84E5190 VA: 0x84E5190
	|-NativeArray.ReadOnly<Color32>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E55F0 Offset: 0x84E55F0 VA: 0x84E55F0
	|-NativeArray.ReadOnly<ContactPairHeader>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E5AD0 Offset: 0x84E5AD0 VA: 0x84E5AD0
	|-NativeArray.ReadOnly<CullingSplit>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E5ED8 Offset: 0x84E5ED8 VA: 0x84E5ED8
	|-NativeArray.ReadOnly<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E63A8 Offset: 0x84E63A8 VA: 0x84E63A8
	|-NativeArray.ReadOnly<LightDataGI>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E67F8 Offset: 0x84E67F8 VA: 0x84E67F8
	|-NativeArray.ReadOnly<Matrix4x4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E6C94 Offset: 0x84E6C94 VA: 0x84E6C94
	|-NativeArray.ReadOnly<ModifiableContactPair>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E70AC Offset: 0x84E70AC VA: 0x84E70AC
	|-NativeArray.ReadOnly<Plane>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E7534 Offset: 0x84E7534 VA: 0x84E7534
	|-NativeArray.ReadOnly<Quaternion>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E7994 Offset: 0x84E7994 VA: 0x84E7994
	|-NativeArray.ReadOnly<ushort>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E7DE0 Offset: 0x84E7DE0 VA: 0x84E7DE0
	|-NativeArray.ReadOnly<Vector2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E81EC Offset: 0x84E81EC VA: 0x84E81EC
	|-NativeArray.ReadOnly<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E8654 Offset: 0x84E8654 VA: 0x84E8654
	|-NativeArray.ReadOnly<Vector4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E8ACC Offset: 0x84E8ACC VA: 0x84E8ACC
	|-NativeArray.ReadOnly<VertexAttributeDescriptor>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E9004 Offset: 0x84E9004 VA: 0x84E9004
	|-NativeArray.ReadOnly<__Il2CppFullySharedGenericStructType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E95D0 Offset: 0x84E95D0 VA: 0x84E95D0
	|-NativeArray.ReadOnly<ParticleSystem.Particle>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E9A00 Offset: 0x84E9A00 VA: 0x84E9A00
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertex>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x84E9E70 Offset: 0x84E9E70 VA: 0x84E9E70
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertexNoTangent>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84E3D74 Offset: 0x84E3D74 VA: 0x84E3D74
	|-NativeArray.ReadOnly<BatchCullingOutputDrawCommands>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E41A0 Offset: 0x84E41A0 VA: 0x84E41A0
	|-NativeArray.ReadOnly<BoneWeight>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E45B4 Offset: 0x84E45B4 VA: 0x84E45B4
	|-NativeArray.ReadOnly<BoneWeight1>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E4A1C Offset: 0x84E4A1C VA: 0x84E4A1C
	|-NativeArray.ReadOnly<BoneWeight2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E4E74 Offset: 0x84E4E74 VA: 0x84E4E74
	|-NativeArray.ReadOnly<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E52C4 Offset: 0x84E52C4 VA: 0x84E52C4
	|-NativeArray.ReadOnly<Color32>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E572C Offset: 0x84E572C VA: 0x84E572C
	|-NativeArray.ReadOnly<ContactPairHeader>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E5BE0 Offset: 0x84E5BE0 VA: 0x84E5BE0
	|-NativeArray.ReadOnly<CullingSplit>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E600C Offset: 0x84E600C VA: 0x84E600C
	|-NativeArray.ReadOnly<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E64B8 Offset: 0x84E64B8 VA: 0x84E64B8
	|-NativeArray.ReadOnly<LightDataGI>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E6918 Offset: 0x84E6918 VA: 0x84E6918
	|-NativeArray.ReadOnly<Matrix4x4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E6D98 Offset: 0x84E6D98 VA: 0x84E6D98
	|-NativeArray.ReadOnly<ModifiableContactPair>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E71E8 Offset: 0x84E71E8 VA: 0x84E71E8
	|-NativeArray.ReadOnly<Plane>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E7670 Offset: 0x84E7670 VA: 0x84E7670
	|-NativeArray.ReadOnly<Quaternion>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E7AC8 Offset: 0x84E7AC8 VA: 0x84E7AC8
	|-NativeArray.ReadOnly<ushort>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E7F0C Offset: 0x84E7F0C VA: 0x84E7F0C
	|-NativeArray.ReadOnly<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E8318 Offset: 0x84E8318 VA: 0x84E8318
	|-NativeArray.ReadOnly<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E8790 Offset: 0x84E8790 VA: 0x84E8790
	|-NativeArray.ReadOnly<Vector4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E8C08 Offset: 0x84E8C08 VA: 0x84E8C08
	|-NativeArray.ReadOnly<VertexAttributeDescriptor>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E9190 Offset: 0x84E9190 VA: 0x84E9190
	|-NativeArray.ReadOnly<__Il2CppFullySharedGenericStructType>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E96EC Offset: 0x84E96EC VA: 0x84E96EC
	|-NativeArray.ReadOnly<ParticleSystem.Particle>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E9B3C Offset: 0x84E9B3C VA: 0x84E9B3C
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertex>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84E9FAC Offset: 0x84E9FAC VA: 0x84E9FAC
	|-NativeArray.ReadOnly<SkinnedMeshCombiner.HotVertexNoTangent>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[ExcludeFromDocs]
public struct Enumerator<T> : IEnumerator<T>, IEnumerator, IDisposable // TypeDefIndex: 42172
{

	// Fields
	private NativeArray.ReadOnly<T> m_Array; // 0x0
	private int m_Index; // 0x0
	private T value; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(in NativeArray.ReadOnly<T> array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD56C Offset: 0x7EDD56C VA: 0x7EDD56C
	|-NativeArray.ReadOnly.Enumerator<BatchCullingOutputDrawCommands>..ctor
	|
	|-RVA: 0x7EDDFB8 Offset: 0x7EDDFB8 VA: 0x7EDDFB8
	|-NativeArray.ReadOnly.Enumerator<BoneWeight>..ctor
	|
	|-RVA: 0x7EDE570 Offset: 0x7EDE570 VA: 0x7EDE570
	|-NativeArray.ReadOnly.Enumerator<BoneWeight1>..ctor
	|
	|-RVA: 0x7EDEB20 Offset: 0x7EDEB20 VA: 0x7EDEB20
	|-NativeArray.ReadOnly.Enumerator<BoneWeight2>..ctor
	|
	|-RVA: 0x7EE0FA8 Offset: 0x7EE0FA8 VA: 0x7EE0FA8
	|-NativeArray.ReadOnly.Enumerator<byte>..ctor
	|
	|-RVA: 0x7EE2AC8 Offset: 0x7EE2AC8 VA: 0x7EE2AC8
	|-NativeArray.ReadOnly.Enumerator<Color32>..ctor
	|
	|-RVA: 0x7EE395C Offset: 0x7EE395C VA: 0x7EE395C
	|-NativeArray.ReadOnly.Enumerator<ContactPairHeader>..ctor
	|
	|-RVA: 0x7EE3FC8 Offset: 0x7EE3FC8 VA: 0x7EE3FC8
	|-NativeArray.ReadOnly.Enumerator<CullingSplit>..ctor
	|
	|-RVA: 0x7EE83C8 Offset: 0x7EE83C8 VA: 0x7EE83C8
	|-NativeArray.ReadOnly.Enumerator<int>..ctor
	|
	|-RVA: 0x7EEB010 Offset: 0x7EEB010 VA: 0x7EEB010
	|-NativeArray.ReadOnly.Enumerator<LightDataGI>..ctor
	|
	|-RVA: 0x7EEBAF0 Offset: 0x7EEBAF0 VA: 0x7EEBAF0
	|-NativeArray.ReadOnly.Enumerator<Matrix4x4>..ctor
	|
	|-RVA: 0x7EEC1B0 Offset: 0x7EEC1B0 VA: 0x7EEC1B0
	|-NativeArray.ReadOnly.Enumerator<ModifiableContactPair>..ctor
	|
	|-RVA: 0x7EEEF68 Offset: 0x7EEEF68 VA: 0x7EEEF68
	|-NativeArray.ReadOnly.Enumerator<Plane>..ctor
	|
	|-RVA: 0x7EF0A30 Offset: 0x7EF0A30 VA: 0x7EF0A30
	|-NativeArray.ReadOnly.Enumerator<Quaternion>..ctor
	|
	|-RVA: 0x7EF6B80 Offset: 0x7EF6B80 VA: 0x7EF6B80
	|-NativeArray.ReadOnly.Enumerator<ushort>..ctor
	|
	|-RVA: 0x7EFA18C Offset: 0x7EFA18C VA: 0x7EFA18C
	|-NativeArray.ReadOnly.Enumerator<Vector2>..ctor
	|
	|-RVA: 0x7EFBC1C Offset: 0x7EFBC1C VA: 0x7EFBC1C
	|-NativeArray.ReadOnly.Enumerator<Vector3>..ctor
	|
	|-RVA: 0x7EFC5F0 Offset: 0x7EFC5F0 VA: 0x7EFC5F0
	|-NativeArray.ReadOnly.Enumerator<Vector4>..ctor
	|
	|-RVA: 0x7EFCFC4 Offset: 0x7EFCFC4 VA: 0x7EFCFC4
	|-NativeArray.ReadOnly.Enumerator<VertexAttributeDescriptor>..ctor
	|
	|-RVA: 0x7EFE028 Offset: 0x7EFE028 VA: 0x7EFE028
	|-NativeArray.ReadOnly.Enumerator<__Il2CppFullySharedGenericStructType>..ctor
	|
	|-RVA: 0x7F0C17C Offset: 0x7F0C17C VA: 0x7F0C17C
	|-NativeArray.ReadOnly.Enumerator<ParticleSystem.Particle>..ctor
	|
	|-RVA: 0x7F0D4D0 Offset: 0x7F0D4D0 VA: 0x7F0D4D0
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertex>..ctor
	|
	|-RVA: 0x7F0DAB4 Offset: 0x7F0DAB4 VA: 0x7F0DAB4
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD5BC Offset: 0x7EDD5BC VA: 0x7EDD5BC
	|-NativeArray.ReadOnly.Enumerator<BatchCullingOutputDrawCommands>.Dispose
	|
	|-RVA: 0x7EDDFF8 Offset: 0x7EDDFF8 VA: 0x7EDDFF8
	|-NativeArray.ReadOnly.Enumerator<BoneWeight>.Dispose
	|
	|-RVA: 0x7EDE5A0 Offset: 0x7EDE5A0 VA: 0x7EDE5A0
	|-NativeArray.ReadOnly.Enumerator<BoneWeight1>.Dispose
	|
	|-RVA: 0x7EDEB58 Offset: 0x7EDEB58 VA: 0x7EDEB58
	|-NativeArray.ReadOnly.Enumerator<BoneWeight2>.Dispose
	|
	|-RVA: 0x7EE0FD8 Offset: 0x7EE0FD8 VA: 0x7EE0FD8
	|-NativeArray.ReadOnly.Enumerator<byte>.Dispose
	|
	|-RVA: 0x7EE2AF0 Offset: 0x7EE2AF0 VA: 0x7EE2AF0
	|-NativeArray.ReadOnly.Enumerator<Color32>.Dispose
	|
	|-RVA: 0x7EE39A4 Offset: 0x7EE39A4 VA: 0x7EE39A4
	|-NativeArray.ReadOnly.Enumerator<ContactPairHeader>.Dispose
	|
	|-RVA: 0x7EE4028 Offset: 0x7EE4028 VA: 0x7EE4028
	|-NativeArray.ReadOnly.Enumerator<CullingSplit>.Dispose
	|
	|-RVA: 0x7EE83F0 Offset: 0x7EE83F0 VA: 0x7EE83F0
	|-NativeArray.ReadOnly.Enumerator<int>.Dispose
	|
	|-RVA: 0x7EEB070 Offset: 0x7EEB070 VA: 0x7EEB070
	|-NativeArray.ReadOnly.Enumerator<LightDataGI>.Dispose
	|
	|-RVA: 0x7EEBB40 Offset: 0x7EEBB40 VA: 0x7EEBB40
	|-NativeArray.ReadOnly.Enumerator<Matrix4x4>.Dispose
	|
	|-RVA: 0x7EEC218 Offset: 0x7EEC218 VA: 0x7EEC218
	|-NativeArray.ReadOnly.Enumerator<ModifiableContactPair>.Dispose
	|
	|-RVA: 0x7EEEFA0 Offset: 0x7EEEFA0 VA: 0x7EEEFA0
	|-NativeArray.ReadOnly.Enumerator<Plane>.Dispose
	|
	|-RVA: 0x7EF0A68 Offset: 0x7EF0A68 VA: 0x7EF0A68
	|-NativeArray.ReadOnly.Enumerator<Quaternion>.Dispose
	|
	|-RVA: 0x7EF6BB0 Offset: 0x7EF6BB0 VA: 0x7EF6BB0
	|-NativeArray.ReadOnly.Enumerator<ushort>.Dispose
	|
	|-RVA: 0x7EFA1BC Offset: 0x7EFA1BC VA: 0x7EFA1BC
	|-NativeArray.ReadOnly.Enumerator<Vector2>.Dispose
	|
	|-RVA: 0x7EFBC54 Offset: 0x7EFBC54 VA: 0x7EFBC54
	|-NativeArray.ReadOnly.Enumerator<Vector3>.Dispose
	|
	|-RVA: 0x7EFC628 Offset: 0x7EFC628 VA: 0x7EFC628
	|-NativeArray.ReadOnly.Enumerator<Vector4>.Dispose
	|
	|-RVA: 0x7EFCFFC Offset: 0x7EFCFFC VA: 0x7EFCFFC
	|-NativeArray.ReadOnly.Enumerator<VertexAttributeDescriptor>.Dispose
	|
	|-RVA: 0x7EFE1D8 Offset: 0x7EFE1D8 VA: 0x7EFE1D8
	|-NativeArray.ReadOnly.Enumerator<__Il2CppFullySharedGenericStructType>.Dispose
	|
	|-RVA: 0x7F0C1F4 Offset: 0x7F0C1F4 VA: 0x7F0C1F4
	|-NativeArray.ReadOnly.Enumerator<ParticleSystem.Particle>.Dispose
	|
	|-RVA: 0x7F0D518 Offset: 0x7F0D518 VA: 0x7F0D518
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertex>.Dispose
	|
	|-RVA: 0x7F0DAF4 Offset: 0x7F0DAF4 VA: 0x7F0DAF4
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD5C4 Offset: 0x7EDD5C4 VA: 0x7EDD5C4
	|-NativeArray.ReadOnly.Enumerator<BatchCullingOutputDrawCommands>.MoveNext
	|
	|-RVA: 0x7EDE000 Offset: 0x7EDE000 VA: 0x7EDE000
	|-NativeArray.ReadOnly.Enumerator<BoneWeight>.MoveNext
	|
	|-RVA: 0x7EDE5A8 Offset: 0x7EDE5A8 VA: 0x7EDE5A8
	|-NativeArray.ReadOnly.Enumerator<BoneWeight1>.MoveNext
	|
	|-RVA: 0x7EDEB60 Offset: 0x7EDEB60 VA: 0x7EDEB60
	|-NativeArray.ReadOnly.Enumerator<BoneWeight2>.MoveNext
	|
	|-RVA: 0x7EE0FE0 Offset: 0x7EE0FE0 VA: 0x7EE0FE0
	|-NativeArray.ReadOnly.Enumerator<byte>.MoveNext
	|
	|-RVA: 0x7EE2AF8 Offset: 0x7EE2AF8 VA: 0x7EE2AF8
	|-NativeArray.ReadOnly.Enumerator<Color32>.MoveNext
	|
	|-RVA: 0x7EE39AC Offset: 0x7EE39AC VA: 0x7EE39AC
	|-NativeArray.ReadOnly.Enumerator<ContactPairHeader>.MoveNext
	|
	|-RVA: 0x7EE4030 Offset: 0x7EE4030 VA: 0x7EE4030
	|-NativeArray.ReadOnly.Enumerator<CullingSplit>.MoveNext
	|
	|-RVA: 0x7EE83F8 Offset: 0x7EE83F8 VA: 0x7EE83F8
	|-NativeArray.ReadOnly.Enumerator<int>.MoveNext
	|
	|-RVA: 0x7EEB078 Offset: 0x7EEB078 VA: 0x7EEB078
	|-NativeArray.ReadOnly.Enumerator<LightDataGI>.MoveNext
	|
	|-RVA: 0x7EEBB48 Offset: 0x7EEBB48 VA: 0x7EEBB48
	|-NativeArray.ReadOnly.Enumerator<Matrix4x4>.MoveNext
	|
	|-RVA: 0x7EEC220 Offset: 0x7EEC220 VA: 0x7EEC220
	|-NativeArray.ReadOnly.Enumerator<ModifiableContactPair>.MoveNext
	|
	|-RVA: 0x7EEEFA8 Offset: 0x7EEEFA8 VA: 0x7EEEFA8
	|-NativeArray.ReadOnly.Enumerator<Plane>.MoveNext
	|
	|-RVA: 0x7EF0A70 Offset: 0x7EF0A70 VA: 0x7EF0A70
	|-NativeArray.ReadOnly.Enumerator<Quaternion>.MoveNext
	|
	|-RVA: 0x7EF6BB8 Offset: 0x7EF6BB8 VA: 0x7EF6BB8
	|-NativeArray.ReadOnly.Enumerator<ushort>.MoveNext
	|
	|-RVA: 0x7EFA1C4 Offset: 0x7EFA1C4 VA: 0x7EFA1C4
	|-NativeArray.ReadOnly.Enumerator<Vector2>.MoveNext
	|
	|-RVA: 0x7EFBC5C Offset: 0x7EFBC5C VA: 0x7EFBC5C
	|-NativeArray.ReadOnly.Enumerator<Vector3>.MoveNext
	|
	|-RVA: 0x7EFC630 Offset: 0x7EFC630 VA: 0x7EFC630
	|-NativeArray.ReadOnly.Enumerator<Vector4>.MoveNext
	|
	|-RVA: 0x7EFD004 Offset: 0x7EFD004 VA: 0x7EFD004
	|-NativeArray.ReadOnly.Enumerator<VertexAttributeDescriptor>.MoveNext
	|
	|-RVA: 0x7EFE1E0 Offset: 0x7EFE1E0 VA: 0x7EFE1E0
	|-NativeArray.ReadOnly.Enumerator<__Il2CppFullySharedGenericStructType>.MoveNext
	|
	|-RVA: 0x7F0C1FC Offset: 0x7F0C1FC VA: 0x7F0C1FC
	|-NativeArray.ReadOnly.Enumerator<ParticleSystem.Particle>.MoveNext
	|
	|-RVA: 0x7F0D520 Offset: 0x7F0D520 VA: 0x7F0D520
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertex>.MoveNext
	|
	|-RVA: 0x7F0DAFC Offset: 0x7F0DAFC VA: 0x7F0DAFC
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD714 Offset: 0x7EDD714 VA: 0x7EDD714
	|-NativeArray.ReadOnly.Enumerator<BatchCullingOutputDrawCommands>.Reset
	|
	|-RVA: 0x7EDE120 Offset: 0x7EDE120 VA: 0x7EDE120
	|-NativeArray.ReadOnly.Enumerator<BoneWeight>.Reset
	|
	|-RVA: 0x7EDE6D0 Offset: 0x7EDE6D0 VA: 0x7EDE6D0
	|-NativeArray.ReadOnly.Enumerator<BoneWeight1>.Reset
	|
	|-RVA: 0x7EDEC90 Offset: 0x7EDEC90 VA: 0x7EDEC90
	|-NativeArray.ReadOnly.Enumerator<BoneWeight2>.Reset
	|
	|-RVA: 0x7EE1108 Offset: 0x7EE1108 VA: 0x7EE1108
	|-NativeArray.ReadOnly.Enumerator<byte>.Reset
	|
	|-RVA: 0x7EE2C20 Offset: 0x7EE2C20 VA: 0x7EE2C20
	|-NativeArray.ReadOnly.Enumerator<Color32>.Reset
	|
	|-RVA: 0x7EE3AE4 Offset: 0x7EE3AE4 VA: 0x7EE3AE4
	|-NativeArray.ReadOnly.Enumerator<ContactPairHeader>.Reset
	|
	|-RVA: 0x7EE41A0 Offset: 0x7EE41A0 VA: 0x7EE41A0
	|-NativeArray.ReadOnly.Enumerator<CullingSplit>.Reset
	|
	|-RVA: 0x7EE8520 Offset: 0x7EE8520 VA: 0x7EE8520
	|-NativeArray.ReadOnly.Enumerator<int>.Reset
	|
	|-RVA: 0x7EEB1E8 Offset: 0x7EEB1E8 VA: 0x7EEB1E8
	|-NativeArray.ReadOnly.Enumerator<LightDataGI>.Reset
	|
	|-RVA: 0x7EEBC90 Offset: 0x7EEBC90 VA: 0x7EEBC90
	|-NativeArray.ReadOnly.Enumerator<Matrix4x4>.Reset
	|
	|-RVA: 0x7EEC398 Offset: 0x7EEC398 VA: 0x7EEC398
	|-NativeArray.ReadOnly.Enumerator<ModifiableContactPair>.Reset
	|
	|-RVA: 0x7EEF0D8 Offset: 0x7EEF0D8 VA: 0x7EEF0D8
	|-NativeArray.ReadOnly.Enumerator<Plane>.Reset
	|
	|-RVA: 0x7EF0BA0 Offset: 0x7EF0BA0 VA: 0x7EF0BA0
	|-NativeArray.ReadOnly.Enumerator<Quaternion>.Reset
	|
	|-RVA: 0x7EF6CE0 Offset: 0x7EF6CE0 VA: 0x7EF6CE0
	|-NativeArray.ReadOnly.Enumerator<ushort>.Reset
	|
	|-RVA: 0x7EFA2EC Offset: 0x7EFA2EC VA: 0x7EFA2EC
	|-NativeArray.ReadOnly.Enumerator<Vector2>.Reset
	|
	|-RVA: 0x7EFBDAC Offset: 0x7EFBDAC VA: 0x7EFBDAC
	|-NativeArray.ReadOnly.Enumerator<Vector3>.Reset
	|
	|-RVA: 0x7EFC760 Offset: 0x7EFC760 VA: 0x7EFC760
	|-NativeArray.ReadOnly.Enumerator<Vector4>.Reset
	|
	|-RVA: 0x7EFD134 Offset: 0x7EFD134 VA: 0x7EFD134
	|-NativeArray.ReadOnly.Enumerator<VertexAttributeDescriptor>.Reset
	|
	|-RVA: 0x7EFE5A0 Offset: 0x7EFE5A0 VA: 0x7EFE5A0
	|-NativeArray.ReadOnly.Enumerator<__Il2CppFullySharedGenericStructType>.Reset
	|
	|-RVA: 0x7F0C384 Offset: 0x7F0C384 VA: 0x7F0C384
	|-NativeArray.ReadOnly.Enumerator<ParticleSystem.Particle>.Reset
	|
	|-RVA: 0x7F0D658 Offset: 0x7F0D658 VA: 0x7F0D658
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertex>.Reset
	|
	|-RVA: 0x7F0DC54 Offset: 0x7F0DC54 VA: 0x7F0DC54
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD72C Offset: 0x7EDD72C VA: 0x7EDD72C
	|-NativeArray.ReadOnly.Enumerator<BatchCullingOutputDrawCommands>.get_Current
	|
	|-RVA: 0x7EDE138 Offset: 0x7EDE138 VA: 0x7EDE138
	|-NativeArray.ReadOnly.Enumerator<BoneWeight>.get_Current
	|
	|-RVA: 0x7EDE6E8 Offset: 0x7EDE6E8 VA: 0x7EDE6E8
	|-NativeArray.ReadOnly.Enumerator<BoneWeight1>.get_Current
	|
	|-RVA: 0x7EDECA8 Offset: 0x7EDECA8 VA: 0x7EDECA8
	|-NativeArray.ReadOnly.Enumerator<BoneWeight2>.get_Current
	|
	|-RVA: 0x7EE1120 Offset: 0x7EE1120 VA: 0x7EE1120
	|-NativeArray.ReadOnly.Enumerator<byte>.get_Current
	|
	|-RVA: 0x7EE2C38 Offset: 0x7EE2C38 VA: 0x7EE2C38
	|-NativeArray.ReadOnly.Enumerator<Color32>.get_Current
	|
	|-RVA: 0x7EE3AFC Offset: 0x7EE3AFC VA: 0x7EE3AFC
	|-NativeArray.ReadOnly.Enumerator<ContactPairHeader>.get_Current
	|
	|-RVA: 0x7EE41B8 Offset: 0x7EE41B8 VA: 0x7EE41B8
	|-NativeArray.ReadOnly.Enumerator<CullingSplit>.get_Current
	|
	|-RVA: 0x7EE8538 Offset: 0x7EE8538 VA: 0x7EE8538
	|-NativeArray.ReadOnly.Enumerator<int>.get_Current
	|
	|-RVA: 0x7EEB200 Offset: 0x7EEB200 VA: 0x7EEB200
	|-NativeArray.ReadOnly.Enumerator<LightDataGI>.get_Current
	|
	|-RVA: 0x7EEBCA8 Offset: 0x7EEBCA8 VA: 0x7EEBCA8
	|-NativeArray.ReadOnly.Enumerator<Matrix4x4>.get_Current
	|
	|-RVA: 0x7EEC3B0 Offset: 0x7EEC3B0 VA: 0x7EEC3B0
	|-NativeArray.ReadOnly.Enumerator<ModifiableContactPair>.get_Current
	|
	|-RVA: 0x7EEF0F0 Offset: 0x7EEF0F0 VA: 0x7EEF0F0
	|-NativeArray.ReadOnly.Enumerator<Plane>.get_Current
	|
	|-RVA: 0x7EF0BB8 Offset: 0x7EF0BB8 VA: 0x7EF0BB8
	|-NativeArray.ReadOnly.Enumerator<Quaternion>.get_Current
	|
	|-RVA: 0x7EF6CF8 Offset: 0x7EF6CF8 VA: 0x7EF6CF8
	|-NativeArray.ReadOnly.Enumerator<ushort>.get_Current
	|
	|-RVA: 0x7EFA304 Offset: 0x7EFA304 VA: 0x7EFA304
	|-NativeArray.ReadOnly.Enumerator<Vector2>.get_Current
	|
	|-RVA: 0x7EFBDC4 Offset: 0x7EFBDC4 VA: 0x7EFBDC4
	|-NativeArray.ReadOnly.Enumerator<Vector3>.get_Current
	|
	|-RVA: 0x7EFC778 Offset: 0x7EFC778 VA: 0x7EFC778
	|-NativeArray.ReadOnly.Enumerator<Vector4>.get_Current
	|
	|-RVA: 0x7EFD14C Offset: 0x7EFD14C VA: 0x7EFD14C
	|-NativeArray.ReadOnly.Enumerator<VertexAttributeDescriptor>.get_Current
	|
	|-RVA: 0x7EFE698 Offset: 0x7EFE698 VA: 0x7EFE698
	|-NativeArray.ReadOnly.Enumerator<__Il2CppFullySharedGenericStructType>.get_Current
	|
	|-RVA: 0x7F0C39C Offset: 0x7F0C39C VA: 0x7F0C39C
	|-NativeArray.ReadOnly.Enumerator<ParticleSystem.Particle>.get_Current
	|
	|-RVA: 0x7F0D670 Offset: 0x7F0D670 VA: 0x7F0D670
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertex>.get_Current
	|
	|-RVA: 0x7F0DC6C Offset: 0x7F0DC6C VA: 0x7F0DC6C
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDD76C Offset: 0x7EDD76C VA: 0x7EDD76C
	|-NativeArray.ReadOnly.Enumerator<BatchCullingOutputDrawCommands>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDE158 Offset: 0x7EDE158 VA: 0x7EDE158
	|-NativeArray.ReadOnly.Enumerator<BoneWeight>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDE6F8 Offset: 0x7EDE6F8 VA: 0x7EDE6F8
	|-NativeArray.ReadOnly.Enumerator<BoneWeight1>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EDECC8 Offset: 0x7EDECC8 VA: 0x7EDECC8
	|-NativeArray.ReadOnly.Enumerator<BoneWeight2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE1130 Offset: 0x7EE1130 VA: 0x7EE1130
	|-NativeArray.ReadOnly.Enumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE2C48 Offset: 0x7EE2C48 VA: 0x7EE2C48
	|-NativeArray.ReadOnly.Enumerator<Color32>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE3B2C Offset: 0x7EE3B2C VA: 0x7EE3B2C
	|-NativeArray.ReadOnly.Enumerator<ContactPairHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE4208 Offset: 0x7EE4208 VA: 0x7EE4208
	|-NativeArray.ReadOnly.Enumerator<CullingSplit>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE8548 Offset: 0x7EE8548 VA: 0x7EE8548
	|-NativeArray.ReadOnly.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEB250 Offset: 0x7EEB250 VA: 0x7EEB250
	|-NativeArray.ReadOnly.Enumerator<LightDataGI>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEBCE0 Offset: 0x7EEBCE0 VA: 0x7EEBCE0
	|-NativeArray.ReadOnly.Enumerator<Matrix4x4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEC410 Offset: 0x7EEC410 VA: 0x7EEC410
	|-NativeArray.ReadOnly.Enumerator<ModifiableContactPair>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEF108 Offset: 0x7EEF108 VA: 0x7EEF108
	|-NativeArray.ReadOnly.Enumerator<Plane>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF0BD0 Offset: 0x7EF0BD0 VA: 0x7EF0BD0
	|-NativeArray.ReadOnly.Enumerator<Quaternion>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF6D08 Offset: 0x7EF6D08 VA: 0x7EF6D08
	|-NativeArray.ReadOnly.Enumerator<ushort>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFA314 Offset: 0x7EFA314 VA: 0x7EFA314
	|-NativeArray.ReadOnly.Enumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFBDDC Offset: 0x7EFBDDC VA: 0x7EFBDDC
	|-NativeArray.ReadOnly.Enumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFC790 Offset: 0x7EFC790 VA: 0x7EFC790
	|-NativeArray.ReadOnly.Enumerator<Vector4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFD16C Offset: 0x7EFD16C VA: 0x7EFD16C
	|-NativeArray.ReadOnly.Enumerator<VertexAttributeDescriptor>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFE850 Offset: 0x7EFE850 VA: 0x7EFE850
	|-NativeArray.ReadOnly.Enumerator<__Il2CppFullySharedGenericStructType>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0C414 Offset: 0x7F0C414 VA: 0x7F0C414
	|-NativeArray.ReadOnly.Enumerator<ParticleSystem.Particle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0D6A0 Offset: 0x7F0D6A0 VA: 0x7F0D6A0
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertex>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F0DC94 Offset: 0x7F0DC94 VA: 0x7F0DC94
	|-NativeArray.ReadOnly.Enumerator<SkinnedMeshCombiner.HotVertexNoTangent>.System.Collections.IEnumerator.get_Current
	*/
}
