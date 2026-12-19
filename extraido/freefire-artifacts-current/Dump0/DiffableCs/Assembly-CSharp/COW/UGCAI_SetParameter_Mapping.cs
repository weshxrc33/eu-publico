// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAI_SetParameter_Mapping : CSVBaseData, IGetId // TypeDefIndex: 11968
{

	// Fields
	public string ParameterName; // 0x10
	public int[] TemplateID; // 0x18
	public int[] MapID; // 0x20
	public string LabelKey; // 0x28
	public uint id; // 0x30
	public int Type; // 0x34
	public int DataType; // 0x38

	// Methods

	// RVA: 0x50DA0FC Offset: 0x50DA0FC VA: 0x50DA0FC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DA158 Offset: 0x50DA158 VA: 0x50DA158 Slot: 14
	public uint GetId() { }

	// RVA: 0x50DA1B0 Offset: 0x50DA1B0 VA: 0x50DA1B0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50DA208 Offset: 0x50DA208 VA: 0x50DA208 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50DA260 Offset: 0x50DA260 VA: 0x50DA260 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50DA3B4 Offset: 0x50DA3B4 VA: 0x50DA3B4
	public void .ctor() { }

	// RVA: 0x50DA43C Offset: 0x50DA43C VA: 0x50DA43C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DA488 Offset: 0x50DA488 VA: 0x50DA488
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50DA490 Offset: 0x50DA490 VA: 0x50DA490
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50DA498 Offset: 0x50DA498 VA: 0x50DA498
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
