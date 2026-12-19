// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupOpenInfoDesc : IMessage // TypeDefIndex: 10651
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3)]
	public long entrance_open_time; // 0x18
	[ProtoMember(4)]
	public long entrance_end_time; // 0x20
	[ProtoMember(5)]
	public long season_start_time; // 0x28
	[ProtoMember(6)]
	public long season_end_time; // 0x30
	[ProtoMember(7)]
	public long match_start_time; // 0x38
	[ProtoMember(8)]
	public long match_end_time; // 0x40

	// Methods

	// RVA: 0x3FBC3DC Offset: 0x3FBC3DC VA: 0x3FBC3DC
	public void .ctor() { }

	// RVA: 0x3FBC3E4 Offset: 0x3FBC3E4 VA: 0x3FBC3E4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
