// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFootballGameMiniMapController : UIBaseController // TypeDefIndex: 14506
{

	// Fields
	private Player m_LocalPlayer; // 0xB0
	private UIHudFootballGameMiniMapView m_View; // 0xB8
	private Vector3 m_WorldCorner1; // 0xC0
	private Vector3 m_WorldCorner2; // 0xCC
	private Vector3 m_WorldCorner3; // 0xD8
	private Vector3 m_WorldAnchorUp; // 0xE4
	private Vector3 m_MapAnchorUp; // 0xF0
	private float m_WorldWidth; // 0xFC
	private float m_WorldHeight; // 0x100
	private float m_MapWidth; // 0x104
	private float m_MapHeight; // 0x108
	private List<GameObject> m_FootballPool; // 0x110
	private List<GameObject> m_TeammatePool; // 0x118
	private List<GameObject> m_OpponentPool; // 0x120
	private Dictionary<uint, GameObject> m_ActiveFootballs; // 0x128
	private Dictionary<uint, UIHudFootballGameMiniMapController.PlayerIcon> m_ActivePlayers; // 0x130
	private Vector3 m_FootballMatchRotate; // 0x138

	// Methods

	// RVA: 0x163F964 Offset: 0x163F964 VA: 0x163F964
	public static ResourceID GetResourceID() { }

	// RVA: 0x163FA08 Offset: 0x163FA08 VA: 0x163FA08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x163FE30 Offset: 0x163FE30 VA: 0x163FE30
	private void Init() { }

	// RVA: 0x1640330 Offset: 0x1640330 VA: 0x1640330
	private Player GetLocalPlayer() { }

	// RVA: 0x1640438 Offset: 0x1640438 VA: 0x1640438
	private void Update() { }

	// RVA: 0x1641048 Offset: 0x1641048 VA: 0x1641048
	private void RotateMap(byte teamID) { }

	// RVA: 0x1640A7C Offset: 0x1640A7C VA: 0x1640A7C
	private void SetIconPosition(Vector3 worldPos, GameObject icon) { }

	// RVA: 0x1640EBC Offset: 0x1640EBC VA: 0x1640EBC
	private void SetIconRotation(Vector3 forward, GameObject icon) { }

	[IDTag(0)]
	// RVA: 0x1641180 Offset: 0x1641180 VA: 0x1641180
	private void OnPlayerChange(uint id, int value1) { }

	// RVA: 0x16419F4 Offset: 0x16419F4 VA: 0x16419F4
	private void OnPlayerChange2(uint data, uint data2) { }

	[IDTag(1)]
	// RVA: 0x1641AF8 Offset: 0x1641AF8 VA: 0x1641AF8
	private void OnPlayerChange(uint data) { }

	// RVA: 0x1641284 Offset: 0x1641284 VA: 0x1641284
	private void RemovePlayerIcon(HMGPJFPFGNN playerID) { }

	// RVA: 0x16414C4 Offset: 0x16414C4 VA: 0x16414C4
	private void AddPlayerIconIfNeed(HMGPJFPFGNN playerID) { }

	// RVA: 0x1641F7C Offset: 0x1641F7C VA: 0x1641F7C
	private void OnFootballCreated(uint uniqueID) { }

	// RVA: 0x1641FE0 Offset: 0x1641FE0 VA: 0x1641FE0
	private void AddFootballIcon(uint uniqueID) { }

	// RVA: 0x1641DB4 Offset: 0x1641DB4 VA: 0x1641DB4
	private GameObject PoolGet(GameObject template, List<GameObject> pool) { }

	// RVA: 0x1641BF4 Offset: 0x1641BF4 VA: 0x1641BF4
	private void PoolReturn(GameObject go, List<GameObject> pool) { }

	// RVA: 0x1642184 Offset: 0x1642184 VA: 0x1642184
	private void OnShowHideChange(bool show) { }

	// RVA: 0x16421F8 Offset: 0x16421F8 VA: 0x16421F8
	private void OnTeamChanged(uint id, int value1) { }

	// RVA: 0x164230C Offset: 0x164230C VA: 0x164230C
	public void .ctor() { }

	// RVA: 0x16424F4 Offset: 0x16424F4 VA: 0x16424F4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PlayerIcon // TypeDefIndex: 14505
{

	// Fields
	public byte TeamID; // 0x10
	public GameObject Icon; // 0x18

	// Methods

	// RVA: 0x1641F74 Offset: 0x1641F74 VA: 0x1641F74
	public void .ctor() { }
}
