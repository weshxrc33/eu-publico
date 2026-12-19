// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarV2MatchStatusController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 20135
{

	// Fields
	private UIClanWarV2MatchStatusView m_View; // 0xF0
	private UIModelClanWarV2 m_ModelWar; // 0xF8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0x100
	private List<GuildWarMemberStats> m_DataList; // 0x108
	private Action m_OnClose; // 0x110
	private UIClanWarV2MatchStatusController.RoundType roundType; // 0x118

	// Methods

	// RVA: 0x2F58B48 Offset: 0x2F58B48 VA: 0x2F58B48
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F58BF4 Offset: 0x2F58BF4 VA: 0x2F58BF4 Slot: 56
	public override string Rule() { }

	// RVA: 0x2F58C7C Offset: 0x2F58C7C VA: 0x2F58C7C Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x2F58D04 Offset: 0x2F58D04 VA: 0x2F58D04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F590AC Offset: 0x2F590AC VA: 0x2F590AC Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2F59228 Offset: 0x2F59228 VA: 0x2F59228 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2F59298 Offset: 0x2F59298 VA: 0x2F59298
	private void RefreshView() { }

	// RVA: 0x2F56494 Offset: 0x2F56494 VA: 0x2F56494
	public void SetCloseAction(Action func) { }

	// RVA: 0x2F56504 Offset: 0x2F56504 VA: 0x2F56504
	public void SetRoundType(UIClanWarV2MatchStatusController.RoundType type) { }

	// RVA: 0x2F59818 Offset: 0x2F59818 VA: 0x2F59818 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2F59894 Offset: 0x2F59894 VA: 0x2F59894
	private void GotoLeaderBoard() { }

	// RVA: 0x2F59A44 Offset: 0x2F59A44 VA: 0x2F59A44
	private void GotoLeaderBoard_ClanActive() { }

	// RVA: 0x2F59C1C Offset: 0x2F59C1C VA: 0x2F59C1C Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F59CD8 Offset: 0x2F59CD8 VA: 0x2F59CD8 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F59DC4 Offset: 0x2F59DC4 VA: 0x2F59DC4
	public void .ctor() { }

	// RVA: 0x2F59E58 Offset: 0x2F59E58 VA: 0x2F59E58
	public string <>iFixBaseProxy_Rule() { }

	// RVA: 0x2F59EA4 Offset: 0x2F59EA4 VA: 0x2F59EA4
	public string <>iFixBaseProxy_CustomTitle() { }

	// RVA: 0x2F59EF0 Offset: 0x2F59EF0 VA: 0x2F59EF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F59EF8 Offset: 0x2F59EF8 VA: 0x2F59EF8
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RoundType // TypeDefIndex: 20133
{

	// Fields
	public int value__; // 0x0
	public const UIClanWarV2MatchStatusController.RoundType ClanWar = 1;
	public const UIClanWarV2MatchStatusController.RoundType ClanWarChampionship = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20134
{

	// Fields
	public static readonly UIClanWarV2MatchStatusController.<>c <>9; // 0x0
	public static Func<GuildWarMemberStats, uint> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x2F59F00 Offset: 0x2F59F00 VA: 0x2F59F00
	private static void .cctor() { }

	// RVA: 0x2F59F64 Offset: 0x2F59F64 VA: 0x2F59F64
	public void .ctor() { }

	// RVA: 0x2F59F6C Offset: 0x2F59F6C VA: 0x2F59F6C
	internal uint <RefreshView>b__13_0(GuildWarMemberStats x) { }
}
