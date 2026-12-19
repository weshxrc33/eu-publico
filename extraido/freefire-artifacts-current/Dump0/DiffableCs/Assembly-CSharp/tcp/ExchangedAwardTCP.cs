// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ExchangedAwardTCP : IMessage // TypeDefIndex: 2405
{

	// Fields
	[ProtoMember(1)]
	public int origin_award_type; // 0x10
	[ProtoMember(2)]
	public uint origin_award_id; // 0x14
	[ProtoMember(3)]
	public uint origin_award_num; // 0x18
	[ProtoMember(4)]
	public int dest_award_type; // 0x1C
	[ProtoMember(5)]
	public uint dest_award_id; // 0x20
	[ProtoMember(6)]
	public uint dest_award_num; // 0x24
	[ProtoMember(7)]
	public uint origin_award_time; // 0x28

	// Methods

	// RVA: 0x2315068 Offset: 0x2315068 VA: 0x2315068
	public void .ctor() { }

	// RVA: 0x2315070 Offset: 0x2315070 VA: 0x2315070 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
