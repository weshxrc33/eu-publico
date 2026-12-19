// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarConditionConfigDesc : IMessage // TypeDefIndex: 10339
{

	// Fields
	[ProtoMember(1)]
	public uint guild_scale; // 0x10
	[ProtoMember(2)]
	public uint personal_condition; // 0x14
	[ProtoMember(3)]
	public uint guild_condition; // 0x18
	[ProtoMember(4)]
	public uint season_type; // 0x1C

	// Methods

	// RVA: 0x3DC3A48 Offset: 0x3DC3A48 VA: 0x3DC3A48
	public void .ctor() { }

	// RVA: 0x3DC3A50 Offset: 0x3DC3A50 VA: 0x3DC3A50 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
