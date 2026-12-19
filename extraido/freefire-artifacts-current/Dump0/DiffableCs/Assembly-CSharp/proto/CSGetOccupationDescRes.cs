// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetOccupationDescRes : IMessage // TypeDefIndex: 9412
{

	// Fields
	[ProtoMember(1)]
	public OccupationSettingDesc settings; // 0x10
	[ProtoMember(2)]
	public List<OccupationDesc> occupations; // 0x18
	[ProtoMember(3)]
	public List<OccupationProficiencyLevelDesc> proficiency_levels; // 0x20

	// Methods

	// RVA: 0x3DAAF2C Offset: 0x3DAAF2C VA: 0x3DAAF2C
	public void .ctor() { }

	// RVA: 0x3DAB00C Offset: 0x3DAB00C VA: 0x3DAB00C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
