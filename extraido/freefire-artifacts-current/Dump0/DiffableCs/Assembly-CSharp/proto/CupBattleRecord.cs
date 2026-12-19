// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupBattleRecord // TypeDefIndex: 7714
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public bool win; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x28

	// Methods

	// RVA: 0x3A9A304 Offset: 0x3A9A304 VA: 0x3A9A304
	public void .ctor() { }
}
