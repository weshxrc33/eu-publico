// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMapFeedsReq // TypeDefIndex: 9938
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string language; // 0x10
	[ProtoMember(2)]
	public uint map_pool_id; // 0x18
	[ProtoMember(3)]
	public uint genre_id; // 0x1C
	[ProtoMember(4)]
	public List<string> index; // 0x20

	// Methods

	// RVA: 0x3DB637C Offset: 0x3DB637C VA: 0x3DB637C
	public void .ctor() { }
}
