// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDTeamBattleScoreBoardItemController : UIBaseController // TypeDefIndex: 18996
{

	// Fields
	protected TeamScoreBoardItemView m_View; // 0xB0
	protected Player m_Player; // 0xB8
	protected List<OOADMBAGAPO> m_ActiveSkills; // 0xC0
	protected AvatarSkillData m_SamoActiveSkillData; // 0xC8
	protected List<AvatarSkillData> m_SamoSkillList; // 0xD0
	private List<UILabel> m_InfoLabelList; // 0xD8
	private bool hasReported; // 0xE0
	private bool hasAddedFriend; // 0xE1
	private bool m_IsSelf; // 0xE2
	private ScoreBoardData m_DataShowing; // 0xE4
	private GameObject m_AceVFX; // 0xE8
	private uint m_AsyncLoadAceVFXTicket; // 0xF0
	private uint m_AceVFXContinueDelayCallID; // 0xF4
	private List<Transform> m_SlotRoots; // 0xF8
	private List<UIHUDTeamBattleScoreBoardSkillController> m_SkillCtrls; // 0x100
	private List<UIHUDTeamBattleScoreBoardSkillController> m_KDAPanelSkillCtrls; // 0x108
	private List<UIHUDTeamBattleScoreBoardAbilityController> m_AbilityCtrls; // 0x110
	private List<GameObject> m_AbilityConnectLines; // 0x118
	private bool m_IsCSAbilityPointEventRegistered; // 0x120
	private bool m_LastEnableCSAbilityPoint; // 0x121
	private uint m_LastCSShopSkinType; // 0x124
	private UIHUDCSScoreBoardBuildIconController m_ExtraScoreBoardBuildIconCtrl; // 0x128
	private UIHUDCSScoreBoardBuildIconController m_KDAPanelExtraScoreBoardBuildIconCtrl; // 0x130
	private PetSkillLevelData m_PetSkillLevelData; // 0x138
	private MutableString m_TextBuilder0; // 0x140
	private MutableString m_TextBuilder1; // 0x148
	private MutableString m_TextBuilder2; // 0x150
	private UIWidget.Pivot m_HeadIconPivot; // 0x158
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x160
	private GameObject m_PrimeAvatarFrame; // 0x168
	private ResourceID m_AvatarFrameRes; // 0x170
	private string m_AbilityLineFinishSpriteDefault; // 0x178
	private List<int> m_InfoTypeList; // 0x180

	// Properties
	protected List<int> InfoTypeList { get; }

	// Methods

	// RVA: 0x29BB04C Offset: 0x29BB04C VA: 0x29BB04C
	public static ResourceID GetResourceID() { }

	// RVA: 0x29BB0F8 Offset: 0x29BB0F8 VA: 0x29BB0F8
	protected List<int> get_InfoTypeList() { }

	// RVA: 0x29BB1CC Offset: 0x29BB1CC VA: 0x29BB1CC
	private static bool IsAdditionalSlotNeeded() { }

	// RVA: 0x29BB34C Offset: 0x29BB34C VA: 0x29BB34C
	private void InitBattleLevelAdditionalSlot(Player player) { }

	// RVA: 0x29BB544 Offset: 0x29BB544 VA: 0x29BB544
	public void UpdateBattleLevelAdditionalSlot() { }

	// RVA: 0x29BB6B0 Offset: 0x29BB6B0 VA: 0x29BB6B0
	public void UpdateBattleLevelAdditionalSlotOnSFRoleplay(uint playerID) { }

	// RVA: 0x29BBB70 Offset: 0x29BBB70 VA: 0x29BBB70
	private void PrepareAbilityPanelSlots(uint maxLevel) { }

	// RVA: 0x29BC490 Offset: 0x29BC490 VA: 0x29BC490
	private void RefreshAbilityConnectLinesState() { }

	// RVA: 0x29BC66C Offset: 0x29BC66C VA: 0x29BC66C
	private uint GetCurChoosedLevelForPlayer(Player player) { }

	// RVA: 0x29BC2F8 Offset: 0x29BC2F8 VA: 0x29BC2F8
	private void DestroyAbilityConnectLines() { }

	// RVA: 0x29BC16C Offset: 0x29BC16C VA: 0x29BC16C
	private void CloseAbilityChildControllers() { }

	// RVA: 0x29BC9A4 Offset: 0x29BC9A4 VA: 0x29BC9A4
	private void PrepareSkillPanelSlots() { }

	// RVA: 0x29BD488 Offset: 0x29BD488 VA: 0x29BD488
	private void PrepareKDAPanelSlots() { }

	// RVA: 0x29BD8C8 Offset: 0x29BD8C8 VA: 0x29BD8C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29BDA7C Offset: 0x29BDA7C VA: 0x29BDA7C
	private void RecordDefaultSkinInfo() { }

	// RVA: 0x29BDB74 Offset: 0x29BDB74 VA: 0x29BDB74 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x29BE454 Offset: 0x29BE454 VA: 0x29BE454
	private void CacheCSAbilityPointMatchSettingState() { }

	// RVA: 0x29BE8E4 Offset: 0x29BE8E4 VA: 0x29BE8E4
	private bool UpdateCSAbilityPointMatchSettingCache(out bool enableChanged, out bool skinTypeChanged) { }

	// RVA: 0x29BE4FC Offset: 0x29BE4FC VA: 0x29BE4FC
	private void TryRegisterCSAbilityPointEvents() { }

	// RVA: 0x29BE9DC Offset: 0x29BE9DC VA: 0x29BE9DC
	private void OnGetOverrideMatchSetting() { }

	// RVA: 0x29BE6CC Offset: 0x29BE6CC VA: 0x29BE6CC
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x29BEAC4 Offset: 0x29BEAC4 VA: 0x29BEAC4
	private void RefreshAbilityPanelSkin() { }

	// RVA: 0x29BF308 Offset: 0x29BF308 VA: 0x29BF308
	private void PlayerSkillChanged(uint id) { }

	// RVA: 0x29BFE90 Offset: 0x29BFE90 VA: 0x29BFE90
	private void PlayerPetSkillChanged(uint id) { }

	// RVA: 0x29C0338 Offset: 0x29C0338 VA: 0x29C0338
	private void OnBindActiveSkillCard(GEvent evt) { }

	// RVA: 0x29C04F0 Offset: 0x29C04F0 VA: 0x29C04F0
	private void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x29C05E4 Offset: 0x29C05E4 VA: 0x29C05E4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x29C09F0 Offset: 0x29C09F0 VA: 0x29C09F0
	private bool ShouldShowInteractButtons() { }

	// RVA: 0x29C0A58 Offset: 0x29C0A58 VA: 0x29C0A58
	private void HideInteractButtonsIfNeeded() { }

	// RVA: 0x29C0B14 Offset: 0x29C0B14 VA: 0x29C0B14
	public void ShowReportButton(bool show) { }

	// RVA: 0x29C0E44 Offset: 0x29C0E44 VA: 0x29C0E44
	public void ShowAddFriendButton(bool show) { }

	// RVA: 0x29C12A8 Offset: 0x29C12A8 VA: 0x29C12A8
	public void SwitchDataShowing(ScoreBoardData dataShowing) { }

	// RVA: 0x29C163C Offset: 0x29C163C VA: 0x29C163C
	public void InitData(List<int> list, Player player, bool isLocalSelf) { }

	// RVA: 0x29C1D08 Offset: 0x29C1D08 VA: 0x29C1D08
	public int GetPlayerTeamIndex() { }

	// RVA: 0x29C1DE4 Offset: 0x29C1DE4 VA: 0x29C1DE4 Slot: 56
	protected virtual void OnInitData(Player player) { }

	// RVA: 0x29BF694 Offset: 0x29BF694 VA: 0x29BF694
	protected void SetSkillData(Player player) { }

	// RVA: 0x29BEF4C Offset: 0x29BEF4C VA: 0x29BEF4C
	protected void SetAbilityData(Player player) { }

	// RVA: 0x29C1E58 Offset: 0x29C1E58 VA: 0x29C1E58
	private void RefreshLoadOutIcon(Player player) { }

	// RVA: 0x29BF4A8 Offset: 0x29BF4A8 VA: 0x29BF4A8
	protected void UpdatePlayerActiveSkillData(Player player) { }

	// RVA: 0x29C1C8C Offset: 0x29C1C8C VA: 0x29C1C8C
	public void ShowSelf(bool isShow) { }

	[IDTag(0)]
	// RVA: 0x29C1BCC Offset: 0x29C1BCC VA: 0x29C1BCC
	public void RefreshData(Player player) { }

	// RVA: 0x29C2720 Offset: 0x29C2720 VA: 0x29C2720
	public void UpdatePlayerAceVFX(uint id) { }

	// RVA: 0x29C2B64 Offset: 0x29C2B64 VA: 0x29C2B64
	private void HideAceVFX() { }

	// RVA: 0x29C093C Offset: 0x29C093C VA: 0x29C093C
	private void CancelDelayCallVFX() { }

	// RVA: 0x29C2C9C Offset: 0x29C2C9C VA: 0x29C2C9C
	private void OnVFXLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x29C2E68 Offset: 0x29C2E68 VA: 0x29C2E68
	private void ResetObjectTransform(GameObject obj) { }

	[IDTag(1)]
	// RVA: 0x29C304C Offset: 0x29C304C VA: 0x29C304C
	public void RefreshData(int index, string msg) { }

	// RVA: 0x29C17F0 Offset: 0x29C17F0 VA: 0x29C17F0
	public void SetInfoTypeList(List<int> list) { }

	// RVA: 0x29C1860 Offset: 0x29C1860 VA: 0x29C1860
	public void SetIsSelf(bool isSelf) { }

	// RVA: 0x29C1968 Offset: 0x29C1968 VA: 0x29C1968
	private void SetDeadBG(bool isDead) { }

	// RVA: 0x29C19DC Offset: 0x29C19DC VA: 0x29C19DC
	private void InitInfoTxtByType() { }

	// RVA: 0x29C3164 Offset: 0x29C3164 VA: 0x29C3164 Slot: 57
	public virtual void UpdatePlayerData(Player player) { }

	// RVA: 0x29C44B4 Offset: 0x29C44B4 VA: 0x29C44B4 Slot: 58
	protected virtual void RefreshPrivilegeIcon(Player player) { }

	// RVA: 0x29C3D50 Offset: 0x29C3D50 VA: 0x29C3D50
	private void UpdateTeamIndex(Player player) { }

	// RVA: 0x29C2074 Offset: 0x29C2074 VA: 0x29C2074
	private void UpdateInfoData(UILabel infoTxt, Player player, int index, MutableString m_TextBuilder) { }

	// RVA: 0x29C49BC Offset: 0x29C49BC VA: 0x29C49BC Slot: 59
	protected virtual void OnKillChange(int kill) { }

	// RVA: 0x29C4A18 Offset: 0x29C4A18 VA: 0x29C4A18 Slot: 60
	protected virtual void OnDeadChange(int dead) { }

	// RVA: 0x29C4A74 Offset: 0x29C4A74 VA: 0x29C4A74 Slot: 61
	protected virtual void OnDamageChange(uint damage) { }

	// RVA: 0x29C4AD0 Offset: 0x29C4AD0 VA: 0x29C4AD0 Slot: 62
	protected virtual void OnFootballScoreChange(int goal) { }

	// RVA: 0x29C4B34 Offset: 0x29C4B34 VA: 0x29C4B34 Slot: 63
	protected virtual void OnFootballAssistChange(int assist) { }

	// RVA: 0x29C4B98 Offset: 0x29C4B98 VA: 0x29C4B98
	private void OnPlayerAliveStateChanged(uint data) { }

	// RVA: 0x29C4D4C Offset: 0x29C4D4C VA: 0x29C4D4C
	protected void OnClickReportBtn() { }

	// RVA: 0x29C4EF0 Offset: 0x29C4EF0 VA: 0x29C4EF0
	protected void OnClickAddFriendBtn() { }

	// RVA: 0x29C5248 Offset: 0x29C5248 VA: 0x29C5248
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x29BECDC Offset: 0x29BECDC VA: 0x29BECDC
	private void OnInitCSAbilityPointInfo() { }

	// RVA: 0x29C54E4 Offset: 0x29C54E4 VA: 0x29C54E4
	private void OnAllPlayersAbilityPointChoiceUpdated(UiCsAllPlayersAbilityPointChoiceUpdatedContext ctx) { }

	// RVA: 0x29C5668 Offset: 0x29C5668 VA: 0x29C5668
	private void OnPlayerLoadoutChanged(uint id) { }

	// RVA: 0x29C0024 Offset: 0x29C0024 VA: 0x29C0024
	private void UpdatePetSkill(Player player) { }

	// RVA: 0x29C57DC Offset: 0x29C57DC VA: 0x29C57DC
	private void OnPetSkillBtnPress(GameObject go) { }

	// RVA: 0x29C5BA0 Offset: 0x29C5BA0 VA: 0x29C5BA0
	private void OnIngameAddFriendConfirmed(ulong accountId) { }

	// RVA: 0x29C5C44 Offset: 0x29C5C44 VA: 0x29C5C44
	private void OnInfinteEffectShowStateChange(uint changePlayerID) { }

	// RVA: 0x29C5E48 Offset: 0x29C5E48 VA: 0x29C5E48
	public ulong GetPlayerAccountId() { }

	// RVA: 0x29C5EB0 Offset: 0x29C5EB0 VA: 0x29C5EB0
	public int GetCSPeakPoints() { }

	// RVA: 0x29C3F5C Offset: 0x29C3F5C VA: 0x29C3F5C
	public void SetPresetPickHideView() { }

	// RVA: 0x29C5F98 Offset: 0x29C5F98 VA: 0x29C5F98
	private void OnPetSkillPresetPickHideBtnClick() { }

	// RVA: 0x29C4644 Offset: 0x29C4644 VA: 0x29C4644
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x29C61E8 Offset: 0x29C61E8 VA: 0x29C61E8
	public void .ctor() { }

	// RVA: 0x29C62A0 Offset: 0x29C62A0 VA: 0x29C62A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29C62A8 Offset: 0x29C62A8 VA: 0x29C62A8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x29C62B0 Offset: 0x29C62B0 VA: 0x29C62B0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SkillBaseComp : IComparer<GJGHHDOCGBM> // TypeDefIndex: 18994
{

	// Methods

	// RVA: 0x29C62B8 Offset: 0x29C62B8 VA: 0x29C62B8 Slot: 4
	public int Compare(GJGHHDOCGBM x, GJGHHDOCGBM y) { }

	// RVA: 0x29C6374 Offset: 0x29C6374 VA: 0x29C6374
	private int GetScore(GJGHHDOCGBM skill) { }

	// RVA: 0x29C6438 Offset: 0x29C6438 VA: 0x29C6438
	private uint GetID(GJGHHDOCGBM skill) { }

	// RVA: 0x29C64D4 Offset: 0x29C64D4 VA: 0x29C64D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18995
{

	// Fields
	public static readonly UIHUDTeamBattleScoreBoardItemController.<>c <>9; // 0x0
	public static Func<GJGHHDOCGBM, bool> <>9__69_0; // 0x8

	// Methods

	// RVA: 0x29C64DC Offset: 0x29C64DC VA: 0x29C64DC
	private static void .cctor() { }

	// RVA: 0x29C6540 Offset: 0x29C6540 VA: 0x29C6540
	public void .ctor() { }

	// RVA: 0x29C6548 Offset: 0x29C6548 VA: 0x29C6548
	internal bool <SetSkillData>b__69_0(GJGHHDOCGBM skill) { }
}
