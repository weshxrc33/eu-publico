// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponSkinPermanentDesc : IMessage // TypeDefIndex: 10555
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_skin_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(3)]
	public bool has_permanent_value; // 0x20
	[ProtoMember(4)]
	public uint conversion_rate; // 0x24

	// Methods

	// RVA: 0x3FB8FEC Offset: 0x3FB8FEC VA: 0x3FB8FEC
	public void .ctor() { }

	// RVA: 0x3FB9050 Offset: 0x3FB9050 VA: 0x3FB9050 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
