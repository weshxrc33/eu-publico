// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[CreateAssetMenu(fileName = "New Spine SpriteAtlas Asset", menuName = "Spine/Spine SpriteAtlas Asset")]
public class SpineSpriteAtlasAsset : AtlasAssetBase // TypeDefIndex: 41949
{

	// Fields
	public SpriteAtlas spriteAtlasFile; // 0x18
	public Material[] materials; // 0x20
	protected Atlas atlas; // 0x28
	public bool updateRegionsInPlayMode; // 0x30
	[SerializeField]
	protected SpineSpriteAtlasAsset.SavedRegionInfo[] savedRegions; // 0x38

	// Properties
	public override bool IsLoaded { get; }
	public override IEnumerable<Material> Materials { get; }
	public override int MaterialCount { get; }
	public override Material PrimaryMaterial { get; }

	// Methods

	// RVA: 0x143E968 Offset: 0x143E968 VA: 0x143E968 Slot: 7
	public override bool get_IsLoaded() { }

	// RVA: 0x143E978 Offset: 0x143E978 VA: 0x143E978 Slot: 5
	public override IEnumerable<Material> get_Materials() { }

	// RVA: 0x143E980 Offset: 0x143E980 VA: 0x143E980 Slot: 6
	public override int get_MaterialCount() { }

	// RVA: 0x143E998 Offset: 0x143E998 VA: 0x143E998 Slot: 4
	public override Material get_PrimaryMaterial() { }

	// RVA: 0x143E9C4 Offset: 0x143E9C4 VA: 0x143E9C4 Slot: 8
	public override void Clear() { }

	// RVA: 0x143E9D0 Offset: 0x143E9D0 VA: 0x143E9D0 Slot: 9
	public override Atlas GetAtlas() { }

	// RVA: 0x143F1F4 Offset: 0x143F1F4 VA: 0x143F1F4
	protected void AssignRegionsFromSavedRegions(Sprite[] sprites, Atlas usedAtlas) { }

	// RVA: 0x143ECEC Offset: 0x143ECEC VA: 0x143ECEC
	private Atlas LoadAtlas(SpriteAtlas spriteAtlas) { }

	// RVA: 0x143F5F4 Offset: 0x143F5F4 VA: 0x143F5F4
	public static Texture2D AccessPackedTexture(Sprite[] sprites) { }

	// RVA: 0x143F624 Offset: 0x143F624 VA: 0x143F624
	public static Sprite[] AccessPackedSprites(SpriteAtlas spriteAtlas) { }

	// RVA: 0x143F6AC Offset: 0x143F6AC VA: 0x143F6AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
protected class SavedRegionInfo // TypeDefIndex: 41948
{

	// Fields
	public float x; // 0x10
	public float y; // 0x14
	public float width; // 0x18
	public float height; // 0x1C
	public SpritePackingRotation packingRotation; // 0x20

	// Methods

	// RVA: 0x143F6B4 Offset: 0x143F6B4 VA: 0x143F6B4
	public void .ctor() { }
}
