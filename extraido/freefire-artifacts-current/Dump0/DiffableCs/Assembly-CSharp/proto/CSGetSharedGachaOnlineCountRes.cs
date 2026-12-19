// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSharedGachaOnlineCountRes // TypeDefIndex: 10064
{

	// Fields
	[ProtoMember(1)]
	public uint online_count; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] account_ids; // 0x18

	// Methods

	// RVA: 0x3DB9FB4 Offset: 0x3DB9FB4 VA: 0x3DB9FB4
	public void .ctor() { }
}
