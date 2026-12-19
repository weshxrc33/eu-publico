// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomPlayerMatchStatsInfo // TypeDefIndex: 2416
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint kills; // 0x20
	[ProtoMember(4)]
	public uint deaths; // 0x24
	[ProtoMember(5)]
	public uint assists; // 0x28
	[ProtoMember(6)]
	public uint damage; // 0x2C

	// Methods

	// RVA: 0x2316214 Offset: 0x2316214 VA: 0x2316214
	public void .ctor() { }
}
