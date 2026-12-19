// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUGCSingleFightMatchResultController : UIHudMatchResultBaseController, IEasyList // TypeDefIndex: 17922
{

	// Fields
	protected UIHudUGCSingleFightMatchResultView m_View; // 0x498
	private UIHudUGCSingleFightMatchResultItemController m_SelfUIItem; // 0x4A0
	protected int m_LocalPlayerItemIndex; // 0x4A8
	private const int ShowSelfItemRank = 4;
	private const int ShowAvatarPlayerRank = 3;

	// Properties
	public int LocalPlayerItemIndex { get; }

	// Methods

	// RVA: 0x24E70C4 Offset: 0x24E70C4 VA: 0x24E70C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x24E7170 Offset: 0x24E7170 VA: 0x24E7170
	public int get_LocalPlayerItemIndex() { }

	// RVA: 0x24E5A84 Offset: 0x24E5A84 VA: 0x24E5A84
	public void .ctor() { }

	// RVA: 0x24E71D0 Offset: 0x24E71D0 VA: 0x24E71D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24E7700 Offset: 0x24E7700 VA: 0x24E7700 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x24E7870 Offset: 0x24E7870 VA: 0x24E7870 Slot: 128
	protected override void OnShowAvatarInfoUI() { }

	// RVA: 0x24E5B20 Offset: 0x24E5B20 VA: 0x24E5B20 Slot: 95
	protected override bool NeedCountDown() { }

	// RVA: 0x24E7980 Offset: 0x24E7980 VA: 0x24E7980 Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x24E7B70 Offset: 0x24E7B70 VA: 0x24E7B70 Slot: 138
	protected virtual void UpdateInfoTitles() { }

	// RVA: 0x24E5B9C Offset: 0x24E5B9C VA: 0x24E5B9C Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24E7EBC Offset: 0x24E7EBC VA: 0x24E7EBC Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x24E7F74 Offset: 0x24E7F74 VA: 0x24E7F74 Slot: 129
	protected override void OnUpdate(float delta) { }

	// RVA: 0x24E81C0 Offset: 0x24E81C0 VA: 0x24E81C0 Slot: 139
	protected virtual PlayerData GetPlayerData(TeammateStats stats) { }

	// RVA: 0x24E8248 Offset: 0x24E8248 VA: 0x24E8248 Slot: 130
	protected override List<PlayerData> CreateShowAvatarPlayerData() { }

	// RVA: 0x24E8780 Offset: 0x24E8780 VA: 0x24E8780 Slot: 119
	protected override int SortPlayerData(PlayerData player1, PlayerData player2) { }

	// RVA: 0x24E880C Offset: 0x24E880C VA: 0x24E880C Slot: 131
	protected override EMatchResultIsWin CheckIsWin(MatchStats stats) { }

	// RVA: 0x24E8870 Offset: 0x24E8870 VA: 0x24E8870 Slot: 105
	protected override void ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24E6130 Offset: 0x24E6130 VA: 0x24E6130 Slot: 98
	protected override void AdjustCountDownLabelPos() { }

	[IDTag(0)]
	// RVA: 0x24E89D4 Offset: 0x24E89D4 VA: 0x24E89D4 Slot: 140
	protected virtual UIHudUGCSingleFightMatchResultItemController OpenItemController(TeammateStats data, bool single) { }

	// RVA: 0x24E8A90 Offset: 0x24E8A90 VA: 0x24E8A90 Slot: 141
	protected virtual List<TeammateStats> ProcesssStatesList(List<TeammateStats> orgList, ulong localAccountID) { }

	// RVA: 0x24E7C38 Offset: 0x24E7C38 VA: 0x24E7C38
	protected void UpdatePlayerListInfo(List<TeammateStats> players, ulong localplayerID) { }

	[IDTag(1)]
	// RVA: 0x24E5EF8 Offset: 0x24E5EF8 VA: 0x24E5EF8 Slot: 142
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x24E8BFC Offset: 0x24E8BFC VA: 0x24E8BFC Slot: 137
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x24E8C6C Offset: 0x24E8C6C VA: 0x24E8C6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24E8C74 Offset: 0x24E8C74 VA: 0x24E8C74
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x24E8C7C Offset: 0x24E8C7C VA: 0x24E8C7C
	public void <>iFixBaseProxy_OnShowAvatarInfoUI() { }

	// RVA: 0x24E8C84 Offset: 0x24E8C84 VA: 0x24E8C84
	public bool <>iFixBaseProxy_NeedCountDown() { }

	// RVA: 0x24E8C8C Offset: 0x24E8C8C VA: 0x24E8C8C
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x24E8C94 Offset: 0x24E8C94 VA: 0x24E8C94
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24E8C9C Offset: 0x24E8C9C VA: 0x24E8C9C
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x24E8CA4 Offset: 0x24E8CA4 VA: 0x24E8CA4
	public void <>iFixBaseProxy_OnUpdate(float P0) { }

	// RVA: 0x24E8CAC Offset: 0x24E8CAC VA: 0x24E8CAC
	public List<PlayerData> <>iFixBaseProxy_CreateShowAvatarPlayerData() { }

	// RVA: 0x24E8CB4 Offset: 0x24E8CB4 VA: 0x24E8CB4
	public int <>iFixBaseProxy_SortPlayerData(PlayerData P0, PlayerData P1) { }

	// RVA: 0x24E8CBC Offset: 0x24E8CBC VA: 0x24E8CBC
	public EMatchResultIsWin <>iFixBaseProxy_CheckIsWin(MatchStats P0) { }

	// RVA: 0x24E8CC4 Offset: 0x24E8CC4 VA: 0x24E8CC4
	public void <>iFixBaseProxy_ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24E8CCC Offset: 0x24E8CCC VA: 0x24E8CCC
	public void <>iFixBaseProxy_AdjustCountDownLabelPos() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17921
{

	// Fields
	public static readonly UIHudUGCSingleFightMatchResultController.<>c <>9; // 0x0
	public static Comparison<TeammateStats> <>9__25_0; // 0x8

	// Methods

	// RVA: 0x24E8CD4 Offset: 0x24E8CD4 VA: 0x24E8CD4
	private static void .cctor() { }

	// RVA: 0x24E8D38 Offset: 0x24E8D38 VA: 0x24E8D38
	public void .ctor() { }

	// RVA: 0x24E8D40 Offset: 0x24E8D40 VA: 0x24E8D40
	internal int <ProcesssStatesList>b__25_0(TeammateStats a, TeammateStats b) { }
}
