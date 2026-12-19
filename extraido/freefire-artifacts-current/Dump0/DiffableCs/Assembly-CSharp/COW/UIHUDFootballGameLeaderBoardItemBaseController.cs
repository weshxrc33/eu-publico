// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDFootballGameLeaderBoardItemBaseController : UIBaseController // TypeDefIndex: 21392
{

	// Fields
	protected UIHudFootballGameLeaderBoardItemView m_View; // 0xB0
	protected Player m_Player; // 0xB8
	protected HMGPJFPFGNN m_PlayerID; // 0xC0
	protected ulong m_UserID; // 0xD8
	private List<int> m_InfoTypeList; // 0xE0
	protected List<UILabel> m_InfoLabelList; // 0xE8
	private Dictionary<int, LeaderBoardSortingData> m_SortingDataDict; // 0xF0
	private List<LeaderBoardSortingData> m_SortingDatas; // 0xF8
	private bool m_Reported; // 0x100
	private uint m_Rank; // 0x104
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x108

	// Properties
	public List<LeaderBoardSortingData> SortingDatas { get; }

	// Methods

	// RVA: 0x351F8D4 Offset: 0x351F8D4 VA: 0x351F8D4
	public List<LeaderBoardSortingData> get_SortingDatas() { }

	// RVA: 0x351F934 Offset: 0x351F934 VA: 0x351F934
	public static ResourceID GetResourceID() { }

	// RVA: 0x351F9E0 Offset: 0x351F9E0 VA: 0x351F9E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x351FD2C Offset: 0x351FD2C VA: 0x351FD2C
	public void InitData(List<int> list, Player player, bool isLocalSelf, List<LeaderBoardSortingData> sortingDatas) { }

	// RVA: 0x35204FC Offset: 0x35204FC VA: 0x35204FC Slot: 56
	protected virtual void SetInfoLabelList() { }

	// RVA: 0x3520768 Offset: 0x3520768 VA: 0x3520768 Slot: 57
	public virtual void RefreshPlayerProfile(bool isLocalSelf) { }

	// RVA: 0x35211D0 Offset: 0x35211D0 VA: 0x35211D0 Slot: 58
	protected virtual void OnInitData(Player player) { }

	// RVA: 0x3521234 Offset: 0x3521234 VA: 0x3521234 Slot: 59
	protected virtual bool ShowDeadBg() { }

	// RVA: 0x352128C Offset: 0x352128C VA: 0x352128C Slot: 60
	protected virtual bool ShowTop3Icon() { }

	// RVA: 0x35212E8 Offset: 0x35212E8 VA: 0x35212E8 Slot: 61
	protected virtual bool UseSelectBGReplaceSelfBG() { }

	// RVA: 0x3521344 Offset: 0x3521344 VA: 0x3521344 Slot: 62
	public virtual void SetRank(uint rank) { }

	// RVA: 0x35215D8 Offset: 0x35215D8 VA: 0x35215D8
	protected void OnReportBtnClick() { }

	// RVA: 0x35217E0 Offset: 0x35217E0 VA: 0x35217E0
	private void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x35218D4 Offset: 0x35218D4 VA: 0x35218D4 Slot: 63
	protected virtual void OnPlayerAliveStateChanged(uint data) { }

	// RVA: 0x3520480 Offset: 0x3520480 VA: 0x3520480
	public void ShowSelf(bool isShow) { }

	// RVA: 0x3521A78 Offset: 0x3521A78 VA: 0x3521A78
	public HMGPJFPFGNN GetPlayerID() { }

	// RVA: 0x3521BA8 Offset: 0x3521BA8 VA: 0x3521BA8
	public Player GetPlayer() { }

	// RVA: 0x3521C08 Offset: 0x3521C08 VA: 0x3521C08
	public ulong GetUserID() { }

	// RVA: 0x3521C60 Offset: 0x3521C60 VA: 0x3521C60 Slot: 64
	protected virtual void SetPlayer(Player player) { }

	// RVA: 0x3521D0C Offset: 0x3521D0C VA: 0x3521D0C
	public uint GetRank() { }

	// RVA: 0x3521D6C Offset: 0x3521D6C VA: 0x3521D6C
	public void ShowReportButton(bool show) { }

	// RVA: 0x351FEAC Offset: 0x351FEAC VA: 0x351FEAC
	private void SetInfoTypeList(List<int> list) { }

	// RVA: 0x351FF1C Offset: 0x351FF1C VA: 0x351FF1C
	private void SetSortingDatas(List<LeaderBoardSortingData> sortingDatas) { }

	// RVA: 0x3521124 Offset: 0x3521124 VA: 0x3521124
	private void SetIsSelf(bool isSelf) { }

	// RVA: 0x3521F44 Offset: 0x3521F44 VA: 0x3521F44 Slot: 65
	protected virtual void SetDeadBG() { }

	// RVA: 0x3522090 Offset: 0x3522090 VA: 0x3522090 Slot: 66
	protected virtual void OnRefreshPlayerStats() { }

	// RVA: 0x352020C Offset: 0x352020C VA: 0x352020C
	public void RefreshPlayerStats() { }

	// RVA: 0x35220EC Offset: 0x35220EC VA: 0x35220EC
	private void RefreshInfoLabels() { }

	// RVA: 0x3522318 Offset: 0x3522318 VA: 0x3522318
	private void RefreshInfoLabel(int index) { }

	// RVA: 0x3520290 Offset: 0x3520290 VA: 0x3520290
	private void InitInfoLabelByType() { }

	// RVA: 0x3522198 Offset: 0x3522198 VA: 0x3522198
	public void RefreshSortingDatas() { }

	// RVA: 0x3522984 Offset: 0x3522984 VA: 0x3522984
	private void RefreshSortingData(LeaderBoardSortingData sortingData) { }

	// RVA: 0x3520DAC Offset: 0x3520DAC VA: 0x3520DAC
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3522BFC Offset: 0x3522BFC VA: 0x3522BFC
	public void .ctor() { }

	// RVA: 0x3522DB4 Offset: 0x3522DB4 VA: 0x3522DB4
	public void <>iFixBaseProxy_OnUIInit() { }
}
