// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccusationCount // TypeDefIndex: 7009
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint accused_count; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string happen_time; // 0x20

	// Methods

	// RVA: 0x3A8AEB0 Offset: 0x3A8AEB0 VA: 0x3A8AEB0
	public void .ctor() { }
}
