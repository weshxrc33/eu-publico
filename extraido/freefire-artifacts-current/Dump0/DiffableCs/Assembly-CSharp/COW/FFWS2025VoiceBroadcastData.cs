// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFWS2025VoiceBroadcastData : CSVBaseData, IGetId // TypeDefIndex: 11463
{

	// Fields
	public string voice; // 0x10
	public uint voice_id; // 0x18
	public float delay; // 0x1C
	public uint priority; // 0x20

	// Methods

	// RVA: 0x4886C44 Offset: 0x4886C44 VA: 0x4886C44 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4886CA0 Offset: 0x4886CA0 VA: 0x4886CA0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4886CF8 Offset: 0x4886CF8 VA: 0x4886CF8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4886D50 Offset: 0x4886D50 VA: 0x4886D50 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4886DA8 Offset: 0x4886DA8 VA: 0x4886DA8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4886E94 Offset: 0x4886E94 VA: 0x4886E94
	public void .ctor() { }

	// RVA: 0x4886F1C Offset: 0x4886F1C VA: 0x4886F1C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4886F68 Offset: 0x4886F68 VA: 0x4886F68
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4886F70 Offset: 0x4886F70 VA: 0x4886F70
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4886F78 Offset: 0x4886F78 VA: 0x4886F78
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
