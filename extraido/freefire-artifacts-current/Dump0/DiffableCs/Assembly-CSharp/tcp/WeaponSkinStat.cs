// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WeaponSkinStat : IMessage // TypeDefIndex: 2364
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_skin_id; // 0x10
	[ProtoMember(2)]
	public uint weapon_power_skin_id; // 0x14
	[ProtoMember(3)]
	public uint weapon_skill_skin_id; // 0x18
	[ProtoMember(4)]
	public List<PUint32KeyVal> rights; // 0x20
	[ProtoMember(5)]
	public List<PUint32KeyVal> counters; // 0x28

	// Methods

	// RVA: 0x231364C Offset: 0x231364C VA: 0x231364C
	public void .ctor() { }

	// RVA: 0x23136FC Offset: 0x23136FC VA: 0x23136FC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
