// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RematchPlayer // TypeDefIndex: 2085
{

	// Fields
	[ProtoMember(1)]
	public ulong player_id; // 0x10
	[ProtoMember(2)]
	public ulong pre_group_id; // 0x18
	[ProtoMember(3)]
	public ERematch.Status status; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string nickname; // 0x28
	[ProtoMember(5)]
	public uint change_status_reason; // 0x30
	[ProtoMember(6)]
	public bool is_passive_accepted; // 0x34

	// Methods

	// RVA: 0x220BF50 Offset: 0x220BF50 VA: 0x220BF50
	public void .ctor() { }
}
