// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarPointParamDesc : IMessage // TypeDefIndex: 10340
{

	// Fields
	[ProtoMember(1)]
	public uint rank; // 0x10
	[ProtoMember(2)]
	public uint rank_param; // 0x14
	[ProtoMember(3)]
	public uint kill_param; // 0x18
	[ProtoMember(4)]
	public uint id; // 0x1C

	// Methods

	// RVA: 0x3DC3B0C Offset: 0x3DC3B0C VA: 0x3DC3B0C
	public void .ctor() { }

	// RVA: 0x3DC3B14 Offset: 0x3DC3B14 VA: 0x3DC3B14 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
