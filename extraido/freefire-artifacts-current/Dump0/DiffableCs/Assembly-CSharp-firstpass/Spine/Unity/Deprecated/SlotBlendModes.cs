// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity.Deprecated
[DisallowMultipleComponent]
[Obsolete("The spine-unity 3.7 runtime introduced SkeletonDataModifierAssets BlendModeMaterials which replaced SlotBlendModes. Will be removed in spine-unity 3.9.", false)]
public class SlotBlendModes : MonoBehaviour // TypeDefIndex: 42026
{

	// Fields
	private static Dictionary<SlotBlendModes.MaterialTexturePair, SlotBlendModes.MaterialWithRefcount> materialTable; // 0x0
	public Material multiplyMaterialSource; // 0x20
	public Material screenMaterialSource; // 0x28
	private Texture2D texture; // 0x30
	private SlotBlendModes.SlotMaterialTextureTuple[] slotsWithCustomMaterial; // 0x38
	[CompilerGenerated]
	private bool <Applied>k__BackingField; // 0x40

	// Properties
	internal static Dictionary<SlotBlendModes.MaterialTexturePair, SlotBlendModes.MaterialWithRefcount> MaterialTable { get; }
	public bool Applied { get; set; }

	// Methods

	// RVA: 0x145C35C Offset: 0x145C35C VA: 0x145C35C
	internal static Dictionary<SlotBlendModes.MaterialTexturePair, SlotBlendModes.MaterialWithRefcount> get_MaterialTable() { }

	// RVA: 0x145C464 Offset: 0x145C464 VA: 0x145C464
	internal static Material GetOrAddMaterialFor(Material materialSource, Texture2D texture) { }

	// RVA: 0x145C774 Offset: 0x145C774 VA: 0x145C774
	internal static SlotBlendModes.MaterialWithRefcount GetExistingMaterialFor(Material materialSource, Texture2D texture) { }

	// RVA: 0x145C910 Offset: 0x145C910 VA: 0x145C910
	internal static void RemoveMaterialFromTable(Material materialSource, Texture2D texture) { }

	[CompilerGenerated]
	// RVA: 0x145C9C8 Offset: 0x145C9C8 VA: 0x145C9C8
	public bool get_Applied() { }

	[CompilerGenerated]
	// RVA: 0x145C9D0 Offset: 0x145C9D0 VA: 0x145C9D0
	private void set_Applied(bool value) { }

	// RVA: 0x145C9D8 Offset: 0x145C9D8 VA: 0x145C9D8
	private void Start() { }

	// RVA: 0x145D044 Offset: 0x145D044 VA: 0x145D044
	private void OnDestroy() { }

	// RVA: 0x145C9E8 Offset: 0x145C9E8 VA: 0x145C9E8
	public void Apply() { }

	// RVA: 0x145D058 Offset: 0x145D058 VA: 0x145D058
	public void Remove() { }

	// RVA: 0x145D2F0 Offset: 0x145D2F0 VA: 0x145D2F0
	public void GetTexture() { }

	// RVA: 0x145D5F4 Offset: 0x145D5F4 VA: 0x145D5F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class MaterialTexturePair // TypeDefIndex: 42022
{

	// Fields
	public Texture2D texture2D; // 0x10
	public Material material; // 0x18

	// Methods

	// RVA: 0x145C730 Offset: 0x145C730 VA: 0x145C730
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private class MaterialTexturePairComparer : IEqualityComparer<SlotBlendModes.MaterialTexturePair> // TypeDefIndex: 42023
{

	// Fields
	internal static readonly SlotBlendModes.MaterialTexturePairComparer Instance; // 0x0

	// Methods

	// RVA: 0x145D664 Offset: 0x145D664 VA: 0x145D664 Slot: 4
	private bool System.Collections.Generic.IEqualityComparer<Spine.Unity.Deprecated.SlotBlendModes.MaterialTexturePair>.Equals(SlotBlendModes.MaterialTexturePair e1, SlotBlendModes.MaterialTexturePair e2) { }

	// RVA: 0x145D6AC Offset: 0x145D6AC VA: 0x145D6AC Slot: 5
	private int System.Collections.Generic.IEqualityComparer<Spine.Unity.Deprecated.SlotBlendModes.MaterialTexturePair>.GetHashCode(SlotBlendModes.MaterialTexturePair e) { }

	// RVA: 0x145D71C Offset: 0x145D71C VA: 0x145D71C
	public void .ctor() { }

	// RVA: 0x145D724 Offset: 0x145D724 VA: 0x145D724
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
internal class MaterialWithRefcount // TypeDefIndex: 42024
{

	// Fields
	public Material materialClone; // 0x10
	public int refcount; // 0x18

	// Methods

	// RVA: 0x145C738 Offset: 0x145C738 VA: 0x145C738
	public void .ctor(Material mat) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
internal class SlotMaterialTextureTuple // TypeDefIndex: 42025
{

	// Fields
	public Slot slot; // 0x10
	public Texture2D texture2D; // 0x18
	public Material material; // 0x20

	// Methods

	// RVA: 0x145D590 Offset: 0x145D590 VA: 0x145D590
	public void .ctor(Slot slot, Material material, Texture2D texture) { }
}
