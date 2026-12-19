// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[CreateAssetMenu(menuName = "Spine/SkeletonData Modifiers/Blend Mode Materials", order = 200)]
public class BlendModeMaterialsAsset : SkeletonDataModifierAsset // TypeDefIndex: 42004
{

	// Fields
	public Material multiplyMaterialTemplate; // 0x18
	public Material screenMaterialTemplate; // 0x20
	public Material additiveMaterialTemplate; // 0x28
	public bool applyAdditiveMaterial; // 0x30

	// Methods

	// RVA: 0x1459564 Offset: 0x1459564 VA: 0x1459564 Slot: 4
	public override void Apply(SkeletonData skeletonData) { }

	// RVA: 0x145957C Offset: 0x145957C VA: 0x145957C
	public static void ApplyMaterials(SkeletonData skeletonData, Material multiplyTemplate, Material screenTemplate, Material additiveTemplate, bool includeAdditiveSlots) { }

	// RVA: 0x1459E8C Offset: 0x1459E8C VA: 0x1459E8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private class AtlasMaterialCache : IDisposable // TypeDefIndex: 42003
{

	// Fields
	private readonly Dictionary<KeyValuePair<AtlasPage, Material>, AtlasPage> cache; // 0x10

	// Methods

	// RVA: 0x1459E20 Offset: 0x1459E20 VA: 0x1459E20
	public AtlasRegion CloneAtlasRegionWithMaterial(AtlasRegion originalRegion, Material materialTemplate) { }

	// RVA: 0x1459E9C Offset: 0x1459E9C VA: 0x1459E9C
	private AtlasPage GetAtlasPageWithMaterial(AtlasPage originalPage, Material materialTemplate) { }

	// RVA: 0x145A108 Offset: 0x145A108 VA: 0x145A108 Slot: 4
	public void Dispose() { }

	// RVA: 0x1459D94 Offset: 0x1459D94 VA: 0x1459D94
	public void .ctor() { }
}
