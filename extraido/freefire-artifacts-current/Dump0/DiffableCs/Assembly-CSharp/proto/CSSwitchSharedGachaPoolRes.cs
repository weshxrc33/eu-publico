// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSwitchSharedGachaPoolRes // TypeDefIndex: 10060
{

	// Fields
	[ProtoMember(1)]
	public SharedGachaAccountInfo account_info; // 0x10
	[ProtoMember(2)]
	public SharedGachaPoolInfo pool_info; // 0x18
	[ProtoMember(3)]
	public List<SharedGachaHistoryInfo> new_historys; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public ulong[] account_ids; // 0x28

	// Methods

	// RVA: 0x3DB9E08 Offset: 0x3DB9E08 VA: 0x3DB9E08
	public void .ctor() { }
}
