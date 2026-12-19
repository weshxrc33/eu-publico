// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSearchWorkshopDataStorageRes // TypeDefIndex: 8920
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string sheet_name; // 0x18
	[ProtoMember(3)]
	public WorkshopDataStorageContent data_storage_content; // 0x20

	// Methods

	// RVA: 0x3CA53EC Offset: 0x3CA53EC VA: 0x3CA53EC
	public void .ctor() { }
}
