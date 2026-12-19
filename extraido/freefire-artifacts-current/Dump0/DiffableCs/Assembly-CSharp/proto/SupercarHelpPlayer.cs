// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SupercarHelpPlayer // TypeDefIndex: 6644
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public bool is_speed; // 0x20
	[ProtoMember(4)]
	public uint car_id; // 0x24

	// Methods

	// RVA: 0x3A830B0 Offset: 0x3A830B0 VA: 0x3A830B0
	public void .ctor() { }
}
