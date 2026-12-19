// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSingleFightMatchResultController : UIHudMatchResultBaseController, IEasyList // TypeDefIndex: 17900
{

	// Fields
	protected UIHudSingleFightMatchResultView m_View; // 0x498
	private UIHudSingleFightMatchResultItemController m_SelfUIItem; // 0x4A0
	protected int m_LocalPlayerItemIndex; // 0x4A8
	private const int ShowSelfItemRank = 4;
	private const int ShowAvatarPlayerRank = 3;

	// Properties
	public int LocalPlayerItemIndex { get; }

	// Methods

	// RVA: 0x24CAE90 Offset: 0x24CAE90 VA: 0x24CAE90
	public static ResourceID GetResourceID() { }

	// RVA: 0x24CAF3C Offset: 0x24CAF3C VA: 0x24CAF3C
	public int get_LocalPlayerItemIndex() { }

	// RVA: 0x24CAF9C Offset: 0x24CAF9C VA: 0x24CAF9C
	public void .ctor() { }

	// RVA: 0x24CAFD0 Offset: 0x24CAFD0 VA: 0x24CAFD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24CB6C8 Offset: 0x24CB6C8 VA: 0x24CB6C8 Slot: 128
	protected override void OnShowAvatarInfoUI() { }

	// RVA: 0x24CB7D8 Offset: 0x24CB7D8 VA: 0x24CB7D8 Slot: 95
	protected override bool NeedCountDown() { }

	// RVA: 0x24CB838 Offset: 0x24CB838 VA: 0x24CB838 Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x24CBA28 Offset: 0x24CBA28 VA: 0x24CBA28 Slot: 138
	protected virtual void UpdateInfoTitles() { }

	// RVA: 0x24CBAF0 Offset: 0x24CBAF0 VA: 0x24CBAF0 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24CC0CC Offset: 0x24CC0CC VA: 0x24CC0CC Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x24CC184 Offset: 0x24CC184 VA: 0x24CC184 Slot: 129
	protected override void OnUpdate(float delta) { }

	// RVA: 0x24CC3D4 Offset: 0x24CC3D4 VA: 0x24CC3D4 Slot: 139
	protected virtual PlayerData GetPlayerData(TeammateStats stats) { }

	// RVA: 0x24CC45C Offset: 0x24CC45C VA: 0x24CC45C Slot: 130
	protected override List<PlayerData> CreateShowAvatarPlayerData() { }

	// RVA: 0x24CC994 Offset: 0x24CC994 VA: 0x24CC994 Slot: 119
	protected override int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x24CCA20 Offset: 0x24CCA20 VA: 0x24CCA20 Slot: 131
	protected override EMatchResultIsWin CheckIsWin(MatchStats stats) { }

	// RVA: 0x24CCA84 Offset: 0x24CCA84 VA: 0x24CCA84 Slot: 105
	protected override void ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24CCBE8 Offset: 0x24CCBE8 VA: 0x24CCBE8 Slot: 98
	protected override void AdjustCountDownLabelPos() { }

	[IDTag(0)]
	// RVA: 0x24CCC44 Offset: 0x24CCC44 VA: 0x24CCC44 Slot: 140
	protected virtual UIHudSingleFightMatchResultItemController OpenItemController(TeammateStats data, bool single) { }

	// RVA: 0x24CCD00 Offset: 0x24CCD00 VA: 0x24CCD00 Slot: 141
	protected virtual List<TeammateStats> ProcesssStatesList(List<TeammateStats> orgList, ulong localAccountID) { }

	// RVA: 0x24CBE48 Offset: 0x24CBE48 VA: 0x24CBE48
	protected void UpdatePlayerListInfo(List<TeammateStats> players, ulong localplayerID) { }

	[IDTag(1)]
	// RVA: 0x24CCE6C Offset: 0x24CCE6C VA: 0x24CCE6C Slot: 142
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x24CD048 Offset: 0x24CD048 VA: 0x24CD048 Slot: 137
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x24CD0B8 Offset: 0x24CD0B8 VA: 0x24CD0B8
	private void OnGroupJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x24CD248 Offset: 0x24CD248 VA: 0x24CD248
	private void OnGroupLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x24CD120 Offset: 0x24CD120 VA: 0x24CD120
	private void RefreshInviteBtnVisibility() { }

	// RVA: 0x24CD2B0 Offset: 0x24CD2B0 VA: 0x24CD2B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24CD2B8 Offset: 0x24CD2B8 VA: 0x24CD2B8
	public void <>iFixBaseProxy_OnShowAvatarInfoUI() { }

	// RVA: 0x24CD2C0 Offset: 0x24CD2C0 VA: 0x24CD2C0
	public bool <>iFixBaseProxy_NeedCountDown() { }

	// RVA: 0x24CD2C8 Offset: 0x24CD2C8 VA: 0x24CD2C8
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x24CD2D0 Offset: 0x24CD2D0 VA: 0x24CD2D0
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24CD2D8 Offset: 0x24CD2D8 VA: 0x24CD2D8
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x24CD2E0 Offset: 0x24CD2E0 VA: 0x24CD2E0
	public void <>iFixBaseProxy_OnUpdate(float P0) { }

	// RVA: 0x24CD2E8 Offset: 0x24CD2E8 VA: 0x24CD2E8
	public List<PlayerData> <>iFixBaseProxy_CreateShowAvatarPlayerData() { }

	// RVA: 0x24CD2F0 Offset: 0x24CD2F0 VA: 0x24CD2F0
	public int <>iFixBaseProxy_SortPlayerData(PlayerData P0, PlayerData P1) { }

	// RVA: 0x24CD2F8 Offset: 0x24CD2F8 VA: 0x24CD2F8
	public EMatchResultIsWin <>iFixBaseProxy_CheckIsWin(MatchStats P0) { }

	// RVA: 0x24CD300 Offset: 0x24CD300 VA: 0x24CD300
	public void <>iFixBaseProxy_ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24CD308 Offset: 0x24CD308 VA: 0x24CD308
	public void <>iFixBaseProxy_AdjustCountDownLabelPos() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17899
{

	// Fields
	public static readonly UIHudSingleFightMatchResultController.<>c <>9; // 0x0
	public static Comparison<TeammateStats> <>9__24_0; // 0x8

	// Methods

	// RVA: 0x24CD310 Offset: 0x24CD310 VA: 0x24CD310
	private static void .cctor() { }

	// RVA: 0x24CD374 Offset: 0x24CD374 VA: 0x24CD374
	public void .ctor() { }

	// RVA: 0x24CD37C Offset: 0x24CD37C VA: 0x24CD37C
	internal int <ProcesssStatesList>b__24_0(TeammateStats a, TeammateStats b) { }
}
