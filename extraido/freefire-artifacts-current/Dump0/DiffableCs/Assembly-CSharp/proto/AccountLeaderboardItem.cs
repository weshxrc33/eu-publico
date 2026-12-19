// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountLeaderboardItem // TypeDefIndex: 7699
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public double score; // 0x18
	[ProtoMember(3)]
	public AccountLeaderboardProfile account_profile; // 0x20
	[ProtoMember(4)]
	public int pos; // 0x28

	// Methods

	// RVA: 0x3A99158 Offset: 0x3A99158 VA: 0x3A99158
	public void .ctor() { }
}
