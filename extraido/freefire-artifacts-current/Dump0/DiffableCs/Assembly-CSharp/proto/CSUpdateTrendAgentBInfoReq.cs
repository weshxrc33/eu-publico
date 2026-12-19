// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUpdateTrendAgentBInfoReq // TypeDefIndex: 9269
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2)]
	public uint pose_id; // 0x14
	[ProtoMember(3)]
	public uint theme_id; // 0x18
	[ProtoMember(4)]
	public uint head_pic; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string nickname; // 0x20

	// Methods

	// RVA: 0x3CB0B94 Offset: 0x3CB0B94 VA: 0x3CB0B94
	public void .ctor() { }
}
