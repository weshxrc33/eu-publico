// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCustomMilestoneRewardRes // TypeDefIndex: 9329
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public ExchangeChangeData rewards; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_stages; // 0x20
	[ProtoMember(4)]
	public uint claimed_circle_progress; // 0x28

	// Methods

	// RVA: 0x3CB17A8 Offset: 0x3CB17A8 VA: 0x3CB17A8
	public void .ctor() { }
}
