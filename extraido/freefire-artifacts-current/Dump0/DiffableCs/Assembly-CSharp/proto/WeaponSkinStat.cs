// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponSkinStat : IMessage // TypeDefIndex: 6771
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_skin_id; // 0x10
	[ProtoMember(2)]
	public PString weapon_name; // 0x18
	[ProtoMember(3)]
	public PUint32 weapon_power_skin_id; // 0x20
	[ProtoMember(4)]
	public PUint32 weapon_skill_skin_id; // 0x28
	[ProtoMember(5)]
	public List<PUint32KeyVal> rights; // 0x30
	[ProtoMember(6)]
	public List<PUint32KeyVal> counters; // 0x38

	// Methods

	// RVA: 0x3A86BB8 Offset: 0x3A86BB8 VA: 0x3A86BB8
	public void .ctor() { }

	// RVA: 0x3A86C68 Offset: 0x3A86C68 VA: 0x3A86C68 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
