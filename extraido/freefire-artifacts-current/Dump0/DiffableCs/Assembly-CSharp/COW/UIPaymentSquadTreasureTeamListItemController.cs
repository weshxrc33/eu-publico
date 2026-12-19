// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureTeamListItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 16834
{

	// Fields
	private UIPaymentSquadTreasureTeamListItemView m_View; // 0xB0
	private RecommendTopUpTeam m_Info; // 0xB8
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xC0
	private List<UIPaymentSquadTreasureTeammateItemSmallController> m_TeammateItemSmallList; // 0xC8
	private const int TEAMMATE_ITEM_DEPTH = 25;
	private ESquadTreasureTeamListType m_ListType; // 0xD0

	// Methods

	// RVA: 0x1F5D0B8 Offset: 0x1F5D0B8 VA: 0x1F5D0B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F5D16C Offset: 0x1F5D16C VA: 0x1F5D16C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F5D458 Offset: 0x1F5D458 VA: 0x1F5D458
	public void SetUIData(RecommendTopUpTeam info, ESquadTreasureTeamListType listType) { }

	// RVA: 0x1F5DDF0 Offset: 0x1F5DDF0 VA: 0x1F5DDF0
	private void InitSmallTemplate() { }

	// RVA: 0x1F5D5D8 Offset: 0x1F5D5D8 VA: 0x1F5D5D8
	private void RefreshInfo() { }

	// RVA: 0x1F5D898 Offset: 0x1F5D898 VA: 0x1F5D898
	private void RefreshTeamList() { }

	// RVA: 0x1F5DD38 Offset: 0x1F5DD38 VA: 0x1F5DD38
	private void RefreshJoinAgainButton() { }

	// RVA: 0x1F5E334 Offset: 0x1F5E334 VA: 0x1F5E334
	private void OnBtnClick() { }

	// RVA: 0x1F5E534 Offset: 0x1F5E534 VA: 0x1F5E534
	private void OnBtnJoinAgainClick() { }

	// RVA: 0x1F5E7D0 Offset: 0x1F5E7D0 VA: 0x1F5E7D0
	public void JoinCurrentTeam() { }

	// RVA: 0x1F5E864 Offset: 0x1F5E864 VA: 0x1F5E864 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1F5E9BC Offset: 0x1F5E9BC VA: 0x1F5E9BC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1F5EA54 Offset: 0x1F5EA54 VA: 0x1F5EA54 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1F5EB4C Offset: 0x1F5EB4C VA: 0x1F5EB4C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F5EC04 Offset: 0x1F5EC04 VA: 0x1F5EC04
	private bool <RefreshInfo>b__10_0(TopUpMember x) { }

	// RVA: 0x1F5EC44 Offset: 0x1F5EC44 VA: 0x1F5EC44
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16833
{

	// Fields
	public static readonly UIPaymentSquadTreasureTeamListItemController.<>c <>9; // 0x0
	public static Comparison<TopUpMember> <>9__11_0; // 0x8

	// Methods

	// RVA: 0x1F5EC4C Offset: 0x1F5EC4C VA: 0x1F5EC4C
	private static void .cctor() { }

	// RVA: 0x1F5ECB0 Offset: 0x1F5ECB0 VA: 0x1F5ECB0
	public void .ctor() { }

	// RVA: 0x1F5ECB8 Offset: 0x1F5ECB8 VA: 0x1F5ECB8
	internal int <RefreshTeamList>b__11_0(TopUpMember a, TopUpMember b) { }
}
