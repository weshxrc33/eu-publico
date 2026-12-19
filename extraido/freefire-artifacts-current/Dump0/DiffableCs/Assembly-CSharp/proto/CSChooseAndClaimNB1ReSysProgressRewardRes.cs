// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseAndClaimNB1ReSysProgressRewardRes // TypeDefIndex: 10122
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint item_id; // 0x20

	// Methods

	// RVA: 0x3DBABE0 Offset: 0x3DBABE0 VA: 0x3DBABE0
	public void .ctor() { }
}
