// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChoosedEmote : IMessage // TypeDefIndex: 6819
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public uint emote_id; // 0x14

	// Methods

	// RVA: 0x3A87954 Offset: 0x3A87954 VA: 0x3A87954
	public void .ctor() { }

	// RVA: 0x3A8795C Offset: 0x3A8795C VA: 0x3A8795C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
