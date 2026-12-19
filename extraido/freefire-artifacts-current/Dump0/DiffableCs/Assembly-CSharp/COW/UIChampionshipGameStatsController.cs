// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipGameStatsController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 16146
{

	// Fields
	private UIChampionshipGameStatsView m_View; // 0x128
	protected UIModelChampionship m_ModelChampionship; // 0x130
	protected ChampionshipOpenInfoDesc m_ChampionshipOpenInfo; // 0x138
	private UIChampionshipTeamOverviewController m_TeamOverviewUI; // 0x140
	private ulong m_TeamID; // 0x148
	private TeamInfo m_TeamInfo; // 0x150
	private uint m_ChampionshipType; // 0x158

	// Methods

	// RVA: 0x1C5DEA4 Offset: 0x1C5DEA4 VA: 0x1C5DEA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C5DF48 Offset: 0x1C5DF48 VA: 0x1C5DF48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C5E290 Offset: 0x1C5E290 VA: 0x1C5E290 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1C5E6D8 Offset: 0x1C5E6D8 VA: 0x1C5E6D8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1C5E734 Offset: 0x1C5E734 VA: 0x1C5E734 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C5E620 Offset: 0x1C5E620 VA: 0x1C5E620
	private void RequestData() { }

	// RVA: 0x1C5E7A4 Offset: 0x1C5E7A4 VA: 0x1C5E7A4
	private void UpdateTeamInfo() { }

	// RVA: 0x1C5E458 Offset: 0x1C5E458 VA: 0x1C5E458
	private void UpdateSeasonInfo() { }

	// RVA: 0x1C5E900 Offset: 0x1C5E900 VA: 0x1C5E900
	private void UpdateStatsInfo(CSTeamChampionshipSeasonStatsRes res) { }

	// RVA: 0x1C5EED4 Offset: 0x1C5EED4 VA: 0x1C5EED4
	private string SecFormat(uint _sec) { }

	// RVA: 0x1C5EFD0 Offset: 0x1C5EFD0 VA: 0x1C5EFD0
	private string uniFormat(uint n) { }

	// RVA: 0x1C5F0C8 Offset: 0x1C5F0C8 VA: 0x1C5F0C8
	private void OnViewMatchHistoryBtnClick() { }

	// RVA: 0x1C5F23C Offset: 0x1C5F23C VA: 0x1C5F23C
	protected void OnShareBtnClick() { }

	// RVA: 0x1C5F390 Offset: 0x1C5F390 VA: 0x1C5F390 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1C5F43C Offset: 0x1C5F43C VA: 0x1C5F43C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1C5F594 Offset: 0x1C5F594 VA: 0x1C5F594 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C5F760 Offset: 0x1C5F760 VA: 0x1C5F760 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C5F7E8 Offset: 0x1C5F7E8 VA: 0x1C5F7E8
	public void .ctor() { }

	// RVA: 0x1C5F870 Offset: 0x1C5F870 VA: 0x1C5F870
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C5F878 Offset: 0x1C5F878 VA: 0x1C5F878
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1C5F880 Offset: 0x1C5F880 VA: 0x1C5F880
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1C5F888 Offset: 0x1C5F888 VA: 0x1C5F888
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1C5F890 Offset: 0x1C5F890 VA: 0x1C5F890
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1C5F898 Offset: 0x1C5F898 VA: 0x1C5F898
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NavArgs // TypeDefIndex: 16145
{

	// Fields
	public ulong teamID; // 0x10
	public TeamInfo teamInfo; // 0x18
	public uint championshipType; // 0x20

	// Methods

	// RVA: 0x1C5F8A0 Offset: 0x1C5F8A0 VA: 0x1C5F8A0
	public void .ctor() { }
}
