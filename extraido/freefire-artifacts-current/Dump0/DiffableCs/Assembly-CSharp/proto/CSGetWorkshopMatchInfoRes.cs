// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopMatchInfoRes // TypeDefIndex: 8869
{

	// Fields
	[ProtoMember(1)]
	public uint group_mode; // 0x10
	[ProtoMember(2)]
	public List<string> workshop_codes; // 0x18
	[ProtoMember(3)]
	public bool is_workshop_team_contest; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] workshop_team_counts; // 0x28

	// Methods

	// RVA: 0x3CA3208 Offset: 0x3CA3208 VA: 0x3CA3208
	public void .ctor() { }
}
