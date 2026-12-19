// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GunTraceSmokeConfigData : CSVBaseData, IGetId // TypeDefIndex: 11509
{

	// Fields
	public float LocalSmokeDuration; // 0x10
	public int weaponSubType; // 0x14
	public int TrajectoryDisplayInterval; // 0x18
	public float SpectatorSmokeDuration; // 0x1C
	public float SpectatorSmokeLength; // 0x20
	public float ThirdSmokeDuration; // 0x24
	public float ThirdSmokeLength; // 0x28
	public uint WeaponType; // 0x2C
	public float LocalSmokeLength; // 0x30

	// Methods

	// RVA: 0x49BA524 Offset: 0x49BA524 VA: 0x49BA524 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BA580 Offset: 0x49BA580 VA: 0x49BA580 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BA5D8 Offset: 0x49BA5D8 VA: 0x49BA5D8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BA630 Offset: 0x49BA630 VA: 0x49BA630 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BA688 Offset: 0x49BA688 VA: 0x49BA688 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BA808 Offset: 0x49BA808 VA: 0x49BA808
	public void .ctor() { }

	// RVA: 0x49BA890 Offset: 0x49BA890 VA: 0x49BA890
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BA8DC Offset: 0x49BA8DC VA: 0x49BA8DC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BA8E4 Offset: 0x49BA8E4 VA: 0x49BA8E4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BA8EC Offset: 0x49BA8EC VA: 0x49BA8EC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
