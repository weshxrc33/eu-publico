// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMultiTeamMatchResultTeamItemController : UIEasyListItemController // TypeDefIndex: 17891
{

	// Fields
	protected UIHudLWMultiMatchResultTeamItemView m_View; // 0xC8
	private UIHudMultiTeamMatchResultController m_parentController; // 0xD0
	private List<UIHudMultiTeamMatchResultPlayerItemController> m_items; // 0xD8
	private static float playerItemHeight; // 0x0
	private GameObject[] m_RankIcons; // 0xE0

	// Methods

	// RVA: 0x24BE7FC Offset: 0x24BE7FC VA: 0x24BE7FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x24BDC98 Offset: 0x24BDC98 VA: 0x24BDC98
	internal void SetParentController(UIHudMultiTeamMatchResultController parentController) { }

	// RVA: 0x24BE8A8 Offset: 0x24BE8A8 VA: 0x24BE8A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24BEB5C Offset: 0x24BEB5C VA: 0x24BEB5C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x24BD54C Offset: 0x24BD54C VA: 0x24BD54C
	public static int CalculateContainerHeight(int numOfPlayerItem, int offy) { }

	// RVA: 0x24BF440 Offset: 0x24BF440 VA: 0x24BF440 Slot: 64
	protected virtual int SortPlayerData(Transform tr1, Transform tr2) { }

	// RVA: 0x24BF274 Offset: 0x24BF274 VA: 0x24BF274
	protected void SetRank(uint rank) { }

	// RVA: 0x24BF328 Offset: 0x24BF328 VA: 0x24BF328
	protected void SetTeamID(int teamIndex) { }

	// RVA: 0x24BF708 Offset: 0x24BF708 VA: 0x24BF708
	public void .ctor() { }

	// RVA: 0x24BF710 Offset: 0x24BF710 VA: 0x24BF710
	private static void .cctor() { }

	// RVA: 0x24BF760 Offset: 0x24BF760 VA: 0x24BF760
	public void <>iFixBaseProxy_OnUIInit() { }
}
