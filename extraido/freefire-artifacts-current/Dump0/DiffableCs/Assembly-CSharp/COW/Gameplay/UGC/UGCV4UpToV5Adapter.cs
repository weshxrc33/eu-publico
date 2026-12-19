// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCV4UpToV5Adapter : UGCBaseVersionAdapter // TypeDefIndex: 33478
{

	// Fields
	private readonly Dictionary<uint, UGCV4UpToV5Adapter.AdapterVehicleInfo> m_ItemIDToVehicleIDDict; // 0x10
	private readonly Dictionary<int, UGCV4UpToV5Adapter.AdapterVehicleDetailInfo> m_ItemIDToVehicleDetailDict; // 0x18
	private readonly Dictionary<string, int> m_VehicleEntityIDToTypeID; // 0x20
	private readonly Dictionary<string, int> m_VehicleEntityIDToVehicleID; // 0x28

	// Methods

	// RVA: 0x5973DAC Offset: 0x5973DAC VA: 0x5973DAC Slot: 4
	public override void Convert(IOHPNPIDMEK verCtl, KLKGABNDALD gameData) { }

	// RVA: 0x597461C Offset: 0x597461C VA: 0x597461C
	private void UGCVehicleEntityDataV4ToV5(HDDHALKMFOB oldData, int newTypeID, int vehicleID, UGCV4UpToV5Adapter.AdapterVehicleDetailInfo detailInfo) { }

	// RVA: 0x5975790 Offset: 0x5975790 VA: 0x5975790
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AdapterVehicleInfo // TypeDefIndex: 33476
{

	// Fields
	public int TypeID; // 0x10
	public int VehicleID; // 0x14

	// Methods

	// RVA: 0x5975EAC Offset: 0x5975EAC VA: 0x5975EAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AdapterVehicleDetailInfo // TypeDefIndex: 33477
{

	// Fields
	public int ID; // 0x10
	public float EngineTorque; // 0x14
	public float BrakeTorque; // 0x18
	public float HighSpeedSteerAngle; // 0x1C
	public float HighSpeedSteerAngleAtSpeed; // 0x20
	public float IdleBrakeInput; // 0x24
	public float GearShiftingDelay; // 0x28
	public float MaxSpeed; // 0x2C
	public float CrashMessFactor; // 0x30
	public float CrashMaxSpeed; // 0x34
	public float CrashMinDamage; // 0x38
	public float CrashMaxDamage; // 0x3C
	public float ExplodeDelay; // 0x40
	public float ExplodeRange; // 0x44
	public int ExplodeDamage; // 0x48
	public float BurnTime; // 0x4C
	public int BurnDamage; // 0x50
	public float BurnInterval; // 0x54
	public int HP; // 0x58

	// Methods

	// RVA: 0x5975EB4 Offset: 0x5975EB4 VA: 0x5975EB4
	public void .ctor() { }
}
