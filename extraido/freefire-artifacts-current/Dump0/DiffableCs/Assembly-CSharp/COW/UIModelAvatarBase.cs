// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAvatarBase : UIBaseModel // TypeDefIndex: 25351
{

	// Fields
	public const uint PropID_AvatarClothRetOK = 2;
	public const uint PropID_AvatarSkinRetOK = 4;
	public const uint PropID_AvatarBagpack = 8;
	private static Color _FemaleStartColor; // 0x0
	private static Color _AvatarStartColor; // 0x10
	private static Color _AvatarEndColor; // 0x20
	public static readonly Dictionary<byte, int> SpotlightSortOrderWithWardrobeType; // 0x30
	public const string DefaultInGameRaceFemale = "BaseFemale";
	public const string DefaultInGameRaceMale = "BaseMale";
	public const string HQInGameRaceFemale = "BaseFemale_N";
	public const string HQInGameRaceMale = "BaseMale_N";
	public const string ClothesFaceSlotName = "Face";
	public const string ClothesHairSlotName = "Hair";
	public const string ClothesSetSlotName = "Set";
	public const string ClothesBagPackSlotName = "BagPack";
	public const string ClothesHeadAdditiveSlotName = "HeadAdditive";
	public const string ClothesChestSlotName = "Chest";
	public const string ClothesLegsSlotName = "Legs";
	public const string ClothesFeetSlotName = "Feet";
	public const int ClothesSetTypeValue = 12;
	public const int ClothesHairSlotValue = 11;
	public const int ClothesFaceSlotValue = 8;
	public const uint InitialEnterTeamAnim = 269478308;
	private static Dictionary<int, string> m_AvatarSlotDic; // 0x38
	private static Dictionary<int, string> m_AvatarCanEquipSlotDict; // 0x40
	protected static Dictionary<int, string> m_RaceDic; // 0x48
	protected static Dictionary<int, string> m_RaceDicLow; // 0x50
	public const uint DEFAULT_HAIR_ID = 211000000;
	public const uint DEFAULT_FACE_ID = 208000000;
	public const uint DEFAULT_HEAD_ADDITIVE_ID = 214000000;

	// Properties
	public static Color FemaleStartColor { get; }
	public static Color AvatarStartColor { get; }
	public static Color AvatarEndColor { get; }

	// Methods

	// RVA: 0x46747A0 Offset: 0x46747A0 VA: 0x46747A0
	public static Color get_FemaleStartColor() { }

	// RVA: 0x4674978 Offset: 0x4674978 VA: 0x4674978
	public static Color get_AvatarStartColor() { }

	// RVA: 0x4674B58 Offset: 0x4674B58 VA: 0x4674B58
	public static Color get_AvatarEndColor() { }

	// RVA: 0x4674D38 Offset: 0x4674D38 VA: 0x4674D38
	public static Color GetSkinColor(float v) { }

	// RVA: 0x4674E48 Offset: 0x4674E48 VA: 0x4674E48
	public static Color GetFemaleSkinColor(float v) { }

	// RVA: 0x467502C Offset: 0x467502C VA: 0x467502C
	public static Dictionary<int, string> AvatarSlotDict() { }

	// RVA: 0x46750D0 Offset: 0x46750D0 VA: 0x46750D0
	public static Dictionary<int, string> AvatarCanEquipSlotDict() { }

	// RVA: 0x4675174 Offset: 0x4675174 VA: 0x4675174
	public static bool IsFemale(uint avatar_id) { }

	// RVA: 0x467521C Offset: 0x467521C VA: 0x467521C
	public static bool IsDefaultClothesID(uint id) { }

	// RVA: 0x46752A4 Offset: 0x46752A4 VA: 0x46752A4
	public static bool IsDefaultClothesWithNoDefaultRecipe(uint id) { }

	// RVA: 0x467531C Offset: 0x467531C VA: 0x467531C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x467537C Offset: 0x467537C VA: 0x467537C
	public void .ctor() { }

	// RVA: 0x4675384 Offset: 0x4675384 VA: 0x4675384
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EWardrobeType // TypeDefIndex: 25343
{

	// Fields
	public int value__; // 0x0
	public const UIModelAvatarBase.EWardrobeType CLOTHESTYPENONE = 0;
	public const UIModelAvatarBase.EWardrobeType Head = 1;
	public const UIModelAvatarBase.EWardrobeType Hands = 2;
	public const UIModelAvatarBase.EWardrobeType Chest = 3;
	public const UIModelAvatarBase.EWardrobeType Legs = 4;
	public const UIModelAvatarBase.EWardrobeType Feet = 5;
	public const UIModelAvatarBase.EWardrobeType Waist = 6;
	public const UIModelAvatarBase.EWardrobeType Eye = 7;
	public const UIModelAvatarBase.EWardrobeType Face = 8;
	public const UIModelAvatarBase.EWardrobeType Parachute = 9;
	public const UIModelAvatarBase.EWardrobeType ParachuteBag = 10;
	public const UIModelAvatarBase.EWardrobeType Hair = 11;
	public const UIModelAvatarBase.EWardrobeType Set = 12;
	public const UIModelAvatarBase.EWardrobeType BagPack = 13;
	public const UIModelAvatarBase.EWardrobeType HeadAdditive = 14;
	public const UIModelAvatarBase.EWardrobeType EventTrigger = 20;
	public const UIModelAvatarBase.EWardrobeType All = 21;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGenderType // TypeDefIndex: 25344
{

	// Fields
	public int value__; // 0x0
	public const UIModelAvatarBase.EGenderType GENDERTYPENONE = 0;
	public const UIModelAvatarBase.EGenderType Woman = 1;
	public const UIModelAvatarBase.EGenderType Man = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHairType // TypeDefIndex: 25345
{

	// Fields
	public int value__; // 0x0
	public const UIModelAvatarBase.EHairType HAIRTYPENONE = 0;
	public const UIModelAvatarBase.EHairType SINGLEHAIR = 1;
	public const UIModelAvatarBase.EHairType DOUBLEHAIR = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EClothGenderType // TypeDefIndex: 25346
{

	// Fields
	public int value__; // 0x0
	public const UIModelAvatarBase.EClothGenderType GENDERTYPENONE = 0;
	public const UIModelAvatarBase.EClothGenderType Woman = 1;
	public const UIModelAvatarBase.EClothGenderType Man = 2;
	public const UIModelAvatarBase.EClothGenderType Common = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAvatarType // TypeDefIndex: 25347
{

	// Fields
	public int value__; // 0x0
	public const UIModelAvatarBase.EAvatarType AVATARTYPENONE = 0;
	public const UIModelAvatarBase.EAvatarType DefaultCharacter = 1;
	public const UIModelAvatarBase.EAvatarType CharacterWithSkill = 2;
	public const UIModelAvatarBase.EAvatarType OnlyCharacter = 3;
	public const UIModelAvatarBase.EAvatarType OnlySkill = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AvatarSkin // TypeDefIndex: 25348
{

	// Fields
	public Color color; // 0x10
	public float colorNormalized; // 0x20
	public uint avatar_id; // 0x24
	public uint skin_color; // 0x28

	// Methods

	// RVA: 0x4675934 Offset: 0x4675934 VA: 0x4675934
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AvatarCloth // TypeDefIndex: 25349
{

	// Fields
	public Dictionary<int, uint> ClothDict; // 0x10

	// Methods

	// RVA: 0x4675960 Offset: 0x4675960 VA: 0x4675960
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarData // TypeDefIndex: 25350
{

	// Fields
	public bool dirty; // 0x10
	public uint avatarID; // 0x14
	public bool isFemale; // 0x18
	public uint skin_color; // 0x1C
	public UIModelAvatarBase.EHairType hairType; // 0x20
	public Dictionary<int, uint> ClothDict; // 0x28

	// Methods

	// RVA: 0x4675968 Offset: 0x4675968 VA: 0x4675968
	public static UIModelAvatarBase.AvatarData Clone(UIModelAvatarBase.AvatarData sr) { }

	// RVA: 0x4675AFC Offset: 0x4675AFC VA: 0x4675AFC
	public void .ctor() { }
}
