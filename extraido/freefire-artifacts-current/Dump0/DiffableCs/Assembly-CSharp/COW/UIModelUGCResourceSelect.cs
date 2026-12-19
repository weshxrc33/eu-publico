// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCResourceSelect : UIBaseModel // TypeDefIndex: 27401
{

	// Fields
	private Dictionary<uint, List<GNLMCDANCJO>> DataMaps; // 0x20
	private Dictionary<uint, Dictionary<string, GNLMCDANCJO>> DataResIDDictionary; // 0x28
	private Dictionary<uint, Dictionary<uint, GNLMCDANCJO>> DataIDDictionary; // 0x30
	private Dictionary<uint, Dictionary<uint, int>> PlayerDynamicResDic; // 0x38
	private UGCAssetExplorer m_ugcExplorer; // 0x40
	private uint m_generatedUniqueID; // 0x48
	private List<UIModelUGCResourceSelect.AvatarEditorTabData> m_avatarEditorFirstTabs; // 0x50
	private List<UIModelUGCResourceSelect.AvatarEditorTabData> m_avatarEditorAvatarTabs; // 0x58
	private List<UIModelUGCResourceSelect.AvatarEditorTabData> m_avatarEditorClothTabs; // 0x60
	private List<UIModelUGCResourceSelect.AvatarEditorTabData> m_avatarEditorAnimationTabs; // 0x68
	private UIModelUGCResourceSelect.AvatarEditorItemData m_avatarEditorNullItem; // 0x70
	private List<UIModelUGCResourceSelect.AvatarEditorTabData> m_avatarEditorMaleAvatarItems; // 0x78
	private List<UIModelUGCResourceSelect.AvatarEditorTabData> m_avatarEditorFemaleAvatarItems; // 0x80
	private List<UIModelUGCResourceSelect.AvatarEditorTabData> m_avatarEditorPetAvatarItems; // 0x88
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorMaleAllClothItems; // 0x90
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorFemaleAllClothItems; // 0x98
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorCommonClothItems; // 0xA0
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorAllAvatarItems; // 0xA8
	private Dictionary<uint, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorPetClothesItems; // 0xB0
	private Dictionary<uint, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorPetEmoteItems; // 0xB8
	private Dictionary<uint, UIModelUGCResourceSelect.AvatarEditorItemData> m_avatarEditorFFItemID2Item; // 0xC0
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorEmotes; // 0xC8
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorAnimationStates; // 0xD0
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorAnimationStates_AIGenerate; // 0xD8
	private Dictionary<int, List<UIModelUGCResourceSelect.AvatarEditorItemData>> m_avatarEditorAnimationStates_FF; // 0xE0
	private List<WorkshopNPCRigName> m_avatarEditorNPCRigNameList; // 0xE8

	// Properties
	public UGCAssetExplorer UGCAssetExplorer { get; }

	// Methods

	// RVA: 0x4DAEA28 Offset: 0x4DAEA28 VA: 0x4DAEA28 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DAEA88 Offset: 0x4DAEA88 VA: 0x4DAEA88
	public UGCAssetExplorer get_UGCAssetExplorer() { }

	// RVA: 0x4DAEBAC Offset: 0x4DAEBAC VA: 0x4DAEBAC
	private uint GenerateUniqueID() { }

	// RVA: 0x4DAEAE8 Offset: 0x4DAEAE8 VA: 0x4DAEAE8
	private void EnsureUGCExplorer() { }

	// RVA: 0x4DAEC0C Offset: 0x4DAEC0C VA: 0x4DAEC0C
	public void DestroyUGCExplorer() { }

	// RVA: 0x4DAEC90 Offset: 0x4DAEC90 VA: 0x4DAEC90
	public void RegisterRefreshResourcesEvent() { }

	// RVA: 0x4DAEDB8 Offset: 0x4DAEDB8 VA: 0x4DAEDB8
	private void OnLocalFileChanged(int value) { }

	// RVA: 0x4DAF2E0 Offset: 0x4DAF2E0 VA: 0x4DAF2E0
	private List<GNLMCDANCJO> GetListFromExplorer(MFABJLNMPLP resourceType, string tag, Func<UGCAssetMetadata, GNLMCDANCJO> createStub) { }

	// RVA: 0x4DAF724 Offset: 0x4DAF724 VA: 0x4DAF724
	private List<GNLMCDANCJO> GetTextureListFromExplorer() { }

	// RVA: 0x4DAF848 Offset: 0x4DAF848 VA: 0x4DAF848
	private List<GNLMCDANCJO> GetIconListFromExplorer() { }

	// RVA: 0x4DAF8D4 Offset: 0x4DAF8D4 VA: 0x4DAF8D4
	private List<GNLMCDANCJO> GetVfxListFromExplorer() { }

	// RVA: 0x4DAF960 Offset: 0x4DAF960 VA: 0x4DAF960
	private List<GNLMCDANCJO> GetSkyEnvListFromExplorer() { }

	// RVA: 0x4DAF9EC Offset: 0x4DAF9EC VA: 0x4DAF9EC
	private List<GNLMCDANCJO> GetSoundListFromExplorer() { }

	// RVA: 0x4DAFB10 Offset: 0x4DAFB10 VA: 0x4DAFB10
	private List<GNLMCDANCJO> GetTimelineList() { }

	// RVA: 0x4DB0044 Offset: 0x4DB0044 VA: 0x4DB0044
	private List<GNLMCDANCJO> GetHudListFromExplorer() { }

	// RVA: 0x4DB0168 Offset: 0x4DB0168 VA: 0x4DB0168
	private List<GNLMCDANCJO> GetObjectListFromExplorer() { }

	// RVA: 0x4DB01F4 Offset: 0x4DB01F4 VA: 0x4DB01F4
	private List<GNLMCDANCJO> GetItemListFromExplorer() { }

	// RVA: 0x4DB0280 Offset: 0x4DB0280 VA: 0x4DB0280
	private List<GNLMCDANCJO> GetItemGeneratorListFromExplorer() { }

	// RVA: 0x4DB030C Offset: 0x4DB030C VA: 0x4DB030C
	private List<GNLMCDANCJO> GetWeaponGeneratorListFromExplorer() { }

	// RVA: 0x4DB0398 Offset: 0x4DB0398 VA: 0x4DB0398
	private List<GNLMCDANCJO> GetClothesListFromExplorer() { }

	// RVA: 0x4DB0424 Offset: 0x4DB0424 VA: 0x4DB0424
	private List<GNLMCDANCJO> GetNPCAvatarListFromExplorer() { }

	// RVA: 0x4DB04B0 Offset: 0x4DB04B0 VA: 0x4DB04B0
	private List<GNLMCDANCJO> GetPetClothesListFromExplorer() { }

	// RVA: 0x4DB053C Offset: 0x4DB053C VA: 0x4DB053C
	private List<GNLMCDANCJO> GetPetEmoteListFromExplorer() { }

	// RVA: 0x4DB05C8 Offset: 0x4DB05C8 VA: 0x4DB05C8
	private List<GNLMCDANCJO> GetNPCAnimStateClipListFromExplorer() { }

	// RVA: 0x4DB0654 Offset: 0x4DB0654 VA: 0x4DB0654
	private List<GNLMCDANCJO> GetWeaponSkinListFromExplorer() { }

	// RVA: 0x4DB06E0 Offset: 0x4DB06E0 VA: 0x4DB06E0
	private List<GNLMCDANCJO> GetEmoteListFromExplorer() { }

	// RVA: 0x4DB076C Offset: 0x4DB076C VA: 0x4DB076C
	private List<GNLMCDANCJO> GetVehicleSkinListFromExplorer() { }

	// RVA: 0x4DB07F8 Offset: 0x4DB07F8 VA: 0x4DB07F8
	private List<GNLMCDANCJO> GetBagSkinListFromExplorer() { }

	// RVA: 0x4DB0884 Offset: 0x4DB0884 VA: 0x4DB0884
	private List<GNLMCDANCJO> GetAvatarSkillListFromExplorer() { }

	// RVA: 0x4DB0910 Offset: 0x4DB0910 VA: 0x4DB0910
	private List<GNLMCDANCJO> GetPetSkillListFromConfig() { }

	// RVA: 0x4DB1124 Offset: 0x4DB1124 VA: 0x4DB1124
	public void LoadTables(UIModelUGCResourceSelect.ETableType tableFlags) { }

	// RVA: 0x4DAEE8C Offset: 0x4DAEE8C VA: 0x4DAEE8C
	public void MarkReload(UIModelUGCResourceSelect.ETableType tableTypes) { }

	// RVA: 0x4DB14FC Offset: 0x4DB14FC VA: 0x4DB14FC
	private void MakeSureTableLoaded(UIModelUGCResourceSelect.ETableType tableType) { }

	// RVA: -1 Offset: -1
	private void LoadSortAndBuild<T>(UIModelUGCResourceSelect.ETableType tableType, List<T> rawList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E235C Offset: 0x79E235C VA: 0x79E235C
	|-UIModelUGCResourceSelect.LoadSortAndBuild<object>
	*/

	// RVA: 0x4DB23FC Offset: 0x4DB23FC VA: 0x4DB23FC
	public List<GNLMCDANCJO> GetResourceDataList(UIModelUGCResourceSelect.ETableType tableType) { }

	[IDTag(0)]
	// RVA: 0x4DB24E8 Offset: 0x4DB24E8 VA: 0x4DB24E8
	public void GetResourceDataByType(UIModelUGCResourceSelect.ETableType tableType, int itemType, List<object> retDataList) { }

	[IDTag(1)]
	// RVA: 0x4DB27B8 Offset: 0x4DB27B8 VA: 0x4DB27B8
	public void GetResourceDataByType(UIModelUGCResourceSelect.ETableType tableType, int itemType, int itemSubType, List<object> retDataList) { }

	// RVA: 0x4DB2BC8 Offset: 0x4DB2BC8 VA: 0x4DB2BC8
	public void GetResourceData(UIModelUGCResourceSelect.ETableType tableType, List<object> retDataList) { }

	// RVA: 0x4DB2E68 Offset: 0x4DB2E68 VA: 0x4DB2E68
	public GNLMCDANCJO GetResourceDataByResID(UIModelUGCResourceSelect.ETableType tableType, string resID) { }

	// RVA: 0x4DB2FB0 Offset: 0x4DB2FB0 VA: 0x4DB2FB0
	public GNLMCDANCJO GetResourceDataByID(UIModelUGCResourceSelect.ETableType tableType, uint id) { }

	// RVA: 0x4DB30F8 Offset: 0x4DB30F8 VA: 0x4DB30F8
	public static void TryPreviewResource(ValueData valueData) { }

	// RVA: 0x4DB31B4 Offset: 0x4DB31B4 VA: 0x4DB31B4
	public static bool TryExtSelect(ValueData valueData, Action<string, int> callback) { }

	[IDTag(0)]
	// RVA: 0x4DB3810 Offset: 0x4DB3810 VA: 0x4DB3810
	public static string GetEntityName(UIModelUGCResourceSelect.ETableType tableType, int itemID) { }

	[IDTag(1)]
	// RVA: 0x4DB3990 Offset: 0x4DB3990 VA: 0x4DB3990
	public static string GetEntityName(uint itemID) { }

	// RVA: 0x4DB39F4 Offset: 0x4DB39F4 VA: 0x4DB39F4
	public void AddUGCDynamicLegalRes(UIModelUGCResourceSelect.ETableType resType, uint resID) { }

	// RVA: 0x4DB3BBC Offset: 0x4DB3BBC VA: 0x4DB3BBC
	public void RemoveUGCDynamicLegalRes(UIModelUGCResourceSelect.ETableType resType, uint resID) { }

	// RVA: 0x4DB3D94 Offset: 0x4DB3D94 VA: 0x4DB3D94
	public bool CheckIsDynamicRes(UIModelUGCResourceSelect.ETableType type, uint resID) { }

	// RVA: 0x4DB3EBC Offset: 0x4DB3EBC VA: 0x4DB3EBC
	public List<UIModelUGCResourceSelect.AvatarEditorTabData> GetAvatarEditorFirstTabList() { }

	// RVA: 0x4DB4344 Offset: 0x4DB4344 VA: 0x4DB4344
	public List<UIModelUGCResourceSelect.AvatarEditorTabData> GetAvatarEditorAvatarTabList() { }

	// RVA: 0x4DB4718 Offset: 0x4DB4718 VA: 0x4DB4718
	public List<UIModelUGCResourceSelect.AvatarEditorTabData> GetAvatarEditorAnimationTabList() { }

	// RVA: 0x4DB4A0C Offset: 0x4DB4A0C VA: 0x4DB4A0C
	public List<UIModelUGCResourceSelect.AvatarEditorTabData> GetAvatarEditorClothTabList(bool refreshCount, bool isFemale) { }

	// RVA: 0x4DB588C Offset: 0x4DB588C VA: 0x4DB588C
	public List<UIModelUGCResourceSelect.AvatarEditorItemData> GetAvatarEditorClothItemsNoSex(UIModelUGCResourceSelect.EAvatarFirstTab tabIDEnum) { }

	// RVA: 0x4DB53BC Offset: 0x4DB53BC VA: 0x4DB53BC
	public List<UIModelUGCResourceSelect.AvatarEditorItemData> GetAvatarEditorItems(UIModelUGCResourceSelect.EAvatarFirstTab tabIDEnum, bool isFemale) { }

	// RVA: 0x4DB5E3C Offset: 0x4DB5E3C VA: 0x4DB5E3C
	public List<UIModelUGCResourceSelect.AvatarEditorItemData> GetAvatarEditorAvatarItems(UIModelUGCResourceSelect.EAvatarFirstTab tabIDEnum) { }

	// RVA: 0x4DB624C Offset: 0x4DB624C VA: 0x4DB624C
	public List<UIModelUGCResourceSelect.AvatarEditorItemData> GetAvatarEditorPetClothesItems(uint petID) { }

	// RVA: 0x4DB6640 Offset: 0x4DB6640 VA: 0x4DB6640
	public List<UIModelUGCResourceSelect.AvatarEditorItemData> GetAvatarEditorPetEmoteItems(uint petID) { }

	// RVA: 0x4DB6A40 Offset: 0x4DB6A40 VA: 0x4DB6A40
	public List<UIModelUGCResourceSelect.AvatarEditorItemData> GetAvatarEditorAnimationStateItems(int avatarType, int subAnimationType = -1) { }

	// RVA: 0x4DB6F54 Offset: 0x4DB6F54 VA: 0x4DB6F54
	public List<UIModelUGCResourceSelect.AvatarEditorItemData> GetAvatarEditorEmoteItems(int avatarType) { }

	// RVA: 0x4DB7330 Offset: 0x4DB7330 VA: 0x4DB7330
	public List<WorkshopNPCRigName> GetAvatarEditorRigNames() { }

	// RVA: 0x4DB7458 Offset: 0x4DB7458 VA: 0x4DB7458
	public UIModelUGCResourceSelect.AvatarEditorItemData LookupAvatarEditorItem(uint FFItemID) { }

	// RVA: 0x4DB5D28 Offset: 0x4DB5D28 VA: 0x4DB5D28
	public UIModelUGCResourceSelect.AvatarEditorItemData GetAvatarEditorNullItem() { }

	// RVA: 0x4DB751C Offset: 0x4DB751C VA: 0x4DB751C
	public UIModelUGCResourceSelect.AvatarEditorItemData GetAvatarEditorItemByWeaponID(uint nWeaponID) { }

	// RVA: 0x4DB22F4 Offset: 0x4DB22F4 VA: 0x4DB22F4
	private GNLMCDANCJO GetNoneSkin() { }

	// RVA: 0x4DB7664 Offset: 0x4DB7664 VA: 0x4DB7664
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4DB7920 Offset: 0x4DB7920 VA: 0x4DB7920
	private GNLMCDANCJO <GetTextureListFromExplorer>b__16_0(UGCAssetMetadata md) { }

	[CompilerGenerated]
	// RVA: 0x4DB7B2C Offset: 0x4DB7B2C VA: 0x4DB7B2C
	private GNLMCDANCJO <GetSoundListFromExplorer>b__20_0(UGCAssetMetadata md) { }

	[CompilerGenerated]
	// RVA: 0x4DB7D1C Offset: 0x4DB7D1C VA: 0x4DB7D1C
	private GNLMCDANCJO <GetHudListFromExplorer>b__22_0(UGCAssetMetadata md) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
public enum ETableType // TypeDefIndex: 27394
{

	// Fields
	public int value__; // 0x0
	public const UIModelUGCResourceSelect.ETableType enIcon = 1;
	public const UIModelUGCResourceSelect.ETableType enVFX = 2;
	public const UIModelUGCResourceSelect.ETableType enSound = 4;
	public const UIModelUGCResourceSelect.ETableType enObject = 8;
	public const UIModelUGCResourceSelect.ETableType enItem = 16;
	public const UIModelUGCResourceSelect.ETableType enSkyEnv = 32;
	public const UIModelUGCResourceSelect.ETableType enTexture = 64;
	public const UIModelUGCResourceSelect.ETableType enItemGenerator = 128;
	public const UIModelUGCResourceSelect.ETableType enWeaponGenerator = 256;
	public const UIModelUGCResourceSelect.ETableType enClothes = 512;
	public const UIModelUGCResourceSelect.ETableType enWeaponSkin = 1024;
	public const UIModelUGCResourceSelect.ETableType enEmote = 2048;
	public const UIModelUGCResourceSelect.ETableType enVehicleSkin = 4096;
	public const UIModelUGCResourceSelect.ETableType enBagSkin = 8192;
	public const UIModelUGCResourceSelect.ETableType enAvatarSkill = 16384;
	public const UIModelUGCResourceSelect.ETableType enNPCAvatar = 32768;
	public const UIModelUGCResourceSelect.ETableType enPetClothes = 65536;
	public const UIModelUGCResourceSelect.ETableType enPetEmote = 131072;
	public const UIModelUGCResourceSelect.ETableType enNPCRigName = 262144;
	public const UIModelUGCResourceSelect.ETableType enNPCAnimStateClip = 524288;
	public const UIModelUGCResourceSelect.ETableType enDialogueStyle = 1048576;
	public const UIModelUGCResourceSelect.ETableType enHud = 2097152;
	public const UIModelUGCResourceSelect.ETableType enTimeline = 4194304;
	public const UIModelUGCResourceSelect.ETableType enPetSkill = 8388608;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAvatarFirstTab // TypeDefIndex: 27395
{

	// Fields
	public int value__; // 0x0
	public const UIModelUGCResourceSelect.EAvatarFirstTab enNone = 0;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothTShirt = 3;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothLeg = 4;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothShoes = 5;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothFace = 8;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothHead = 11;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothSet = 12;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothTattoo = 14;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothWeapon = 201;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enClothBag = 202;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enAnimationState = 210;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enAnimationEmote = 211;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enAnimationState_AI = 212;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enModel = 101;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enCloth = 102;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enBone = 103;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enAnimation = 104;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enFemaleAvatar = 1001;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enMaleAvatar = 1002;
	public const UIModelUGCResourceSelect.EAvatarFirstTab enPetAvatar = 1003;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarEditorTabData // TypeDefIndex: 27396
{

	// Fields
	public int TabID; // 0x10
	public string TabNameKey; // 0x18
	public string TabIcon; // 0x20
	public int ChildItemCount; // 0x28
	public bool IsEnable; // 0x2C

	// Methods

	// RVA: 0x4DB4334 Offset: 0x4DB4334 VA: 0x4DB4334
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAvatarEditorItemType // TypeDefIndex: 27397
{

	// Fields
	public int value__; // 0x0
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enNone = 0;
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enCloth = 1;
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enAvatar = 2;
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enPet = 3;
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enWeapon = 4;
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enEmote = 5;
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enBag = 6;
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enNull = 7;
	public const UIModelUGCResourceSelect.EAvatarEditorItemType enAnimationState = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarEditorItemData // TypeDefIndex: 27398
{

	// Fields
	public UIModelUGCResourceSelect.EAvatarEditorItemType FFItemType; // 0x10
	public int FFItemID; // 0x14
	public GNLMCDANCJO BaseResData; // 0x18

	// Methods

	// RVA: 0x4DB5E34 Offset: 0x4DB5E34 VA: 0x4DB5E34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27399
{

	// Fields
	public static readonly UIModelUGCResourceSelect.<>c <>9; // 0x0
	public static Comparison<UGCAssetMetadata> <>9__15_0; // 0x8

	// Methods

	// RVA: 0x4DB7F24 Offset: 0x4DB7F24 VA: 0x4DB7F24
	private static void .cctor() { }

	// RVA: 0x4DB7F88 Offset: 0x4DB7F88 VA: 0x4DB7F88
	public void .ctor() { }

	// RVA: 0x4DB7F90 Offset: 0x4DB7F90 VA: 0x4DB7F90
	internal int <GetListFromExplorer>b__15_0(UGCAssetMetadata a, UGCAssetMetadata b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c__41<T> // TypeDefIndex: 27400
{

	// Fields
	public static readonly UIModelUGCResourceSelect.<>c__41<T> <>9; // 0x0
	public static Func<GNLMCDANCJO, int> <>9__41_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3208C Offset: 0x7B3208C VA: 0x7B3208C
	|-UIModelUGCResourceSelect.<>c__41<object>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3225C Offset: 0x7B3225C VA: 0x7B3225C
	|-UIModelUGCResourceSelect.<>c__41<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal int <LoadSortAndBuild>b__41_0(GNLMCDANCJO item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32264 Offset: 0x7B32264 VA: 0x7B32264
	|-UIModelUGCResourceSelect.<>c__41<object>.<LoadSortAndBuild>b__41_0
	*/
}
