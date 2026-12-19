// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MicMuteAccusationCount // TypeDefIndex: 7168
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint accused_count; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string happen_time; // 0x20

	// Methods

	// RVA: 0x3A8DA4C Offset: 0x3A8DA4C VA: 0x3A8DA4C
	public void .ctor() { }
}
