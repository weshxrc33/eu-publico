// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionBookStoreShowData : CSVBaseData, IGetId // TypeDefIndex: 11329
{

	// Fields
	public uint HyperBookID; // 0x10
	public ResourceID PreviewRes; // 0x14
	public ResourceID AnimRes; // 0x18
	[CompilerGenerated]
	private string <BookshelfCoverSpriteName>k__BackingField; // 0x20
	[CompilerGenerated]
	private ResourceID <BookshelfCoverSpriteRes>k__BackingField; // 0x28
	[CompilerGenerated]
	private ResourceID <BookshelfOpenRes>k__BackingField; // 0x2C
	[CompilerGenerated]
	private ResourceID <ContentRes>k__BackingField; // 0x30
	[CompilerGenerated]
	private ResourceID <ContentDecorationNormalRes>k__BackingField; // 0x34
	[CompilerGenerated]
	private ResourceID <ContentDecorationHiddenRes>k__BackingField; // 0x38
	[CompilerGenerated]
	private ResourceID <ContentBackgroundNormalRes>k__BackingField; // 0x3C
	[CompilerGenerated]
	private ResourceID <ContentBackgroundHiddenRes>k__BackingField; // 0x40
	[CompilerGenerated]
	private ResourceID[] <ContentMaterialNormalResArray>k__BackingField; // 0x48
	[CompilerGenerated]
	private ResourceID[] <ContentMaterialHiddenResArray>k__BackingField; // 0x50
	public bool IsAnimDelete; // 0x58
	public string CircleLightRoationItemCameraStr; // 0x60
	public string CircleLightRoationAvatarCameraStr; // 0x68
	public bool IsNewStyle; // 0x70

	// Properties
	public string BookshelfCoverSpriteName { get; set; }
	public ResourceID BookshelfCoverSpriteRes { get; set; }
	public ResourceID BookshelfOpenRes { get; set; }
	public ResourceID ContentRes { get; set; }
	public ResourceID ContentDecorationNormalRes { get; set; }
	public ResourceID ContentDecorationHiddenRes { get; set; }
	public ResourceID ContentBackgroundNormalRes { get; set; }
	public ResourceID ContentBackgroundHiddenRes { get; set; }
	public ResourceID[] ContentMaterialNormalResArray { get; set; }
	public ResourceID[] ContentMaterialHiddenResArray { get; set; }
	public bool IsMaterialNormalResEmpty { get; }
	public bool IsMaterialHiddenResEmpty { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x451BB3C Offset: 0x451BB3C VA: 0x451BB3C
	public string get_BookshelfCoverSpriteName() { }

	[CompilerGenerated]
	// RVA: 0x451BB44 Offset: 0x451BB44 VA: 0x451BB44
	private void set_BookshelfCoverSpriteName(string value) { }

	[CompilerGenerated]
	// RVA: 0x451BB4C Offset: 0x451BB4C VA: 0x451BB4C
	public ResourceID get_BookshelfCoverSpriteRes() { }

	[CompilerGenerated]
	// RVA: 0x451BB54 Offset: 0x451BB54 VA: 0x451BB54
	private void set_BookshelfCoverSpriteRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x451BB5C Offset: 0x451BB5C VA: 0x451BB5C
	public ResourceID get_BookshelfOpenRes() { }

	[CompilerGenerated]
	// RVA: 0x451BB64 Offset: 0x451BB64 VA: 0x451BB64
	private void set_BookshelfOpenRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x451BB6C Offset: 0x451BB6C VA: 0x451BB6C
	public ResourceID get_ContentRes() { }

	[CompilerGenerated]
	// RVA: 0x451BB74 Offset: 0x451BB74 VA: 0x451BB74
	private void set_ContentRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x451BB7C Offset: 0x451BB7C VA: 0x451BB7C
	public ResourceID get_ContentDecorationNormalRes() { }

	[CompilerGenerated]
	// RVA: 0x451BB84 Offset: 0x451BB84 VA: 0x451BB84
	private void set_ContentDecorationNormalRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x451BB8C Offset: 0x451BB8C VA: 0x451BB8C
	public ResourceID get_ContentDecorationHiddenRes() { }

	[CompilerGenerated]
	// RVA: 0x451BB94 Offset: 0x451BB94 VA: 0x451BB94
	private void set_ContentDecorationHiddenRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x451BB9C Offset: 0x451BB9C VA: 0x451BB9C
	public ResourceID get_ContentBackgroundNormalRes() { }

	[CompilerGenerated]
	// RVA: 0x451BBA4 Offset: 0x451BBA4 VA: 0x451BBA4
	private void set_ContentBackgroundNormalRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x451BBAC Offset: 0x451BBAC VA: 0x451BBAC
	public ResourceID get_ContentBackgroundHiddenRes() { }

	[CompilerGenerated]
	// RVA: 0x451BBB4 Offset: 0x451BBB4 VA: 0x451BBB4
	private void set_ContentBackgroundHiddenRes(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x451BBBC Offset: 0x451BBBC VA: 0x451BBBC
	public ResourceID[] get_ContentMaterialNormalResArray() { }

	[CompilerGenerated]
	// RVA: 0x451BBC4 Offset: 0x451BBC4 VA: 0x451BBC4
	private void set_ContentMaterialNormalResArray(ResourceID[] value) { }

	[CompilerGenerated]
	// RVA: 0x451BBCC Offset: 0x451BBCC VA: 0x451BBCC
	public ResourceID[] get_ContentMaterialHiddenResArray() { }

	[CompilerGenerated]
	// RVA: 0x451BBD4 Offset: 0x451BBD4 VA: 0x451BBD4
	private void set_ContentMaterialHiddenResArray(ResourceID[] value) { }

	// RVA: 0x451BBDC Offset: 0x451BBDC VA: 0x451BBDC
	public bool get_IsMaterialNormalResEmpty() { }

	// RVA: 0x451BCB4 Offset: 0x451BCB4 VA: 0x451BCB4
	public bool get_IsMaterialHiddenResEmpty() { }

	// RVA: 0x451BD8C Offset: 0x451BD8C VA: 0x451BD8C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451BDE8 Offset: 0x451BDE8 VA: 0x451BDE8 Slot: 14
	public uint GetId() { }

	// RVA: 0x451BE40 Offset: 0x451BE40 VA: 0x451BE40 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x451C510 Offset: 0x451C510 VA: 0x451C510
	public void .ctor() { }

	// RVA: 0x451C5EC Offset: 0x451C5EC VA: 0x451C5EC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451C638 Offset: 0x451C638 VA: 0x451C638
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
