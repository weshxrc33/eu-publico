// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBDistributeSettingDesc // TypeDefIndex: 10903
{

	// Fields
	[ProtoMember(1)]
	public uint distribute_item_id; // 0x10
	[ProtoMember(2)]
	public List<AwardDesc> award; // 0x18
	[ProtoMember(3)]
	public uint recruit_gopos; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string recruit_sub_gopos; // 0x28
	[ProtoMember(5)]
	public uint gopos; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string sub_gopos; // 0x38

	// Methods

	// RVA: 0x40AAA84 Offset: 0x40AAA84 VA: 0x40AAA84
	public void .ctor() { }
}
