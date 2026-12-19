// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OccupationProficiencyLevelDesc : IMessage // TypeDefIndex: 10895
{

	// Fields
	[ProtoMember(1)]
	public uint occupation_id; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x14
	[ProtoMember(3)]
	public uint point; // 0x18
	[ProtoMember(4)]
	public uint rank; // 0x1C

	// Methods

	// RVA: 0x40AA420 Offset: 0x40AA420 VA: 0x40AA420
	public void .ctor() { }

	// RVA: 0x40AA428 Offset: 0x40AA428 VA: 0x40AA428 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
