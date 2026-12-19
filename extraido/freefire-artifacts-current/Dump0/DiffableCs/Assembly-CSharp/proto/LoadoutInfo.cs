// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoadoutInfo : IMessage // TypeDefIndex: 6660
{

	// Fields
	[ProtoMember(1)]
	public uint loadout_id; // 0x10
	[ProtoMember(2)]
	public uint loadout_num; // 0x14
	[ProtoMember(3)]
	public bool is_free_play; // 0x18

	// Methods

	// RVA: 0x3A8511C Offset: 0x3A8511C VA: 0x3A8511C
	public void .ctor() { }

	// RVA: 0x3A85124 Offset: 0x3A85124 VA: 0x3A85124 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
