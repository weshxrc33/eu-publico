// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class BPReceivePremiumPassNtf // TypeDefIndex: 1725
{

	// Fields
	[ProtoMember(1)]
	public ulong sender_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint banner_id; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x24
	[ProtoMember(5)]
	public uint current_pass_status; // 0x28

	// Methods

	// RVA: 0x2201FF0 Offset: 0x2201FF0 VA: 0x2201FF0
	public void .ctor() { }
}
