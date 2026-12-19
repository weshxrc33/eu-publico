// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPokedexDesc : IMessage // TypeDefIndex: 10557
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_skin_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(3)]
	public uint display_threshold; // 0x20

	// Methods

	// RVA: 0x3FB9224 Offset: 0x3FB9224 VA: 0x3FB9224
	public void .ctor() { }

	// RVA: 0x3FB9288 Offset: 0x3FB9288 VA: 0x3FB9288 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
