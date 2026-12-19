// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewPlayerGoalInfo // TypeDefIndex: 8498
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public ENewPlayerGoal.TaskType task_type; // 0x14
	[ProtoMember(3)]
	public uint value; // 0x18
	[ProtoMember(4)]
	public uint progress; // 0x1C
	[ProtoMember(5)]
	public uint target; // 0x20
	[ProtoMember(6)]
	public AwardDesc display_award; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string text; // 0x30

	// Methods

	// RVA: 0x3C9A0C4 Offset: 0x3C9A0C4 VA: 0x3C9A0C4
	public void .ctor() { }
}
