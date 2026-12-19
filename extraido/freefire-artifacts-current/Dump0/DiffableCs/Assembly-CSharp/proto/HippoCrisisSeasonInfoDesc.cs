// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoCrisisSeasonInfoDesc : IMessage // TypeDefIndex: 10937
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public long open_time; // 0x18
	[ProtoMember(3)]
	public long end_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string season_name; // 0x28
	[ProtoMember(5)]
	public uint starting_rp; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] season_award_preview_rank; // 0x38

	// Methods

	// RVA: 0x40AC678 Offset: 0x40AC678 VA: 0x40AC678
	public void .ctor() { }

	// RVA: 0x40AC6DC Offset: 0x40AC6DC VA: 0x40AC6DC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
