// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OppositeSexModelDesc : IMessage // TypeDefIndex: 10404
{

	// Fields
	[ProtoMember(1)]
	public uint male_model_id; // 0x10
	[ProtoMember(2)]
	public uint female_model_id; // 0x14
	[ProtoMember(3)]
	public uint start_timestamp; // 0x18
	[ProtoMember(4)]
	public uint end_timestamp; // 0x1C

	// Methods

	// RVA: 0x3EC212C Offset: 0x3EC212C VA: 0x3EC212C
	public void .ctor() { }

	// RVA: 0x3EC2134 Offset: 0x3EC2134 VA: 0x3EC2134 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
