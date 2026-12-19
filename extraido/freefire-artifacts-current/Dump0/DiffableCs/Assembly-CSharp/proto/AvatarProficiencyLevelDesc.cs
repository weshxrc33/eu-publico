// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AvatarProficiencyLevelDesc : IMessage // TypeDefIndex: 10363
{

	// Fields
	[ProtoMember(1)]
	public uint level; // 0x10
	[ProtoMember(2)]
	public uint exp; // 0x14

	// Methods

	// RVA: 0x3EBD214 Offset: 0x3EBD214 VA: 0x3EBD214
	public void .ctor() { }

	// RVA: 0x3EBD21C Offset: 0x3EBD21C VA: 0x3EBD21C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
