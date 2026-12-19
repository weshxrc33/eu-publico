// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLoadout : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 26413
{

	// Fields
	public const uint PropID_SlotChange = 2;
	public const uint PropID_LoadoutChoose = 4;
	public const uint PropID_PlanNameUpdate = 8;
	public const uint PropID_RefreshPlan = 16;
	public const uint PropID_PetSkillUpdate = 32;
	public const uint PropID_RecommendInfoUpdate = 64;
	public const uint PropID_ChangePlan = 128;
	public const uint PropID_PetChange = 256;
	public const uint PropID_AvatarChange = 512;
	public const uint PropID_LoadoutChooseV2 = 1024;
	public const uint PropID_LoadoutBubbleShow = 2048;
	public const uint PropID_SearchResultUpdate = 4096;
	public const uint PropID_PlayerEditPlanUpdate = 8192;
	public const uint PropID_TopRecommenderTabUpdate = 16384;
	public const uint PropID_PresetGuideAvatarSuccess = 32768;
	public const uint PropID_AccountFreshStatsInfoReady = 65536;
	public static int MaxAvatarSkillSlot; // 0x0
	public const int CSBPPlanIndex = 999;
	private int m_CSBPActiveSkillSlotIndex; // 0x1C
	private List<RecommendPlanItem> m_RecommendPlans; // 0x20
	public List<RecommendPlanItem> CurRecommendPlans; // 0x28
	private List<RecommendPlanItem> m_SearchResultList; // 0x30
	private List<RecommendPlanItem> m_KOLRecommendPlans; // 0x38
	private List<PlayerEditRecPlanItem> m_PlayerEditPlans; // 0x40
	private List<PlayerEditRecPlanItem> m_PlayerEditPlansCache; // 0x48
	public List<LoadoutRecommendTabDesc> RecommendModeTab; // 0x50
	public List<RecommenderTabDesc> RecommenderTabs; // 0x58
	public Dictionary<uint, string> AutoModeDict; // 0x60
	public static uint DefaultAutoMode; // 0x4
	public string OnlySkillSprite; // 0x68
	public bool HasRequestPlayerPlan; // 0x70
	public bool ShowDetailSkillDesc; // 0x71
	private Dictionary<uint, PetExpCalculateData> m_PetExpCal; // 0x78
	private Dictionary<int, PlayerPlanItem> m_PlayerPlans; // 0x80
	private Dictionary<int, PlayerPlanItem> m_PrePlayerPlans; // 0x88
	private Dictionary<int, bool> m_PlayerManualModify; // 0x90
	private Dictionary<uint, List<uint>> m_ActiveSkillId2RecSkillList; // 0x98
	private int m_CurrentApplyPlanIndex; // 0xA0
	private int m_CurrentShowPlanIndex; // 0xA4
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xA8
	private UIModelInventory m_ModelInventory; // 0xB0
	private UIModelPet m_ModelPet; // 0xB8
	private UIModelGroup m_ModelGroup; // 0xC0
	private UIModelCustomRoom m_ModelCustomRoom; // 0xC8
	private UIModelMatch m_ModelMatch; // 0xD0
	private UIModelMapOpeningInfo m_ModelMap; // 0xD8
	private int m_MaxBuild; // 0xE0
	private ulong m_LastSendTs; // 0xE8
	private string ShareCodeKey; // 0xF0
	private string ShowDetailSkillDescPrefKey; // 0xF8
	private bool m_IsKOLPlanRequested; // 0x100
	private bool m_IsPlayerEditPlanRequested; // 0x101
	private uint m_NumPlayerEditList; // 0x104
	private bool m_IsShowKOLRec; // 0x108
	private string m_KOLRegion; // 0x110
	private Queue<RequestPresetParam> m_RequestSelectPresetQueue; // 0x118
	private bool m_IsWaitingRequestRes; // 0x120
	private RequestPresetParam m_LastRequestParam; // 0x128
	private Dictionary<uint, IngameBattleStyleLoadoutData> m_LoadoutV2DataDict; // 0x130
	private Dictionary<uint, BattleStyleLoadoutLevelData> m_LoadoutV2AbilityDataDict; // 0x138
	private Dictionary<uint, LoadoutStyleData> m_LoadoutV2StyleDict; // 0x140
	private InventorySwitchDesc m_LoadoutV2Switch; // 0x148
	public const uint DEFAULT_LOADOUTV2ID = 105;
	private bool m_ShowingLoadoutBubble; // 0x150
	private bool m_ShouldShowLoadoutEmptyBox; // 0x151
	private bool m_HasClickedContinuePlayInCurrentSession; // 0x152
	public static string LOADOUT_BUBBLE_SHOWTODAY; // 0x8
	public static string LOADOUT_PRESET_EMPTY_SKILL_GUIDE; // 0x10
	private Dictionary<uint, uint> m_PresetAgentFastMessageClickCount; // 0x158
	private bool m_IsCurrentPlayerKOL; // 0x160
	private uint m_ClaimedNewbiePresetId; // 0x164
	private bool m_AccountFreshStatsInfoReady; // 0x168
	private static List<NewbiePreset> m_NewbiePresetDataList; // 0x18
	private Dictionary<uint, string> m_AvatarId2KeywordDict; // 0x170
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x178
	private bool m_HasGetPlayerEditLoadout; // 0x180
	public string RecPresetVersionKey; // 0x188
	public bool HasRefreshRecTips; // 0x190
	public const string GUIDE_AVATAR_LOADOUT = "GUIDE_AVATAR_LOADOUT";
	public const string GUIDE_PET_LOADOUT = "GUIDE_PET_LOADOUT";
	public const float GUIDE_TIME = 5;
	public const int GUIDE_CTRL_PANEL_DEPTH = 100;
	public const int GUIDE_CTRL_PANEL_DEPTH_IN_NAVIGATION = 29;
	public const int GUIDE_CTRL_PANEL_WND_DEPTH = 200;
	public const string GUIDE_STEP1_KEY = "LoadoutV2_GuideStep1";
	public const string GUIDE_STEP2_KEY = "LoadoutV2_GuideStep2";
	public const string GUIDE_STEP3_KEY = "LoadoutV2_GuideStep3";
	public const string GUIDE_STEP4_KEY = "LoadoutV2_GuideStep4";
	private List<uint> GuideSkillIdList; // 0x198
	private bool m_DisableRequestGuideAvatar; // 0x1A0
	public static string RequestPresetGuideAvatarKey; // 0x20
	public static string NewbieFillSkillsPresetIDKey; // 0x28
	public const string PresetTitle = "#FF#";
	public const int ParamCount = 8;
	private Dictionary<uint, uint> ModeCorrelationDic; // 0x1A8

	// Properties
	public int CSBPActiveSkillSlotIndex { get; }
	public List<RecommendPlanItem> SearchResultList { get; }
	public List<RecommendPlanItem> KOLRecommendPlans { get; }
	public List<PlayerEditRecPlanItem> PlayerEditRecPlans { get; }
	public string KOLRegion { get; set; }
	public bool IsShowKOLRec { get; set; }
	public uint NumPlayerEditList { get; set; }
	public int ApplyPlanIndex { get; }
	public int ShowPlanIndex { get; set; }
	public int MaxBuild { get; }
	public string ExpandStateKey { get; }
	public bool ShowLoadoutBubble { get; set; }
	public bool ShowPresetAgent { get; }
	public Dictionary<uint, uint> PresetAgentFastMessageClickCount { get; }
	public bool IsCurrentPlayerKOL { get; }
	public int EffectiveTargetPlanIndex { get; }

	// Methods

	// RVA: 0x49E06C4 Offset: 0x49E06C4 VA: 0x49E06C4
	public int get_CSBPActiveSkillSlotIndex() { }

	// RVA: 0x49E0724 Offset: 0x49E0724 VA: 0x49E0724
	public void SetCSBPActiveSkillSlotIndex(int slotIndex) { }

	// RVA: 0x49E0784 Offset: 0x49E0784 VA: 0x49E0784
	public List<RecommendPlanItem> get_SearchResultList() { }

	// RVA: 0x49E07DC Offset: 0x49E07DC VA: 0x49E07DC
	public List<RecommendPlanItem> get_KOLRecommendPlans() { }

	// RVA: 0x49E083C Offset: 0x49E083C VA: 0x49E083C
	public List<PlayerEditRecPlanItem> get_PlayerEditRecPlans() { }

	// RVA: 0x49E0894 Offset: 0x49E0894 VA: 0x49E0894
	public string get_KOLRegion() { }

	// RVA: 0x49E08F4 Offset: 0x49E08F4 VA: 0x49E08F4
	public void set_KOLRegion(string value) { }

	// RVA: 0x49E0964 Offset: 0x49E0964 VA: 0x49E0964
	public bool get_IsShowKOLRec() { }

	// RVA: 0x49E09C4 Offset: 0x49E09C4 VA: 0x49E09C4
	public void set_IsShowKOLRec(bool value) { }

	// RVA: 0x49E0A2C Offset: 0x49E0A2C VA: 0x49E0A2C
	public uint get_NumPlayerEditList() { }

	// RVA: 0x49E0A8C Offset: 0x49E0A8C VA: 0x49E0A8C
	public void set_NumPlayerEditList(uint value) { }

	// RVA: 0x49E0AF4 Offset: 0x49E0AF4 VA: 0x49E0AF4
	public int get_ApplyPlanIndex() { }

	// RVA: 0x49E0B4C Offset: 0x49E0B4C VA: 0x49E0B4C
	public int get_ShowPlanIndex() { }

	// RVA: 0x49E0BA4 Offset: 0x49E0BA4 VA: 0x49E0BA4
	public void set_ShowPlanIndex(int value) { }

	// RVA: 0x49E0D34 Offset: 0x49E0D34 VA: 0x49E0D34
	public int get_MaxBuild() { }

	// RVA: 0x49E0D94 Offset: 0x49E0D94 VA: 0x49E0D94
	public string get_ExpandStateKey() { }

	// RVA: 0x49E0E88 Offset: 0x49E0E88 VA: 0x49E0E88
	public bool get_ShowLoadoutBubble() { }

	// RVA: 0x49E0EE8 Offset: 0x49E0EE8 VA: 0x49E0EE8
	public void set_ShowLoadoutBubble(bool value) { }

	// RVA: 0x49E0F50 Offset: 0x49E0F50 VA: 0x49E0F50
	public bool get_ShowPresetAgent() { }

	// RVA: 0x49E1094 Offset: 0x49E1094 VA: 0x49E1094
	public Dictionary<uint, uint> get_PresetAgentFastMessageClickCount() { }

	// RVA: 0x49E10F4 Offset: 0x49E10F4 VA: 0x49E10F4
	public bool get_IsCurrentPlayerKOL() { }

	// RVA: 0x49E1154 Offset: 0x49E1154 VA: 0x49E1154 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x49E11B4 Offset: 0x49E11B4 VA: 0x49E11B4 Slot: 4
	public override void Init() { }

	// RVA: 0x49E189C Offset: 0x49E189C VA: 0x49E189C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x49E1FEC Offset: 0x49E1FEC VA: 0x49E1FEC
	private void CreatePlayerEditPlansSnapshot() { }

	// RVA: 0x49E25AC Offset: 0x49E25AC VA: 0x49E25AC
	public bool IsPlayerEditPlanItemEqual(PlayerEditRecPlanItem item1, PlayerEditRecPlanItem item2) { }

	// RVA: 0x49E264C Offset: 0x49E264C VA: 0x49E264C
	private bool IsRecommendPlanEqual(RecommendPlanItem plan1, RecommendPlanItem plan2) { }

	// RVA: 0x49E27AC Offset: 0x49E27AC VA: 0x49E27AC
	private bool IsEquippedSkillsEqual(uint[] skills1, uint[] skills2) { }

	// RVA: 0x49E2898 Offset: 0x49E2898 VA: 0x49E2898
	private bool IsTagsEqual(uint[] tags1, uint[] tags2) { }

	// RVA: 0x49E2984 Offset: 0x49E2984 VA: 0x49E2984
	private List<PlayerEditRecPlanItem> GetChangedPlayerEditPlans() { }

	// RVA: 0x49E2254 Offset: 0x49E2254 VA: 0x49E2254
	public PlayerEditRecPlanItem CreatePlayerEditRecPlanItemSnapshot(PlayerEditRecPlanItem source) { }

	// RVA: 0x49E2BD4 Offset: 0x49E2BD4 VA: 0x49E2BD4
	private RecommendPlanItem CreateRecommendPlanFromScheme(AccountLoadoutScheme schemeItem) { }

	// RVA: 0x49E2DEC Offset: 0x49E2DEC VA: 0x49E2DEC
	private AccountLoadoutScheme CreateAccountLoadoutScheme(PlayerEditRecPlanItem plan) { }

	// RVA: 0x49E3168 Offset: 0x49E3168 VA: 0x49E3168
	public void InitPlayerPlan() { }

	// RVA: 0x49E3870 Offset: 0x49E3870 VA: 0x49E3870
	public void SaveShowDetailSkillDescPref(bool value) { }

	// RVA: 0x49E1BF4 Offset: 0x49E1BF4 VA: 0x49E1BF4
	public void ResetManualModifyFlag() { }

	// RVA: 0x49E39D8 Offset: 0x49E39D8 VA: 0x49E39D8
	public void SetManualModifyFlag(int index, UIModelLoadout.EnumManualModifyFlagReason reason) { }

	// RVA: 0x49E3C38 Offset: 0x49E3C38 VA: 0x49E3C38
	public void SetUsingPlanManualModifyFlag(int index) { }

	// RVA: 0x49E3F18 Offset: 0x49E3F18 VA: 0x49E3F18
	public bool CheckHasManualModify(int index) { }

	// RVA: 0x49E3FF4 Offset: 0x49E3FF4 VA: 0x49E3FF4
	public void InitLoadoutAdjustTips() { }

	// RVA: 0x49E44C0 Offset: 0x49E44C0 VA: 0x49E44C0
	public void RefreshTipsWithLimitCard() { }

	// RVA: 0x49E43B4 Offset: 0x49E43B4 VA: 0x49E43B4
	public string GetLoadoutItemPlayerPrefKey(uint itemId) { }

	// RVA: 0x49E4644 Offset: 0x49E4644 VA: 0x49E4644
	public bool IsLoadoutAdjust(uint itemId) { }

	// RVA: 0x49E4718 Offset: 0x49E4718 VA: 0x49E4718
	public bool IsShowLoadoutItemRedPoint(uint itemId) { }

	// RVA: 0x49E4800 Offset: 0x49E4800 VA: 0x49E4800
	public void RecordLoadoutItemRedPoint(uint itemId) { }

	// RVA: 0x49E496C Offset: 0x49E496C VA: 0x49E496C
	public bool IsPetBanned(uint gameMode) { }

	// RVA: 0x49E4A80 Offset: 0x49E4A80 VA: 0x49E4A80
	public uint GetLoadoutID(int planIndex = -1) { }

	// RVA: 0x49E4B64 Offset: 0x49E4B64 VA: 0x49E4B64
	public bool IsLoadoutV2Lock(uint loadoutV2) { }

	// RVA: 0x49E4D30 Offset: 0x49E4D30 VA: 0x49E4D30
	public uint GetLoadoutV2ID(int planIndex = -1) { }

	// RVA: 0x49E4E1C Offset: 0x49E4E1C VA: 0x49E4E1C
	public uint GetAvatarId(int planIndex = -1) { }

	// RVA: 0x49E4F00 Offset: 0x49E4F00 VA: 0x49E4F00
	public uint GetPetId(int planIndex = -1) { }

	// RVA: 0x49E4FEC Offset: 0x49E4FEC VA: 0x49E4FEC
	public uint GetAutoMode(int planIndex = -1) { }

	// RVA: 0x49E50D8 Offset: 0x49E50D8 VA: 0x49E50D8
	public uint GetPetSkillID(int planIndex = -1) { }

	// RVA: 0x49E51BC Offset: 0x49E51BC VA: 0x49E51BC
	public uint GetSkillID(int slot, int planIndex = -1) { }

	// RVA: 0x49E5330 Offset: 0x49E5330 VA: 0x49E5330
	public PlayerPlanItem GetPlan(int planIndex = -1) { }

	// RVA: 0x49E541C Offset: 0x49E541C VA: 0x49E541C
	public string GetPlanName(int planIndex = -1) { }

	// RVA: 0x49E5530 Offset: 0x49E5530 VA: 0x49E5530
	public List<PlayerPlanItem> GetAllPlayerPlan() { }

	// RVA: 0x49E58F4 Offset: 0x49E58F4 VA: 0x49E58F4
	public void ChangeAvatarSkill(int planIndex, uint skillID, int slotIndex, bool isShared, UIModelLoadout.EnumChangeAvatarSkillReason reason, bool needToNoti = true) { }

	// RVA: 0x49E5F28 Offset: 0x49E5F28 VA: 0x49E5F28
	public void ChangeAvatar(int planIndex, uint avatarID, UIModelLoadout.EnumChangeAvatarReason reason, bool needToNoti = true) { }

	// RVA: 0x49E62DC Offset: 0x49E62DC VA: 0x49E62DC
	public void RefreshExpirePetInLoadout() { }

	// RVA: 0x49E6A48 Offset: 0x49E6A48 VA: 0x49E6A48
	public void RefreshCanNotUseLoadout() { }

	// RVA: 0x49E7188 Offset: 0x49E7188 VA: 0x49E7188
	public void RefreshSharedSkill() { }

	// RVA: 0x49E756C Offset: 0x49E756C VA: 0x49E756C
	public void RefreshOutExpriedAvatar() { }

	// RVA: 0x49E6DD4 Offset: 0x49E6DD4 VA: 0x49E6DD4
	public void ChangeLoadout(int planIndex, uint loadoutID, UIModelLoadout.EnumChangeLoadoutReason reason, bool needToNoti = true) { }

	// RVA: 0x49E7B30 Offset: 0x49E7B30 VA: 0x49E7B30
	public void ChangeLoadoutV2(int planIndex, uint loadoutV2Id, bool needToNoti = true) { }

	// RVA: 0x49E7C84 Offset: 0x49E7C84 VA: 0x49E7C84
	public void ChangePlanName(int planIndex, string name, bool needToNoti = true) { }

	// RVA: 0x49E6900 Offset: 0x49E6900 VA: 0x49E6900
	public void ChangePetSkill(int planIndex, uint petSkillId, bool needToNoti = true) { }

	// RVA: 0x49E676C Offset: 0x49E676C VA: 0x49E676C
	public void ChangePet(int planIndex, uint petId, bool needToNoti = true) { }

	// RVA: 0x49E7E40 Offset: 0x49E7E40 VA: 0x49E7E40
	public void ChangeAutoMode(int planIndex, uint mode, bool needToNoti = true) { }

	// RVA: 0x49E80E8 Offset: 0x49E80E8 VA: 0x49E80E8
	public bool HasActiveSkillBesidesSlot(int slot, int planIndex = -1) { }

	// RVA: 0x49E81BC Offset: 0x49E81BC VA: 0x49E81BC
	public uint GetActiveSkillInOtherSlot(int slot, int planIndex = -1) { }

	// RVA: 0x49E8310 Offset: 0x49E8310 VA: 0x49E8310
	public bool OtherSlotHasRepeatSkill(int slot, uint skillId, int planIndex = -1) { }

	// RVA: 0x49E83B0 Offset: 0x49E83B0 VA: 0x49E83B0
	public int GetRepeatSkillSlotIndex(int slot, uint skillId, int planIndex = -1) { }

	// RVA: 0x49E8558 Offset: 0x49E8558 VA: 0x49E8558
	public bool IsEquipSkill(uint skillId, int planIndex = -1, Nullable<bool> isSharedSkill) { }

	// RVA: 0x49E873C Offset: 0x49E873C VA: 0x49E873C
	public bool IsModifyingUnusedPlan() { }

	// RVA: 0x49E879C Offset: 0x49E879C VA: 0x49E879C
	public bool CanFillSkills() { }

	// RVA: 0x49E8814 Offset: 0x49E8814 VA: 0x49E8814
	public bool IsUserAvailableForFillSkills() { }

	// RVA: 0x49E8980 Offset: 0x49E8980 VA: 0x49E8980
	public bool HasEmptySkillsInCurrentShowPlan() { }

	// RVA: 0x49E8A58 Offset: 0x49E8A58 VA: 0x49E8A58
	public bool IsCurrentShowPlanEmpty() { }

	// RVA: 0x49E8B30 Offset: 0x49E8B30 VA: 0x49E8B30
	public bool IsPlanComplete(int planIndex) { }

	// RVA: 0x49E8D08 Offset: 0x49E8D08 VA: 0x49E8D08
	public bool SlotSkillIsShared(int slot, int planIndex = -1) { }

	// RVA: 0x49E8E18 Offset: 0x49E8E18 VA: 0x49E8E18
	public void ApplyRecommend(RecommendPlanItem recommendPlan, int planIndex, bool isV2Plan) { }

	// RVA: 0x49E91B4 Offset: 0x49E91B4 VA: 0x49E91B4
	public void ChangePlan(int targetPlanIndex, bool needBlock = false, bool forceApply = false, bool needTips = false) { }

	// RVA: 0x49EA20C Offset: 0x49EA20C VA: 0x49EA20C
	public bool CheckIsActiveSkill(uint skillId) { }

	// RVA: 0x49E6C80 Offset: 0x49E6C80 VA: 0x49E6C80
	public bool CanUseLoadout(uint loadoutId) { }

	// RVA: 0x49EA2D8 Offset: 0x49EA2D8 VA: 0x49EA2D8
	public string EncodeShareCode(string resource) { }

	// RVA: 0x49EA348 Offset: 0x49EA348 VA: 0x49EA348
	public string DecodeShareCode(string resource) { }

	// RVA: 0x49EA5B4 Offset: 0x49EA5B4 VA: 0x49EA5B4
	public void CheckAutoMode(uint gameMode) { }

	// RVA: 0x49EAB0C Offset: 0x49EAB0C VA: 0x49EAB0C
	public int get_EffectiveTargetPlanIndex() { }

	// RVA: 0x49EAB84 Offset: 0x49EAB84 VA: 0x49EAB84
	public void RestoreRoomPlan(int planIndex) { }

	// RVA: 0x49EACB4 Offset: 0x49EACB4 VA: 0x49EACB4
	public bool HandleQuickEquip(uint itemId, int targetPlanIndex, uint targetSlot) { }

	// RVA: 0x49EBA48 Offset: 0x49EBA48 VA: 0x49EBA48
	public void ClearEmptyLoadoutRedDot() { }

	// RVA: 0x49EBAE4 Offset: 0x49EBAE4 VA: 0x49EBAE4
	public PlayerPlanItem GetCSBPPreset() { }

	// RVA: 0x49EBB40 Offset: 0x49EBB40 VA: 0x49EBB40
	public void RefreshCSBPPresetFromRoomPlayerInfo(RoomPlayerInfo playerInfo) { }

	// RVA: 0x49E1DF8 Offset: 0x49E1DF8 VA: 0x49E1DF8
	public void ResetCSBPPreset() { }

	// RVA: 0x49EC15C Offset: 0x49EC15C VA: 0x49EC15C
	public int GetCSBPActiveSkillSlotIndex() { }

	// RVA: 0x49EC3B8 Offset: 0x49EC3B8 VA: 0x49EC3B8 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x49EC5BC Offset: 0x49EC5BC VA: 0x49EC5BC Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x49EC6DC Offset: 0x49EC6DC VA: 0x49EC6DC
	private void OnSelectProfileSuccess(AvatarProfile profile, int buildId, bool callFromAvatarList) { }

	// RVA: 0x49ECE9C Offset: 0x49ECE9C VA: 0x49ECE9C
	public void OnEquipSkillSuccess(List<AvatarProfile> profiles) { }

	// RVA: 0x49ECFFC Offset: 0x49ECFFC VA: 0x49ECFFC
	public void OnChooseLoadoutSuccess(SelectedItems items) { }

	// RVA: 0x49ED08C Offset: 0x49ED08C VA: 0x49ED08C
	public void OnChooseLoadoutV2Success(uint loadoutV2) { }

	// RVA: 0x49ED0F8 Offset: 0x49ED0F8 VA: 0x49ED0F8
	public void OnSelectPetSuccess(uint petId, bool carryState, uint planIndex) { }

	// RVA: 0x49ED734 Offset: 0x49ED734 VA: 0x49ED734
	public void OnSelectPetSkillSuccess(uint petId, uint petSkillId, uint planIndex) { }

	// RVA: 0x49ED9E4 Offset: 0x49ED9E4 VA: 0x49ED9E4
	public void InitLoadoutV2Switch(InventorySwitchDesc switchDesc) { }

	// RVA: 0x49E4248 Offset: 0x49E4248 VA: 0x49E4248
	public bool IsLoadoutV2Open() { }

	// RVA: 0x49EDA4C Offset: 0x49EDA4C VA: 0x49EDA4C
	public ulong GetV2EndTime() { }

	// RVA: 0x49EDABC Offset: 0x49EDABC VA: 0x49EDABC
	public bool CheckLoadoutV2GuideStepFinish(string step) { }

	// RVA: 0x49EDC10 Offset: 0x49EDC10 VA: 0x49EDC10
	public void FinishLoadoutV2GuideStep(string step) { }

	// RVA: 0x49EDD70 Offset: 0x49EDD70 VA: 0x49EDD70
	public bool IsOnlyShowLoadoutV2() { }

	// RVA: 0x49EDE04 Offset: 0x49EDE04 VA: 0x49EDE04
	public BattleStyleLoadoutLevelData GetLoadoutV2Ability(uint id) { }

	// RVA: 0x49EDEC0 Offset: 0x49EDEC0 VA: 0x49EDEC0
	public bool IsLoadoutV2AbilityLock(uint id) { }

	// RVA: 0x49EDF38 Offset: 0x49EDF38 VA: 0x49EDF38
	public IngameBattleStyleLoadoutData GetLoadoutV2Data(uint id, uint modeId = 1) { }

	// RVA: 0x49E4C6C Offset: 0x49E4C6C VA: 0x49E4C6C
	public LoadoutStyleData GetLoadoutV2StyleData(uint id) { }

	// RVA: 0x49EE010 Offset: 0x49EE010 VA: 0x49EE010
	public IngameBattleStyleLoadoutData GetLoadoutV2DataInGame(byte id) { }

	// RVA: 0x49EE0C4 Offset: 0x49EE0C4 VA: 0x49EE0C4
	public List<IngameBattleStyleLoadoutData> GetLoadoutV2DataListByMode(uint gamemode) { }

	// RVA: 0x49EE4B4 Offset: 0x49EE4B4 VA: 0x49EE4B4
	public List<uint> GetLoadoutV2AbilityList(uint loadoutV2, uint modeId) { }

	// RVA: 0x49EE5CC Offset: 0x49EE5CC VA: 0x49EE5CC
	public bool TargetAvatarIsOnlyCharacter(int plaxIndex = -1) { }

	// RVA: 0x49EE688 Offset: 0x49EE688 VA: 0x49EE688
	public void LoadAvatarKeywordata() { }

	// RVA: 0x49EEA20 Offset: 0x49EEA20 VA: 0x49EEA20
	public string GetAvtarKeyword(uint avatarId) { }

	// RVA: 0x49EEB98 Offset: 0x49EEB98 VA: 0x49EEB98
	public bool AvatarHasKeyword(uint avatarId, string searchContent) { }

	// RVA: 0x49EED54 Offset: 0x49EED54 VA: 0x49EED54
	private void ReplaceDefaultAvatar() { }

	// RVA: 0x49EF058 Offset: 0x49EF058 VA: 0x49EF058
	private void InitFirstPresetPlan(bool needToNoti = true) { }

	// RVA: 0x49E172C Offset: 0x49E172C VA: 0x49E172C
	private void LoadLoadoutV2Data() { }

	// RVA: 0x49E1470 Offset: 0x49E1470 VA: 0x49E1470
	private void LoadPetBannedDict() { }

	// RVA: 0x49EF484 Offset: 0x49EF484 VA: 0x49EF484
	private void AppendBuild(int target) { }

	// RVA: 0x49E3640 Offset: 0x49E3640 VA: 0x49E3640
	private void ParseAutoMode() { }

	// RVA: 0x49EF734 Offset: 0x49EF734 VA: 0x49EF734
	private void InitPrePlayerPlan() { }

	// RVA: 0x49E95FC Offset: 0x49E95FC VA: 0x49E95FC
	private CSSelectPresetLoadoutReq.EquipSkill BatchEquipSkillToAvatar(uint avatarId, int planIndex = -1) { }

	// RVA: 0x49EFB4C Offset: 0x49EFB4C VA: 0x49EFB4C
	private void EnqueuePresetRequest(RequestPresetParam param) { }

	// RVA: 0x49EFC1C Offset: 0x49EFC1C VA: 0x49EFC1C
	private void HandleQueuePresetRequest() { }

	// RVA: 0x49ECC20 Offset: 0x49ECC20 VA: 0x49ECC20
	public void ResetLobbyAvatar() { }

	// RVA: 0x49EFCF8 Offset: 0x49EFCF8 VA: 0x49EFCF8
	private void CheckNeedSendRequest(RequestPresetParam target) { }

	// RVA: 0x49F03C0 Offset: 0x49F03C0 VA: 0x49F03C0
	public void CheckLoadoutSideEmptyRedDot() { }

	// RVA: 0x49F04C0 Offset: 0x49F04C0 VA: 0x49F04C0
	private void CheckHasHandleReq(RequestPresetParam req) { }

	// RVA: 0x49F0540 Offset: 0x49F0540 VA: 0x49F0540
	private bool IsEmptySlotsInLoadout(int planIndex = -1) { }

	// RVA: 0x49F0618 Offset: 0x49F0618 VA: 0x49F0618
	public void GetEmptyAndEquippedSlotsInCurPlan(out List<int> currentEmptySlots, out List<int> equippedSkillSlotIds, int planIndex = -1) { }

	// RVA: 0x49F081C Offset: 0x49F081C VA: 0x49F081C
	private bool HasSkillsCanEquip(int planIndex = -1) { }

	// RVA: 0x49F1228 Offset: 0x49F1228 VA: 0x49F1228
	private bool HasLoadoutCanEquip(int planIndex = -1) { }

	// RVA: 0x49F141C Offset: 0x49F141C VA: 0x49F141C
	public void RequestChangeAvatar(uint avatarID, bool callFromAvatarList = false, uint httpOp = 0, int planIndex = -1) { }

	// RVA: 0x49EB1F4 Offset: 0x49EB1F4 VA: 0x49EB1F4
	public void RequestChangeAvatarSkill(uint httpOp = 0, int planIndex = -1) { }

	// RVA: 0x49F22B4 Offset: 0x49F22B4 VA: 0x49F22B4
	public void RequestChangeLoadout(uint itemId, uint httpOp = 0, int planIndex = -1) { }

	// RVA: 0x49F25C4 Offset: 0x49F25C4 VA: 0x49F25C4
	public void RequestChangeLoadoutV2(uint loadoutV2Id, uint httpOp = 0, int planIndex = -1) { }

	// RVA: 0x49EB6A0 Offset: 0x49EB6A0 VA: 0x49EB6A0
	public void RequestChangePet(uint petId, bool carryState, int planIndex = -1, bool resetPetSkill = true) { }

	// RVA: 0x49F288C Offset: 0x49F288C VA: 0x49F288C
	public void RequestChangePetSkill(uint petId, uint petSkillId, int planIndex = -1) { }

	// RVA: 0x49E9E48 Offset: 0x49E9E48 VA: 0x49E9E48
	public void RequestChangePlan(int planIndex, uint httpOp, bool needTips) { }

	// RVA: 0x49F0088 Offset: 0x49F0088 VA: 0x49F0088
	public void SendSelectPresetRequest(RequestPresetParam req) { }

	// RVA: 0x49E9BF4 Offset: 0x49E9BF4 VA: 0x49E9BF4
	public void RequestChangePlanName(int planIndex, string planName) { }

	// RVA: 0x49F2AAC Offset: 0x49F2AAC VA: 0x49F2AAC
	public void RequestGetKOLLoadoutSchemeDescRes(HttpManager.EHttpChannel channel) { }

	// RVA: 0x49F2CAC Offset: 0x49F2CAC VA: 0x49F2CAC
	public void RequestSearchKOLPlan(List<RecommendPlanItem> matchedActiveSkillPlanList, string searchText = "", ulong searchId = 0) { }

	// RVA: 0x49F2F0C Offset: 0x49F2F0C VA: 0x49F2F0C
	public void RequestPlayerEditLoadout() { }

	// RVA: 0x49F3190 Offset: 0x49F3190 VA: 0x49F3190
	public void RequestGetRegionKOLPlan() { }

	// RVA: 0x49F3554 Offset: 0x49F3554 VA: 0x49F3554
	public void RequestUploadLoadoutScheme(int publishIndex = -1, Action<uint> onSuccess) { }

	// RVA: 0x49F3B44 Offset: 0x49F3B44 VA: 0x49F3B44
	public void RequestPublishLoadoutScheme(int publishIndex) { }

	// RVA: 0x49F3CE0 Offset: 0x49F3CE0 VA: 0x49F3CE0
	public void RequestDeleteLoadoutScheme(int index) { }

	// RVA: 0x49F3FAC Offset: 0x49F3FAC VA: 0x49F3FAC
	private void SetPlayerEditPlanToNoContent(int index) { }

	// RVA: 0x49F421C Offset: 0x49F421C VA: 0x49F421C
	public void RequestLikeLoadoutScheme(ulong targetAccountID, uint schemeId) { }

	// RVA: 0x49F4468 Offset: 0x49F4468 VA: 0x49F4468
	public void RequestRecommendPlan() { }

	// RVA: 0x49F4720 Offset: 0x49F4720 VA: 0x49F4720
	public void RefreshCurRecommendPlans() { }

	// RVA: 0x49F4CBC Offset: 0x49F4CBC VA: 0x49F4CBC
	private void AddSkillsToRecSkillList(RecommendPlanItem item, uint skillId, int index) { }

	// RVA: 0x49F4F64 Offset: 0x49F4F64 VA: 0x49F4F64
	public RecommendPlanItem GetRecommendPlanItemByPlanID(uint planID) { }

	// RVA: 0x49E913C Offset: 0x49E913C VA: 0x49E913C
	public void CheckInvalidPlanData() { }

	// RVA: 0x49EB458 Offset: 0x49EB458 VA: 0x49EB458
	public void RequestPlayerPlan(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x49F1768 Offset: 0x49F1768 VA: 0x49F1768
	public CSSelectPresetLoadoutReq.UpdatePresetLoadout GetModifyPlayerPlans(int targetIndex = -1) { }

	// RVA: 0x49F5508 Offset: 0x49F5508 VA: 0x49F5508
	public bool CheckIncludeTag(AvatarSkillData data, uint currentTag) { }

	// RVA: 0x49F55DC Offset: 0x49F55DC VA: 0x49F55DC
	public void SendApplyLoadoutPlanLog(uint plan_type, uint plan_id, uint avatar_status, uint loadout_status, uint pet_status, bool isCopy) { }

	// RVA: 0x49F5798 Offset: 0x49F5798 VA: 0x49F5798
	public void SendPlanRenameLog(string name) { }

	// RVA: 0x49E3E38 Offset: 0x49E3E38 VA: 0x49E3E38
	public PlayerPlanItem GetPrePlayerPlanByIndex(int index) { }

	// RVA: 0x49F5114 Offset: 0x49F5114 VA: 0x49F5114
	public void SendBuildSystemSettingLog(PlayerPlanItem prePlanItem, PlayerPlanItem curPlanItem, bool isPaste = false, bool isRecommend = false, uint gamemode = 0, uint role = 0, ulong accountID = 0, ERecommenderType recommendType = 0) { }

	// RVA: 0x49F58F8 Offset: 0x49F58F8 VA: 0x49F58F8
	public bool ShouldShowLoadoutEmptyBox() { }

	// RVA: 0x49F59F0 Offset: 0x49F59F0 VA: 0x49F59F0
	public void SetClickedContinuePlayInCurrentSession() { }

	// RVA: 0x49F5A4C Offset: 0x49F5A4C VA: 0x49F5A4C
	public bool RecordDailyLoadBubble() { }

	// RVA: 0x49F5B9C Offset: 0x49F5B9C VA: 0x49F5B9C
	public bool HasPrePlayerPlansSet() { }

	// RVA: 0x49F5C30 Offset: 0x49F5C30 VA: 0x49F5C30
	public bool LoadoutCanGuide() { }

	// RVA: 0x49F5DE0 Offset: 0x49F5DE0 VA: 0x49F5DE0
	public static BuildGuideData GetBuildGuideDataByGuideStep(int guideStep) { }

	// RVA: 0x49F61E8 Offset: 0x49F61E8 VA: 0x49F61E8
	public static BuildGuideData GetPresetGuideDataByGuideStepV2(EGuideV2PresetNewbie guideStep) { }

	// RVA: 0x49F6440 Offset: 0x49F6440 VA: 0x49F6440
	public bool CheckPlayerOwnAllGuideSkill() { }

	// RVA: 0x49F6748 Offset: 0x49F6748 VA: 0x49F6748
	public void NewbieGuideSetPreset(NewbiePresetDesc newbiePresetData) { }

	// RVA: 0x49F6CD8 Offset: 0x49F6CD8 VA: 0x49F6CD8
	public List<NewbiePresetDesc> GetNewbiePresetDataWithEmpty() { }

	// RVA: 0x49F7068 Offset: 0x49F7068 VA: 0x49F7068
	public bool NewbieSetPresetWithEmpty(out List<uint> filledSkills) { }

	// RVA: 0x49F7FF8 Offset: 0x49F7FF8 VA: 0x49F7FF8
	public void ApplyFillSkills(List<uint> filledSkills) { }

	// RVA: 0x49F82EC Offset: 0x49F82EC VA: 0x49F82EC
	public void RequestPresetGuideAvatar(bool isNewbie, NewbiePresetDesc newbiePresetData, bool isNewbieGuideCall = true) { }

	// RVA: 0x49F893C Offset: 0x49F893C VA: 0x49F893C
	public void RequestAccountFreshStatsInfo() { }

	// RVA: 0x49F8B28 Offset: 0x49F8B28 VA: 0x49F8B28
	public uint GetClaimedNewbiePresetId() { }

	// RVA: 0x49F8B88 Offset: 0x49F8B88 VA: 0x49F8B88
	public bool IsAccountFreshStatsInfoReady() { }

	// RVA: 0x49F8BE8 Offset: 0x49F8BE8 VA: 0x49F8BE8
	private void LoadNewbiePresetCsvData() { }

	// RVA: 0x49F8FA8 Offset: 0x49F8FA8 VA: 0x49F8FA8
	public List<NewbiePreset> GetAllNewbiePresetData() { }

	// RVA: 0x49F9064 Offset: 0x49F9064 VA: 0x49F9064
	public NewbiePreset GetNewbiePresetById(uint presetId) { }

	// RVA: 0x49F9210 Offset: 0x49F9210 VA: 0x49F9210
	public List<NewbiePreset> GetNewbiePresetsByTypeAtStage2_3(uint presetType) { }

	// RVA: 0x49F96A8 Offset: 0x49F96A8 VA: 0x49F96A8
	private bool IsCurrentAccountVeteran() { }

	// RVA: 0x49F9768 Offset: 0x49F9768 VA: 0x49F9768
	private UIModelLoadout.ENewbiePresetType GetNewbiePresetType() { }

	// RVA: 0x49F97D8 Offset: 0x49F97D8 VA: 0x49F97D8
	public List<NewbiePreset> BuildNewbiePresetDisplayList() { }

	// RVA: 0x49F9B04 Offset: 0x49F9B04 VA: 0x49F9B04
	public bool HasUnequippedNewbiePreset() { }

	// RVA: 0x49F9C0C Offset: 0x49F9C0C VA: 0x49F9C0C
	public bool CheckNewbieRecommendLoadoutEligibility() { }

	// RVA: 0x49F9D48 Offset: 0x49F9D48 VA: 0x49F9D48
	private ulong GetRecommendLoadoutApplyTime() { }

	// RVA: 0x49F9ED8 Offset: 0x49F9ED8 VA: 0x49F9ED8
	public bool HasClaimableNewbiePresetReward() { }

	// RVA: 0x49FA0EC Offset: 0x49FA0EC VA: 0x49FA0EC
	private bool CheckNewbiePresetAllAvatarsOwned(NewbiePreset data, UIModelAvatarProfile modelAvatarProfile) { }

	// RVA: 0x49FA278 Offset: 0x49FA278 VA: 0x49FA278
	public bool NeedShowNewbieGuide() { }

	// RVA: 0x49FA334 Offset: 0x49FA334 VA: 0x49FA334
	public bool ShowAvatarCountDown(AvatarProfile profile) { }

	// RVA: 0x49FA440 Offset: 0x49FA440 VA: 0x49FA440
	public void OnCopyBtnClick() { }

	// RVA: 0x49FA984 Offset: 0x49FA984 VA: 0x49FA984
	public void OnPasteBtnClick() { }

	// RVA: 0x49FAFC0 Offset: 0x49FAFC0 VA: 0x49FAFC0
	private void ApplyPastePlan(RecommendPlanItem item) { }

	// RVA: 0x49FB284 Offset: 0x49FB284 VA: 0x49FB284
	public bool IsCurrentRecPassiveSkill(uint activeSkill, uint passiveSkill) { }

	// RVA: 0x49FB2FC Offset: 0x49FB2FC VA: 0x49FB2FC
	public bool HasRecPassiveSkill(uint activeSkill) { }

	// RVA: 0x49FB360 Offset: 0x49FB360 VA: 0x49FB360
	public void InitPresetModeCorrelation(List<LoadoutModePresetCorrelationDesc> datas) { }

	// RVA: 0x49FB57C Offset: 0x49FB57C VA: 0x49FB57C
	public void RequestUploadCSBPPreset(uint avatarId, uint httpOp = 0) { }

	// RVA: 0x49FB5F4 Offset: 0x49FB5F4 VA: 0x49FB5F4
	public void .ctor() { }

	// RVA: 0x49FBC8C Offset: 0x49FBC8C VA: 0x49FBC8C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x49FBD98 Offset: 0x49FBD98 VA: 0x49FBD98
	private void <RequestGetKOLLoadoutSchemeDescRes>b__247_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x49FC530 Offset: 0x49FC530 VA: 0x49FC530
	private void <RequestPlayerPlan>b__264_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x49FCF78 Offset: 0x49FCF78 VA: 0x49FCF78
	private void <RequestAccountFreshStatsInfo>b__299_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x49FD1C0 Offset: 0x49FD1C0 VA: 0x49FD1C0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x49FD1C8 Offset: 0x49FD1C8 VA: 0x49FD1C8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LOADOUT_PLAN_TYPE // TypeDefIndex: 26389
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.LOADOUT_PLAN_TYPE OFFICIAL = 1;
	public const UIModelLoadout.LOADOUT_PLAN_TYPE KOL = 2;
	public const UIModelLoadout.LOADOUT_PLAN_TYPE PLAYER = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CHANGE_LOADOUT_PLAN_STATUS // TypeDefIndex: 26390
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.CHANGE_LOADOUT_PLAN_STATUS FAILURE = 0;
	public const UIModelLoadout.CHANGE_LOADOUT_PLAN_STATUS SUCCESS = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum QUICK_EQUIP_TARGET_DETAIL // TypeDefIndex: 26391
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.QUICK_EQUIP_TARGET_DETAIL SLOT0 = 0;
	public const UIModelLoadout.QUICK_EQUIP_TARGET_DETAIL SLOT1 = 1;
	public const UIModelLoadout.QUICK_EQUIP_TARGET_DETAIL SLOT2 = 2;
	public const UIModelLoadout.QUICK_EQUIP_TARGET_DETAIL SLOT3 = 3;
	public const UIModelLoadout.QUICK_EQUIP_TARGET_DETAIL PET = 4;
	public const UIModelLoadout.QUICK_EQUIP_TARGET_DETAIL LOADOUT = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESkillTag // TypeDefIndex: 26392
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.ESkillTag All = 0;
	public const UIModelLoadout.ESkillTag Group = 1;
	public const UIModelLoadout.ESkillTag Survive = 2;
	public const UIModelLoadout.ESkillTag Attack = 3;
	public const UIModelLoadout.ESkillTag Info = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EnumManualModifyFlagReason // TypeDefIndex: 26393
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.EnumManualModifyFlagReason RequestChangePlan = 0;
	public const UIModelLoadout.EnumManualModifyFlagReason ApplyRecommend = 1;
	public const UIModelLoadout.EnumManualModifyFlagReason RequestChangeAvatar = 2;
	public const UIModelLoadout.EnumManualModifyFlagReason RequestChangeAvatarSkill = 3;
	public const UIModelLoadout.EnumManualModifyFlagReason RequestChangeLoadout = 4;
	public const UIModelLoadout.EnumManualModifyFlagReason RequestChangeLoadoutV2 = 5;
	public const UIModelLoadout.EnumManualModifyFlagReason RequestChangePet = 6;
	public const UIModelLoadout.EnumManualModifyFlagReason RequestChangePetSkill = 7;
	public const UIModelLoadout.EnumManualModifyFlagReason ManualChangeAvatarSkill = 8;
	public const UIModelLoadout.EnumManualModifyFlagReason ManualChangePetSkill = 9;
	public const UIModelLoadout.EnumManualModifyFlagReason ManualChangeAvatar = 10;
	public const UIModelLoadout.EnumManualModifyFlagReason ManualChangeLoadoutV2 = 11;
	public const UIModelLoadout.EnumManualModifyFlagReason ManualChangeLoadout = 12;
	public const UIModelLoadout.EnumManualModifyFlagReason ManualChangeAutoMode = 13;
	public const UIModelLoadout.EnumManualModifyFlagReason Guide = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EnumChangeAvatarSkillReason // TypeDefIndex: 26394
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.EnumChangeAvatarSkillReason ReplaceExpiredAvatarSkill = 0;
	public const UIModelLoadout.EnumChangeAvatarSkillReason PlayerManualChangeSkill = 1;
	public const UIModelLoadout.EnumChangeAvatarSkillReason ChangeAvatar = 2;
	public const UIModelLoadout.EnumChangeAvatarSkillReason ReplaceInvalidSharedSkill = 3;
	public const UIModelLoadout.EnumChangeAvatarSkillReason ReplaceDifferentSkillId = 4;
	public const UIModelLoadout.EnumChangeAvatarSkillReason ReplaceAwakenSkillId = 5;
	public const UIModelLoadout.EnumChangeAvatarSkillReason ApplyRecommend = 6;
	public const UIModelLoadout.EnumChangeAvatarSkillReason QuickEquip = 7;
	public const UIModelLoadout.EnumChangeAvatarSkillReason OtherSlotHasRepeatSkill = 8;
	public const UIModelLoadout.EnumChangeAvatarSkillReason HasActiveSkillBesidesSlot = 9;
	public const UIModelLoadout.EnumChangeAvatarSkillReason InitFirstPresetPlan = 10;
	public const UIModelLoadout.EnumChangeAvatarSkillReason NewbieGuide = 11;
	public const UIModelLoadout.EnumChangeAvatarSkillReason CSBanPick = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EnumChangeAvatarReason // TypeDefIndex: 26395
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.EnumChangeAvatarReason ReplaceEmptyAvatar = 0;
	public const UIModelLoadout.EnumChangeAvatarReason ReplaceExpiredAvatar = 1;
	public const UIModelLoadout.EnumChangeAvatarReason PlayerManualChange = 2;
	public const UIModelLoadout.EnumChangeAvatarReason ApplyRecommend = 3;
	public const UIModelLoadout.EnumChangeAvatarReason QuickEquip = 4;
	public const UIModelLoadout.EnumChangeAvatarReason RequestChangeAvatar = 5;
	public const UIModelLoadout.EnumChangeAvatarReason InitFirstPresetPlan = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EnumChangeLoadoutReason // TypeDefIndex: 26396
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.EnumChangeLoadoutReason ReplaceInvalidLoadout = 0;
	public const UIModelLoadout.EnumChangeLoadoutReason PlayerManualChangeLoadout = 1;
	public const UIModelLoadout.EnumChangeLoadoutReason ApplyRecommend = 2;
	public const UIModelLoadout.EnumChangeLoadoutReason RequestChangeLoadout = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERole // TypeDefIndex: 26397
{

	// Fields
	public int value__; // 0x0
	public const UIModelLoadout.ERole Newbie = 1;
	public const UIModelLoadout.ERole Veteren = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ENewbiePresetType // TypeDefIndex: 26398
{

	// Fields
	public uint value__; // 0x0
	public const UIModelLoadout.ENewbiePresetType Newbie = 1;
	public const UIModelLoadout.ENewbiePresetType Veteran = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26399
{

	// Fields
	public static readonly UIModelLoadout.<>c <>9; // 0x0
	public static Comparison<PlayerPlanItem> <>9__149_0; // 0x8
	public static Predicate<PetInfo> <>9__199_0; // 0x10
	public static Predicate<PetInfo> <>9__199_2; // 0x18
	public static Comparison<IngameBattleStyleLoadoutData> <>9__212_0; // 0x20
	public static Comparison<PlayerEditRecPlanItem> <>9__250_1; // 0x28
	public static Comparison<LoadoutRecommendTabDesc> <>9__257_1; // 0x30
	public static Comparison<NewbiePreset> <>9__305_0; // 0x38

	// Methods

	// RVA: 0x4A00874 Offset: 0x4A00874 VA: 0x4A00874
	private static void .cctor() { }

	// RVA: 0x4A008D8 Offset: 0x4A008D8 VA: 0x4A008D8
	public void .ctor() { }

	// RVA: 0x4A008E0 Offset: 0x4A008E0 VA: 0x4A008E0
	internal int <GetAllPlayerPlan>b__149_0(PlayerPlanItem x, PlayerPlanItem y) { }

	// RVA: 0x4A0090C Offset: 0x4A0090C VA: 0x4A0090C
	internal bool <OnSelectPetSuccess>b__199_0(PetInfo temp) { }

	// RVA: 0x4A00924 Offset: 0x4A00924 VA: 0x4A00924
	internal bool <OnSelectPetSuccess>b__199_2(PetInfo temp) { }

	// RVA: 0x4A0093C Offset: 0x4A0093C VA: 0x4A0093C
	internal int <GetLoadoutV2DataListByMode>b__212_0(IngameBattleStyleLoadoutData a, IngameBattleStyleLoadoutData b) { }

	// RVA: 0x4A00968 Offset: 0x4A00968 VA: 0x4A00968
	internal int <RequestPlayerEditLoadout>b__250_1(PlayerEditRecPlanItem a, PlayerEditRecPlanItem b) { }

	// RVA: 0x4A009A0 Offset: 0x4A009A0 VA: 0x4A009A0
	internal int <RequestRecommendPlan>b__257_1(LoadoutRecommendTabDesc a, LoadoutRecommendTabDesc b) { }

	// RVA: 0x4A009CC Offset: 0x4A009CC VA: 0x4A009CC
	internal int <GetNewbiePresetsByTypeAtStage2_3>b__305_0(NewbiePreset a, NewbiePreset b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass199_0 // TypeDefIndex: 26400
{

	// Fields
	public uint petId; // 0x10

	// Methods

	// RVA: 0x4A009F8 Offset: 0x4A009F8 VA: 0x4A009F8
	public void .ctor() { }

	// RVA: 0x4A00A00 Offset: 0x4A00A00 VA: 0x4A00A00
	internal bool <OnSelectPetSuccess>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass245_0 // TypeDefIndex: 26401
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public RequestPresetParam req; // 0x18

	// Methods

	// RVA: 0x4A00A20 Offset: 0x4A00A20 VA: 0x4A00A20
	public void .ctor() { }

	// RVA: 0x4A00A28 Offset: 0x4A00A28 VA: 0x4A00A28
	internal void <SendSelectPresetRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass246_0 // TypeDefIndex: 26402
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public CSUpdatePresetLoadoutNameReq req; // 0x18

	// Methods

	// RVA: 0x4A01104 Offset: 0x4A01104 VA: 0x4A01104
	public void .ctor() { }

	// RVA: 0x4A0110C Offset: 0x4A0110C VA: 0x4A0110C
	internal void <RequestChangePlanName>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass248_0 // TypeDefIndex: 26403
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public List<RecommendPlanItem> matchedActiveSkillPlanList; // 0x18

	// Methods

	// RVA: 0x4A01270 Offset: 0x4A01270 VA: 0x4A01270
	public void .ctor() { }

	// RVA: 0x4A01278 Offset: 0x4A01278 VA: 0x4A01278
	internal void <RequestSearchKOLPlan>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass250_0 // TypeDefIndex: 26404
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4A015E0 Offset: 0x4A015E0 VA: 0x4A015E0
	public void .ctor() { }

	// RVA: 0x4A015E8 Offset: 0x4A015E8 VA: 0x4A015E8
	internal void <RequestPlayerEditLoadout>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass251_0 // TypeDefIndex: 26405
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4A01FD8 Offset: 0x4A01FD8 VA: 0x4A01FD8
	public void .ctor() { }

	// RVA: 0x4A01FE0 Offset: 0x4A01FE0 VA: 0x4A01FE0
	internal void <RequestGetRegionKOLPlan>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass252_0 // TypeDefIndex: 26406
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public string cmd; // 0x18
	public Action<uint> onSuccess; // 0x20
	public int publishIndex; // 0x28
	public List<PlayerEditRecPlanItem> changedPlans; // 0x30

	// Methods

	// RVA: 0x4A0245C Offset: 0x4A0245C VA: 0x4A0245C
	public void .ctor() { }

	// RVA: 0x4A02464 Offset: 0x4A02464 VA: 0x4A02464
	internal void <RequestUploadLoadoutScheme>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass253_0 // TypeDefIndex: 26407
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public string cmd; // 0x18
	public int publishIndex; // 0x20
	public Action<HttpErrorCode, object> <>9__1; // 0x28

	// Methods

	// RVA: 0x4A026B0 Offset: 0x4A026B0 VA: 0x4A026B0
	public void .ctor() { }

	// RVA: 0x4A026B8 Offset: 0x4A026B8 VA: 0x4A026B8
	internal void <RequestPublishLoadoutScheme>b__0(uint schemeId) { }

	// RVA: 0x4A02898 Offset: 0x4A02898 VA: 0x4A02898
	internal void <RequestPublishLoadoutScheme>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass254_0 // TypeDefIndex: 26408
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public string cmd; // 0x18
	public int index; // 0x20
	public uint schemeId; // 0x24

	// Methods

	// RVA: 0x4A02B68 Offset: 0x4A02B68 VA: 0x4A02B68
	public void .ctor() { }

	// RVA: 0x4A02B70 Offset: 0x4A02B70 VA: 0x4A02B70
	internal void <RequestDeleteLoadoutScheme>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass256_0 // TypeDefIndex: 26409
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public uint schemeId; // 0x18
	public ulong targetAccountID; // 0x20

	// Methods

	// RVA: 0x4A02D9C Offset: 0x4A02D9C VA: 0x4A02D9C
	public void .ctor() { }

	// RVA: 0x4A02DA4 Offset: 0x4A02DA4 VA: 0x4A02DA4
	internal void <RequestLikeLoadoutScheme>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass257_0 // TypeDefIndex: 26410
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4A02F44 Offset: 0x4A02F44 VA: 0x4A02F44
	public void .ctor() { }

	// RVA: 0x4A02F4C Offset: 0x4A02F4C VA: 0x4A02F4C
	internal void <RequestRecommendPlan>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass291_0 // TypeDefIndex: 26411
{

	// Fields
	public int presetID; // 0x10

	// Methods

	// RVA: 0x4A0386C Offset: 0x4A0386C VA: 0x4A0386C
	public void .ctor() { }

	// RVA: 0x4A03874 Offset: 0x4A03874 VA: 0x4A03874
	internal bool <GetNewbiePresetDataWithEmpty>b__0(NewbiePresetDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass298_0 // TypeDefIndex: 26412
{

	// Fields
	public UIModelLoadout <>4__this; // 0x10
	public string cmd; // 0x18
	public bool isNewbie; // 0x20
	public NewbiePresetDesc newbiePresetData; // 0x28
	public string prefKey; // 0x30
	public uint targetIndex; // 0x38
	public bool isNewbieGuideCall; // 0x3C

	// Methods

	// RVA: 0x4A03898 Offset: 0x4A03898 VA: 0x4A03898
	public void .ctor() { }

	// RVA: 0x4A038A0 Offset: 0x4A038A0 VA: 0x4A038A0
	internal void <RequestPresetGuideAvatar>b__0(HttpErrorCode errorCode, object res) { }
}
