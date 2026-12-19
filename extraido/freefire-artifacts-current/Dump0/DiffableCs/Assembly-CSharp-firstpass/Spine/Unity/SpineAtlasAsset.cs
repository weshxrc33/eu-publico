// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[CreateAssetMenu(fileName = "New Spine Atlas Asset", menuName = "Spine/Spine Atlas Asset")]
public class SpineAtlasAsset : AtlasAssetBase // TypeDefIndex: 41946
{

	// Fields
	public TextAsset atlasFile; // 0x18
	public Material[] materials; // 0x20
	protected Atlas atlas; // 0x28

	// Properties
	public override bool IsLoaded { get; }
	public override IEnumerable<Material> Materials { get; }
	public override int MaterialCount { get; }
	public override Material PrimaryMaterial { get; }

	// Methods

	// RVA: 0x143DD50 Offset: 0x143DD50 VA: 0x143DD50 Slot: 7
	public override bool get_IsLoaded() { }

	// RVA: 0x143DD60 Offset: 0x143DD60 VA: 0x143DD60 Slot: 5
	public override IEnumerable<Material> get_Materials() { }

	// RVA: 0x143DD68 Offset: 0x143DD68 VA: 0x143DD68 Slot: 6
	public override int get_MaterialCount() { }

	// RVA: 0x143DD80 Offset: 0x143DD80 VA: 0x143DD80 Slot: 4
	public override Material get_PrimaryMaterial() { }

	// RVA: 0x143DDAC Offset: 0x143DDAC VA: 0x143DDAC Slot: 8
	public override void Clear() { }

	// RVA: 0x143DDB8 Offset: 0x143DDB8 VA: 0x143DDB8 Slot: 9
	public override Atlas GetAtlas() { }

	// RVA: 0x143E210 Offset: 0x143E210 VA: 0x143E210
	public Mesh GenerateMesh(string name, Mesh mesh, out Material material, float scale = 0.01) { }

	// RVA: 0x143E624 Offset: 0x143E624 VA: 0x143E624
	public void .ctor() { }
}
