// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayerRampageInfoRes // TypeDefIndex: 8571
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.RampageFaction faction; // 0x18
	[ProtoMember(3)]
	public ulong rampage_points; // 0x20
	[ProtoMember(4)]
	public uint rampage_rank; // 0x28

	// Methods

	// RVA: 0x3C9DC90 Offset: 0x3C9DC90 VA: 0x3C9DC90
	public void .ctor() { }
}
