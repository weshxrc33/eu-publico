// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlayerModeStats // TypeDefIndex: 7246
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x18
	[ProtoMember(3)]
	public uint matches; // 0x1C
	[ProtoMember(4)]
	public uint kills; // 0x20
	[ProtoMember(5)]
	public uint deaths; // 0x24
	[ProtoMember(6)]
	public uint assists; // 0x28
	[ProtoMember(7)]
	public uint wins; // 0x2C

	// Methods

	// RVA: 0x3A8EC78 Offset: 0x3A8EC78 VA: 0x3A8EC78
	public void .ctor() { }
}
