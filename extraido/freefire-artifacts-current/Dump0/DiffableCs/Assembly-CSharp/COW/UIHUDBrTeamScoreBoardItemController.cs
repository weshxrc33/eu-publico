// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDBrTeamScoreBoardItemController : UIBaseController // TypeDefIndex: 18983
{

	// Fields
	protected BrTeamScoreBoardItemView m_View; // 0xB0
	protected Player m_Player; // 0xB8
	protected ulong m_AccountID; // 0xC0
	protected string m_Nickname; // 0xC8
	protected HMGPJFPFGNN m_PlayerID; // 0xD0
	private List<int> m_InfoTypeList; // 0xE8
	private bool m_IsSelf; // 0xF0
	public int TeamIndexNum; // 0xF4
	private MOFLNNOHBOF m_PlayerModule; // 0xF8
	private List<UILabel> m_InfoLabelList; // 0x100
	protected OOADMBAGAPO m_ActiveSkill; // 0x108
	protected List<GJGHHDOCGBM> m_SkillList; // 0x110
	private PetSkillLevelData m_PetSkillLevelData; // 0x118
	private List<UIEventListener> m_SkillBtnList; // 0x120
	private List<UISprite> m_SkillSpriteList; // 0x128
	private string ExtraSkillDesc; // 0x130
	public const int MAX_SKILL_NUM = 4;
	private string FilledArmorIcon; // 0x138
	private string FilledArmorIconBG; // 0x140
	private string FilledArmorIconExplode; // 0x148
	private string FilledArmorIconExplodeBG; // 0x150
	private string FilledHeadIcon; // 0x158
	private string FilledHeadIconBG; // 0x160
	private string FilledHeadIconProtect; // 0x168
	private string FilledHeadIconProtectBG; // 0x170
	private int m_CurHelmetLevel; // 0x178
	private int m_CurVestLevel; // 0x17C
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x180
	private GameObject m_PrimeAvatarFrame; // 0x188
	private ResourceID m_AvatarFrameRes; // 0x190
	private UIModelMatch m_ModelMatch; // 0x198

	// Properties
	protected List<int> InfoTypeList { get; }

	// Methods

	// RVA: 0x29AC708 Offset: 0x29AC708 VA: 0x29AC708
	protected List<int> get_InfoTypeList() { }

	// RVA: 0x29AC7DC Offset: 0x29AC7DC VA: 0x29AC7DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x29AC888 Offset: 0x29AC888 VA: 0x29AC888 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29AD30C Offset: 0x29AD30C VA: 0x29AD30C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x29AD45C Offset: 0x29AD45C VA: 0x29AD45C
	protected void Update() { }

	// RVA: 0x29AD708 Offset: 0x29AD708 VA: 0x29AD708 Slot: 56
	public virtual void UpdatePlayerData(Player player) { }

	// RVA: 0x29AE540 Offset: 0x29AE540 VA: 0x29AE540
	private void UpdateTeamIndex(Player player) { }

	// RVA: 0x29AD274 Offset: 0x29AD274 VA: 0x29AD274
	public void SetScoreBoardPage(bool isSkillPage = true) { }

	// RVA: 0x29AEB08 Offset: 0x29AEB08 VA: 0x29AEB08
	public void SetInteractionBtn(bool isAddFriend = true) { }

	// RVA: 0x29AEBB8 Offset: 0x29AEBB8 VA: 0x29AEBB8
	public void SetIsSelf(bool isSelf) { }

	// RVA: 0x29AECC0 Offset: 0x29AECC0 VA: 0x29AECC0 Slot: 57
	protected virtual void SetDeadBG(bool isDead) { }

	[IDTag(0)]
	// RVA: 0x29AEF40 Offset: 0x29AEF40 VA: 0x29AEF40
	public void RefreshData(Player player) { }

	// RVA: 0x29AC334 Offset: 0x29AC334 VA: 0x29AC334
	public void RefreshRatingViewEx() { }

	[IDTag(1)]
	// RVA: 0x29B03B4 Offset: 0x29B03B4 VA: 0x29B03B4
	public void RefreshData(Player player, int intoType) { }

	// RVA: 0x29AF074 Offset: 0x29AF074 VA: 0x29AF074
	private void UpdateInfoData(UILabel infoTxt, Player player, int index) { }

	// RVA: 0x29B051C Offset: 0x29B051C VA: 0x29B051C
	public int GetWeaponLevel(uint weaponId) { }

	// RVA: 0x29B0754 Offset: 0x29B0754 VA: 0x29B0754
	private void SetLevelEffect(LLKBKJNHFAO weapon, UISprite effect) { }

	[IDTag(0)]
	// RVA: 0x29AF3D4 Offset: 0x29AF3D4 VA: 0x29AF3D4
	public void RefreshSlotData(Player player, PBJFPNMNEIK slot) { }

	[IDTag(1)]
	// RVA: 0x29AFFB4 Offset: 0x29AFFB4 VA: 0x29AFFB4
	public void RefreshSlotData(Player player, JIDOABAGEAB slot) { }

	// RVA: 0x29B092C Offset: 0x29B092C VA: 0x29B092C
	private void SetRankInfo(int rankLevel, int peakRankPos, int rankPoint) { }

	// RVA: 0x29B09F8 Offset: 0x29B09F8 VA: 0x29B09F8
	protected void OnInitData(Player player) { }

	// RVA: 0x29B0B78 Offset: 0x29B0B78 VA: 0x29B0B78
	public void ShowSelf(bool isShow) { }

	// RVA: 0x29B0BF4 Offset: 0x29B0BF4 VA: 0x29B0BF4
	protected void UpdateActiveSkillIcon() { }

	// RVA: 0x29B0DFC Offset: 0x29B0DFC VA: 0x29B0DFC
	private void SetSkillData() { }

	// RVA: 0x29AE664 Offset: 0x29AE664 VA: 0x29AE664
	private void RefreshReportStatus(UiReportCheatSentContext ctx) { }

	// RVA: 0x29B1528 Offset: 0x29B1528 VA: 0x29B1528
	private void OnReportBtnClick() { }

	// RVA: 0x29B1740 Offset: 0x29B1740 VA: 0x29B1740
	private void OnAddFriendBtnClick() { }

	// RVA: 0x29AE860 Offset: 0x29AE860 VA: 0x29AE860
	public void RefreshAddFriend() { }

	// RVA: 0x29B1AF0 Offset: 0x29B1AF0 VA: 0x29B1AF0
	public ulong GetPlayerAccountId() { }

	// RVA: 0x29B1B50 Offset: 0x29B1B50 VA: 0x29B1B50
	public void InitData(List<int> list, Player player, bool isLocalSelf) { }

	// RVA: 0x29B1CF8 Offset: 0x29B1CF8 VA: 0x29B1CF8
	public void SetInfoTypeList(List<int> list) { }

	// RVA: 0x29B1D68 Offset: 0x29B1D68 VA: 0x29B1D68
	private void UpdatePlayerActiveSkillData(Player player) { }

	// RVA: 0x29B2510 Offset: 0x29B2510 VA: 0x29B2510
	private void UpdatePetSkill(Player player) { }

	// RVA: 0x29B20CC Offset: 0x29B20CC VA: 0x29B20CC
	private void UpdatePlayerExtraSkillData(Player player) { }

	// RVA: 0x29B27F4 Offset: 0x29B27F4 VA: 0x29B27F4
	private bool SetLoadout(uint id) { }

	// RVA: 0x29B2AA4 Offset: 0x29B2AA4 VA: 0x29B2AA4
	private void SetEmptyState() { }

	// RVA: 0x29B2B78 Offset: 0x29B2B78 VA: 0x29B2B78
	private void OnPlayerLevelChange(uint playerID) { }

	// RVA: 0x29B2DFC Offset: 0x29B2DFC VA: 0x29B2DFC
	private void OnSkillBtnPress(GameObject go) { }

	// RVA: 0x29B3204 Offset: 0x29B3204 VA: 0x29B3204
	private void OnPetSkillBtnPress(GameObject go) { }

	// RVA: 0x29B35D0 Offset: 0x29B35D0 VA: 0x29B35D0
	private void OnExtraSkillBtnPress(GameObject go) { }

	// RVA: 0x29B3820 Offset: 0x29B3820 VA: 0x29B3820 Slot: 58
	protected virtual void OnKillChange(int kill) { }

	// RVA: 0x29B3884 Offset: 0x29B3884 VA: 0x29B3884 Slot: 59
	protected virtual void OnDeadChange(int dead) { }

	// RVA: 0x29B38E8 Offset: 0x29B38E8 VA: 0x29B38E8 Slot: 60
	protected virtual void OnDamageChange(uint damage) { }

	// RVA: 0x29B394C Offset: 0x29B394C VA: 0x29B394C
	private void OnPlayerAliveStateChanged(uint pid) { }

	// RVA: 0x29B3B00 Offset: 0x29B3B00 VA: 0x29B3B00
	private void OnMaxDurabilityChanged(uint playerID) { }

	// RVA: 0x29B3C90 Offset: 0x29B3C90 VA: 0x29B3C90
	private void OnUpdateSkillIcon(uint id_) { }

	// RVA: 0x29B3E28 Offset: 0x29B3E28 VA: 0x29B3E28
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x29B402C Offset: 0x29B402C VA: 0x29B402C
	private void OnIngameAddFriendConfirmed(ulong accountId) { }

	// RVA: 0x29AE1C8 Offset: 0x29AE1C8 VA: 0x29AE1C8
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x29B4178 Offset: 0x29B4178 VA: 0x29B4178
	private void OnPlayerPetSkillChanged(uint id) { }

	// RVA: 0x29B42FC Offset: 0x29B42FC VA: 0x29B42FC
	private void OnPlayerSkillChanged(uint id) { }

	// RVA: 0x29B4488 Offset: 0x29B4488 VA: 0x29B4488
	private void OnPlayerLoadoutChanged(uint id) { }

	// RVA: 0x29AC4E4 Offset: 0x29AC4E4 VA: 0x29AC4E4
	public void .ctor() { }

	// RVA: 0x29B460C Offset: 0x29B460C VA: 0x29B460C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29B4614 Offset: 0x29B4614 VA: 0x29B4614
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18981
{

	// Fields
	public static readonly UIHUDBrTeamScoreBoardItemController.<>c <>9; // 0x0
	public static Func<GJGHHDOCGBM, bool> <>9__63_0; // 0x8

	// Methods

	// RVA: 0x29B461C Offset: 0x29B461C VA: 0x29B461C
	private static void .cctor() { }

	// RVA: 0x29B4680 Offset: 0x29B4680 VA: 0x29B4680
	public void .ctor() { }

	// RVA: 0x29B4688 Offset: 0x29B4688 VA: 0x29B4688
	internal bool <UpdatePlayerActiveSkillData>b__63_0(GJGHHDOCGBM skill) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 18982
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x29B2B70 Offset: 0x29B2B70 VA: 0x29B2B70
	public void .ctor() { }

	// RVA: 0x29B46C8 Offset: 0x29B46C8 VA: 0x29B46C8
	internal bool <SetLoadout>b__0(Item x) { }
}
