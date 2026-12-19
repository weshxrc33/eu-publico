// Dll : Assembly-CSharp.dll
// Namespace: 
public class IceWallCrossHairTrigger : MonoBehaviour // TypeDefIndex: 123
{

	// Fields
	public bool CheckPlayer; // 0x20
	public bool CheckVehicle; // 0x21
	public bool CheckCannon; // 0x22
	public bool CheckPortal; // 0x23
	public bool CheckDeIceWall; // 0x24
	public bool CheckHelicopter; // 0x25
	private Dictionary<HMGPJFPFGNN, List<Collider>> mPlayersInside; // 0x28
	private Dictionary<uint, List<Collider>> mVehiclesInside; // 0x30
	private Dictionary<uint, List<Collider>> mCannonsInside; // 0x38
	private Dictionary<uint, List<Collider>> mPortalsInside; // 0x40
	private Dictionary<uint, List<Collider>> mDeIceWallInside; // 0x48
	private HashSet<uint> mHasPlayersInsideVehicles; // 0x50
	private HashSet<uint> mHashelicopterInside; // 0x58
	private bool mAreaOccupied; // 0x60

	// Properties
	public bool AreaOccupied { get; }
	public bool IsHitDeIceWall { get; }

	// Methods

	// RVA: 0x154F084 Offset: 0x154F084 VA: 0x154F084
	private void OnDisable() { }

	// RVA: 0x154F314 Offset: 0x154F314 VA: 0x154F314
	private void Start() { }

	// RVA: 0x154F754 Offset: 0x154F754 VA: 0x154F754
	private void OnDestroy() { }

	// RVA: 0x154FAC0 Offset: 0x154FAC0 VA: 0x154FAC0
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x154FBCC Offset: 0x154FBCC VA: 0x154FBCC
	private void OnVehicleDead(Vehicle ctx) { }

	// RVA: 0x154FD5C Offset: 0x154FD5C VA: 0x154FD5C
	private void OnVehicleSeatChange(Vehicle ctx) { }

	// RVA: 0x154FF9C Offset: 0x154FF9C VA: 0x154FF9C
	private void OnDeIceWallRemoved(uint d) { }

	// RVA: 0x155003C Offset: 0x155003C VA: 0x155003C
	private void OnPortalRemoved(uint d) { }

	// RVA: 0x15500DC Offset: 0x15500DC VA: 0x15500DC
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x1550E1C Offset: 0x1550E1C VA: 0x1550E1C
	private void OnTriggerExit(Collider other) { }

	// RVA: 0x1551510 Offset: 0x1551510 VA: 0x1551510
	public bool get_AreaOccupied() { }

	// RVA: 0x154F168 Offset: 0x154F168 VA: 0x154F168
	private void OnObjInsideChanged() { }

	// RVA: 0x1551518 Offset: 0x1551518 VA: 0x1551518
	public bool get_IsHitDeIceWall() { }

	// RVA: 0x1551578 Offset: 0x1551578 VA: 0x1551578
	public void .ctor() { }
}
