// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Pony25BPOIBaseDesc // TypeDefIndex: 10971
{

	// Fields
	[ProtoMember(1)]
	public uint poi_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string poi_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string poi_desc; // 0x20
	[ProtoMember(4)]
	public uint poi_pic_cdn_id; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string poi_activity_id; // 0x30

	// Methods

	// RVA: 0x40AD7C4 Offset: 0x40AD7C4 VA: 0x40AD7C4
	public void .ctor() { }
}
