// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class StatsInfo // TypeDefIndex: 2341
{

	// Fields
	[ProtoMember(1)]
	public uint wins; // 0x10
	[ProtoMember(2)]
	public uint kills; // 0x14
	[ProtoMember(3)]
	public uint deaths; // 0x18
	[ProtoMember(4)]
	public uint mvp_count; // 0x1C
	[ProtoMember(5)]
	public uint damage; // 0x20
	[ProtoMember(6)]
	public uint games_played; // 0x24
	[ProtoMember(7)]
	public uint double_kills; // 0x28
	[ProtoMember(8)]
	public uint triple_kills; // 0x2C
	[ProtoMember(9)]
	public uint four_kills; // 0x30
	[ProtoMember(10)]
	public uint head_shot_kills; // 0x34
	[ProtoMember(11)]
	public uint assists; // 0x38

	// Methods

	// RVA: 0x2210EE0 Offset: 0x2210EE0 VA: 0x2210EE0
	public void .ctor() { }
}
