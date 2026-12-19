// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MMRInfo : IMessage // TypeDefIndex: 2268
{

	// Fields
	[ProtoMember(1)]
	public EMatch.GameMode game_mode; // 0x10
	[ProtoMember(2)]
	public uint mmr; // 0x14
	[ProtoMember(3)]
	public uint bot_point; // 0x18
	[ProtoMember(4)]
	public uint streak_wins; // 0x1C

	// Methods

	// RVA: 0x220E64C Offset: 0x220E64C VA: 0x220E64C
	public void .ctor() { }

	// RVA: 0x220E654 Offset: 0x220E654 VA: 0x220E654 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
