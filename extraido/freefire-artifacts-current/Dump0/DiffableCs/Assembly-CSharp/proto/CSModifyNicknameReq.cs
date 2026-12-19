// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSModifyNicknameReq // TypeDefIndex: 7507
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string nickname; // 0x10
	[ProtoMember(2)]
	public bool use_card; // 0x18
	[ProtoMember(3)]
	public ulong shard_key; // 0x20
	[ProtoMember(4)]
	public uint game_mode; // 0x28

	// Methods

	// RVA: 0x3A93C04 Offset: 0x3A93C04 VA: 0x3A93C04
	public void .ctor() { }
}
