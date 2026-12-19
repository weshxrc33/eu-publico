// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class KolHudRecommendDesc // TypeDefIndex: 11051
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[ProtoMember(3)]
	public uint sort_id; // 0x20
	[ProtoMember(4)]
	public List<string> search_key; // 0x28

	// Methods

	// RVA: 0x40B15D0 Offset: 0x40B15D0 VA: 0x40B15D0
	public void .ctor() { }
}
