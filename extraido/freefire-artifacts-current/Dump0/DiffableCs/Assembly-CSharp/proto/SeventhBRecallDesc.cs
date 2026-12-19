// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBRecallDesc // TypeDefIndex: 10904
{

	// Fields
	[ProtoMember(1)]
	public uint loc_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string content; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string color; // 0x28
	[ProtoMember(5)]
	public uint stay_time; // 0x30
	[ProtoMember(6)]
	public uint sort; // 0x34
	[ProtoMember(7)]
	public uint gopos; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string sub_gopos; // 0x40

	// Methods

	// RVA: 0x40AAB4C Offset: 0x40AAB4C VA: 0x40AAB4C
	public void .ctor() { }
}
