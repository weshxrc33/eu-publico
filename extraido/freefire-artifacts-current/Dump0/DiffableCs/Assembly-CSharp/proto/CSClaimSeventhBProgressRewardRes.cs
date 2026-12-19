// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimSeventhBProgressRewardRes // TypeDefIndex: 9446
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3DAC360 Offset: 0x3DAC360 VA: 0x3DAC360
	public void .ctor() { }
}
