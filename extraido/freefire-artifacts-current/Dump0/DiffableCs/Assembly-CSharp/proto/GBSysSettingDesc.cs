// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GBSysSettingDesc // TypeDefIndex: 11095
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint training_consume; // 0x14
	[ProtoMember(3)]
	public uint competition_consume; // 0x18
	[ProtoMember(4)]
	public uint br_gopos; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string br_sub_gopos; // 0x20
	[ProtoMember(6)]
	[DefaultValue("")]
	public string br_backup_sub_gopos; // 0x28
	[ProtoMember(7)]
	public uint cs_gopos; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string cs_sub_gopos; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string cs_backup_sub_gopos; // 0x40
	[ProtoMember(10)]
	public uint tutorial_gopos; // 0x48
	[ProtoMember(11)]
	[DefaultValue("")]
	public string br_tutorial_sub_gopos; // 0x50
	[ProtoMember(12)]
	[DefaultValue("")]
	public string cs_tutorial_sub_gopos; // 0x58

	// Methods

	// RVA: 0x41B0D10 Offset: 0x41B0D10 VA: 0x41B0D10
	public void .ctor() { }
}
