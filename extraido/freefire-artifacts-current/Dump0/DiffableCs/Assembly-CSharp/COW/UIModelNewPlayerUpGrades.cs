// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNewPlayerUpGrades : UIBaseModel // TypeDefIndex: 24930
{

	// Fields
	private NewPlayerTargetData m_TrainIslandData; // 0x20
	private NewPlayerTargetData m_RankGameData; // 0x28
	private List<NewPlayerTargetData> m_LevelUpRewardDataList; // 0x30
	private Dictionary<int, int> m_CanShowLevelUpBubbleMap; // 0x38
	private UIModelProfile m_ModelProfile; // 0x40
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x48
	private bool m_RankGameTypeToGuideAfterRankedFlg; // 0x50
	private int m_RankModePreferenceCount; // 0x54
	private float m_ModePreference; // 0x58
	private Dictionary<uint, List<NewPlayerTargetData>> m_NewPlayerTargetDataDic; // 0x60
	public List<uint> LevelUpRewardAvatarId; // 0x68
	public List<uint> NewPlayerTaskAvatarId; // 0x70

	// Properties
	public NewPlayerTargetData TrainIslandData { get; }
	public NewPlayerTargetData RankGameData { get; }
	public List<NewPlayerTargetData> LevelUpRewardDataList { get; }

	// Methods

	// RVA: 0x455A138 Offset: 0x455A138 VA: 0x455A138
	public NewPlayerTargetData get_TrainIslandData() { }

	// RVA: 0x455A198 Offset: 0x455A198 VA: 0x455A198
	public NewPlayerTargetData get_RankGameData() { }

	// RVA: 0x455A1F8 Offset: 0x455A1F8 VA: 0x455A1F8
	public List<NewPlayerTargetData> get_LevelUpRewardDataList() { }

	// RVA: 0x455A258 Offset: 0x455A258 VA: 0x455A258 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x455A2B8 Offset: 0x455A2B8 VA: 0x455A2B8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x455A328 Offset: 0x455A328 VA: 0x455A328 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x455A398 Offset: 0x455A398 VA: 0x455A398 Slot: 4
	public override void Init() { }

	// RVA: 0x455A3FC Offset: 0x455A3FC VA: 0x455A3FC
	public void InitAfterLogin() { }

	// RVA: 0x455AE64 Offset: 0x455AE64 VA: 0x455AE64
	public bool CheckSpecGotoGuide(ENewbieGuideType guideType) { }

	// RVA: 0x455AEF0 Offset: 0x455AEF0 VA: 0x455AEF0
	public ENewbieGuideType RankGameTypeToGuide() { }

	// RVA: 0x455B264 Offset: 0x455B264 VA: 0x455B264
	private ENewbieGuideType RankGameTypeToGuideBeforeRanked() { }

	// RVA: 0x455B1E0 Offset: 0x455B1E0 VA: 0x455B1E0
	private ENewbieGuideType RankGameTypeToGuideAfterRanked(uint brTimes, uint csTimes) { }

	// RVA: 0x455B48C Offset: 0x455B48C VA: 0x455B48C
	private ENewbieGuideType BRorCSGame(uint brTimes, uint csTimes) { }

	// RVA: 0x455ACAC Offset: 0x455ACAC VA: 0x455ACAC
	private void GenerateLevelUpRewardBubbleMap() { }

	// RVA: 0x455B5BC Offset: 0x455B5BC VA: 0x455B5BC
	public bool IsUserGuest() { }

	// RVA: 0x455B66C Offset: 0x455B66C VA: 0x455B66C
	public bool IsLevelUpReward(uint id) { }

	// RVA: 0x455B878 Offset: 0x455B878 VA: 0x455B878
	public bool IsFreeAvatar(uint id) { }

	// RVA: 0x455BA94 Offset: 0x455BA94 VA: 0x455BA94
	public void .ctor() { }

	// RVA: 0x455BD58 Offset: 0x455BD58 VA: 0x455BD58
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x455BD60 Offset: 0x455BD60 VA: 0x455BD60
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x455BD68 Offset: 0x455BD68 VA: 0x455BD68
	public void <>iFixBaseProxy_Init() { }
}
