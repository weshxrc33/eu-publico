// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTrea25BFriendMapInfoRes // TypeDefIndex: 9928
{

	// Fields
	[ProtoMember(1)]
	public Trea25BErrorCode code; // 0x10
	[ProtoMember(2)]
	public ulong target_account_id; // 0x18
	[ProtoMember(3)]
	public uint map_id; // 0x20
	[ProtoMember(4)]
	public List<Trea25BGridInfo> grids; // 0x28

	// Methods

	// RVA: 0x3DB5FE8 Offset: 0x3DB5FE8 VA: 0x3DB5FE8
	public void .ctor() { }
}
