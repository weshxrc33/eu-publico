// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopTimeLimitedModeRuleTagDesc // TypeDefIndex: 10835
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string comment; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string tag_key; // 0x20
	[ProtoMember(4)]
	public int tag_filter; // 0x28
	[ProtoMember(5)]
	public bool obsolete; // 0x2C
	[ProtoMember(6)]
	public int color; // 0x30

	// Methods

	// RVA: 0x40A6C94 Offset: 0x40A6C94 VA: 0x40A6C94
	public void .ctor() { }
}
