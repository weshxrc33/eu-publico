// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameCloseInfoDesc : IMessage // TypeDefIndex: 10852
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint pre_close_time; // 0x18

	// Methods

	// RVA: 0x40A7A10 Offset: 0x40A7A10 VA: 0x40A7A10
	public void .ctor() { }

	// RVA: 0x40A7A18 Offset: 0x40A7A18 VA: 0x40A7A18 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
