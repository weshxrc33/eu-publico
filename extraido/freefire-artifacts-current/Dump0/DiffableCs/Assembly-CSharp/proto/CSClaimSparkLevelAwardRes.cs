// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimSparkLevelAwardRes // TypeDefIndex: 9843
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData rewards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_levels; // 0x18
	[ProtoMember(3)]
	public SparkGachaPoolInfo spark_gacha_pool_info; // 0x20

	// Methods

	// RVA: 0x3DB43CC Offset: 0x3DB43CC VA: 0x3DB43CC
	public void .ctor() { }
}
