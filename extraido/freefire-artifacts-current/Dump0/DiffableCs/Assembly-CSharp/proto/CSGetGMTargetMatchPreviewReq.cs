// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGMTargetMatchPreviewReq // TypeDefIndex: 7676
{

	// Fields
	[ProtoMember(1)]
	public uint entry_type; // 0x10
	[ProtoMember(2)]
	public ulong target_account_id; // 0x18
	[ProtoMember(3)]
	public ulong match_id; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] map_ids; // 0x28
	[ProtoMember(5)]
	public List<MapVersionInfo> map_versions; // 0x30

	// Methods

	// RVA: 0x3A98BD8 Offset: 0x3A98BD8 VA: 0x3A98BD8
	public void .ctor() { }
}
