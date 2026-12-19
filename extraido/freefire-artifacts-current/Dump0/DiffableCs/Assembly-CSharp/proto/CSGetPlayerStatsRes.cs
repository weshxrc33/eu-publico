// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayerStatsRes // TypeDefIndex: 7559
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoWithStatsToClient solo_stats; // 0x10
	[ProtoMember(2)]
	public AccountInfoWithStatsToClient duo_stats; // 0x18
	[ProtoMember(3)]
	public AccountInfoWithStatsToClient quad_stats; // 0x20

	// Methods

	// RVA: 0x3A94AD0 Offset: 0x3A94AD0 VA: 0x3A94AD0
	public void .ctor() { }
}
