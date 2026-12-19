// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PetOpenTimeData : CSVBaseData // TypeDefIndex: 11777
{

	// Fields
	public uint PetID; // 0x10
	public string Region; // 0x18
	public string StringOpenTime; // 0x20

	// Properties
	public DateTime OpenTime { get; }

	// Methods

	// RVA: 0x4F26BEC Offset: 0x4F26BEC VA: 0x4F26BEC
	public DateTime get_OpenTime() { }

	// RVA: 0x4F26C98 Offset: 0x4F26C98 VA: 0x4F26C98 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F26D2C Offset: 0x4F26D2C VA: 0x4F26D2C
	public static string GenerateKey(uint petID, string region) { }

	// RVA: 0x4F26DE8 Offset: 0x4F26DE8 VA: 0x4F26DE8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F26F70 Offset: 0x4F26F70 VA: 0x4F26F70 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F27034 Offset: 0x4F27034 VA: 0x4F27034
	public void .ctor() { }

	// RVA: 0x4F270BC Offset: 0x4F270BC VA: 0x4F270BC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F27108 Offset: 0x4F27108 VA: 0x4F27108
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F27110 Offset: 0x4F27110 VA: 0x4F27110
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
