// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditCompensationInfo // TypeDefIndex: 9056
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint amount; // 0x14
	[ProtoMember(3)]
	public long ts; // 0x18
	[ProtoMember(4)]
	public ulong punish_account_id; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string punish_nickname; // 0x28
	[ProtoMember(6)]
	public bool is_punishing; // 0x30

	// Methods

	// RVA: 0x3CAAE24 Offset: 0x3CAAE24 VA: 0x3CAAE24
	public void .ctor() { }
}
