// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSetSparkCustomInfoRes // TypeDefIndex: 9846
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public SparkInfo user_spark_info; // 0x18
	[ProtoMember(3)]
	public bool show_spark_in_lobby; // 0x20
	[ProtoMember(4)]
	public bool show_collab_spark; // 0x21

	// Methods

	// RVA: 0x3DB4468 Offset: 0x3DB4468 VA: 0x3DB4468
	public void .ctor() { }
}
