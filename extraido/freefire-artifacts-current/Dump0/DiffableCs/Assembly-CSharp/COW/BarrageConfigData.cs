// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BarrageConfigData : CSVBaseData, IGetId // TypeDefIndex: 11283
{

	// Fields
	public uint BarrageType; // 0x10
	public Dictionary<uint, BarrageSingleConfig> BarrageOneRowConfigs; // 0x18

	// Methods

	// RVA: 0x450FEE0 Offset: 0x450FEE0 VA: 0x450FEE0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4510360 Offset: 0x4510360 VA: 0x4510360 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x45103BC Offset: 0x45103BC VA: 0x45103BC Slot: 14
	public uint GetId() { }

	// RVA: 0x4510414 Offset: 0x4510414 VA: 0x4510414
	public void .ctor() { }

	// RVA: 0x45104CC Offset: 0x45104CC VA: 0x45104CC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x45104D4 Offset: 0x45104D4 VA: 0x45104D4
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
