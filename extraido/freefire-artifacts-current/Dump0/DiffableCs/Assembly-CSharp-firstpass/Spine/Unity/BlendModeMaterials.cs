// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[Serializable]
public class BlendModeMaterials // TypeDefIndex: 41937
{

	// Fields
	[HideInInspector]
	[SerializeField]
	protected bool requiresBlendModeMaterials; // 0x10
	public bool applyAdditiveMaterial; // 0x11
	public List<BlendModeMaterials.ReplacementMaterial> additiveMaterials; // 0x18
	public List<BlendModeMaterials.ReplacementMaterial> multiplyMaterials; // 0x20
	public List<BlendModeMaterials.ReplacementMaterial> screenMaterials; // 0x28

	// Properties
	public bool RequiresBlendModeMaterials { get; set; }

	// Methods

	// RVA: 0x143C184 Offset: 0x143C184 VA: 0x143C184
	public bool get_RequiresBlendModeMaterials() { }

	// RVA: 0x143C18C Offset: 0x143C18C VA: 0x143C18C
	public void set_RequiresBlendModeMaterials(bool value) { }

	// RVA: 0x143C194 Offset: 0x143C194 VA: 0x143C194
	public void ApplyMaterials(SkeletonData skeletonData) { }

	// RVA: 0x143C774 Offset: 0x143C774 VA: 0x143C774
	protected AtlasRegion CloneAtlasRegionWithMaterial(AtlasRegion originalRegion, List<BlendModeMaterials.ReplacementMaterial> replacementMaterials) { }

	// RVA: 0x143C9B8 Offset: 0x143C9B8 VA: 0x143C9B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class ReplacementMaterial // TypeDefIndex: 41936
{

	// Fields
	public string pageName; // 0x10
	public Material material; // 0x18

	// Methods

	// RVA: 0x143CA8C Offset: 0x143CA8C VA: 0x143CA8C
	public void .ctor() { }
}
