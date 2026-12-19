// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountOccupationData : IMessage // TypeDefIndex: 2297
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint occupation_id; // 0x18
	[ProtoMember(4)]
	public uint proficient_lv; // 0x1C
	[ProtoMember(5)]
	public bool is_select; // 0x20
	[ProtoMember(6)]
	public uint match_mode; // 0x24
	[ProtoMember(7)]
	public uint extend_val; // 0x28

	// Methods

	// RVA: 0x220EDF0 Offset: 0x220EDF0 VA: 0x220EDF0
	public void .ctor() { }

	// RVA: 0x220EDF8 Offset: 0x220EDF8 VA: 0x220EDF8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
