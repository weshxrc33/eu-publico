// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollabUnlockTime // TypeDefIndex: 10445
{

	// Fields
	[ProtoMember(1)]
	public uint ip_id; // 0x10
	[ProtoMember(2)]
	public uint sub_type; // 0x14
	[ProtoMember(3)]
	public uint detailed_type; // 0x18
	[ProtoMember(4)]
	public long unlock_timestamp; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string region; // 0x28

	// Methods

	// RVA: 0x3EC58E0 Offset: 0x3EC58E0 VA: 0x3EC58E0
	public void .ctor() { }
}
