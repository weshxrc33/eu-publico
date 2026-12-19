// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MaxLobbyDisplayInfo : IMessage // TypeDefIndex: 6825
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

	// RVA: 0x3A88018 Offset: 0x3A88018 VA: 0x3A88018
	public void .ctor() { }

	// RVA: 0x3A88020 Offset: 0x3A88020 VA: 0x3A88020 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
