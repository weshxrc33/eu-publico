// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewbieTutorialScoreDesc // TypeDefIndex: 10932
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public double[] thresholds; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public int[] scores; // 0x20
	[ProtoMember(4)]
	public double weight; // 0x28
	[ProtoMember(5)]
	public uint step_id; // 0x30
	[ProtoMember(6)]
	public uint event_id; // 0x34

	// Methods

	// RVA: 0x40AC394 Offset: 0x40AC394 VA: 0x40AC394
	public void .ctor() { }
}
