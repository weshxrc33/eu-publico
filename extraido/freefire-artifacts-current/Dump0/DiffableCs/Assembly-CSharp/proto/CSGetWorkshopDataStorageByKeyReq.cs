// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopDataStorageByKeyReq // TypeDefIndex: 8914
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public List<WorkshopDataStorage> storage_data; // 0x18

	// Methods

	// RVA: 0x3CA4FF4 Offset: 0x3CA4FF4 VA: 0x3CA4FF4
	public void .ctor() { }
}
