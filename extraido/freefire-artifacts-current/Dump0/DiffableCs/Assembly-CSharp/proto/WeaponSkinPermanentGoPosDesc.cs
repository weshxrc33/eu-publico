// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponSkinPermanentGoPosDesc : IMessage // TypeDefIndex: 10556
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_skin_id; // 0x10
	[ProtoMember(2)]
	public uint go_pos; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string sub_go_pos; // 0x18

	// Methods

	// RVA: 0x3FB9118 Offset: 0x3FB9118 VA: 0x3FB9118
	public void .ctor() { }

	// RVA: 0x3FB917C Offset: 0x3FB917C VA: 0x3FB917C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
