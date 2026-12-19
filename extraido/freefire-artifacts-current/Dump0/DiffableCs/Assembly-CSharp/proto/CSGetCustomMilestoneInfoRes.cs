// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCustomMilestoneInfoRes // TypeDefIndex: 9325
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint cur_progress; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_stages; // 0x18
	[ProtoMember(4)]
	public uint claimed_circle_progress; // 0x20

	// Methods

	// RVA: 0x3CB1788 Offset: 0x3CB1788 VA: 0x3CB1788
	public void .ctor() { }
}
