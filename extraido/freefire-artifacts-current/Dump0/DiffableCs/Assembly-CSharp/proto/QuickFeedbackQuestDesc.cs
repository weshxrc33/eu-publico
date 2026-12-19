// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class QuickFeedbackQuestDesc // TypeDefIndex: 10867
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint pre_id; // 0x14
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public uint match_mode; // 0x1C
	[ProtoMember(5, IsPacked = true)]
	public uint[] player_type; // 0x20
	[ProtoMember(6)]
	public uint type; // 0x28
	[ProtoMember(7)]
	public uint value; // 0x2C
	[ProtoMember(8)]
	[DefaultValue("")]
	public string key; // 0x30
	[ProtoMember(9)]
	public uint option_type; // 0x38
	[ProtoMember(10)]
	public uint weight; // 0x3C
	[ProtoMember(11)]
	public bool if_only; // 0x40
	[ProtoMember(12, IsPacked = true)]
	public uint[] stage; // 0x48

	// Methods

	// RVA: 0x40A8A64 Offset: 0x40A8A64 VA: 0x40A8A64
	public void .ctor() { }
}
