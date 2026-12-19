// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequireComponent]
[NativeHeader(nullReferenceDelegate = , SpawnPointList = , <>4__this = , , circles = , CannotTakeDamageGO = , <SlideGroupID>k__BackingField = , m_CachedTransform = , invalidCastDelegate = , UID = , m_Materials = , invalidCastDelegate = )]
public sealed class MeshFilter : Component // TypeDefIndex: 42294
{

	// Properties
	public Mesh sharedMesh { get; set; }
	public Mesh mesh { get; set; }

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D690E0 Offset: 0x8D690E0 VA: 0x8D690E0
	private void DontStripMeshFilter() { }

	// RVA: 0x8D690E4 Offset: 0x8D690E4 VA: 0x8D690E4
	public Mesh get_sharedMesh() { }

	// RVA: 0x8D69134 Offset: 0x8D69134 VA: 0x8D69134
	public void set_sharedMesh(Mesh value) { }

	[NativeName("GetInstantiatedMeshFromScript")]
	// RVA: 0x8D69198 Offset: 0x8D69198 VA: 0x8D69198
	public Mesh get_mesh() { }

	[NativeName("SetInstantiatedMesh")]
	// RVA: 0x8D691E8 Offset: 0x8D691E8 VA: 0x8D691E8
	public void set_mesh(Mesh value) { }
}
