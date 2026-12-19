// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NinthSysGamePlayDesc // TypeDefIndex: 11120
{

	// Fields
	[ProtoMember(1)]
	public uint tab_type; // 0x10
	[ProtoMember(2)]
	public uint sub_tab_type; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string sub_tab_loc_key; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string title; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string desc; // 0x28
	[ProtoMember(6)]
	public uint cdnid; // 0x30
	[ProtoMember(7)]
	public bool is_exist_tutorial; // 0x34

	// Methods

	// RVA: 0x41B1E90 Offset: 0x41B1E90 VA: 0x41B1E90
	public void .ctor() { }
}
