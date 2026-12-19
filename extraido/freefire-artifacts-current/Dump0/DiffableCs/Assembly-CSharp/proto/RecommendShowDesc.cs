// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RecommendShowDesc : IMessage // TypeDefIndex: 10280
{

	// Fields
	[ProtoMember(1)]
	public uint high_kd; // 0x10
	[ProtoMember(2)]
	public uint high_win_rate; // 0x14
	[ProtoMember(3)]
	public uint high_head_shot; // 0x18
	[ProtoMember(4)]
	public uint high_streak; // 0x1C

	// Methods

	// RVA: 0x3DC0A10 Offset: 0x3DC0A10 VA: 0x3DC0A10
	public void .ctor() { }

	// RVA: 0x3DC0A18 Offset: 0x3DC0A18 VA: 0x3DC0A18 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
