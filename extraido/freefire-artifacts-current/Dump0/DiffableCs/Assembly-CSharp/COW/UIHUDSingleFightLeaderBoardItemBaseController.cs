// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDSingleFightLeaderBoardItemBaseController : UIBaseController // TypeDefIndex: 22026
{

	// Fields
	protected UIHudSingleFightLeaderBoardItemView m_View; // 0xB0
	protected Player m_Player; // 0xB8
	protected HMGPJFPFGNN m_PlayerID; // 0xC0
	protected ulong m_UserID; // 0xD8
	private List<int> m_InfoTypeList; // 0xE0
	protected List<UILabel> m_InfoLabelList; // 0xE8
	protected List<MutableString> m_InfoLabelTextBuilders; // 0xF0
	private Dictionary<int, LeaderBoardSortingData> m_SortingDataDict; // 0xF8
	private List<LeaderBoardSortingData> m_SortingDatas; // 0x100
	private bool m_Reported; // 0x108
	private uint m_Rank; // 0x10C
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x110
	private GameObject m_PrimeAvatarFrame; // 0x118
	private ResourceID m_AvatarFrameRes; // 0x120

	// Properties
	public List<LeaderBoardSortingData> SortingDatas { get; }

	// Methods

	// RVA: 0x38D1384 Offset: 0x38D1384 VA: 0x38D1384
	public List<LeaderBoardSortingData> get_SortingDatas() { }

	// RVA: 0x38D13E4 Offset: 0x38D13E4 VA: 0x38D13E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x38D1490 Offset: 0x38D1490 VA: 0x38D1490 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38D17E4 Offset: 0x38D17E4 VA: 0x38D17E4
	public void InitData(List<int> list, Player player, bool isLocalSelf, List<LeaderBoardSortingData> sortingDatas) { }

	// RVA: 0x38D1FB4 Offset: 0x38D1FB4 VA: 0x38D1FB4 Slot: 56
	protected virtual void SetInfoLabelList() { }

	// RVA: 0x38D2410 Offset: 0x38D2410 VA: 0x38D2410 Slot: 57
	public virtual void RefreshPlayerProfile(bool isLocalSelf) { }

	// RVA: 0x38D32F8 Offset: 0x38D32F8 VA: 0x38D32F8 Slot: 58
	protected virtual void OnInitData(Player player) { }

	// RVA: 0x38D335C Offset: 0x38D335C VA: 0x38D335C Slot: 59
	protected virtual bool ShowDeadBg() { }

	// RVA: 0x38D33BC Offset: 0x38D33BC VA: 0x38D33BC Slot: 60
	protected virtual bool ShowTop3Icon() { }

	// RVA: 0x38D3418 Offset: 0x38D3418 VA: 0x38D3418 Slot: 61
	protected virtual bool UseSelectBGReplaceSelfBG() { }

	// RVA: 0x38D3474 Offset: 0x38D3474 VA: 0x38D3474 Slot: 62
	public virtual void SetRank(uint rank) { }

	// RVA: 0x38D3708 Offset: 0x38D3708 VA: 0x38D3708
	protected void OnReportBtnClick() { }

	// RVA: 0x38D3918 Offset: 0x38D3918 VA: 0x38D3918
	private void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x38D3A14 Offset: 0x38D3A14 VA: 0x38D3A14 Slot: 63
	protected virtual void OnPlayerAliveStateChanged(uint data) { }

	// RVA: 0x38D1F38 Offset: 0x38D1F38 VA: 0x38D1F38
	public void ShowSelf(bool isShow) { }

	// RVA: 0x38D3BC0 Offset: 0x38D3BC0 VA: 0x38D3BC0
	public HMGPJFPFGNN GetPlayerID() { }

	// RVA: 0x38D3CF0 Offset: 0x38D3CF0 VA: 0x38D3CF0
	public Player GetPlayer() { }

	// RVA: 0x38D3D50 Offset: 0x38D3D50 VA: 0x38D3D50
	public ulong GetUserID() { }

	// RVA: 0x38D3DB0 Offset: 0x38D3DB0 VA: 0x38D3DB0 Slot: 64
	protected virtual void SetPlayer(Player player) { }

	// RVA: 0x38D3E64 Offset: 0x38D3E64 VA: 0x38D3E64
	public uint GetRank() { }

	// RVA: 0x38D3EC4 Offset: 0x38D3EC4 VA: 0x38D3EC4
	public void ShowReportButton(bool show) { }

	// RVA: 0x38D1964 Offset: 0x38D1964 VA: 0x38D1964
	private void SetInfoTypeList(List<int> list) { }

	// RVA: 0x38D19D4 Offset: 0x38D19D4 VA: 0x38D19D4
	private void SetSortingDatas(List<LeaderBoardSortingData> sortingDatas) { }

	// RVA: 0x38D324C Offset: 0x38D324C VA: 0x38D324C
	private void SetIsSelf(bool isSelf) { }

	// RVA: 0x38D409C Offset: 0x38D409C VA: 0x38D409C Slot: 65
	protected virtual void SetDeadBG() { }

	// RVA: 0x38D41F0 Offset: 0x38D41F0 VA: 0x38D41F0 Slot: 66
	protected virtual void OnRefreshPlayerStats() { }

	// RVA: 0x38D1CC4 Offset: 0x38D1CC4 VA: 0x38D1CC4
	public void RefreshPlayerStats() { }

	// RVA: 0x38D424C Offset: 0x38D424C VA: 0x38D424C
	private void RefreshInfoLabels() { }

	// RVA: 0x38D4478 Offset: 0x38D4478 VA: 0x38D4478
	private void RefreshInfoLabel(int index) { }

	// RVA: 0x38D1D48 Offset: 0x38D1D48 VA: 0x38D1D48
	private void InitInfoLabelByType() { }

	// RVA: 0x38D42F8 Offset: 0x38D42F8 VA: 0x38D42F8
	public void RefreshSortingDatas() { }

	// RVA: 0x38D495C Offset: 0x38D495C VA: 0x38D495C
	private void RefreshSortingData(LeaderBoardSortingData sortingData) { }

	// RVA: 0x38D2ED4 Offset: 0x38D2ED4 VA: 0x38D2ED4
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x38D4B94 Offset: 0x38D4B94 VA: 0x38D4B94
	public void .ctor() { }

	// RVA: 0x38D4D98 Offset: 0x38D4D98 VA: 0x38D4D98
	public void <>iFixBaseProxy_OnUIInit() { }
}
