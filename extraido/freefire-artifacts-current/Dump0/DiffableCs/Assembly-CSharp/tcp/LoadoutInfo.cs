// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class LoadoutInfo : IMessage // TypeDefIndex: 2269
{

	// Fields
	[ProtoMember(1)]
	public uint loadout_id; // 0x10
	[ProtoMember(2)]
	public uint loadout_num; // 0x14
	[ProtoMember(3)]
	public bool is_free_play; // 0x18

	// Methods

	// RVA: 0x220E710 Offset: 0x220E710 VA: 0x220E710
	public void .ctor() { }

	// RVA: 0x220E718 Offset: 0x220E718 VA: 0x220E718 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
