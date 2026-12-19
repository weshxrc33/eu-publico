// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileMultiTeamMatchResultTeamItemController : UIHudMultiTeamMatchResultTeamItemController // TypeDefIndex: 17608
{

	// Fields
	private UIProfileLWMultiMatchResultController m_parentController; // 0xE8
	private List<UIProfileMultiTeamMatchResultPlayerItemController> m_items; // 0xF0
	private static float playerItemHeight; // 0x0
	private int m_Rank; // 0xF8
	private int m_TeamIndex; // 0xFC

	// Properties
	public int Rank { get; }
	public int TeamIndex { get; }

	// Methods

	// RVA: 0x2381780 Offset: 0x2381780 VA: 0x2381780
	public int get_Rank() { }

	// RVA: 0x23817E0 Offset: 0x23817E0 VA: 0x23817E0
	public int get_TeamIndex() { }

	// RVA: 0x2382308 Offset: 0x2382308 VA: 0x2382308
	public static ResourceID GetResourceID() { }

	// RVA: 0x23814D8 Offset: 0x23814D8 VA: 0x23814D8
	public void SetParentController(UIProfileLWMultiMatchResultController parentController) { }

	// RVA: 0x23823B4 Offset: 0x23823B4 VA: 0x23823B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2382450 Offset: 0x2382450 VA: 0x2382450
	public void SetViewData(List<TeammateStats> teamStats, MatchStats state, ulong mid) { }

	// RVA: 0x2382BB8 Offset: 0x2382BB8 VA: 0x2382BB8 Slot: 64
	protected override int SortPlayerData(Transform tr1, Transform tr2) { }

	// RVA: 0x2382E80 Offset: 0x2382E80 VA: 0x2382E80
	public void .ctor() { }

	// RVA: 0x2382F08 Offset: 0x2382F08 VA: 0x2382F08
	private static void .cctor() { }

	// RVA: 0x2382F58 Offset: 0x2382F58 VA: 0x2382F58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2382F60 Offset: 0x2382F60 VA: 0x2382F60
	public int <>iFixBaseProxy_SortPlayerData(Transform P0, Transform P1) { }
}
