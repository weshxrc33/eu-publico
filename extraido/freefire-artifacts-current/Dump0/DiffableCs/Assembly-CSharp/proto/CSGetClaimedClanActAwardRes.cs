// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetClaimedClanActAwardRes // TypeDefIndex: 8039
{

	// Fields
	[ProtoMember(1)]
	public uint clan_weekly_activeness; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_clan_award; // 0x18

	// Methods

	// RVA: 0x3BA4AC0 Offset: 0x3BA4AC0 VA: 0x3BA4AC0
	public void .ctor() { }
}
