// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PayLevelPoolDesc : IMessage // TypeDefIndex: 10448
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint unique_id; // 0x14
	[ProtoMember(3)]
	public uint start_time; // 0x18
	[ProtoMember(4)]
	public uint end_time; // 0x1C

	// Methods

	// RVA: 0x3EC5CB4 Offset: 0x3EC5CB4 VA: 0x3EC5CB4
	public void .ctor() { }

	// RVA: 0x3EC5CBC Offset: 0x3EC5CBC VA: 0x3EC5CBC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
