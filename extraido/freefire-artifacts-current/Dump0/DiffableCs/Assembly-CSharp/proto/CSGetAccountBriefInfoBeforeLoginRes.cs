// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountBriefInfoBeforeLoginRes // TypeDefIndex: 9423
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint head_pic; // 0x20
	[ProtoMember(4)]
	public uint banner_id; // 0x24
	[ProtoMember(5)]
	public uint level; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string lock_reigon; // 0x30

	// Methods

	// RVA: 0x3DAB744 Offset: 0x3DAB744 VA: 0x3DAB744
	public void .ctor() { }
}
