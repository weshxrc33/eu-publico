// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditScoreChangeInfo // TypeDefIndex: 9051
{

	// Fields
	[ProtoMember(1)]
	public ulong change_time; // 0x10
	[ProtoMember(2)]
	public uint reason_id; // 0x18
	[ProtoMember(3)]
	public int credit_score_delta; // 0x1C
	[ProtoMember(4)]
	public uint credit_score_after_change; // 0x20
	[ProtoMember(5)]
	public bool is_exempt; // 0x24

	// Methods

	// RVA: 0x3CAAC08 Offset: 0x3CAAC08 VA: 0x3CAAC08
	public void .ctor() { }
}
