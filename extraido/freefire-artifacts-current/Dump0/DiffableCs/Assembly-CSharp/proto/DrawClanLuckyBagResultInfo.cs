// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawClanLuckyBagResultInfo // TypeDefIndex: 7991
{

	// Fields
	[ProtoMember(1)]
	public EDrawClanLuckyBagResultType.ResultType result_type; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] bag_ids; // 0x18

	// Methods

	// RVA: 0x3BA2EA8 Offset: 0x3BA2EA8 VA: 0x3BA2EA8
	public void .ctor() { }
}
