// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDataModelGacha // TypeDefIndex: 25140
{

	// Fields
	private static readonly string RULE_CHEST_RULE_TILTE; // 0x0
	private static readonly string RULE_CHEST_RULE_INFO2; // 0x8
	private static readonly string RULE_CHEST_WHEEL_HELP_TAB; // 0x10
	private static readonly string RULE_CHEST_WHEEL_HELP_DESC; // 0x18
	private static readonly string RULE_CHEST_LEGEND_HELP_TAB; // 0x20
	private static readonly string RULE_CHEST_LEGEND_HELP_DESC; // 0x28
	private static readonly string RULE_CHEST_FADED_HELP_TAB; // 0x30
	private static readonly string RULE_CHEST_FADED_HELP_DESC; // 0x38
	private static readonly string RULE_CHEST_HACKER_STORE_HELP_TAB; // 0x40
	private static readonly string RULE_CHEST_HACKER_STORE_HELP_DESC; // 0x48
	private static readonly string RULE_CHEST_NEW_UNLIMITED_TAB; // 0x50
	private static readonly string RULE_CHEST_NEW_UNLIMITED_DESC; // 0x58
	private static readonly string RULE_CHEST_DOUBLEWHEEL_TAB; // 0x60
	private static readonly string RULE_CHEST_DOUBLEWHEEL_DESC; // 0x68
	private const string GachaFreeDraw_Prefs = "GachaFreeDraw";
	public GachaCDNAdData GachaCDNInfo; // 0x10
	public Dictionary<uint, GachaInfoDataBase> GachaAllInfoDic; // 0x18
	public Dictionary<uint, GachaPackageInfoData> GachaPackageInfoDic; // 0x20
	public Dictionary<uint, GachaSpDescData> GachaSpDescDic; // 0x28
	public Dictionary<uint, GachaSpDescData> GachaExchangeDic; // 0x30
	public Dictionary<uint, GachaResultInfo> GachaResultInfoDic; // 0x38
	public Dictionary<ELottery.Type, string> GachaTutorialWndTitleKeyDic; // 0x40
	public Dictionary<ELottery.Type, string> GachaRuleTitleKeyDic; // 0x48
	public Dictionary<ELottery.Type, string> GachaRuleDescKeyDic; // 0x50
	public List<ChestLuckyRemindConfigDesc> GachaLuckyConfigDesc; // 0x58
	private uint m_Month_Max_Reward_Count; // 0x60
	[CompilerGenerated]
	private long <Month_Max_Reward_TS>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <MonthMaxRewardCountHasPlused>k__BackingField; // 0x70

	// Properties
	public uint Month_Max_Reward_Count { get; set; }
	public long Month_Max_Reward_TS { get; set; }
	public bool MonthMaxRewardCountHasPlused { get; set; }

	// Methods

	// RVA: 0x45BFEFC Offset: 0x45BFEFC VA: 0x45BFEFC
	public uint get_Month_Max_Reward_Count() { }

	// RVA: 0x45C00AC Offset: 0x45C00AC VA: 0x45C00AC
	public void set_Month_Max_Reward_Count(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45C0114 Offset: 0x45C0114 VA: 0x45C0114
	public long get_Month_Max_Reward_TS() { }

	[CompilerGenerated]
	// RVA: 0x45C011C Offset: 0x45C011C VA: 0x45C011C
	public void set_Month_Max_Reward_TS(long value) { }

	[CompilerGenerated]
	// RVA: 0x45C0124 Offset: 0x45C0124 VA: 0x45C0124
	public bool get_MonthMaxRewardCountHasPlused() { }

	[CompilerGenerated]
	// RVA: 0x45C012C Offset: 0x45C012C VA: 0x45C012C
	public void set_MonthMaxRewardCountHasPlused(bool value) { }

	// RVA: 0x45BFF5C Offset: 0x45BFF5C VA: 0x45BFF5C
	private void CheckMonthMaxRewardTimeStamp() { }

	// RVA: 0x45C0134 Offset: 0x45C0134 VA: 0x45C0134
	public void .ctor() { }

	// RVA: 0x45C077C Offset: 0x45C077C VA: 0x45C077C
	public void ClearInfoData() { }

	// RVA: 0x45C0848 Offset: 0x45C0848 VA: 0x45C0848
	public void ProcessSpecialDesc(ChestSpecialExchangeDesc desc) { }

	// RVA: 0x45C09B8 Offset: 0x45C09B8 VA: 0x45C09B8 Slot: 4
	public virtual void OnProcessSpecialDesc() { }

	// RVA: 0x45C100C Offset: 0x45C100C VA: 0x45C100C
	public void UpdateMonthMaxRewardCount(uint chestID, CSLotteryRes gachaResult) { }

	// RVA: 0x45C13EC Offset: 0x45C13EC VA: 0x45C13EC
	public void CacheGachaResult(uint chestID, UIModelGacha.GachaDrawType drawType, CSLotteryRes gachaResult) { }

	// RVA: 0x45C1B1C Offset: 0x45C1B1C VA: 0x45C1B1C
	public string GetDefaultChestName(uint chestID, ELottery.Type type) { }

	// RVA: 0x45C1C00 Offset: 0x45C1C00 VA: 0x45C1C00
	public string GetDefaultChestRule(uint chestID, ELottery.Type type) { }

	// RVA: 0x45C1CE4 Offset: 0x45C1CE4 VA: 0x45C1CE4
	public ELottery.Type GetGachaTypeByID(uint gachaID) { }

	// RVA: 0x45C1E34 Offset: 0x45C1E34 VA: 0x45C1E34
	public void ProcessGachaDescInfo(GachaDesc descInfo) { }

	// RVA: 0x45C1330 Offset: 0x45C1330 VA: 0x45C1330
	public GachaInfoDataBase GetGachaInfoByID(uint gachaID) { }

	// RVA: 0x45C1FFC Offset: 0x45C1FFC VA: 0x45C1FFC
	public GachaInfoDataBase GetGachaInfoByForgeID(uint forgeID) { }

	// RVA: 0x45C1D54 Offset: 0x45C1D54 VA: 0x45C1D54
	public ClientChestType GetClientChestTypeByID(uint gachaID) { }

	// RVA: 0x45C2268 Offset: 0x45C2268 VA: 0x45C2268
	public void ProcessGachaFreeDraw() { }

	// RVA: 0x45C1668 Offset: 0x45C1668 VA: 0x45C1668
	public void CacheGachaFreeDraw() { }

	// RVA: 0x45C280C Offset: 0x45C280C VA: 0x45C280C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 25139
{

	// Fields
	public ClientChestType chestType; // 0x10

	// Methods

	// RVA: 0x45C2804 Offset: 0x45C2804 VA: 0x45C2804
	public void .ctor() { }

	// RVA: 0x45C2A98 Offset: 0x45C2A98 VA: 0x45C2A98
	internal bool <ProcessGachaFreeDraw>b__0(GachaFreeDrawInfo item) { }
}
