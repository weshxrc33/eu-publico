// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBlockConfigData : CSVBaseData, IGetId // TypeDefIndex: 11971
{

	// Fields
	public string TypeName; // 0x10
	public string BlockCategory; // 0x18
	public string weblink; // 0x20
	public string SearchKey; // 0x28
	public string Tips; // 0x30
	public EBEDevOnlyRule devOnlyRule; // 0x38
	public string CustomRule; // 0x40
	public string apiRef; // 0x48
	public string name; // 0x50
	public string BlockSubType; // 0x58
	public float UtilizationFactor; // 0x60
	public int ID; // 0x64
	public int Order; // 0x68

	// Methods

	// RVA: 0x50DA834 Offset: 0x50DA834 VA: 0x50DA834 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x50DA8F4 Offset: 0x50DA8F4 VA: 0x50DA8F4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50DAC78 Offset: 0x50DAC78 VA: 0x50DAC78 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DACD0 Offset: 0x50DACD0 VA: 0x50DACD0 Slot: 14
	public uint GetId() { }

	// RVA: 0x50DAD28 Offset: 0x50DAD28 VA: 0x50DAD28
	public bool IsDevOnly() { }

	// RVA: 0x50DAD8C Offset: 0x50DAD8C VA: 0x50DAD8C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50DAF90 Offset: 0x50DAF90 VA: 0x50DAF90
	public void .ctor() { }

	// RVA: 0x50DB018 Offset: 0x50DB018 VA: 0x50DB018
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x50DB020 Offset: 0x50DB020 VA: 0x50DB020
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x50DB028 Offset: 0x50DB028 VA: 0x50DB028
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DB074 Offset: 0x50DB074 VA: 0x50DB074
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
