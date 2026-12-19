// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SutoritoBoxingDesc // TypeDefIndex: 10574
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.SutoritoManner manner_id; // 0x10
	[ProtoMember(2)]
	public uint consume_token_id; // 0x14
	[ProtoMember(3)]
	public uint consume_token_num; // 0x18
	[ProtoMember(4)]
	public uint damage_lower; // 0x1C
	[ProtoMember(5)]
	public uint damage_upper; // 0x20
	[ProtoMember(6)]
	public ELimitedEvent.SutoritoCharacter character; // 0x24
	[ProtoMember(7)]
	public bool is_enemy; // 0x28

	// Methods

	// RVA: 0x3FB996C Offset: 0x3FB996C VA: 0x3FB996C
	public void .ctor() { }
}
