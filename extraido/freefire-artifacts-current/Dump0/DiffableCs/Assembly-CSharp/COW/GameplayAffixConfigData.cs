// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameplayAffixConfigData : CSVBaseData, IGetId // TypeDefIndex: 11497
{

	// Fields
	private string m_PackedAffixDesc; // 0x10
	public string AffixTitleKey; // 0x18
	public string AffixDescKey; // 0x20
	public string IngameTutorialDesc; // 0x28
	public string[] AffixDescArguments; // 0x30
	public string AffixTutorialCDN; // 0x38
	public uint[] CDNGroupMode; // 0x40
	public string SeasonalTag; // 0x48
	public ResourceID LobbyAffixIconLarge; // 0x50
	public ResourceID LobbyAffixIcon; // 0x54
	public ResourceID IngameTabIcon; // 0x58
	public ResourceID IngameTutorialIcon; // 0x5C
	public ResourceID IngameTutorialPrefabRes; // 0x60
	public int IngameTutorialType; // 0x64
	public ResourceID IngameBigMapAffixIconBg; // 0x68
	public int IngameDisplayTab; // 0x6C
	public uint AffixID; // 0x70
	public ResourceID IngameAffixIcon; // 0x74
	public ResourceID LobbyAffixIconPreview; // 0x78
	public bool HideIngame; // 0x7C
	public bool IngameBigMapAffixIconNoTint; // 0x7D
	public bool ShowMinimapCarousel; // 0x7E
	public bool IngameShowTutorial; // 0x7F
	public ResourceID IngameAffixBottomTipsRes; // 0x80

	// Properties
	public string AffixDesc { get; }

	// Methods

	// RVA: 0x49B5BDC Offset: 0x49B5BDC VA: 0x49B5BDC
	public string get_AffixDesc() { }

	// RVA: 0x49B5D14 Offset: 0x49B5D14 VA: 0x49B5D14 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49B5D70 Offset: 0x49B5D70 VA: 0x49B5D70 Slot: 14
	public uint GetId() { }

	// RVA: 0x49B5DC8 Offset: 0x49B5DC8 VA: 0x49B5DC8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49B5E20 Offset: 0x49B5E20 VA: 0x49B5E20 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49B5E78 Offset: 0x49B5E78 VA: 0x49B5E78 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49B6240 Offset: 0x49B6240 VA: 0x49B6240
	public void .ctor() { }

	// RVA: 0x49B62C8 Offset: 0x49B62C8 VA: 0x49B62C8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49B6314 Offset: 0x49B6314 VA: 0x49B6314
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49B631C Offset: 0x49B631C VA: 0x49B631C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49B6324 Offset: 0x49B6324 VA: 0x49B6324
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
