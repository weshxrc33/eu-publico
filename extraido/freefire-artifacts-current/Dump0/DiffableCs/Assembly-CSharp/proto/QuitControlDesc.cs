// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class QuitControlDesc : IMessage // TypeDefIndex: 10613
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public bool delayed_exit; // 0x18

	// Methods

	// RVA: 0x3FBAC24 Offset: 0x3FBAC24 VA: 0x3FBAC24
	public void .ctor() { }

	// RVA: 0x3FBAC2C Offset: 0x3FBAC2C VA: 0x3FBAC2C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
