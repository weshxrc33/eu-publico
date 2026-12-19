// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HurricaneBEleRandomDesc // TypeDefIndex: 10752
{

	// Fields
	[ProtoMember(1)]
	public uint level_id; // 0x10
	[ProtoMember(2)]
	public List<HurricaneBRandomEle> elements; // 0x18
	[ProtoMember(3)]
	public List<HurricaneBTarget> targets; // 0x20
	[ProtoMember(4)]
	public uint steps_required_1; // 0x28
	[ProtoMember(5)]
	public uint steps_required_2; // 0x2C
	[ProtoMember(6)]
	public uint total_steps; // 0x30

	// Methods

	// RVA: 0x3FC0BB8 Offset: 0x3FC0BB8 VA: 0x3FC0BB8
	public void .ctor() { }
}
