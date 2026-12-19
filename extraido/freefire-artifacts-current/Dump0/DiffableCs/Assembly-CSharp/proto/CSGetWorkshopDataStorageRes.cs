// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopDataStorageRes // TypeDefIndex: 8915
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public List<WorkshopDataStorage> data_storage; // 0x18
	[ProtoMember(3)]
	public uint size; // 0x20

	// Methods

	// RVA: 0x3CA50AC Offset: 0x3CA50AC VA: 0x3CA50AC
	public void .ctor() { }
}
