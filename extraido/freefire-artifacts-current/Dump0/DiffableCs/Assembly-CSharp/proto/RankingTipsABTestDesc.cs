// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingTipsABTestDesc : IMessage // TypeDefIndex: 10323
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public long start_timestamp; // 0x18
	[ProtoMember(3)]
	public long end_timestamp; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public ulong[] category_ids; // 0x28
	[ProtoMember(5)]
	public uint show_rules_id; // 0x30
	[ProtoMember(6)]
	public uint group_id; // 0x34

	// Methods

	// RVA: 0x3DC21EC Offset: 0x3DC21EC VA: 0x3DC21EC
	public void .ctor() { }

	// RVA: 0x3DC2250 Offset: 0x3DC2250 VA: 0x3DC2250 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
