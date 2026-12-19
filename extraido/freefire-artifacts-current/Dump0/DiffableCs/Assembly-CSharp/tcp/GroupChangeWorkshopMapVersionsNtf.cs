// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupChangeWorkshopMapVersionsNtf // TypeDefIndex: 1895
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public List<WorkshopMapVersionInfo> workshop_map_versions; // 0x18

	// Methods

	// RVA: 0x2209980 Offset: 0x2209980 VA: 0x2209980
	public void .ctor() { }
}
