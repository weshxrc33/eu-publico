// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public static class DynamicOverrideManager // TypeDefIndex: 32569
{

	// Fields
	private static bool s_isRegistered; // 0x0
	private static bool s_isApplied; // 0x1
	private static int s_materialOverrideVersion; // 0x4
	private static List<DynamicOverrideManager.MaterialOverrideEntry> s_materialEntries; // 0x8
	private static List<DynamicOverrideManager.TextureOverrideEntry> s_textureEntries; // 0x10
	private static List<DynamicOverrideManager.VegetationMaterialEntry> s_vegEntries; // 0x18
	private static List<DynamicOverrideManager.TreeMaterialEntry> s_treeEntries; // 0x20
	private static List<DynamicOverrideManager.GrassGroupMaterialEntry> s_grassGroupEntries; // 0x28
	private static List<DynamicOverrideManager.GrassSystemMaterialEntry> s_grassSystemEntries; // 0x30
	private static HashSet<MaterialOverride> s_vegManagedMatOverrides; // 0x38
	private static HashSet<TextureOverride> s_vegManagedTexOverrides; // 0x40
	private static VegetationManager s_treeFarVegManager; // 0x48
	private static Material s_treeFarOriginalMaterial; // 0x50
	private static Material s_treeFarOverrideMaterial; // 0x58

	// Properties
	public static bool IsApplied { get; }
	public static bool IsRegistered { get; }
	public static int Version { get; }

	// Methods

	// RVA: 0x5642C54 Offset: 0x5642C54 VA: 0x5642C54
	public static bool get_IsApplied() { }

	// RVA: 0x5642D00 Offset: 0x5642D00 VA: 0x5642D00
	public static bool get_IsRegistered() { }

	// RVA: 0x5642DAC Offset: 0x5642DAC VA: 0x5642DAC
	public static int get_Version() { }

	// RVA: 0x5642E58 Offset: 0x5642E58 VA: 0x5642E58
	public static void RegisterAll() { }

	// RVA: 0x5645B5C Offset: 0x5645B5C VA: 0x5645B5C
	public static void ApplyAll() { }

	// RVA: 0x56465C4 Offset: 0x56465C4 VA: 0x56465C4
	public static void RevertAll() { }

	// RVA: 0x5646524 Offset: 0x5646524 VA: 0x5646524
	private static void NotifyMaterialOverridesChanged() { }

	// RVA: 0x5646EC8 Offset: 0x5646EC8 VA: 0x5646EC8
	public static void Cleanup() { }

	// RVA: 0x56471E4 Offset: 0x56471E4 VA: 0x56471E4
	public static void RegisterMaterialOverride(MaterialOverride comp) { }

	// RVA: 0x56437BC Offset: 0x56437BC VA: 0x56437BC
	private static void RegisterVegetationManager(VegetationManager vegManager) { }

	// RVA: 0x5647B98 Offset: 0x5647B98 VA: 0x5647B98
	private static void TryRecordTreeFarMaterial(VegetationManager vegManager, int typeIndex, int lodIndex, Material overrideMat) { }

	// RVA: 0x5643FB0 Offset: 0x5643FB0 VA: 0x5643FB0
	private static void RegisterGrassGroup(VegetationManager vegManager) { }

	// RVA: 0x5644858 Offset: 0x5644858 VA: 0x5644858
	private static void RegisterTreeSystem(TreeSystem treeSystem) { }

	// RVA: 0x5645168 Offset: 0x5645168 VA: 0x5645168
	private static void RegisterGrassSystem(GrassSystem grassSystem) { }

	// RVA: 0x564825C Offset: 0x564825C VA: 0x564825C
	private static void TryRegisterGrassSystemPrefab(GrassSystem grassSystem, GameObject prefab, bool isBillboard) { }

	// RVA: 0x56452E4 Offset: 0x56452E4 VA: 0x56452E4
	private static void RegisterStandaloneMaterialOverrides() { }

	// RVA: 0x5645768 Offset: 0x5645768 VA: 0x5645768
	private static void RegisterStandaloneTextureOverrides() { }

	// RVA: 0x5647ABC Offset: 0x5647ABC VA: 0x5647ABC
	private static Material PreloadOverrideMaterial(MaterialOverride comp) { }

	// RVA: 0x5647790 Offset: 0x5647790 VA: 0x5647790
	private static Material[] PreloadOverrideMaterials(MaterialOverride comp, Material[] originalMats) { }

	// RVA: 0x5647E90 Offset: 0x5647E90 VA: 0x5647E90
	private static Material PreloadOverrideTextureMaterial(TextureOverride comp, Material baseMaterial) { }

	// RVA: 0x56481D0 Offset: 0x56481D0 VA: 0x56481D0
	private static Material GetTreeDepthMaterial(TreeSystem treeSystem, int typeIndex, int lodIndex) { }

	// RVA: 0x5647D8C Offset: 0x5647D8C VA: 0x5647D8C
	private static bool HasDynamicMode(TextureOverride comp) { }

	// RVA: 0x56487F4 Offset: 0x56487F4 VA: 0x56487F4
	private static TextureOverride.OverrideMode GetDynamicMode(TextureOverride comp) { }

	// RVA: 0x56488F8 Offset: 0x56488F8 VA: 0x56488F8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MaterialOverrideEntry // TypeDefIndex: 32563
{

	// Fields
	public MaterialOverride component; // 0x10
	public MeshRenderer renderer; // 0x18
	public Material originalMaterial; // 0x20
	public Material overrideMaterial; // 0x28
	public Material[] originalMaterials; // 0x30
	public Material[] overrideMaterials; // 0x38
	public bool isMultiMaterial; // 0x40

	// Methods

	// RVA: 0x56634BC Offset: 0x56634BC VA: 0x56634BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TextureOverrideEntry // TypeDefIndex: 32564
{

	// Fields
	public TextureOverride component; // 0x10
	public MeshRenderer renderer; // 0x18
	public int materialIndex; // 0x20
	public Material originalMaterial; // 0x28
	public Material overrideMaterial; // 0x30

	// Methods

	// RVA: 0x56634C4 Offset: 0x56634C4 VA: 0x56634C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class VegetationMaterialEntry // TypeDefIndex: 32565
{

	// Fields
	public VegetationManager vegManager; // 0x10
	public int typeIndex; // 0x18
	public int lodIndex; // 0x1C
	public Material originalMaterial; // 0x20
	public Material overrideMaterial; // 0x28

	// Methods

	// RVA: 0x56634CC Offset: 0x56634CC VA: 0x56634CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TreeMaterialEntry // TypeDefIndex: 32566
{

	// Fields
	public TreeSystem treeSystem; // 0x10
	public int typeIndex; // 0x18
	public int lodIndex; // 0x1C
	public Material originalMaterial; // 0x20
	public Material overrideMaterial; // 0x28
	public Material originalDepthMaterial; // 0x30
	public Material overrideDepthMaterial; // 0x38

	// Methods

	// RVA: 0x56634D4 Offset: 0x56634D4 VA: 0x56634D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GrassGroupMaterialEntry // TypeDefIndex: 32567
{

	// Fields
	public VegetationManager vegManager; // 0x10
	public int groupType; // 0x18
	public int lodIndex; // 0x1C
	public Material originalMaterial; // 0x20
	public Material overrideMaterial; // 0x28

	// Methods

	// RVA: 0x56634DC Offset: 0x56634DC VA: 0x56634DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GrassSystemMaterialEntry // TypeDefIndex: 32568
{

	// Fields
	public GrassSystem grassSystem; // 0x10
	public bool isBillboard; // 0x18
	public Material originalMaterial; // 0x20
	public Material overrideMaterial; // 0x28

	// Methods

	// RVA: 0x56634E4 Offset: 0x56634E4 VA: 0x56634E4
	public void .ctor() { }
}
