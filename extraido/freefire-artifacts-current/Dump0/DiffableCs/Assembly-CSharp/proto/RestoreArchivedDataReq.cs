// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RestoreArchivedDataReq // TypeDefIndex: 7410
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] batch_ids; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string noti_region; // 0x28

	// Methods

	// RVA: 0x3A92338 Offset: 0x3A92338 VA: 0x3A92338
	public void .ctor() { }
}
