// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ProfileCustomModuleData : IEventContext // TypeDefIndex: 26835
{

	// Fields
	public int Row; // 0x10
	public int Col; // 0x14
	public object Data; // 0x18
	public ulong ExpireTime; // 0x20
	public uint SerialNumber; // 0x28
	public UIModelProfileCustom.EDataSource DataSource; // 0x2C
	public ProfileCollectionItemTemplate ItemTemplate; // 0x30
	public Vector2Int CellSize; // 0x34
	public int ModuleID; // 0x3C

	// Methods

	// RVA: 0x4BF426C Offset: 0x4BF426C VA: 0x4BF426C
	public ProfileCustomModuleData Clone() { }

	// RVA: 0x4BF433C Offset: 0x4BF433C VA: 0x4BF433C
	public void SetPositionOnlyForGrid(int row, int col) { }

	// RVA: 0x4BF43B0 Offset: 0x4BF43B0 VA: 0x4BF43B0
	private void .ctor() { }

	// RVA: 0x4BF43B8 Offset: 0x4BF43B8 VA: 0x4BF43B8
	public static ProfileCustomModuleData CreateNone() { }

	// RVA: 0x4BF444C Offset: 0x4BF444C VA: 0x4BF444C
	public static ProfileCustomModuleData CreateVault(CSSharedItemData data, uint serialNumber) { }

	// RVA: 0x4BF4514 Offset: 0x4BF4514 VA: 0x4BF4514
	public static ProfileCustomModuleData CreateLoadingCard(CSSharedItemData data, uint serialNumber) { }

	// RVA: 0x4BF45DC Offset: 0x4BF45DC VA: 0x4BF45DC
	public static ProfileCustomModuleData CreateWeaponSkin(WeaponSkinBaseInfo data) { }

	// RVA: 0x4BF468C Offset: 0x4BF468C VA: 0x4BF468C
	public static ProfileCustomModuleData CreateAchievement(AchievementProfileItemData data) { }

	// RVA: 0x4BF473C Offset: 0x4BF473C VA: 0x4BF473C
	public static ProfileCustomModuleData CreateAchievementPoint(AchievementPointData data) { }

	// RVA: 0x4BF47EC Offset: 0x4BF47EC VA: 0x4BF47EC
	public static ProfileCustomModuleData CreateTitle(TitleInfo data, ulong expireTime) { }

	[IDTag(1)]
	// RVA: 0x4BF48B4 Offset: 0x4BF48B4 VA: 0x4BF48B4
	public static ProfileCustomModuleData CreateLeaderBoard(RankingPlayerTitleInfo data, ulong expireTime) { }

	[IDTag(2)]
	// RVA: 0x4BF497C Offset: 0x4BF497C VA: 0x4BF497C
	public static ProfileCustomModuleData CreateLeaderBoard(CSPeakPlayerTitleInfo data, ulong expireTime) { }

	[IDTag(0)]
	// RVA: 0x4BF4A44 Offset: 0x4BF4A44 VA: 0x4BF4A44
	public static ProfileCustomModuleData CreateLeaderBoard(WeaponPowerPlayerTitleInfo data, ulong expireTime) { }

	// RVA: 0x4BF4B0C Offset: 0x4BF4B0C VA: 0x4BF4B0C
	public static ProfileCustomModuleData CreateWeaponProficiency(ProfileCustomWeaponProficiencyData data) { }

	// RVA: 0x4BF4BBC Offset: 0x4BF4BBC VA: 0x4BF4BBC
	public static ProfileCustomModuleData CreateBigEventCollection(ProfileCustomBigEventEquippedData data) { }

	// RVA: 0x4BF4C6C Offset: 0x4BF4C6C VA: 0x4BF4C6C
	public static ProfileCustomModuleData CreateBP(List<BasicEPInfo> data) { }

	// RVA: 0x4BF4D1C Offset: 0x4BF4D1C VA: 0x4BF4D1C
	public static ProfileCustomModuleData CreateOccupation(ProfileCustomOccupationData data) { }

	// RVA: 0x4BF4DCC Offset: 0x4BF4DCC VA: 0x4BF4DCC
	public static ProfileCustomModuleData CreateBattleCard(BattleCardStatsInfo data) { }

	// RVA: 0x4BF4E7C Offset: 0x4BF4E7C VA: 0x4BF4E7C
	public static ProfileCustomModuleData CreateCSPeakBattleCard(BattleCardStatsInfo data) { }

	// RVA: 0x4BF4F2C Offset: 0x4BF4F2C VA: 0x4BF4F2C
	public static ProfileCustomModuleData CreatePrivilegeIcon(ProfileCustomPrivilegeIconData data) { }

	// RVA: 0x4BF4FDC Offset: 0x4BF4FDC VA: 0x4BF4FDC
	public static ProfileCustomModuleData CreateSignature(string data) { }

	// RVA: 0x4BF508C Offset: 0x4BF508C VA: 0x4BF508C
	public static ProfileCustomModuleData CreateCloseFriend(ProfileCustomCloseFriendData data) { }

	// RVA: 0x4BF513C Offset: 0x4BF513C VA: 0x4BF513C
	public static ProfileCustomModuleData CreateClanInfo(ClanInfo data) { }

	// RVA: 0x4BF51EC Offset: 0x4BF51EC VA: 0x4BF51EC
	public static ProfileCustomModuleData CreateClanLeaderBoard(GuildWarPlayerTitleInfo data, ulong expireTime) { }

	// RVA: 0x4BF52B4 Offset: 0x4BF52B4 VA: 0x4BF52B4
	public static ProfileCustomModuleData CreateClanHistoryLeaderBoard(ProfileCustomClanHistoryLeaderBoardData data) { }

	// RVA: 0x4BF5364 Offset: 0x4BF5364 VA: 0x4BF5364
	public static ProfileCustomModuleData CreateSocialMedia(ProfileCustomSocialMediaData data) { }

	// RVA: 0x4BF5414 Offset: 0x4BF5414 VA: 0x4BF5414
	public static ProfileCustomModuleData CreateSparkPet(ProfileCustomSparkPetData data) { }

	// RVA: 0x4BF54C4 Offset: 0x4BF54C4 VA: 0x4BF54C4
	public static ProfileCustomModuleData CreateKOLPrivilegeIcon(ProfileCustomPrivilegeIconData data) { }

	// RVA: 0x4BF5574 Offset: 0x4BF5574 VA: 0x4BF5574
	public static ProfileCustomModuleData CreateVehicle(CSSharedItemData data, uint serialNumber) { }

	// RVA: 0x4BF563C Offset: 0x4BF563C VA: 0x4BF563C
	public static ProfileCustomModuleData CreateFinalShot(CSSharedItemData data, uint serialNumber) { }
}
