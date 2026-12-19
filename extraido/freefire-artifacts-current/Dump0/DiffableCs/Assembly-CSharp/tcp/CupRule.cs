// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CupRule // TypeDefIndex: 2333
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint limited_level; // 0x14
	[ProtoMember(3)]
	public uint limited_rank; // 0x18
	[ProtoMember(4)]
	public uint upper_limited_level; // 0x1C
	[ProtoMember(5)]
	public uint upper_limited_rank; // 0x20
	[ProtoMember(6)]
	public uint player_count_limit; // 0x24

	// Methods

	// RVA: 0x22109F4 Offset: 0x22109F4 VA: 0x22109F4
	public void .ctor() { }
}
