// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGuildWarPointParamDesc : IMessage // TypeDefIndex: 10341
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint participation_limit; // 0x14
	[ProtoMember(3)]
	public uint win_param; // 0x18
	[ProtoMember(4)]
	public uint win_round_param; // 0x1C

	// Methods

	// RVA: 0x3DC3BD0 Offset: 0x3DC3BD0 VA: 0x3DC3BD0
	public void .ctor() { }

	// RVA: 0x3DC3BD8 Offset: 0x3DC3BD8 VA: 0x3DC3BD8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
