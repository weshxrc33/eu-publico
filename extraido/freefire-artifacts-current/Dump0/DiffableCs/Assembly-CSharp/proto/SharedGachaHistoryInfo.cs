// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaHistoryInfo // TypeDefIndex: 10053
{

	// Fields
	[ProtoMember(1)]
	public uint pool_version; // 0x10
	[ProtoMember(2)]
	public long drawn_time; // 0x18
	[ProtoMember(3)]
	public ulong account_id; // 0x20
	[ProtoMember(4)]
	public uint unique_id; // 0x28
	[ProtoMember(5)]
	public ulong shared_gacha_id; // 0x30

	// Methods

	// RVA: 0x3DB9CD0 Offset: 0x3DB9CD0 VA: 0x3DB9CD0
	public void .ctor() { }
}
