// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILoadingPlayerInfoController : MonoBehaviour // TypeDefIndex: 22523
{

	// Fields
	private UILoadingPlayerInfoView m_View; // 0x20
	private List<UILoadingPlayerInfoItemController> m_InfoItemCtrls; // 0x28
	private GameObject m_EliteVFX; // 0x30
	private const int COUNT_BATTLE_TAG = 2;
	private List<UISprite> m_ListPassiveSkillSprites; // 0x38
	private UIModelProfile m_ModelProfile; // 0x40
	private UIModelCollection m_ModelCollection; // 0x48
	private UIModelLadderMatch m_ModelLadderMatch; // 0x50
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x58
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0x60
	private UIModelNewVault m_ModelNewVault; // 0x68
	private UIModelUser m_ModelUser; // 0x70
	private UIModelInventory m_ModelInvetory; // 0x78
	private bool m_CurBattleCardUIShow; // 0x80
	private ELoadingBattleType m_BattleCardType; // 0x84
	private uint m_DelayShow; // 0x88
	private UILaunchTagFrameController m_LaunchTag; // 0x90
	private VisualInstanceHolder m_PrivilegeVFXHolder; // 0x98
	private int m_NickNameOriginWidth; // 0xA0
	private int OFFSET_PRIVILEGE; // 0xA4
	private UICSPeakInfoItemController m_CSPeakInfoCtrl; // 0xA8
	private Dictionary<int, Color> m_IndexColorTop; // 0xB0
	private Dictionary<int, Color> m_IndexColorBottom; // 0xB8
	private UITitleCommonController titleCtrl; // 0xC0

	// Methods

	// RVA: 0x3B3ED98 Offset: 0x3B3ED98 VA: 0x3B3ED98
	public void SetView(UILoadingPlayerInfoView view, LoadingCardShowPage showPage = 2, int index = 0) { }

	// RVA: 0x3B401BC Offset: 0x3B401BC VA: 0x3B401BC
	public void SetViewDataByTcpNtf(ELoadingBattleType loadingBattleType, MatchPregameInfo info, int index) { }

	// RVA: 0x3B42204 Offset: 0x3B42204 VA: 0x3B42204
	private void SetOccupationView(List<AccountOccupationData> infos, ELoadingBattleType type) { }

	[IDTag(1)]
	// RVA: 0x3B409E0 Offset: 0x3B409E0 VA: 0x3B409E0
	public void SetHeadIconAndNickName(uint headIconId, string nickName, ulong accountId, PrimePrivilegeDetail primeInfo) { }

	// RVA: 0x3B40EC4 Offset: 0x3B40EC4 VA: 0x3B40EC4
	public void RefreshPrivilegeIcon(BadgeInfoInGame badgeInfo, bool showBadgeConsiderMatchMode = true, ECreditScore.SummaryLevel periodicSummaryLevel = 0) { }

	// RVA: 0x3B43EB8 Offset: 0x3B43EB8 VA: 0x3B43EB8
	public void RefreshSelfPrivilegeIcon() { }

	[IDTag(0)]
	// RVA: 0x3B44118 Offset: 0x3B44118 VA: 0x3B44118
	public void SetHeadIconAndNickName(uint headIconId, string nickName, ulong accountId, PrimePrivilegeDetail primeInfo) { }

	// RVA: 0x3B4124C Offset: 0x3B4124C VA: 0x3B4124C
	public void SetRank(ELoadingBattleType loadingBattleType, uint rank, uint rankingPoints, uint[] heroicSeasons) { }

	// RVA: 0x3B445B4 Offset: 0x3B445B4 VA: 0x3B445B4
	public void SetCharacter(uint avatarId) { }

	// RVA: 0x3B43298 Offset: 0x3B43298 VA: 0x3B43298
	public void SetInfoData(ELoadingBattleType loadingBattleType, uint[] infoArray, BattleStatsInfo statsInfo, bool ignoreDefault = false, bool showPlaceHolder = false, bool showRefreshAnim = false) { }

	// RVA: 0x3B3F458 Offset: 0x3B3F458 VA: 0x3B3F458
	private void PrepareInfoItems() { }

	// RVA: 0x3B44A84 Offset: 0x3B44A84 VA: 0x3B44A84
	private void InitBg() { }

	// RVA: 0x3B3F9CC Offset: 0x3B3F9CC VA: 0x3B3F9CC
	private void PrepareSkills() { }

	// RVA: 0x3B41C18 Offset: 0x3B41C18 VA: 0x3B41C18
	public void RefreshSkill(uint[] skills) { }

	// RVA: 0x3B44C7C Offset: 0x3B44C7C VA: 0x3B44C7C
	public void RefreshTeamIndex(int index) { }

	// RVA: 0x3B3FD04 Offset: 0x3B3FD04 VA: 0x3B3FD04
	public void RefreshTitlAndBg(uint titleId) { }

	// RVA: 0x3B4282C Offset: 0x3B4282C VA: 0x3B4282C
	public void RefreshLeaderBoardTitle(MatchPregameInfo preGameInfo) { }

	// RVA: 0x3B44E14 Offset: 0x3B44E14 VA: 0x3B44E14
	private void OpenUILeaderBoardTitleCommonCtrl(LeaderBoardTitleShowingParams showParams) { }

	// RVA: 0x3B3FBEC Offset: 0x3B3FBEC VA: 0x3B3FBEC
	public void RefreshTeamIndexBg() { }

	// RVA: 0x3B4509C Offset: 0x3B4509C VA: 0x3B4509C
	public void ChangeBattleCardUIState() { }

	// RVA: 0x3B45160 Offset: 0x3B45160 VA: 0x3B45160
	public bool GetBattleCardUIState() { }

	// RVA: 0x3B451C0 Offset: 0x3B451C0 VA: 0x3B451C0
	public void RefreshBattleCardUIInFrontEndPreview(uint cardId, LoadingCardShowPage showPage = 0, int maxDepth = 0) { }

	// RVA: 0x3B45490 Offset: 0x3B45490 VA: 0x3B45490
	public void RefreshtOccpation() { }

	// RVA: 0x3B45B6C Offset: 0x3B45B6C VA: 0x3B45B6C
	private void RefreshBattleCardInfo(ELoadingBattleType loadingBattleType, List<uint> listLoadingPregameInfo, BattleStatsInfo statsInfo) { }

	// RVA: 0x3B45CEC Offset: 0x3B45CEC VA: 0x3B45CEC
	public void RefreshInfo() { }

	// RVA: 0x3B43674 Offset: 0x3B43674 VA: 0x3B43674
	private void AlternatingDisplayTitle(GameObject showObj, GameObject nextShowObj) { }

	// RVA: 0x3B41760 Offset: 0x3B41760 VA: 0x3B41760
	public void RefreshLoadingCard(uint cardId, uint loadingAvatar = 0, LoadingCardShowPage page = 0, int maxDepth = 0) { }

	// RVA: 0x3B408B0 Offset: 0x3B408B0 VA: 0x3B408B0
	public void RefreshCSPeakDecoByBattleType(ELoadingBattleType loadingBattleType) { }

	// RVA: 0x3B3F744 Offset: 0x3B3F744 VA: 0x3B3F744
	private void PrepareCSPeakInfoItems() { }

	// RVA: 0x3B467A4 Offset: 0x3B467A4 VA: 0x3B467A4
	public void SetWeaponIcon(uint weaponId, bool isSelfCard = true) { }

	// RVA: 0x3B42AB8 Offset: 0x3B42AB8 VA: 0x3B42AB8
	public void SetCSPeakInfoData(uint[] infoArray, BattleStatsInfo statsInfo, bool showRefreshAnim = false, bool isSelfCard = true) { }

	// RVA: 0x3B46AB4 Offset: 0x3B46AB4 VA: 0x3B46AB4
	private void SetCSPeakInfoSubInfo(uint subInfoItem, BattleStatsInfo statsInfo) { }

	// RVA: 0x3B43900 Offset: 0x3B43900 VA: 0x3B43900
	public void ShowLaunchTagInLoading(uint cardId, uint serialNumber, bool isForceHide = false) { }

	// RVA: 0x3B45A54 Offset: 0x3B45A54 VA: 0x3B45A54
	public void ShowLaunchTagInFrontEndScene(uint cardID) { }

	// RVA: 0x3B46EF8 Offset: 0x3B46EF8 VA: 0x3B46EF8
	private void ShowLaunchTag(uint tagID, uint serialNumber) { }

	// RVA: 0x3B40150 Offset: 0x3B40150 VA: 0x3B40150
	private void HideLaunchTag() { }

	// RVA: 0x3B43B30 Offset: 0x3B43B30 VA: 0x3B43B30
	private void SetPrivilegeIcon(uint badgeType, uint subType) { }

	// RVA: 0x3B43DF4 Offset: 0x3B43DF4 VA: 0x3B43DF4
	private void SetExcellentBehaviorIcon() { }

	// RVA: 0x3B43C48 Offset: 0x3B43C48 VA: 0x3B43C48
	private void SetPrivilegeVFX(uint badgeType, uint subType) { }

	// RVA: 0x3B43AB4 Offset: 0x3B43AB4 VA: 0x3B43AB4
	private void TryReleasePrivilegeVFXHolder() { }

	// RVA: 0x3B470B4 Offset: 0x3B470B4 VA: 0x3B470B4
	private void OnDestroy() { }

	// RVA: 0x3B47158 Offset: 0x3B47158 VA: 0x3B47158
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 22522
{

	// Fields
	public UILoadingPlayerInfoController <>4__this; // 0x10
	public GameObject nextShowObj; // 0x18
	public GameObject showObj; // 0x20

	// Methods

	// RVA: 0x3B4679C Offset: 0x3B4679C VA: 0x3B4679C
	public void .ctor() { }

	// RVA: 0x3B47334 Offset: 0x3B47334 VA: 0x3B47334
	internal void <AlternatingDisplayTitle>b__0() { }
}
