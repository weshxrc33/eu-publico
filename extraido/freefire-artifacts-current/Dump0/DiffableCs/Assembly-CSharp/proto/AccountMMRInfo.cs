// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountMMRInfo : IMessage // TypeDefIndex: 7329
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint mmr; // 0x14
	[ProtoMember(3)]
	public uint bot_point; // 0x18
	[ProtoMember(4)]
	public uint streak_wins; // 0x1C

	// Methods

	// RVA: 0x3A90898 Offset: 0x3A90898 VA: 0x3A90898
	public void .ctor() { }

	// RVA: 0x3A908A0 Offset: 0x3A908A0 VA: 0x3A908A0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
