// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class NewbieGuideEventMgr // TypeDefIndex: 27548
{

	// Fields
	public const string CommonKey = "SystemGuideKey_";
	public const string LoginDay = "First_Loign_Day";
	public const string Competion = "Competion_time";
	public const string Entrance = "RuKou";
	public const string NewRegistered = "NewRegisted_";
	public const string CompetitionKey = "CompetitionKey_";
	public const string CollectionKey = "CollectionKey_";
	public const string RankCompetitionKey = "RankCompetitionKey_";
	public const string ShopKey = "ShopKey_";
	public const string GachaKey = "GachaKey_";
	public const string ClanKey = "ClanKey_";
	public const string LoadoutKey = "LoadoutKey_";
	public const string BuildAvatarAndLoadoutKey = "BuildAvatarAndLoadoutKey_";
	public const string PetDisableBehaviourKey = "PET_DISABLE_BEHAVIOUR_GUIDE";
	public const string BuildPetAndLoadoutKey = "BuildPetAndLoadoutKey_";
	public const string LoadoutPresetKey = "LoadoutPresetKey_";
	public const string LoadoutPresetStepTwoKey = "LoadoutPresetEmptySkillGuide";
	public const string WeaponSkinCustomKey = "WeaponSkinCustomKey_";
	public const string QuickMessageGuide = "QuickMessageGuide";
	public const string GuildFirstKey = "ShowClanMainPageProgressBarGuide";
	public const string Key_Scene_Edit_UGC_Guide = "SCENE_EDIT_UGC_GUIDE";

	// Methods

	// RVA: 0x4E491D8 Offset: 0x4E491D8 VA: 0x4E491D8
	public static bool CheckLevelEqual(uint level) { }

	// RVA: 0x4E49290 Offset: 0x4E49290 VA: 0x4E49290
	public static bool CheckLevelOver(uint level) { }

	// RVA: 0x4E49348 Offset: 0x4E49348 VA: 0x4E49348
	public static bool CheckLevelLess(uint level) { }

	// RVA: 0x4E49400 Offset: 0x4E49400 VA: 0x4E49400
	public static bool CheckAvatarOver(int num) { }

	// RVA: 0x4E494D8 Offset: 0x4E494D8 VA: 0x4E494D8
	public static bool CheckRedTips(NewbieGuideId newbieid, int open) { }

	// RVA: 0x4E49660 Offset: 0x4E49660 VA: 0x4E49660
	public static bool CheckLadderOver(int score) { }

	// RVA: 0x4E49718 Offset: 0x4E49718 VA: 0x4E49718
	public static bool CheckInClan(int open) { }

	// RVA: 0x4E49814 Offset: 0x4E49814 VA: 0x4E49814
	public static bool CheckfriendAccoutNum(int num) { }

	// RVA: 0x4E498F8 Offset: 0x4E498F8 VA: 0x4E498F8
	public static bool CheckFirstDayLogin(int open) { }

	// RVA: 0x4E49C4C Offset: 0x4E49C4C VA: 0x4E49C4C
	public static bool CheckCompetitionNum(int compenum) { }

	// RVA: 0x4E49DAC Offset: 0x4E49DAC VA: 0x4E49DAC
	public static bool CheckAcccoutType(int open) { }

	// RVA: 0x4E49E60 Offset: 0x4E49E60 VA: 0x4E49E60
	public static bool CheckClickNum(NewbieGuideId newbieid, int num) { }

	// RVA: 0x4E4A2BC Offset: 0x4E4A2BC VA: 0x4E4A2BC
	public static bool CheckHasAvatar(uint avatarID) { }

	// RVA: 0x4E4A38C Offset: 0x4E4A38C VA: 0x4E4A38C
	public static bool CheckWeaponSkinNumOverTwo(uint weaponId) { }

	// RVA: 0x4E49ECC Offset: 0x4E49ECC VA: 0x4E49ECC
	private static int GetClickNum(NewbieGuideId newbieid) { }

	// RVA: 0x4E49548 Offset: 0x4E49548 VA: 0x4E49548
	private static bool CheckHasRedTips(NewbieGuideId newbieid) { }

	// RVA: 0x4E4A45C Offset: 0x4E4A45C VA: 0x4E4A45C
	public static string GetRealGuideKey(NewbieGuideId newbieid) { }

	// RVA: 0x4E4AD68 Offset: 0x4E4AD68 VA: 0x4E4AD68
	public static bool GetOldPlayerPrefValue(NewbieGuideId newbieid) { }
}
