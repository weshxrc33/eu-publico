// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameplayFeedbackDesc : IMessage // TypeDefIndex: 10869
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] match_modes; // 0x18
	[ProtoMember(3)]
	public uint question; // 0x20
	[ProtoMember(4)]
	public uint type; // 0x24
	[ProtoMember(5)]
	public long start_timestamp; // 0x28
	[ProtoMember(6)]
	public long end_timestamp; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] delivery_ids; // 0x38

	// Methods

	// RVA: 0x40A8B3C Offset: 0x40A8B3C VA: 0x40A8B3C
	public void .ctor() { }

	// RVA: 0x40A8B44 Offset: 0x40A8B44 VA: 0x40A8B44 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
