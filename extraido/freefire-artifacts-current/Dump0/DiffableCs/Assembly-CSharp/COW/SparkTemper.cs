// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkTemper : CSVBaseData, IGetId // TypeDefIndex: 11909
{

	// Fields
	public uint TemperID; // 0x10
	public ResourceID TemperIcon; // 0x14

	// Methods

	// RVA: 0x501BA3C Offset: 0x501BA3C VA: 0x501BA3C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x501BA98 Offset: 0x501BA98 VA: 0x501BA98 Slot: 14
	public uint GetId() { }

	// RVA: 0x501BAF0 Offset: 0x501BAF0 VA: 0x501BAF0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x501BB48 Offset: 0x501BB48 VA: 0x501BB48 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x501BBA0 Offset: 0x501BBA0 VA: 0x501BBA0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x501BC9C Offset: 0x501BC9C VA: 0x501BC9C
	public void .ctor() { }

	// RVA: 0x501BD24 Offset: 0x501BD24 VA: 0x501BD24
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501BD70 Offset: 0x501BD70 VA: 0x501BD70
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501BD78 Offset: 0x501BD78 VA: 0x501BD78
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x501BD80 Offset: 0x501BD80 VA: 0x501BD80
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
