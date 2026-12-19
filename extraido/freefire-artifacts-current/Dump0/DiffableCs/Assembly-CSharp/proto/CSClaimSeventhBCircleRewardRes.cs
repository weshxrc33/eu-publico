// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimSeventhBCircleRewardRes // TypeDefIndex: 9450
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint cur_progress; // 0x20

	// Methods

	// RVA: 0x3DAC380 Offset: 0x3DAC380 VA: 0x3DAC380
	public void .ctor() { }
}
