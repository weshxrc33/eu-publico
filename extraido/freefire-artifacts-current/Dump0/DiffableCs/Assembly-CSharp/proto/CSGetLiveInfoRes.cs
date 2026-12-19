// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLiveInfoRes // TypeDefIndex: 8410
{

	// Fields
	[ProtoMember(1)]
	public bool is_streamer; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public EInventory.GenderType sex; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x24
	[ProtoMember(5)]
	public uint banner_id; // 0x28
	[ProtoMember(6)]
	public uint fan_count; // 0x2C

	// Methods

	// RVA: 0x3C98098 Offset: 0x3C98098 VA: 0x3C98098
	public void .ctor() { }
}
