// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuardianChildrenInfo // TypeDefIndex: 7428
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nick_name; // 0x18
	[ProtoMember(3)]
	public uint age_group; // 0x20
	[ProtoMember(4)]
	public long bind_at; // 0x28

	// Methods

	// RVA: 0x3A92ED4 Offset: 0x3A92ED4 VA: 0x3A92ED4
	public void .ctor() { }
}
