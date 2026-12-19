// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanLuckyBagInfoDesc : IMessage // TypeDefIndex: 10327
{

	// Fields
	[ProtoMember(1)]
	public uint level; // 0x10
	[ProtoMember(6)]
	public List<AwardWithExtra> award; // 0x18

	// Methods

	// RVA: 0x3DC25E8 Offset: 0x3DC25E8 VA: 0x3DC25E8
	public void .ctor() { }

	// RVA: 0x3DC2674 Offset: 0x3DC2674 VA: 0x3DC2674 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
