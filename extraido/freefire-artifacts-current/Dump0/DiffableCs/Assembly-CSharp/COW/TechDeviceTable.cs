// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TechDeviceTable : CSVBaseData, IGetId // TypeDefIndex: 11938
{

	// Fields
	public string name_key_splice; // 0x10
	public string decoration_skin; // 0x18
	public string device_hud_button_hint; // 0x20
	public int use_type; // 0x28
	public uint id; // 0x2C
	public ResourceID use_button_icon; // 0x30
	public uint effect; // 0x34
	public float cd; // 0x38
	public uint use_time; // 0x3C
	public uint activity_flag; // 0x40
	public ResourceID cd_refresh_skin; // 0x44
	public int type; // 0x48

	// Methods

	// RVA: 0x50D3DE4 Offset: 0x50D3DE4 VA: 0x50D3DE4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D3E40 Offset: 0x50D3E40 VA: 0x50D3E40 Slot: 14
	public uint GetId() { }

	// RVA: 0x50D3E98 Offset: 0x50D3E98 VA: 0x50D3E98 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D3EF0 Offset: 0x50D3EF0 VA: 0x50D3EF0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D3F48 Offset: 0x50D3F48 VA: 0x50D3F48 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D4194 Offset: 0x50D4194 VA: 0x50D4194
	public void .ctor() { }

	// RVA: 0x50D421C Offset: 0x50D421C VA: 0x50D421C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D4268 Offset: 0x50D4268 VA: 0x50D4268
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D4270 Offset: 0x50D4270 VA: 0x50D4270
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D4278 Offset: 0x50D4278 VA: 0x50D4278
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
