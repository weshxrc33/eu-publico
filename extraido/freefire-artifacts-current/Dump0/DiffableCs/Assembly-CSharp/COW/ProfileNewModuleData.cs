// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ProfileNewModuleData : CSVBaseData, IGetId // TypeDefIndex: 11807
{

	// Fields
	public uint id; // 0x10
	public string name; // 0x18
	public string desc; // 0x20
	public string icon; // 0x28
	public string Cdn; // 0x30
	public uint PathConfig; // 0x38

	// Methods

	// RVA: 0x4F2EEA4 Offset: 0x4F2EEA4 VA: 0x4F2EEA4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2EF00 Offset: 0x4F2EF00 VA: 0x4F2EF00 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2EF58 Offset: 0x4F2EF58 VA: 0x4F2EF58 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F2EFB0 Offset: 0x4F2EFB0 VA: 0x4F2EFB0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F2F008 Offset: 0x4F2F008 VA: 0x4F2F008 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2F158 Offset: 0x4F2F158 VA: 0x4F2F158
	public void .ctor() { }

	// RVA: 0x4F2F1E0 Offset: 0x4F2F1E0 VA: 0x4F2F1E0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2F22C Offset: 0x4F2F22C VA: 0x4F2F22C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F2F234 Offset: 0x4F2F234 VA: 0x4F2F234
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F2F23C Offset: 0x4F2F23C VA: 0x4F2F23C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
