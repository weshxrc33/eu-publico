// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[ExecuteAlways]
[HelpURL("")]
public class SkeletonRendererCustomMaterials : MonoBehaviour // TypeDefIndex: 41971
{

	// Fields
	public SkeletonRenderer skeletonRenderer; // 0x20
	[SerializeField]
	protected List<SkeletonRendererCustomMaterials.SlotMaterialOverride> customSlotMaterials; // 0x28
	[SerializeField]
	protected List<SkeletonRendererCustomMaterials.AtlasMaterialOverride> customMaterialOverrides; // 0x30

	// Methods

	// RVA: 0x144C3A0 Offset: 0x144C3A0 VA: 0x144C3A0
	private void SetCustomSlotMaterials() { }

	// RVA: 0x144C55C Offset: 0x144C55C VA: 0x144C55C
	private void RemoveCustomSlotMaterials() { }

	// RVA: 0x144C7BC Offset: 0x144C7BC VA: 0x144C7BC
	private void SetCustomMaterialOverrides() { }

	// RVA: 0x144C958 Offset: 0x144C958 VA: 0x144C958
	private void RemoveCustomMaterialOverrides() { }

	// RVA: 0x144CB88 Offset: 0x144CB88 VA: 0x144CB88
	private void OnEnable() { }

	// RVA: 0x144CD44 Offset: 0x144CD44 VA: 0x144CD44
	private void OnDisable() { }

	// RVA: 0x144CE50 Offset: 0x144CE50 VA: 0x144CE50
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class SlotMaterialOverride : IEquatable<SkeletonRendererCustomMaterials.SlotMaterialOverride> // TypeDefIndex: 41969
{

	// Fields
	public bool overrideDisabled; // 0x10
	[SpineSlot("", "", false, true, false)]
	public string slotName; // 0x18
	public Material material; // 0x20

	// Methods

	// RVA: 0x144CF30 Offset: 0x144CF30 VA: 0x144CF30 Slot: 4
	public bool Equals(SkeletonRendererCustomMaterials.SlotMaterialOverride other) { }

	// RVA: 0x144CFE4 Offset: 0x144CFE4 VA: 0x144CFE4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class AtlasMaterialOverride : IEquatable<SkeletonRendererCustomMaterials.AtlasMaterialOverride> // TypeDefIndex: 41970
{

	// Fields
	public bool overrideDisabled; // 0x10
	public Material originalMaterial; // 0x18
	public Material replacementMaterial; // 0x20

	// Methods

	// RVA: 0x144CFEC Offset: 0x144CFEC VA: 0x144CFEC Slot: 4
	public bool Equals(SkeletonRendererCustomMaterials.AtlasMaterialOverride other) { }

	// RVA: 0x144D0D8 Offset: 0x144D0D8 VA: 0x144D0D8
	public void .ctor() { }
}
