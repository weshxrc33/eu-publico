// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipLobbyController : UINavigationController // TypeDefIndex: 16149
{

	// Fields
	private UIChampionshipLobbyView m_View; // 0x128
	private UIModelChampionship m_ModelChampionship; // 0x130
	private UIModelCupMatch m_ModelCupMatch; // 0x138
	private AutoPopup m_AutoPopup; // 0x140
	private List<UIOnlineMatchEntranceItemController> m_EntranceList; // 0x148

	// Methods

	// RVA: 0x1C618BC Offset: 0x1C618BC VA: 0x1C618BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C61960 Offset: 0x1C61960 VA: 0x1C61960 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C6206C Offset: 0x1C6206C VA: 0x1C6206C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C620C8 Offset: 0x1C620C8 VA: 0x1C620C8
	protected void Update() { }

	// RVA: 0x1C61E0C Offset: 0x1C61E0C VA: 0x1C61E0C
	public void RefreshUI() { }

	[IDTag(0)]
	// RVA: 0x1C62604 Offset: 0x1C62604 VA: 0x1C62604
	private int SortEntranceItem(UIOnlineMatchEntranceItemController a, UIOnlineMatchEntranceItemController b) { }

	[IDTag(1)]
	// RVA: 0x1C62828 Offset: 0x1C62828 VA: 0x1C62828
	private int SortEntranceItem(Transform a, Transform b) { }

	// RVA: 0x1C62134 Offset: 0x1C62134 VA: 0x1C62134
	private void CreateChampionshipEntrance() { }

	// RVA: 0x1C62314 Offset: 0x1C62314 VA: 0x1C62314
	private void CreateCupMatchEntrance() { }

	// RVA: 0x1C628F0 Offset: 0x1C628F0 VA: 0x1C628F0
	public void OnEntranceItemShowDetail(bool forward, int index) { }

	// RVA: 0x1C62A0C Offset: 0x1C62A0C VA: 0x1C62A0C
	private void OnGridReposition() { }

	// RVA: 0x1C62ADC Offset: 0x1C62ADC VA: 0x1C62ADC
	public int GetEntranceCount() { }

	// RVA: 0x1C62B5C Offset: 0x1C62B5C VA: 0x1C62B5C
	protected void OnRuleButtonClick() { }

	// RVA: 0x1C62CE4 Offset: 0x1C62CE4 VA: 0x1C62CE4
	public void .ctor() { }

	// RVA: 0x1C62D9C Offset: 0x1C62D9C VA: 0x1C62D9C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C62DA4 Offset: 0x1C62DA4 VA: 0x1C62DA4
	public void <>iFixBaseProxy_OnUIOpen() { }
}
