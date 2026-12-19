// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SparkColorWheelDesc // TypeDefIndex: 11045
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(3)]
	public bool is_default; // 0x20
	[ProtoMember(4)]
	public uint unlock_method; // 0x24
	[ProtoMember(5)]
	[DefaultValue("")]
	public string color_icon; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string color_resource; // 0x30
	[ProtoMember(7)]
	public uint item_id; // 0x38

	// Methods

	// RVA: 0x40B0DEC Offset: 0x40B0DEC VA: 0x40B0DEC
	public void .ctor() { }
}
