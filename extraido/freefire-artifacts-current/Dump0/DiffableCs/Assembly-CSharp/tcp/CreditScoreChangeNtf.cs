// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CreditScoreChangeNtf // TypeDefIndex: 1691
{

	// Fields
	[ProtoMember(1)]
	public uint credit_score; // 0x10
	[ProtoMember(2)]
	public int credit_score_delta; // 0x14
	[ProtoMember(3)]
	public long change_time_stamp; // 0x18

	// Methods

	// RVA: 0x2201B98 Offset: 0x2201B98 VA: 0x2201B98
	public void .ctor() { }
}
