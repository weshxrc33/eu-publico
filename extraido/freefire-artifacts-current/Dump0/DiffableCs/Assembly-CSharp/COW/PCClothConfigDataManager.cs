// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class PCClothConfigDataManager : SingletonModule<PCClothConfigDataManager> // TypeDefIndex: 24962
{

	// Fields
	public List<uint> MaleClothList; // 0x18
	public List<uint> FeMaleClothList; // 0x20
	public List<uint> WeaponSkinsList; // 0x28
	public uint DeadboxCollection; // 0x30
	public uint ParachuteCollection; // 0x34
	public uint SkyboardCollection; // 0x38
	public uint FlightCollection; // 0x3C
	public uint BackPackCollection; // 0x40
	public List<uint> VehicleSkinList; // 0x48
	public const int GRENADE_WEAPON_ID = 601;
	public const int SMOKEGRENADE_WEAPON_ID = 603;

	// Methods

	// RVA: 0x4570018 Offset: 0x4570018 VA: 0x4570018 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45700F0 Offset: 0x45700F0 VA: 0x45700F0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x457068C Offset: 0x457068C VA: 0x457068C
	public void .ctor() { }
}
