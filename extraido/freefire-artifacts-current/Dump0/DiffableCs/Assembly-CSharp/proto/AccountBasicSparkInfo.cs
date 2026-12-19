// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountBasicSparkInfo : IMessage // TypeDefIndex: 7421
{

	// Fields
	[ProtoMember(1)]
	public bool claimed; // 0x10
	[ProtoMember(2)]
	public SparkInfo user_spark_info; // 0x18

	// Methods

	// RVA: 0x3A929F0 Offset: 0x3A929F0 VA: 0x3A929F0
	public void .ctor() { }

	// RVA: 0x3A929F8 Offset: 0x3A929F8 VA: 0x3A929F8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
