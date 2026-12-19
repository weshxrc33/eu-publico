// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class HttpSequenceData : CSVBaseData, IGetId // TypeDefIndex: 38592
{

	// Fields
	public uint id; // 0x10
	public string controllerType; // 0x18
	public string[] cmdSequence; // 0x20

	// Methods

	// RVA: 0x70E0AFC Offset: 0x70E0AFC VA: 0x70E0AFC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x70E0B08 Offset: 0x70E0B08 VA: 0x70E0B08 Slot: 14
	public uint GetId() { }

	// RVA: 0x70E0B10 Offset: 0x70E0B10 VA: 0x70E0B10 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x70E0B18 Offset: 0x70E0B18 VA: 0x70E0B18 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x70E0B20 Offset: 0x70E0B20 VA: 0x70E0B20 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x70E0BB0 Offset: 0x70E0BB0 VA: 0x70E0BB0
	public void .ctor() { }
}
