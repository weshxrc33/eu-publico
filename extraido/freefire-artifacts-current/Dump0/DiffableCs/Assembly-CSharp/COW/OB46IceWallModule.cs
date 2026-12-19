// Dll : Assembly-CSharp.dll
// Namespace: COW
public class OB46IceWallModule : CSVBaseData, IGetId // TypeDefIndex: 11714
{

	// Fields
	public uint id; // 0x10
	public uint moduleid; // 0x14
	public uint[] mode; // 0x18
	public string namekey; // 0x20
	public ResourceID icon; // 0x28
	public string desc; // 0x30
	public string[] parameters; // 0x38

	// Methods

	// RVA: 0x4DE0AA8 Offset: 0x4DE0AA8 VA: 0x4DE0AA8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DE0B04 Offset: 0x4DE0B04 VA: 0x4DE0B04 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DE0B5C Offset: 0x4DE0B5C VA: 0x4DE0B5C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DE0BB4 Offset: 0x4DE0BB4 VA: 0x4DE0BB4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DE0C0C Offset: 0x4DE0C0C VA: 0x4DE0C0C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DE0DBC Offset: 0x4DE0DBC VA: 0x4DE0DBC
	public void .ctor() { }

	// RVA: 0x4DE0E44 Offset: 0x4DE0E44 VA: 0x4DE0E44
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DE0E90 Offset: 0x4DE0E90 VA: 0x4DE0E90
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DE0E98 Offset: 0x4DE0E98 VA: 0x4DE0E98
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DE0EA0 Offset: 0x4DE0EA0 VA: 0x4DE0EA0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
