// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterFestStrategyResourceDesc // TypeDefIndex: 10682
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public List<MiniGameItem> cost_items; // 0x18
	[ProtoMember(3)]
	public MiniGameItem product; // 0x20
	[ProtoMember(4)]
	public uint unlock_level; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] unlock_last_digits; // 0x30

	// Methods

	// RVA: 0x3FBDA7C Offset: 0x3FBDA7C VA: 0x3FBDA7C
	public void .ctor() { }
}
