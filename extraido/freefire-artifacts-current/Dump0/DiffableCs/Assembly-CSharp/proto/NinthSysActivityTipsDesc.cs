// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NinthSysActivityTipsDesc // TypeDefIndex: 11121
{

	// Fields
	[ProtoMember(1)]
	public uint cdt_type; // 0x10
	[ProtoMember(2)]
	public uint pre_cdt_type; // 0x14
	[ProtoMember(3)]
	public uint percent; // 0x18
	[ProtoMember(4)]
	public uint priority; // 0x1C
	[DefaultValue("")]
	[ProtoMember(5)]
	public string tips; // 0x20
	[ProtoMember(6)]
	public uint activity_id; // 0x28

	// Methods

	// RVA: 0x41B1F14 Offset: 0x41B1F14 VA: 0x41B1F14
	public void .ctor() { }
}
