// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewbiePresetDesc // TypeDefIndex: 10931
{

	// Fields
	[ProtoMember(1)]
	public uint newbie_preset_id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	public uint avatar_id1; // 0x18
	[ProtoMember(4)]
	public uint avatar_id2; // 0x1C
	[ProtoMember(5)]
	public uint avatar_id3; // 0x20
	[ProtoMember(6, IsPacked = true)]
	public uint[] delivery_ids; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string text1; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string text2; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string text3; // 0x40
	[ProtoMember(10)]
	public uint level; // 0x48
	[ProtoMember(11)]
	public uint avatar_id4; // 0x4C
	[ProtoMember(12)]
	[DefaultValue("")]
	public string text4; // 0x50
	[ProtoMember(13)]
	public uint stage; // 0x58
	[DefaultValue("")]
	[ProtoMember(14)]
	public string text5; // 0x60

	// Methods

	// RVA: 0x40AC2F0 Offset: 0x40AC2F0 VA: 0x40AC2F0
	public void .ctor() { }
}
