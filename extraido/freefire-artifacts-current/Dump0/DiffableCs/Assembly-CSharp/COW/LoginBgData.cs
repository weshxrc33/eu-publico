// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoginBgData : CSVBaseData, IGetId // TypeDefIndex: 11652
{

	// Fields
	public uint ID; // 0x10
	public string Region; // 0x18
	public uint Type; // 0x20
	public ResourceID ResourceName; // 0x24
	public string StartTime; // 0x28
	public string EndTime; // 0x30

	// Methods

	// RVA: 0x4CB6F98 Offset: 0x4CB6F98 VA: 0x4CB6F98 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CB6FF4 Offset: 0x4CB6FF4 VA: 0x4CB6FF4 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CB704C Offset: 0x4CB704C VA: 0x4CB704C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4CB70A4 Offset: 0x4CB70A4 VA: 0x4CB70A4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4CB70FC Offset: 0x4CB70FC VA: 0x4CB70FC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CB729C Offset: 0x4CB729C VA: 0x4CB729C
	public void .ctor() { }

	// RVA: 0x4CB7324 Offset: 0x4CB7324 VA: 0x4CB7324
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB7370 Offset: 0x4CB7370 VA: 0x4CB7370
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4CB7378 Offset: 0x4CB7378 VA: 0x4CB7378
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4CB7380 Offset: 0x4CB7380 VA: 0x4CB7380
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
