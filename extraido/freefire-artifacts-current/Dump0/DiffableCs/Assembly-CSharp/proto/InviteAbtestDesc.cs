// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class InviteAbtestDesc : IMessage // TypeDefIndex: 10461
{

	// Fields
	[ProtoMember(1)]
	public uint end_number; // 0x10
	[ProtoMember(2)]
	public long start_time; // 0x18
	[ProtoMember(3)]
	public long end_time; // 0x20

	// Methods

	// RVA: 0x3EC6A0C Offset: 0x3EC6A0C VA: 0x3EC6A0C
	public void .ctor() { }

	// RVA: 0x3EC6A14 Offset: 0x3EC6A14 VA: 0x3EC6A14 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
