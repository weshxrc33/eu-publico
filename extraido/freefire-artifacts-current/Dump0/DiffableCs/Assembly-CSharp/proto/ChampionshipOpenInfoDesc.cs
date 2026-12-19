// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChampionshipOpenInfoDesc : IMessage // TypeDefIndex: 10476
{

	// Fields
	[ProtoMember(1)]
	public uint championship_type; // 0x10
	[ProtoMember(2)]
	public uint championship_id; // 0x14
	[ProtoMember(3)]
	public long season_start_time; // 0x18
	[ProtoMember(4)]
	public long season_end_time; // 0x20
	[ProtoMember(5)]
	public long trial_start_time; // 0x28
	[ProtoMember(6)]
	public long trial_end_time; // 0x30
	[ProtoMember(7)]
	public long final_start_time; // 0x38
	[ProtoMember(8)]
	public long final_end_time; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string map_id; // 0x48
	[ProtoMember(10)]
	public long entrance_open_time; // 0x50
	[ProtoMember(11)]
	public long entrance_end_time; // 0x58

	// Methods

	// RVA: 0x3EC72F4 Offset: 0x3EC72F4 VA: 0x3EC72F4
	public void .ctor() { }

	// RVA: 0x3EC7358 Offset: 0x3EC7358 VA: 0x3EC7358 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
