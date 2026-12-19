// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class StreamerBaseInfo // TypeDefIndex: 8423
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint head_pic; // 0x20
	[ProtoMember(4)]
	public uint banner_id; // 0x24

	// Methods

	// RVA: 0x3C98490 Offset: 0x3C98490 VA: 0x3C98490
	public void .ctor() { }
}
