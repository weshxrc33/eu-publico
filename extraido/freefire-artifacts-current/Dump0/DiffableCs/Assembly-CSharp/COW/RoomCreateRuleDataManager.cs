// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomCreateRuleDataManager : SingletonModule<RoomCreateRuleDataManager> // TypeDefIndex: 25022
{

	// Fields
	public static uint INVALIAD_MAPCONFIGID; // 0x0
	public static uint CSSHOP_WEAPON_TYPETAB; // 0x4
	public static uint CSSHOP_ITEM_TYPETAB; // 0x8
	private bool m_IsRoomCreateRuleDropInited; // 0x12
	private bool m_IsRoomCreateRulesInited; // 0x13
	private Dictionary<string, RoomCreateRuleDataManager.MapConfigInfo> m_MapConfigGroupDic; // 0x18
	private List<HPConfigInfo> m_HPConfigList; // 0x20
	private List<EPConfigInfo> m_EPConfigList; // 0x28
	private List<SpeedConfigInfo> m_SpeedConfigList; // 0x30
	private List<JumpHeightConfigInfo> m_JumpHeightConfigList; // 0x38
	private List<DropListConfigInfo> m_DropListConfigList; // 0x40
	private List<DropListConfigInfo> m_DropListConfigListCS; // 0x48
	private Dictionary<uint, List<ADCSMapData>> m_RoomCSZoneConfigDic; // 0x50
	private List<DropListConfigInfo> m_DropListConfigListBomb; // 0x58
	private List<RoundNumConfigInfo> m_RoundNumConfigList; // 0x60
	private List<InitCoinConfigInfo> m_InitCoinConfigList; // 0x68
	private List<RoundNumConfigInfo> m_FightClubRoundNumConfigList; // 0x70
	private List<ReviveConfigInfo> m_ReviveConfigList; // 0x78
	private List<MatchStartBuffConfig> m_MatchStartBuffList; // 0x80
	private List<RoomCreateRuleHPEPData> m_AirDropTypeList; // 0x88
	private Dictionary<uint, List<RoomCreateCSShopData>> m_CreateRoomCSShopWeaponDic; // 0x90
	private List<RoomCreateCSShopData> m_CreateRoomCSShopWeaponList; // 0x98
	private List<RoomCreateCSShopData> m_CreateRoomCSShopItemList; // 0xA0
	private List<uint> m_CSShopTypeTabList; // 0xA8
	private List<RoomCreateCSEcoData> m_CreateRoomCSEcoList; // 0xB0
	private Dictionary<uint, RoomCrateSettingData> m_RoomCrateSettingDict; // 0xB8
	private Dictionary<uint, List<uint>> m_MapConfigIdDic; // 0xC0
	private Dictionary<uint, Dictionary<uint, List<uint>>> m_ModeMapIdDic; // 0xC8
	private Dictionary<uint, List<PresetRoomCreateRuleInfo>> m_PresetRoomCreateRuleDic; // 0xD0
	private List<uint> m_GameModeIdList; // 0xD8
	private List<uint> m_CreateRoomModeSort; // 0xE0
	private HashSet<uint> m_OnlyShowShopItemSet; // 0xE8

	// Properties
	public List<uint> GameModeIdList { get; }
	public List<uint> CreateRoomModeSort { get; }

	// Methods

	// RVA: 0x457C43C Offset: 0x457C43C VA: 0x457C43C
	public List<uint> get_GameModeIdList() { }

	// RVA: 0x457C508 Offset: 0x457C508 VA: 0x457C508
	public List<uint> get_CreateRoomModeSort() { }

	// RVA: 0x457C700 Offset: 0x457C700 VA: 0x457C700 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x457C778 Offset: 0x457C778 VA: 0x457C778
	private void LoadRoomCreateRuleHPEPData() { }

	// RVA: 0x457D314 Offset: 0x457D314 VA: 0x457D314
	private void LoadRoomCreateCSShop() { }

	// RVA: 0x457D97C Offset: 0x457D97C VA: 0x457D97C
	private void LoadRoomCreateCSEco() { }

	// RVA: 0x457DCD8 Offset: 0x457DCD8 VA: 0x457DCD8
	private void LoadRoomCrateSetting() { }

	// RVA: 0x457E010 Offset: 0x457E010 VA: 0x457E010
	public List<RoomCreateCSShopData> GetCSShopWeaponList(uint type, bool excludeOnlyShow) { }

	// RVA: 0x457E2CC Offset: 0x457E2CC VA: 0x457E2CC
	public List<RoomCreateCSEcoData> GetCSEcoList() { }

	// RVA: 0x457E324 Offset: 0x457E324 VA: 0x457E324
	public List<uint> GetCSShopTypeTabList() { }

	// RVA: 0x457E384 Offset: 0x457E384 VA: 0x457E384
	public RoomCrateSettingData GetRoomCrateSettingData(uint gameMode) { }

	// RVA: 0x457E46C Offset: 0x457E46C VA: 0x457E46C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x457E978 Offset: 0x457E978 VA: 0x457E978
	public void ClearServerDataState() { }

	// RVA: 0x457E9D8 Offset: 0x457E9D8 VA: 0x457E9D8
	public bool IsRoomCreateRuleDropInited() { }

	// RVA: 0x457EA38 Offset: 0x457EA38 VA: 0x457EA38
	public void UpdateRoomCreateRuleDrop(List<RoomCreateRuleDropDesc> list) { }

	// RVA: 0x457F3E8 Offset: 0x457F3E8 VA: 0x457F3E8
	public List<uint> GetModeIDListByRoomType(uint roomType) { }

	// RVA: 0x457F5D0 Offset: 0x457F5D0 VA: 0x457F5D0
	public List<uint> GetMapIDListByGameModeAndRoomType(uint roomType, uint gameMode) { }

	// RVA: 0x457F714 Offset: 0x457F714 VA: 0x457F714
	public uint[] GetMembers(string key) { }

	// RVA: 0x457F83C Offset: 0x457F83C VA: 0x457F83C
	public uint[] GetSpectators(string key) { }

	// RVA: 0x457F964 Offset: 0x457F964 VA: 0x457F964
	public uint[] GetLevelLimits(string key) { }

	// RVA: 0x457FA70 Offset: 0x457FA70 VA: 0x457FA70
	public bool GetAFKPunish(string key) { }

	// RVA: 0x457FB60 Offset: 0x457FB60 VA: 0x457FB60
	public bool GetScoreBoardPrivilege(string key) { }

	// RVA: 0x457FC50 Offset: 0x457FC50 VA: 0x457FC50
	public bool GetRoomVoiceChannelPrivilege(string key) { }

	// RVA: 0x457FD40 Offset: 0x457FD40 VA: 0x457FD40
	public uint GetShowWinState(string key) { }

	// RVA: 0x457FE10 Offset: 0x457FE10 VA: 0x457FE10
	public uint GetMinMembersCount(string key) { }

	// RVA: 0x457FF88 Offset: 0x457FF88 VA: 0x457FF88
	public bool EnableRoomVoiceChat(string key) { }

	// RVA: 0x457FEE8 Offset: 0x457FEE8 VA: 0x457FEE8
	public bool IsKeyValid(string key) { }

	// RVA: 0x4580060 Offset: 0x4580060 VA: 0x4580060
	public string PrintDic() { }

	// RVA: 0x458027C Offset: 0x458027C VA: 0x458027C
	public uint GetFirstMapConfig(uint roomType) { }

	// RVA: 0x45804A8 Offset: 0x45804A8 VA: 0x45804A8
	public List<HPConfigInfo> GetHPConfigList() { }

	// RVA: 0x4580500 Offset: 0x4580500 VA: 0x4580500
	public string GetHPTxtByKey(uint key) { }

	// RVA: 0x4580664 Offset: 0x4580664 VA: 0x4580664
	public List<EPConfigInfo> GetEPConfigList() { }

	// RVA: 0x45806BC Offset: 0x45806BC VA: 0x45806BC
	public string GetEPTxtByKey(uint key) { }

	// RVA: 0x4580820 Offset: 0x4580820 VA: 0x4580820
	public List<SpeedConfigInfo> GetSpeedConfigList() { }

	// RVA: 0x4580878 Offset: 0x4580878 VA: 0x4580878
	public string GetSpeedTxtByKey(uint key) { }

	// RVA: 0x45809DC Offset: 0x45809DC VA: 0x45809DC
	public List<JumpHeightConfigInfo> GetJumpHeightConfigList() { }

	// RVA: 0x4580A34 Offset: 0x4580A34 VA: 0x4580A34
	public string GetJumpHeightTxtByKey(uint key) { }

	// RVA: 0x4580B98 Offset: 0x4580B98 VA: 0x4580B98
	public List<RoundNumConfigInfo> GetFightClubRoundNumConfigList() { }

	// RVA: 0x4580BF0 Offset: 0x4580BF0 VA: 0x4580BF0
	public string GetFightClubRoundNumTxtByKey(uint key) { }

	// RVA: 0x4580D54 Offset: 0x4580D54 VA: 0x4580D54
	public List<RoundNumConfigInfo> GetRoundNumConfigList() { }

	// RVA: 0x4580DAC Offset: 0x4580DAC VA: 0x4580DAC
	public string GetRoundNumTxtByKey(uint key) { }

	// RVA: 0x4580F34 Offset: 0x4580F34 VA: 0x4580F34
	public List<InitCoinConfigInfo> GetInitCoinConfigList() { }

	// RVA: 0x4580F8C Offset: 0x4580F8C VA: 0x4580F8C
	public string GetInitCoinTxtByKey(uint key) { }

	// RVA: 0x45810F0 Offset: 0x45810F0 VA: 0x45810F0
	public List<DropListConfigInfo> GetDropListConfigList(uint configID) { }

	// RVA: 0x4581734 Offset: 0x4581734 VA: 0x4581734
	public IEnumerable<DropListConfigInfo> GetAllDropListConfigs() { }

	// RVA: 0x4581440 Offset: 0x4581440 VA: 0x4581440
	private List<DropListConfigInfo> GetDropListByGameMode(List<DropListConfigInfo> targetList, uint gamemode) { }

	// RVA: 0x4581804 Offset: 0x4581804 VA: 0x4581804
	public string GetDropListTxtById(uint id, uint configID) { }

	// RVA: 0x45819C8 Offset: 0x45819C8 VA: 0x45819C8
	public DropListConfigInfo GetDropListConfigInfo(uint id, uint configID) { }

	// RVA: 0x4581B0C Offset: 0x4581B0C VA: 0x4581B0C
	public List<ReviveConfigInfo> GetReviveConfigList() { }

	// RVA: 0x4581B64 Offset: 0x4581B64 VA: 0x4581B64
	public string GetReviveSwitchTxtByKey(uint key) { }

	// RVA: 0x4581CC8 Offset: 0x4581CC8 VA: 0x4581CC8
	public List<MatchStartBuffConfig> GetMatchStartBuffList() { }

	// RVA: 0x4581D20 Offset: 0x4581D20 VA: 0x4581D20
	public string GetMatchStartBuffTxtByKey(uint key) { }

	// RVA: 0x4581E84 Offset: 0x4581E84 VA: 0x4581E84
	public List<RoomCreateRuleHPEPData> GetAirDropTypeList() { }

	// RVA: 0x4581EDC Offset: 0x4581EDC VA: 0x4581EDC
	public string GetAirDropTypeTxtByKey(uint key) { }

	// RVA: 0x4582040 Offset: 0x4582040 VA: 0x4582040
	public bool IsOnlyShowShopItem(uint index) { }

	// RVA: 0x457E164 Offset: 0x457E164 VA: 0x457E164
	private List<RoomCreateCSShopData> ExcludeOnlyShow(List<RoomCreateCSShopData> list) { }

	// RVA: 0x45820E8 Offset: 0x45820E8 VA: 0x45820E8
	public RoundNumConfigInfo GetRoundNumConfigByText(string roundNum) { }

	// RVA: 0x4582244 Offset: 0x4582244 VA: 0x4582244
	public InitCoinConfigInfo GetInitCoinConfigByText(string initCoin) { }

	// RVA: 0x45823A0 Offset: 0x45823A0 VA: 0x45823A0
	public RoomCreateRuleHPEPData GetAirDropTypeConfigByLoc(string locKey) { }

	// RVA: 0x45824FC Offset: 0x45824FC VA: 0x45824FC
	public bool IsRoomCreateRulesInited() { }

	// RVA: 0x458255C Offset: 0x458255C VA: 0x458255C
	public void UpdateRoomCreateRules(List<RoomCreateRuleDesc> list) { }

	// RVA: 0x4583240 Offset: 0x4583240 VA: 0x4583240
	private bool IsPresetRoomCreateRuleMatch(PresetRoomCreateRuleInfo info, MapModeData mapModeData) { }

	// RVA: 0x45832D0 Offset: 0x45832D0 VA: 0x45832D0
	public bool TryGetPresetRoomCreateRule(uint roomRuleID, MapModeData mapModeData, out PresetRoomCreateRuleInfo info) { }

	// RVA: 0x45834D8 Offset: 0x45834D8 VA: 0x45834D8
	public bool TryGetPresetRoomModeData(MapModeData mapModeData, out PresetRoomCreateRuleInfo ruleInfo, out DropListConfigInfo dropInfo) { }

	// RVA: 0x45835E0 Offset: 0x45835E0 VA: 0x45835E0
	public void UpdateRoomCSZoneConfig(List<RoomCSZoneConfigDesc> list) { }

	// RVA: 0x4583A04 Offset: 0x4583A04 VA: 0x4583A04
	public List<ADCSMapData> GetRoomCSZoneConfigList(uint mapId) { }

	// RVA: 0x4583AC0 Offset: 0x4583AC0 VA: 0x4583AC0
	public void .ctor() { }

	// RVA: 0x45841F8 Offset: 0x45841F8 VA: 0x45841F8
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x458424C Offset: 0x458424C VA: 0x458424C
	private int <GetModeIDListByRoomType>b__51_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EConfigType // TypeDefIndex: 25003
{

	// Fields
	public int value__; // 0x0
	public const RoomCreateRuleDataManager.EConfigType EConfigType_HP = 0;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_EP = 1;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_Speed = 2;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_JumpHeight = 3;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_RoundNum = 4;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_InitCoin = 5;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_FightClubRoundNum = 6;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_Revive = 7;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_SpecialCSEnv = 8;
	public const RoomCreateRuleDataManager.EConfigType EConfigType_AirDropType = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MapConfigInfo // TypeDefIndex: 25004
{

	// Fields
	public uint[] members; // 0x10
	public uint[] spectators; // 0x18
	public uint[] levelLimits; // 0x20
	public uint minMemberCnt; // 0x28
	public bool enableVoiceChat; // 0x2C
	public bool afkPunish; // 0x2D
	public bool enableIngameVoice; // 0x2E
	public bool enableScoreBoard; // 0x2F
	public uint showWin; // 0x30

	// Methods

	// RVA: 0x45831F8 Offset: 0x45831F8 VA: 0x45831F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25005
{

	// Fields
	public static readonly RoomCreateRuleDataManager.<>c <>9; // 0x0
	public static Comparison<DropListConfigInfo> <>9__50_0; // 0x8
	public static Comparison<DropListConfigInfo> <>9__50_1; // 0x10
	public static Comparison<DropListConfigInfo> <>9__50_2; // 0x18
	public static Predicate<RoomCreateCSShopData> <>9__91_0; // 0x20

	// Methods

	// RVA: 0x4584330 Offset: 0x4584330 VA: 0x4584330
	private static void .cctor() { }

	// RVA: 0x4584394 Offset: 0x4584394 VA: 0x4584394
	public void .ctor() { }

	// RVA: 0x458439C Offset: 0x458439C VA: 0x458439C
	internal int <UpdateRoomCreateRuleDrop>b__50_0(DropListConfigInfo a, DropListConfigInfo b) { }

	// RVA: 0x45843C8 Offset: 0x45843C8 VA: 0x45843C8
	internal int <UpdateRoomCreateRuleDrop>b__50_1(DropListConfigInfo a, DropListConfigInfo b) { }

	// RVA: 0x45843F4 Offset: 0x45843F4 VA: 0x45843F4
	internal int <UpdateRoomCreateRuleDrop>b__50_2(DropListConfigInfo a, DropListConfigInfo b) { }

	// RVA: 0x4584420 Offset: 0x4584420 VA: 0x4584420
	internal bool <ExcludeOnlyShow>b__91_0(RoomCreateCSShopData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 25006
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x458065C Offset: 0x458065C VA: 0x458065C
	public void .ctor() { }

	// RVA: 0x458443C Offset: 0x458443C VA: 0x458443C
	internal bool <GetHPTxtByKey>b__0(HPConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 25007
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x4580818 Offset: 0x4580818 VA: 0x4580818
	public void .ctor() { }

	// RVA: 0x4584460 Offset: 0x4584460 VA: 0x4584460
	internal bool <GetEPTxtByKey>b__0(EPConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 25008
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x45809D4 Offset: 0x45809D4 VA: 0x45809D4
	public void .ctor() { }

	// RVA: 0x4584484 Offset: 0x4584484 VA: 0x4584484
	internal bool <GetSpeedTxtByKey>b__0(SpeedConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 25009
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x4580B90 Offset: 0x4580B90 VA: 0x4580B90
	public void .ctor() { }

	// RVA: 0x45844A8 Offset: 0x45844A8 VA: 0x45844A8
	internal bool <GetJumpHeightTxtByKey>b__0(JumpHeightConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_0 // TypeDefIndex: 25010
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x4580D4C Offset: 0x4580D4C VA: 0x4580D4C
	public void .ctor() { }

	// RVA: 0x45844CC Offset: 0x45844CC VA: 0x45844CC
	internal bool <GetFightClubRoundNumTxtByKey>b__0(RoundNumConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 25011
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x4580F2C Offset: 0x4580F2C VA: 0x4580F2C
	public void .ctor() { }

	// RVA: 0x45844F0 Offset: 0x45844F0 VA: 0x45844F0
	internal bool <GetRoundNumTxtByKey>b__0(RoundNumConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 25012
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x45810E8 Offset: 0x45810E8 VA: 0x45810E8
	public void .ctor() { }

	// RVA: 0x4584514 Offset: 0x4584514 VA: 0x4584514
	internal bool <GetInitCoinTxtByKey>b__0(InitCoinConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 25013
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x45819C0 Offset: 0x45819C0 VA: 0x45819C0
	public void .ctor() { }

	// RVA: 0x4584538 Offset: 0x4584538 VA: 0x4584538
	internal bool <GetDropListTxtById>b__0(DropListConfigInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 25014
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4581B04 Offset: 0x4581B04 VA: 0x4581B04
	public void .ctor() { }

	// RVA: 0x458455C Offset: 0x458455C VA: 0x458455C
	internal bool <GetDropListConfigInfo>b__0(DropListConfigInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 25015
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x4581CC0 Offset: 0x4581CC0 VA: 0x4581CC0
	public void .ctor() { }

	// RVA: 0x4584580 Offset: 0x4584580 VA: 0x4584580
	internal bool <GetReviveSwitchTxtByKey>b__0(ReviveConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 25016
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x4581E7C Offset: 0x4581E7C VA: 0x4581E7C
	public void .ctor() { }

	// RVA: 0x45845A4 Offset: 0x45845A4 VA: 0x45845A4
	internal bool <GetMatchStartBuffTxtByKey>b__0(MatchStartBuffConfig a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 25017
{

	// Fields
	public uint key; // 0x10

	// Methods

	// RVA: 0x4582038 Offset: 0x4582038 VA: 0x4582038
	public void .ctor() { }

	// RVA: 0x45845C8 Offset: 0x45845C8 VA: 0x45845C8
	internal bool <GetAirDropTypeTxtByKey>b__0(RoomCreateRuleHPEPData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass92_0 // TypeDefIndex: 25018
{

	// Fields
	public string roundNum; // 0x10

	// Methods

	// RVA: 0x458223C Offset: 0x458223C VA: 0x458223C
	public void .ctor() { }

	// RVA: 0x45845EC Offset: 0x45845EC VA: 0x45845EC
	internal bool <GetRoundNumConfigByText>b__0(RoundNumConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 25019
{

	// Fields
	public string initCoin; // 0x10

	// Methods

	// RVA: 0x4582398 Offset: 0x4582398 VA: 0x4582398
	public void .ctor() { }

	// RVA: 0x4584610 Offset: 0x4584610 VA: 0x4584610
	internal bool <GetInitCoinConfigByText>b__0(InitCoinConfigInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 25020
{

	// Fields
	public string locKey; // 0x10

	// Methods

	// RVA: 0x45824F4 Offset: 0x45824F4 VA: 0x45824F4
	public void .ctor() { }

	// RVA: 0x4584634 Offset: 0x4584634 VA: 0x4584634
	internal bool <GetAirDropTypeConfigByLoc>b__0(RoomCreateRuleHPEPData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass98_0 // TypeDefIndex: 25021
{

	// Fields
	public RoomCreateRuleDataManager <>4__this; // 0x10
	public MapModeData mapModeData; // 0x18

	// Methods

	// RVA: 0x45834D0 Offset: 0x45834D0 VA: 0x45834D0
	public void .ctor() { }

	// RVA: 0x4584658 Offset: 0x4584658 VA: 0x4584658
	internal bool <TryGetPresetRoomCreateRule>b__0(PresetRoomCreateRuleInfo e) { }
}
