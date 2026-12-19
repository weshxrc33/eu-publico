// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCMultiTeamMatchResultTeamItemController : UIEasyListItemController // TypeDefIndex: 17916
{

	// Fields
	private UIHudUGCMultiTeamMatchResultTeamItemView m_View; // 0xC8
	private UIHudUGCMultiTeamMatchResultController m_parentController; // 0xD0
	private UIDetailTipsInUGCMatchResultController m_Tips; // 0xD8
	private int[] m_RankToScoreRule; // 0xE0
	private List<UIHudUGCMultiTeamMatchResultPlayerItemController> m_items; // 0xE8
	private static float playerItemHeight; // 0x0
	private static float selfHeight; // 0x4

	// Methods

	// RVA: 0x24E3C6C Offset: 0x24E3C6C VA: 0x24E3C6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x24E2C20 Offset: 0x24E2C20 VA: 0x24E2C20
	internal void SetParentController(UIHudUGCMultiTeamMatchResultController parentController) { }

	// RVA: 0x24E2C90 Offset: 0x24E2C90 VA: 0x24E2C90
	public void SetRankToScoreRule(int[] rankToScoreRule) { }

	// RVA: 0x24E3D18 Offset: 0x24E3D18 VA: 0x24E3D18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24E3FD0 Offset: 0x24E3FD0 VA: 0x24E3FD0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x24E40C4 Offset: 0x24E40C4 VA: 0x24E40C4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x24E2560 Offset: 0x24E2560 VA: 0x24E2560
	public static int CalculateContainerHeight(int numOfPlayerItem) { }

	// RVA: 0x24E4938 Offset: 0x24E4938 VA: 0x24E4938
	private void OnQuestionBtnClick() { }

	// RVA: 0x24E4BC8 Offset: 0x24E4BC8 VA: 0x24E4BC8
	public void .ctor() { }

	// RVA: 0x24E4BD0 Offset: 0x24E4BD0 VA: 0x24E4BD0
	private static void .cctor() { }

	// RVA: 0x24E4C24 Offset: 0x24E4C24 VA: 0x24E4C24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24E4C2C Offset: 0x24E4C2C VA: 0x24E4C2C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
