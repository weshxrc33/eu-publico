// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SharedGachaHistoryInfo // TypeDefIndex: 2221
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

	// Methods

	// RVA: 0x220E304 Offset: 0x220E304 VA: 0x220E304
	public void .ctor() { }
}
