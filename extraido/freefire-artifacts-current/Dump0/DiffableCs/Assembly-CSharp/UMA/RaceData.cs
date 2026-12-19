// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class RaceData : ScriptableObject, INameProvider // TypeDefIndex: 1085
{

	// Fields
	public UMARecipeBase baseRaceRecipe; // 0x18
	[UMAAssetFieldVisible]
	public int baseOverlayLimitSizes; // 0x20
	public List<string> wardrobeSlots; // 0x28
	public List<int> overlayLimitSizes; // 0x30
	public List<string> backwardsCompatibleWith; // 0x38
	public RaceData.RaceThumbnails raceThumbnails; // 0x40
	public string raceName; // 0x48
	public UmaTPose TPose; // 0x50
	public RaceData.UMATarget umaTarget; // 0x58
	public string genericRootMotionTransformName; // 0x60
	public float raceHeight; // 0x68
	public float raceRadius; // 0x6C
	public float raceMass; // 0x70

	// Methods

	// RVA: 0x18B4C5C Offset: 0x18B4C5C VA: 0x18B4C5C
	public void AddDefaultWardrobeSlots(bool forceOverride = false) { }

	// RVA: 0x18B5128 Offset: 0x18B5128 VA: 0x18B5128
	public bool ValidateWardrobeSlots(bool setToDefault = false) { }

	// RVA: 0x18B51F0 Offset: 0x18B51F0 VA: 0x18B51F0
	public bool findBackwardsCompatibleWith(List<string> compatibleStrings) { }

	// RVA: 0x18B5364 Offset: 0x18B5364 VA: 0x18B5364
	public int GetSlotLimitSize(string s) { }

	// RVA: 0x18B5454 Offset: 0x18B5454 VA: 0x18B5454 Slot: 4
	public string GetAssetName() { }

	// RVA: 0x18B545C Offset: 0x18B545C VA: 0x18B545C Slot: 5
	public int GetNameHash() { }

	// RVA: 0x18B5464 Offset: 0x18B5464 VA: 0x18B5464
	public bool Validate() { }

	// RVA: 0x18B5554 Offset: 0x18B5554 VA: 0x18B5554
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RaceThumbnails // TypeDefIndex: 1083
{

	// Fields
	public Sprite fullThumb; // 0x10
	public Sprite faceThumb; // 0x18
	[SerializeField]
	private List<RaceData.RaceThumbnails.WardrobeSlotThumb> wardrobeSlotThumbs; // 0x20

	// Methods

	// RVA: 0x18B5A2C Offset: 0x18B5A2C VA: 0x18B5A2C
	public Sprite GetThumbFor(string thumbToGet = "") { }

	// RVA: 0x18B5E30 Offset: 0x18B5E30 VA: 0x18B5E30
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class WardrobeSlotThumb // TypeDefIndex: 1082
{

	// Fields
	[Tooltip("A comma separated list of wardrobe slots this is the base thumbnail for (no spaces)")]
	public string thumbIsFor; // 0x10
	public Sprite thumb; // 0x18

	// Methods

	// RVA: 0x18B5EBC Offset: 0x18B5EBC VA: 0x18B5EBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UMATarget // TypeDefIndex: 1084
{

	// Fields
	public int value__; // 0x0
	public const RaceData.UMATarget Humanoid = 0;
	public const RaceData.UMATarget Generic = 1;
}
