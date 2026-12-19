// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UIHUDUGC_AvatarVaultAdditionalOutfitData // TypeDefIndex: 19358
{

	// Fields
	private readonly List<uint> m_WeaponSkinIDs; // 0x10
	private readonly Dictionary<int, List<uint>> m_OutfitsBySecondTab; // 0x18
	private readonly Dictionary<uint, uint> m_DisplayItemTab; // 0x20
	private readonly Dictionary<uint, uint> m_ClothesSetSelection; // 0x28
	private readonly Dictionary<int, int> m_SortTypes; // 0x30

	// Methods

	// RVA: 0x2B86828 Offset: 0x2B86828 VA: 0x2B86828
	public bool ContainsWeaponSkin(uint skinID) { }

	// RVA: 0x2B868D0 Offset: 0x2B868D0 VA: 0x2B868D0
	public List<uint> MergeWeaponSkins(List<uint> ownedIDs, uint weaponID) { }

	// RVA: 0x2B86B34 Offset: 0x2B86B34 VA: 0x2B86B34
	private UIHUDUGC_AvatarVaultAdditionalOutfitSortType GetSortType(UIHUDUGC_WardrobeCollectionType type) { }

	[IDTag(1)]
	// RVA: 0x2B86D98 Offset: 0x2B86D98 VA: 0x2B86D98
	public void SetOutfits(List<uint> outfitIDs, int sortType) { }

	[IDTag(0)]
	// RVA: 0x2B86E20 Offset: 0x2B86E20 VA: 0x2B86E20
	public void SetOutfits(UIHUDUGC_WardrobeCollectionType type, List<uint> outfitIDs, int sortType) { }

	// RVA: 0x2B87B40 Offset: 0x2B87B40 VA: 0x2B87B40
	public void Clear() { }

	// RVA: 0x2B8773C Offset: 0x2B8773C VA: 0x2B8773C
	public static bool IsValidSortType(int sortType) { }

	// RVA: 0x2B87C48 Offset: 0x2B87C48 VA: 0x2B87C48
	public bool ContainsDisplayItem(uint itemID, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B87D20 Offset: 0x2B87D20 VA: 0x2B87D20
	public bool TryGetClothesSetSelection(uint displayItemID, out uint clothesSetID) { }

	// RVA: 0x2B87DD4 Offset: 0x2B87DD4 VA: 0x2B87DD4
	public List<int> GetAdditionalSecondTabIDs() { }

	// RVA: 0x2B880C0 Offset: 0x2B880C0 VA: 0x2B880C0
	public List<uint> MergeWithAdditionalOutfits(List<uint> sortedItemIDs, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B884FC Offset: 0x2B884FC VA: 0x2B884FC
	public List<int> MergeWithAdditionalSecondTabs(List<int> secondTabIDs) { }

	// RVA: 0x2B86C04 Offset: 0x2B86C04 VA: 0x2B86C04
	private void AddBaseOutfits(List<uint> result, HashSet<uint> addedIDs, List<uint> sortedItemIDs, HashSet<uint> excludeIDs) { }

	// RVA: 0x2B883D4 Offset: 0x2B883D4 VA: 0x2B883D4
	private HashSet<uint> GetAdditionalOutfitSet(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B8828C Offset: 0x2B8828C VA: 0x2B8828C
	private void AddAdditionalOutfits(List<uint> result, HashSet<uint> addedIDs, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B889C0 Offset: 0x2B889C0 VA: 0x2B889C0
	private static void AddIfNeeded(List<uint> result, HashSet<uint> addedIDs, uint itemID) { }

	// RVA: 0x2B87978 Offset: 0x2B87978 VA: 0x2B87978
	private static bool TryGetDisplayItem(uint outfitID, out uint displayItemID, out uint clothesSetID, out UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B88D10 Offset: 0x2B88D10 VA: 0x2B88D10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass2_0 // TypeDefIndex: 19357
{

	// Fields
	public uint weaponID; // 0x10

	// Methods

	// RVA: 0x2B86B2C Offset: 0x2B86B2C VA: 0x2B86B2C
	public void .ctor() { }

	// RVA: 0x2B88EBC Offset: 0x2B88EBC VA: 0x2B88EBC
	internal bool <MergeWeaponSkins>b__0(uint id) { }
}
