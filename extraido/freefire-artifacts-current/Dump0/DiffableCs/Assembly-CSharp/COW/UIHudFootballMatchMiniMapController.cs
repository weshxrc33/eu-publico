// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFootballMatchMiniMapController : UIBaseController // TypeDefIndex: 21394
{

	// Fields
	private Player m_LocalPlayer; // 0xB0
	private UIHudFootballMatchMiniMapView m_View; // 0xB8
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
	private Dictionary<uint, UIHudFootballMatchMiniMapController.PlayerIcon> m_ActivePlayers; // 0x130
	private bool m_HasRotateMap; // 0x138
	private Vector3 m_FootballMatchRotate; // 0x13C

	// Methods

	// RVA: 0x3522DBC Offset: 0x3522DBC VA: 0x3522DBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3522E68 Offset: 0x3522E68 VA: 0x3522E68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35231AC Offset: 0x35231AC VA: 0x35231AC
	private void Init() { }

	// RVA: 0x35237EC Offset: 0x35237EC VA: 0x35237EC
	private void InitMapTexture() { }

	// RVA: 0x3523B70 Offset: 0x3523B70 VA: 0x3523B70
	private Player GetLocalPlayer() { }

	// RVA: 0x3523DBC Offset: 0x3523DBC VA: 0x3523DBC
	private void OnTeamChanged(uint id, int value1) { }

	// RVA: 0x3523C80 Offset: 0x3523C80 VA: 0x3523C80
	private void RotateMap(byte teamID) { }

	// RVA: 0x3523FF4 Offset: 0x3523FF4 VA: 0x3523FF4
	private void Update() { }

	// RVA: 0x3524640 Offset: 0x3524640 VA: 0x3524640
	private void SetIconPosition(Vector3 worldPos, GameObject icon) { }

	// RVA: 0x3524A88 Offset: 0x3524A88 VA: 0x3524A88
	private void SetIconRotation(Vector3 forward, GameObject icon) { }

	[IDTag(0)]
	// RVA: 0x3524BDC Offset: 0x3524BDC VA: 0x3524BDC
	private void OnPlayerChange(uint id, int value1) { }

	[IDTag(1)]
	// RVA: 0x352546C Offset: 0x352546C VA: 0x352546C
	private void OnPlayerChange(uint data) { }

	// RVA: 0x3524CE8 Offset: 0x3524CE8 VA: 0x3524CE8
	private void RemovePlayerIcon(HMGPJFPFGNN playerID) { }

	// RVA: 0x3524F30 Offset: 0x3524F30 VA: 0x3524F30
	private void AddPlayerIconIfNeed(HMGPJFPFGNN playerID) { }

	// RVA: 0x35258C0 Offset: 0x35258C0 VA: 0x35258C0
	private void OnFootballCreated(uint uniqueID) { }

	// RVA: 0x352592C Offset: 0x352592C VA: 0x352592C
	private void AddFootballIcon(uint uniqueID) { }

	// RVA: 0x35256F8 Offset: 0x35256F8 VA: 0x35256F8
	private GameObject PoolGet(GameObject template, List<GameObject> pool) { }

	// RVA: 0x3525570 Offset: 0x3525570 VA: 0x3525570
	private void PoolReturn(GameObject go, List<GameObject> pool) { }

	// RVA: 0x3525AD8 Offset: 0x3525AD8 VA: 0x3525AD8
	private void OnShowHideChange(bool show) { }

	// RVA: 0x3525B54 Offset: 0x3525B54 VA: 0x3525B54
	public void .ctor() { }

	// RVA: 0x3525D40 Offset: 0x3525D40 VA: 0x3525D40
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PlayerIcon // TypeDefIndex: 21393
{

	// Fields
	public byte TeamID; // 0x10
	public GameObject Icon; // 0x18

	// Methods

	// RVA: 0x3562130 Offset: 0x3562130 VA: 0x3562130
	public void .ctor() { }
}
