// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AvatarNewDesc : IMessage // TypeDefIndex: 10366
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2)]
	public long start_timestamp; // 0x18
	[ProtoMember(3)]
	public long end_timestamp; // 0x20

	// Methods

	// RVA: 0x3EBD620 Offset: 0x3EBD620 VA: 0x3EBD620
	public void .ctor() { }

	// RVA: 0x3EBD628 Offset: 0x3EBD628 VA: 0x3EBD628 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
