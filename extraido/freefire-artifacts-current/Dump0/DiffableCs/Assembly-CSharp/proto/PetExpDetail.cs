// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PetExpDetail // TypeDefIndex: 7611
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name; // 0x18
	[ProtoMember(3)]
	public uint level_before; // 0x20
	[ProtoMember(4)]
	public uint level_after; // 0x24
	[ProtoMember(5)]
	public uint exp_before; // 0x28
	[ProtoMember(6)]
	public uint exp_after; // 0x2C
	[ProtoMember(7)]
	public uint skin_id; // 0x30

	// Methods

	// RVA: 0x3A95C84 Offset: 0x3A95C84 VA: 0x3A95C84
	public void .ctor() { }
}
