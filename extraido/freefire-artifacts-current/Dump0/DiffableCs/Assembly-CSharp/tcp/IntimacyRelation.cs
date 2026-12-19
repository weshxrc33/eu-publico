// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class IntimacyRelation : IMessage // TypeDefIndex: 2337
{

	// Fields
	[ProtoMember(1)]
	public ulong related_friend_id; // 0x10
	[ProtoMember(2)]
	public uint relation_type; // 0x18
	[ProtoMember(3)]
	public uint intimacy; // 0x1C

	// Methods

	// RVA: 0x2210CBC Offset: 0x2210CBC VA: 0x2210CBC
	public void .ctor() { }

	// RVA: 0x2210CC4 Offset: 0x2210CC4 VA: 0x2210CC4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
