// Dll : Assembly-CSharp.dll
// Namespace: 
public class UMATextRecipe : UMAPackedRecipeBase, IUintId // TypeDefIndex: 650
{

	// Fields
	public byte recipeTypeByte; // 0x21
	[SerializeField]
	public string DisplayValue; // 0x28
	[SerializeField]
	public List<string> compatibleRaces; // 0x30
	public string wardrobeSlot; // 0x38
	[SerializeField]
	public List<string> Hides; // 0x40
	[SerializeField]
	public List<string> suppressWardrobeSlots; // 0x48
	[SerializeField]
	public List<string> beSuppressWardrobeSlots; // 0x50
	[CompilerGenerated]
	private uint <Id>k__BackingField; // 0x58
	public const byte RecipeTypeStandard = 0;
	public const byte RecipeTypeWardrobe = 1;
	public const byte RecipeTypeWardrobeCollection = 2;
	public UMATextRecipe.MiniPackRecipe recipeData; // 0x60
	private static int[] m_DefaultRect; // 0x0

	// Properties
	public uint Id { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x62AA610 Offset: 0x62AA610 VA: 0x62AA610 Slot: 8
	public uint get_Id() { }

	[CompilerGenerated]
	// RVA: 0x62AA618 Offset: 0x62AA618 VA: 0x62AA618 Slot: 9
	public void set_Id(uint value) { }

	// RVA: 0x62AA620 Offset: 0x62AA620 VA: 0x62AA620
	public string GetWardrobeSlot() { }

	// RVA: 0x62AA628 Offset: 0x62AA628 VA: 0x62AA628
	public static List<WardrobeSettings> GenerateWardrobeSet(Dictionary<string, UMATextRecipe> wardrobeRecipes, string[] slotsToSave) { }

	// RVA: 0x62AAB54 Offset: 0x62AAB54 VA: 0x62AAB54 Slot: 4
	public override void Load(UMAData.UMARecipe umaRecipe, UMAContext context) { }

	// RVA: 0x62AAC00 Offset: 0x62AAC00 VA: 0x62AAC00
	protected UMATextRecipe.DCSUniversalPackRecipe PackedLoadDCSInternal(UMAContext context) { }

	// RVA: 0x62AAC40 Offset: 0x62AAC40 VA: 0x62AAC40
	public static UMATextRecipe.DCSUniversalPackRecipe PackedLoadDCS(UMAContext context, string recipeToUnpack, UMATextRecipe targetUTR) { }

	// RVA: 0x62AB454 Offset: 0x62AB454 VA: 0x62AB454
	public static UMATextRecipe.DCSUniversalPackRecipe PackedLoadDCS(UMAContext context, UMATextRecipe recipe, UMATextRecipe targetUTR) { }

	// RVA: 0x62AB4FC Offset: 0x62AB4FC VA: 0x62AB4FC
	public void Save(UMAData.UMARecipe umaRecipe, UMAContext context, Dictionary<string, UMATextRecipe> wardrobeRecipes, bool backwardsCompatible = true) { }

	// RVA: 0x62AB5B4 Offset: 0x62AB5B4 VA: 0x62AB5B4 Slot: 5
	public override void Save(UMAData.UMARecipe umaRecipe, UMAContext context) { }

	// RVA: 0x62AC42C Offset: 0x62AC42C VA: 0x62AC42C
	public void SaveDCS(DynamicCharacterAvatar dcaToSave, string recipeName, DynamicCharacterAvatar.SaveOptions saveOptions) { }

	// RVA: 0x62AAFFC Offset: 0x62AAFFC VA: 0x62AAFFC
	public static string GetRecipesType(string recipeString) { }

	// RVA: 0x62AB2C8 Offset: 0x62AB2C8 VA: 0x62AB2C8
	public static bool RecipeHasWardrobeSet(string recipeString) { }

	// RVA: 0x62AB3A0 Offset: 0x62AB3A0 VA: 0x62AB3A0
	public static List<WardrobeSettings> GetRecipesWardrobeSet(string recipeString) { }

	// RVA: 0x62AB5B0 Offset: 0x62AB5B0 VA: 0x62AB5B0
	public static byte RecipeTypeToByte(UMATextRecipe.ERecipeType t) { }

	// RVA: 0x62AC4CC Offset: 0x62AC4CC VA: 0x62AC4CC Slot: 6
	public override UMAPackedRecipeBase.UMAPackRecipe PackedLoad(UMAContext context) { }

	// RVA: 0x62AC908 Offset: 0x62AC908 VA: 0x62AC908
	private UMAPackedRecipeBase.PackedSlotDataV2 ConvertToSlotDataV2(UMATextRecipe.MiniPackedSlotData s, ref bool hasSkinColor) { }

	// RVA: 0x62ACC40 Offset: 0x62ACC40 VA: 0x62ACC40
	private UMAPackedRecipeBase.PackedOverlayDataV2 ConvertToOverlayDataV2(UMATextRecipe.MiniPackedOverlayData v, ref bool hasSkinColor) { }

	// RVA: 0x62ACAF0 Offset: 0x62ACAF0 VA: 0x62ACAF0
	public static UMAPackedRecipeBase.PackedOverlayColorDataV3 CreateColorDataV3(string name) { }

	// RVA: 0x62ACE5C Offset: 0x62ACE5C VA: 0x62ACE5C Slot: 7
	public override void PackedSave(UMAPackedRecipeBase.UMAPackRecipe packedRecipe, UMAContext context) { }

	// RVA: 0x62AD518 Offset: 0x62AD518 VA: 0x62AD518
	private int GetSkipCount(int i, LinkedList<UMATextRecipe.IntVec2> skips) { }

	// RVA: 0x62AD2A8 Offset: 0x62AD2A8 VA: 0x62AD2A8
	private UMATextRecipe.MiniPackedSlotData ConvertToSlotDataMini(UMAPackedRecipeBase.PackedSlotDataV2 s2, int skinColorIndex, LinkedList<UMATextRecipe.IntVec2> skips) { }

	// RVA: 0x62AD6C8 Offset: 0x62AD6C8 VA: 0x62AD6C8
	private UMATextRecipe.MiniPackedOverlayData ConvertToOverlayDataMini(UMAPackedRecipeBase.PackedOverlayDataV2 o2, int skinColorIndex) { }

	// RVA: 0x62AD804 Offset: 0x62AD804 VA: 0x62AD804
	public void ClearResourceRef() { }

	// RVA: 0x62AD834 Offset: 0x62AD834 VA: 0x62AD834
	public void .ctor() { }

	// RVA: 0x62AD960 Offset: 0x62AD960 VA: 0x62AD960
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DCSRecipeChecker // TypeDefIndex: 641
{

	// Fields
	public string packedRecipeType; // 0x10
	public List<WardrobeSettings> wardrobeRecipesJson; // 0x18
	public List<WardrobeSettings> wardrobeSet; // 0x20

	// Properties
	public List<WardrobeSettings> checkedWardrobeSet { get; }

	// Methods

	// RVA: 0x62AC46C Offset: 0x62AC46C VA: 0x62AC46C
	public List<WardrobeSettings> get_checkedWardrobeSet() { }

	// RVA: 0x62AD9D8 Offset: 0x62AD9D8 VA: 0x62AD9D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DCSPackRecipe // TypeDefIndex: 642
{

	// Fields
	public string packedRecipeType; // 0x10
	public string name; // 0x18
	public string race; // 0x20
	public List<UMAPackedRecipeBase.PackedOverlayColorDataV3> characterColors; // 0x28
	public List<WardrobeSettings> wardrobeSet; // 0x30
	public string raceAnimatorController; // 0x38
	private OverlayColorData[] _sharedColors; // 0x40

	// Properties
	public OverlayColorData[] sharedColors { get; }

	// Methods

	// RVA: 0x62ADAB4 Offset: 0x62ADAB4 VA: 0x62ADAB4
	public OverlayColorData[] get_sharedColors() { }

	// RVA: 0x62ADEF0 Offset: 0x62ADEF0 VA: 0x62ADEF0
	public void .ctor() { }

	// RVA: 0x62ADF54 Offset: 0x62ADF54 VA: 0x62ADF54
	public void .ctor(DynamicCharacterAvatar dcaToSave, string recipeName, string pRecipeType, DynamicCharacterAvatar.SaveOptions saveOptions, string[] slotsToSave) { }

	// RVA: 0x62AE854 Offset: 0x62AE854 VA: 0x62AE854
	public void .ctor(UMAPackedRecipeBase.UMAPackRecipe umaPackRecipe, string recipeName = "", string pRecipeType = "Standard", List<WardrobeSettings> wardrobeSetToSave) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class DCSUniversalPackRecipe : UMAPackedRecipeBase.UMAPackRecipe // TypeDefIndex: 643
{

	// Fields
	[SerializeField]
	public List<WardrobeSettings> wardrobeSet; // 0x50
	public string packedRecipeType; // 0x58
	private OverlayColorData[] _sharedColors; // 0x60

	// Properties
	public OverlayColorData[] sharedColors { get; }

	// Methods

	// RVA: 0x62AE9F8 Offset: 0x62AE9F8 VA: 0x62AE9F8
	public OverlayColorData[] get_sharedColors() { }

	// RVA: 0x62AAF90 Offset: 0x62AAF90 VA: 0x62AAF90
	public void .ctor() { }

	// RVA: 0x62AB1C4 Offset: 0x62AB1C4 VA: 0x62AB1C4
	public void .ctor(UMAPackedRecipeBase.UMAPackRecipe umaPackRecipe, string pRecipeType = "Standard") { }

	// RVA: 0x62AB090 Offset: 0x62AB090 VA: 0x62AB090
	public void .ctor(UMATextRecipe.DCSPackRecipe dcsPackRecipe) { }

	// RVA: 0x62AEF4C Offset: 0x62AEF4C VA: 0x62AEF4C
	public void .ctor(UMAData.UMARecipe recipeToSave, Dictionary<string, UMATextRecipe> wardrobeRecipes, string pRecipeType = "DynamicCharacterAvatar") { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERecipeType // TypeDefIndex: 644
{

	// Fields
	public byte value__; // 0x0
	public const UMATextRecipe.ERecipeType Standard = 0;
	public const UMATextRecipe.ERecipeType Wardrobe = 1;
	public const UMATextRecipe.ERecipeType WardrobeCollection = 2;
	public const UMATextRecipe.ERecipeType DynamicCharacterAvatar = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ByteFlags // TypeDefIndex: 645
{

	// Fields
	public byte flags; // 0x10

	// Methods

	// RVA: 0x62AF0C0 Offset: 0x62AF0C0 VA: 0x62AF0C0
	public bool HasFlag(byte b) { }

	// RVA: 0x62AF0D0 Offset: 0x62AF0D0 VA: 0x62AF0D0
	public void SetFlag(byte b) { }

	// RVA: 0x62AF0E0 Offset: 0x62AF0E0 VA: 0x62AF0E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MiniPackRecipe // TypeDefIndex: 646
{

	// Fields
	public string race; // 0x10
	public UMATextRecipe.MiniPackedSlotData[] slots; // 0x18
	public bool hasSharedVerts; // 0x20

	// Methods

	// RVA: 0x62AD510 Offset: 0x62AD510 VA: 0x62AD510
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MiniPackedSlotData // TypeDefIndex: 647
{

	// Fields
	public string id; // 0x10
	public int scale; // 0x18
	public int copyIdx; // 0x1C
	public UMATextRecipe.MiniPackedOverlayData overlay; // 0x20

	// Methods

	// RVA: 0x62AD6B4 Offset: 0x62AD6B4 VA: 0x62AD6B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MiniPackedOverlayData : UMATextRecipe.ByteFlags // TypeDefIndex: 648
{

	// Fields
	public const byte FLAG_SKIN_COLOR = 1;
	public string id; // 0x18

	// Methods

	// RVA: 0x62AD7F4 Offset: 0x62AD7F4 VA: 0x62AD7F4
	public void SetSkinColor() { }

	// RVA: 0x62ACDBC Offset: 0x62ACDBC VA: 0x62ACDBC
	public bool HasSkinColor() { }

	// RVA: 0x62AD7EC Offset: 0x62AD7EC VA: 0x62AD7EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IntVec2 // TypeDefIndex: 649
{

	// Fields
	public int a; // 0x10
	public int b; // 0x14

	// Methods

	// RVA: 0x62AD508 Offset: 0x62AD508 VA: 0x62AD508
	public void .ctor() { }
}
