// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountInfoWithStats : IMessage // TypeDefIndex: 6620
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint games_played; // 0x18
	[ProtoMember(3)]
	public uint wins; // 0x1C
	[ProtoMember(4)]
	public uint kills; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string detailed_stats; // 0x28
	[ProtoMember(6)]
	public bool is_cs_ranking; // 0x30

	// Methods

	// RVA: 0x39888F0 Offset: 0x39888F0 VA: 0x39888F0
	public void .ctor() { }

	// RVA: 0x3988954 Offset: 0x3988954 VA: 0x3988954 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
