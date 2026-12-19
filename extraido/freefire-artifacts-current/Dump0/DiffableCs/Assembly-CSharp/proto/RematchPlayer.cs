// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RematchPlayer // TypeDefIndex: 7418
{

	// Fields
	[ProtoMember(1)]
	public ulong player_id; // 0x10
	[ProtoMember(2)]
	public ulong pre_group_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string nickname; // 0x20

	// Methods

	// RVA: 0x3A9249C Offset: 0x3A9249C VA: 0x3A9249C
	public void .ctor() { }
}
