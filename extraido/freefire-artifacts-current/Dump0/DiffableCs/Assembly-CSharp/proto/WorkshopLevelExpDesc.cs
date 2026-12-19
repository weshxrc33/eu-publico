// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopLevelExpDesc // TypeDefIndex: 10687
{

	// Fields
	[ProtoMember(1)]
	public uint level; // 0x10
	[ProtoMember(2)]
	public uint exp; // 0x14
	[ProtoMember(3)]
	public List<ExchangedAward> awards; // 0x18
	[ProtoMember(4)]
	public uint subscriptions; // 0x20
	[ProtoMember(6)]
	public uint follow_num; // 0x24
	[ProtoMember(7)]
	public uint follow_like_num; // 0x28
	[DefaultValue("")]
	[ProtoMember(8)]
	public string name; // 0x30
	[ProtoMember(9)]
	[DefaultValue("")]
	public string icon; // 0x38
	[DefaultValue("")]
	[ProtoMember(10)]
	public string explain; // 0x40

	// Methods

	// RVA: 0x3FBDC80 Offset: 0x3FBDC80 VA: 0x3FBDC80
	public void .ctor() { }
}
