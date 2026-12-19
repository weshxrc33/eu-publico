// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MaxLobbyDisplayInfo : IMessage // TypeDefIndex: 2346
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] weapon_ids; // 0x10
	[ProtoMember(2)]
	public uint vehicle_display; // 0x18
	[ProtoMember(3)]
	public uint gloo_display; // 0x1C
	[ProtoMember(4)]
	public uint skyboard_display; // 0x20

	// Methods

	// RVA: 0x2210F08 Offset: 0x2210F08 VA: 0x2210F08
	public void .ctor() { }

	// RVA: 0x2210F10 Offset: 0x2210F10 VA: 0x2210F10 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
