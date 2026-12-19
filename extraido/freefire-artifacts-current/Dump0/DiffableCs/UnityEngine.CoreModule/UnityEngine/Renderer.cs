// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[RequireComponent]
[NativeHeader(nullReferenceDelegate = , SpawnPointList = , <>4__this = , , circles = , FadeLerpDistance = , nullReferenceDelegate = , m_Materials = , overflowDelegate = , invalidCastDelegate = , <Header>k__BackingField = , )]
public class Renderer : Component // TypeDefIndex: 42282
{

	// Properties
	public Bounds bounds { get; }
	public Bounds localBounds { get; set; }
	public bool enabled { get; set; }
	public bool isVisible { get; }
	public ShadowCastingMode shadowCastingMode { get; set; }
	public bool receiveShadows { get; set; }
	public bool forceRenderingOff { get; set; }
	public MotionVectorGenerationMode motionVectorGenerationMode { get; set; }
	public LightProbeUsage lightProbeUsage { get; set; }
	public ReflectionProbeUsage reflectionProbeUsage { get; set; }
	public string sortingLayerName { get; set; }
	public int sortingOrder { get; set; }
	public bool isPartOfStaticBatch { get; }
	public Matrix4x4 localToWorldMatrix { get; }
	public Transform probeAnchor { get; set; }
	public int lightmapIndex { get; set; }
	public Vector4 lightmapScaleOffset { get; set; }
	public Material[] materials { get; set; }
	public Material material { get; set; }
	public Material sharedMaterial { get; set; }
	public Material[] sharedMaterials { get; set; }

	// Methods

	[FreeFunction(Name = "RendererScripting::GetWorldBounds", HasExplicitThis = true)]
	// RVA: 0x8D5B598 Offset: 0x8D5B598 VA: 0x8D5B598
	public Bounds get_bounds() { }

	[FreeFunction(Name = "RendererScripting::GetLocalBounds", HasExplicitThis = true)]
	// RVA: 0x8D5B674 Offset: 0x8D5B674 VA: 0x8D5B674
	public Bounds get_localBounds() { }

	[NativeName("SetLocalAABB")]
	// RVA: 0x8D5B750 Offset: 0x8D5B750 VA: 0x8D5B750
	public void set_localBounds(Bounds value) { }

	[FreeFunction(Name = "RendererScripting::SetStaticLightmapST", HasExplicitThis = true)]
	// RVA: 0x8D5B818 Offset: 0x8D5B818 VA: 0x8D5B818
	private void SetStaticLightmapST(Vector4 st) { }

	[FreeFunction(Name = "RendererScripting::GetMaterial", HasExplicitThis = true)]
	// RVA: 0x8D5B8F0 Offset: 0x8D5B8F0 VA: 0x8D5B8F0
	private Material GetMaterial() { }

	[FreeFunction(Name = "RendererScripting::GetSharedMaterial", HasExplicitThis = true)]
	// RVA: 0x8D5B940 Offset: 0x8D5B940 VA: 0x8D5B940
	private Material GetSharedMaterial() { }

	[FreeFunction(Name = "RendererScripting::SetMaterial", HasExplicitThis = true)]
	// RVA: 0x8D5B990 Offset: 0x8D5B990 VA: 0x8D5B990
	private void SetMaterial(Material m) { }

	[FreeFunction(Name = "RendererScripting::GetMaterialArray", HasExplicitThis = true)]
	// RVA: 0x8D5B9F4 Offset: 0x8D5B9F4 VA: 0x8D5B9F4
	private Material[] GetMaterialArray() { }

	[FreeFunction(Name = "RendererScripting::GetMaterialArray", HasExplicitThis = true)]
	// RVA: 0x8D5BA44 Offset: 0x8D5BA44 VA: 0x8D5BA44
	private void CopyMaterialArray([Out] Material[] m) { }

	[FreeFunction(Name = "RendererScripting::GetSharedMaterialArray", HasExplicitThis = true)]
	// RVA: 0x8D5BAA8 Offset: 0x8D5BAA8 VA: 0x8D5BAA8
	private void CopySharedMaterialArray([Out] Material[] m) { }

	[FreeFunction(Name = "RendererScripting::SetMaterialArray", HasExplicitThis = true)]
	// RVA: 0x8D5BB0C Offset: 0x8D5BB0C VA: 0x8D5BB0C
	private void SetMaterialArray(Material[] m, int length) { }

	// RVA: 0x8D5BB78 Offset: 0x8D5BB78 VA: 0x8D5BB78
	private void SetMaterialArray(Material[] m) { }

	[FreeFunction(Name = "RendererScripting::SetPropertyBlock", HasExplicitThis = true)]
	// RVA: 0x8D5BBFC Offset: 0x8D5BBFC VA: 0x8D5BBFC
	internal void Internal_SetPropertyBlock(MaterialPropertyBlock properties) { }

	[FreeFunction(Name = "RendererScripting::GetPropertyBlock", HasExplicitThis = true)]
	// RVA: 0x8D5BC60 Offset: 0x8D5BC60 VA: 0x8D5BC60
	internal void Internal_GetPropertyBlock(MaterialPropertyBlock dest) { }

	[FreeFunction(Name = "RendererScripting::SetPropertyBlockMaterialIndex", HasExplicitThis = true)]
	// RVA: 0x8D5BCC4 Offset: 0x8D5BCC4 VA: 0x8D5BCC4
	internal void Internal_SetPropertyBlockMaterialIndex(MaterialPropertyBlock properties, int materialIndex) { }

	[FreeFunction(Name = "RendererScripting::GetPropertyBlockMaterialIndex", HasExplicitThis = true)]
	// RVA: 0x8D5BD30 Offset: 0x8D5BD30 VA: 0x8D5BD30
	internal void Internal_GetPropertyBlockMaterialIndex(MaterialPropertyBlock dest, int materialIndex) { }

	[FreeFunction(Name = "RendererScripting::HasPropertyBlock", HasExplicitThis = true)]
	// RVA: 0x8D5BD9C Offset: 0x8D5BD9C VA: 0x8D5BD9C
	public bool HasPropertyBlock() { }

	// RVA: 0x8D5BDEC Offset: 0x8D5BDEC VA: 0x8D5BDEC
	public void SetPropertyBlock(MaterialPropertyBlock properties) { }

	// RVA: 0x8D5BE50 Offset: 0x8D5BE50 VA: 0x8D5BE50
	public void SetPropertyBlock(MaterialPropertyBlock properties, int materialIndex) { }

	// RVA: 0x8D5BEBC Offset: 0x8D5BEBC VA: 0x8D5BEBC
	public void GetPropertyBlock(MaterialPropertyBlock properties) { }

	// RVA: 0x8D5BF20 Offset: 0x8D5BF20 VA: 0x8D5BF20
	public void GetPropertyBlock(MaterialPropertyBlock properties, int materialIndex) { }

	// RVA: 0x8D5BF8C Offset: 0x8D5BF8C VA: 0x8D5BF8C
	public bool get_enabled() { }

	// RVA: 0x8D5BFDC Offset: 0x8D5BFDC VA: 0x8D5BFDC
	public void set_enabled(bool value) { }

	[NativeName("IsVisibleInScene")]
	// RVA: 0x8D5C040 Offset: 0x8D5C040 VA: 0x8D5C040
	public bool get_isVisible() { }

	// RVA: 0x8D5C090 Offset: 0x8D5C090 VA: 0x8D5C090
	public ShadowCastingMode get_shadowCastingMode() { }

	// RVA: 0x8D5C0E0 Offset: 0x8D5C0E0 VA: 0x8D5C0E0
	public void set_shadowCastingMode(ShadowCastingMode value) { }

	// RVA: 0x8D5C144 Offset: 0x8D5C144 VA: 0x8D5C144
	public bool get_receiveShadows() { }

	// RVA: 0x8D5C194 Offset: 0x8D5C194 VA: 0x8D5C194
	public void set_receiveShadows(bool value) { }

	// RVA: 0x8D5C1F8 Offset: 0x8D5C1F8 VA: 0x8D5C1F8
	public bool get_forceRenderingOff() { }

	// RVA: 0x8D5C248 Offset: 0x8D5C248 VA: 0x8D5C248
	public void set_forceRenderingOff(bool value) { }

	// RVA: 0x8D5C2AC Offset: 0x8D5C2AC VA: 0x8D5C2AC
	public MotionVectorGenerationMode get_motionVectorGenerationMode() { }

	// RVA: 0x8D5C2FC Offset: 0x8D5C2FC VA: 0x8D5C2FC
	public void set_motionVectorGenerationMode(MotionVectorGenerationMode value) { }

	// RVA: 0x8D5C360 Offset: 0x8D5C360 VA: 0x8D5C360
	public LightProbeUsage get_lightProbeUsage() { }

	// RVA: 0x8D5C3B0 Offset: 0x8D5C3B0 VA: 0x8D5C3B0
	public void set_lightProbeUsage(LightProbeUsage value) { }

	// RVA: 0x8D5C414 Offset: 0x8D5C414 VA: 0x8D5C414
	public ReflectionProbeUsage get_reflectionProbeUsage() { }

	// RVA: 0x8D5C464 Offset: 0x8D5C464 VA: 0x8D5C464
	public void set_reflectionProbeUsage(ReflectionProbeUsage value) { }

	// RVA: 0x8D5C4C8 Offset: 0x8D5C4C8 VA: 0x8D5C4C8
	public string get_sortingLayerName() { }

	// RVA: 0x8D5C518 Offset: 0x8D5C518 VA: 0x8D5C518
	public void set_sortingLayerName(string value) { }

	// RVA: 0x8D5C57C Offset: 0x8D5C57C VA: 0x8D5C57C
	public int get_sortingOrder() { }

	// RVA: 0x8D5C5CC Offset: 0x8D5C5CC VA: 0x8D5C5CC
	public void set_sortingOrder(int value) { }

	[NativeName("IsPartOfStaticBatch")]
	// RVA: 0x8D5C630 Offset: 0x8D5C630 VA: 0x8D5C630
	public bool get_isPartOfStaticBatch() { }

	// RVA: 0x8D5C680 Offset: 0x8D5C680 VA: 0x8D5C680
	public Matrix4x4 get_localToWorldMatrix() { }

	// RVA: 0x8D5C760 Offset: 0x8D5C760 VA: 0x8D5C760
	public Transform get_probeAnchor() { }

	// RVA: 0x8D5C7B0 Offset: 0x8D5C7B0 VA: 0x8D5C7B0
	public void set_probeAnchor(Transform value) { }

	[NativeName("GetLightmapIndexInt")]
	// RVA: 0x8D5C814 Offset: 0x8D5C814 VA: 0x8D5C814
	private int GetLightmapIndex(LightmapType lt) { }

	[NativeName("SetLightmapIndexInt")]
	// RVA: 0x8D5C878 Offset: 0x8D5C878 VA: 0x8D5C878
	private void SetLightmapIndex(int index, LightmapType lt) { }

	[NativeName("GetLightmapST")]
	// RVA: 0x8D5C8E4 Offset: 0x8D5C8E4 VA: 0x8D5C8E4
	private Vector4 GetLightmapST(LightmapType lt) { }

	// RVA: 0x8D5C9C0 Offset: 0x8D5C9C0 VA: 0x8D5C9C0
	public int get_lightmapIndex() { }

	// RVA: 0x8D5CA18 Offset: 0x8D5CA18 VA: 0x8D5CA18
	public void set_lightmapIndex(int value) { }

	// RVA: 0x8D5CA84 Offset: 0x8D5CA84 VA: 0x8D5CA84
	public Vector4 get_lightmapScaleOffset() { }

	// RVA: 0x8D5CAE8 Offset: 0x8D5CAE8 VA: 0x8D5CAE8
	public void set_lightmapScaleOffset(Vector4 value) { }

	// RVA: 0x8D5CB5C Offset: 0x8D5CB5C VA: 0x8D5CB5C
	private int GetMaterialCount() { }

	[NativeName("GetMaterialArray")]
	// RVA: 0x8D5CBAC Offset: 0x8D5CBAC VA: 0x8D5CBAC
	private Material[] GetSharedMaterialArray() { }

	// RVA: 0x8D5CBFC Offset: 0x8D5CBFC VA: 0x8D5CBFC
	public Material[] get_materials() { }

	// RVA: 0x8D5CC4C Offset: 0x8D5CC4C VA: 0x8D5CC4C
	public void set_materials(Material[] value) { }

	// RVA: 0x8D5CCD0 Offset: 0x8D5CCD0 VA: 0x8D5CCD0
	public Material get_material() { }

	// RVA: 0x8D5CD20 Offset: 0x8D5CD20 VA: 0x8D5CD20
	public void set_material(Material value) { }

	// RVA: 0x8D5CD84 Offset: 0x8D5CD84 VA: 0x8D5CD84
	public Material get_sharedMaterial() { }

	// RVA: 0x8D5CDD4 Offset: 0x8D5CDD4 VA: 0x8D5CDD4
	public void set_sharedMaterial(Material value) { }

	// RVA: 0x8D5CE38 Offset: 0x8D5CE38 VA: 0x8D5CE38
	public Material[] get_sharedMaterials() { }

	// RVA: 0x8D5CE88 Offset: 0x8D5CE88 VA: 0x8D5CE88
	public void set_sharedMaterials(Material[] value) { }

	// RVA: 0x8D5CF0C Offset: 0x8D5CF0C VA: 0x8D5CF0C
	public void GetMaterials(List<Material> m) { }

	// RVA: 0x8D5D048 Offset: 0x8D5D048 VA: 0x8D5D048
	public void SetSharedMaterials(List<Material> materials) { }

	// RVA: 0x8D5D144 Offset: 0x8D5D144 VA: 0x8D5D144
	public void GetSharedMaterials(List<Material> m) { }

	// RVA: 0x8D585E4 Offset: 0x8D585E4 VA: 0x8D585E4
	public void .ctor() { }

	// RVA: 0x8D5B610 Offset: 0x8D5B610 VA: 0x8D5B610
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x8D5B6EC Offset: 0x8D5B6EC VA: 0x8D5B6EC
	private void get_localBounds_Injected(out Bounds ret) { }

	// RVA: 0x8D5B7B4 Offset: 0x8D5B7B4 VA: 0x8D5B7B4
	private void set_localBounds_Injected(ref Bounds value) { }

	// RVA: 0x8D5B88C Offset: 0x8D5B88C VA: 0x8D5B88C
	private void SetStaticLightmapST_Injected(ref Vector4 st) { }

	// RVA: 0x8D5C6FC Offset: 0x8D5C6FC VA: 0x8D5C6FC
	private void get_localToWorldMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x8D5C954 Offset: 0x8D5C954 VA: 0x8D5C954
	private void GetLightmapST_Injected(LightmapType lt, out Vector4 ret) { }
}
