// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchPlayer // TypeDefIndex: 6773
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public int ranking_points; // 0x18
	[ProtoMember(3)]
	public uint dead_order; // 0x1C
	[ProtoMember(4)]
	[DefaultValue("")]
	public string nickname; // 0x20

	// Methods

	// RVA: 0x3A87268 Offset: 0x3A87268 VA: 0x3A87268
	public void .ctor() { }
}
