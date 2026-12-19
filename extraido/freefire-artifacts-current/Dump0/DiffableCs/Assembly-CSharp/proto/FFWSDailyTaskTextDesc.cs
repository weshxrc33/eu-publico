// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSDailyTaskTextDesc // TypeDefIndex: 10627
{

	// Fields
	[ProtoMember(1)]
	public uint index; // 0x10
	[ProtoMember(2)]
	public uint activity_time; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string task_text1; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string task_text2; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string task_text3; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string task_text4; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string task_text5; // 0x38

	// Methods

	// RVA: 0x3FBB70C Offset: 0x3FBB70C VA: 0x3FBB70C
	public void .ctor() { }
}
