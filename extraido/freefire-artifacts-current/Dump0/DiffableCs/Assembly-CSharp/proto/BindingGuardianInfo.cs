// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BindingGuardianInfo // TypeDefIndex: 9951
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
	public ExternalIconInfo external_icon_info; // 0x28
	[ProtoMember(5)]
	public uint banner_id; // 0x30
	[ProtoMember(6)]
	public long apply_time; // 0x38

	// Methods

	// RVA: 0x3DB66D4 Offset: 0x3DB66D4 VA: 0x3DB66D4
	public void .ctor() { }
}
