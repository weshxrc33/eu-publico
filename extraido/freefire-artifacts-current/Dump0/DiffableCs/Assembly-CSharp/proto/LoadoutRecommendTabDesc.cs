// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoadoutRecommendTabDesc // TypeDefIndex: 10256
{

	// Fields
	[ProtoMember(1)]
	public uint tab_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string tab_title; // 0x18
	[ProtoMember(3)]
	public uint show_level; // 0x20
	[ProtoMember(4)]
	public bool is_show; // 0x24
	[ProtoMember(5)]
	public uint user_type; // 0x28
	[ProtoMember(6)]
	public uint sort_id; // 0x2C

	// Methods

	// RVA: 0x3DBE0C4 Offset: 0x3DBE0C4 VA: 0x3DBE0C4
	public void .ctor() { }
}
