// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDHEXBRTeamScoreBoardItemController : UIBaseController // TypeDefIndex: 16913
{

	// Fields
	private HexBrTeamScoreBoardItemView m_View; // 0xB0
	private Player m_Player; // 0xB8
	private ulong m_AccountID; // 0xC0
	private string m_Nickname; // 0xC8
	private HMGPJFPFGNN m_PlayerID; // 0xD0
	private List<int> m_InfoTypeList; // 0xE8
	private readonly List<UILabel> m_InfoLabelList; // 0xF0
	private List<UIHUDHEXBRBuildIconController> m_BuildIconCtrls; // 0xF8
	private UIHexBRBuildTipsController m_BuildTips; // 0x100
	private bool m_IsSelf; // 0x108
	public int TeamIndexNum; // 0x10C
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x110
	private GameObject m_PrimeAvatarFrame; // 0x118
	private ResourceID m_AvatarFrameRes; // 0x120
	private const int MaxSelectedSlotCount = 5;

	// Methods

	// RVA: 0x1FAD74C Offset: 0x1FAD74C VA: 0x1FAD74C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FAD7F8 Offset: 0x1FAD7F8 VA: 0x1FAD7F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FADE8C Offset: 0x1FADE8C VA: 0x1FADE8C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1FADEF8 Offset: 0x1FADEF8 VA: 0x1FADEF8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1FAAE7C Offset: 0x1FAAE7C VA: 0x1FAAE7C
	public void InitData(List<int> infoTypeList, Player player, bool isLocalSelf) { }

	[IDTag(0)]
	// RVA: 0x1FAE79C Offset: 0x1FAE79C VA: 0x1FAE79C
	public void RefreshData(Player player) { }

	[IDTag(1)]
	// RVA: 0x1FAC280 Offset: 0x1FAC280 VA: 0x1FAC280
	public void RefreshData(Player player, int infoType) { }

	// RVA: 0x1FAE8CC Offset: 0x1FAE8CC VA: 0x1FAE8CC
	private void UpdateInfoData(UILabel infoTxt, Player player, int index) { }

	// RVA: 0x1FAE21C Offset: 0x1FAE21C VA: 0x1FAE21C
	public void UpdatePlayerData(Player player) { }

	// RVA: 0x1FAEB38 Offset: 0x1FAEB38 VA: 0x1FAEB38
	private void RefreshAvatarFrame(Player player) { }

	// RVA: 0x1FAF048 Offset: 0x1FAF048 VA: 0x1FAF048
	private void RefreshPrivilegeIcon(Player player) { }

	// RVA: 0x1FAF73C Offset: 0x1FAF73C VA: 0x1FAF73C
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x1FAF1D8 Offset: 0x1FAF1D8 VA: 0x1FAF1D8
	private void UpdateTeamIndex(Player player) { }

	// RVA: 0x1FAC3D0 Offset: 0x1FAC3D0 VA: 0x1FAC3D0
	public void RefreshBuilds() { }

	// RVA: 0x1FAFAB4 Offset: 0x1FAFAB4 VA: 0x1FAFAB4
	private List<IHexBuildCardInfo> BuildSelectedBuildDatas() { }

	// RVA: 0x1FAFF48 Offset: 0x1FAFF48 VA: 0x1FAFF48
	private void EnsureBuildIconControllers(int count) { }

	// RVA: 0x1FB01AC Offset: 0x1FB01AC VA: 0x1FB01AC
	private void OnBuildAreaPress(GameObject go, bool pressed) { }

	// RVA: 0x1FB023C Offset: 0x1FB023C VA: 0x1FB023C
	private void ShowBuildTips() { }

	// RVA: 0x1FACAA4 Offset: 0x1FACAA4 VA: 0x1FACAA4
	public void CloseBuildTips() { }

	// RVA: 0x1FAE008 Offset: 0x1FAE008 VA: 0x1FAE008
	public void SetIsSelf(bool isSelf) { }

	// RVA: 0x1FAE110 Offset: 0x1FAE110 VA: 0x1FAE110
	private void SetDeadBG(bool isDead) { }

	// RVA: 0x1FAC8A4 Offset: 0x1FAC8A4 VA: 0x1FAC8A4
	public void SetInteractionBtn(bool isAddFriend = true) { }

	// RVA: 0x1FAE850 Offset: 0x1FAE850 VA: 0x1FAE850
	public void ShowSelf(bool isShow) { }

	// RVA: 0x1FAC628 Offset: 0x1FAC628 VA: 0x1FAC628
	public ulong GetPlayerAccountId() { }

	// RVA: 0x1FAF4AC Offset: 0x1FAF4AC VA: 0x1FAF4AC
	public void RefreshAddFriend() { }

	// RVA: 0x1FAF2FC Offset: 0x1FAF2FC VA: 0x1FAF2FC
	private void RefreshReportStatus(UiReportCheatSentContext ctx) { }

	// RVA: 0x1FB0560 Offset: 0x1FB0560 VA: 0x1FB0560
	private void OnReportBtnClick() { }

	// RVA: 0x1FB0778 Offset: 0x1FB0778 VA: 0x1FB0778
	private void OnAddFriendBtnClick() { }

	// RVA: 0x1FB0B0C Offset: 0x1FB0B0C VA: 0x1FB0B0C
	private void OnPlayerAliveStateChanged(uint pid) { }

	// RVA: 0x1FB0CA8 Offset: 0x1FB0CA8 VA: 0x1FB0CA8
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x1FB0EAC Offset: 0x1FB0EAC VA: 0x1FB0EAC
	private void OnIngameAddFriendConfirmed(ulong accountId) { }

	// RVA: 0x1FB0FE0 Offset: 0x1FB0FE0 VA: 0x1FB0FE0
	public void .ctor() { }

	// RVA: 0x1FB10A4 Offset: 0x1FB10A4 VA: 0x1FB10A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FB10AC Offset: 0x1FB10AC VA: 0x1FB10AC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1FB10B4 Offset: 0x1FB10B4 VA: 0x1FB10B4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
