// Dll : Assembly-CSharp.dll
// Namespace: COW
public class JSAnomalyConfig : CSVBaseData, IGetId // TypeDefIndex: 11607
{

	// Fields
	public string Name; // 0x10
	public string Icon; // 0x18
	public string ModelRes; // 0x20
	public uint AnomalyID; // 0x28

	// Methods

	// RVA: 0x4CA6DE8 Offset: 0x4CA6DE8 VA: 0x4CA6DE8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CA6E44 Offset: 0x4CA6E44 VA: 0x4CA6E44 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CA6E9C Offset: 0x4CA6E9C VA: 0x4CA6E9C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4CA6EF4 Offset: 0x4CA6EF4 VA: 0x4CA6EF4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4CA6F4C Offset: 0x4CA6F4C VA: 0x4CA6F4C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CA704C Offset: 0x4CA704C VA: 0x4CA704C
	public void .ctor() { }

	// RVA: 0x4CA70D4 Offset: 0x4CA70D4 VA: 0x4CA70D4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CA7120 Offset: 0x4CA7120 VA: 0x4CA7120
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4CA7128 Offset: 0x4CA7128 VA: 0x4CA7128
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4CA7130 Offset: 0x4CA7130 VA: 0x4CA7130
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
