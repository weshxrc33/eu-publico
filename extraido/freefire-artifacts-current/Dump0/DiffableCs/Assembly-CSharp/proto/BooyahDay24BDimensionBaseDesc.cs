// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahDay24BDimensionBaseDesc // TypeDefIndex: 10911
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] exps; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string name; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string dimension_desc; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string sprite_name; // 0x30
	[ProtoMember(6)]
	public uint default_index; // 0x38

	// Methods

	// RVA: 0x40AB718 Offset: 0x40AB718 VA: 0x40AB718
	public void .ctor() { }
}
