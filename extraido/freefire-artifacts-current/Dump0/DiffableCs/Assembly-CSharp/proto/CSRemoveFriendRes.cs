// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRemoveFriendRes // TypeDefIndex: 8111
{

	// Fields
	[ProtoMember(1)]
	public ulong remover; // 0x10
	[ProtoMember(2)]
	public ulong removee; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string lock_region; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string noti_region; // 0x28

	// Methods

	// RVA: 0x3BA6BB8 Offset: 0x3BA6BB8 VA: 0x3BA6BB8
	public void .ctor() { }
}
