// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRefuseReq // TypeDefIndex: 1810
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public uint reason; // 0x18
	[ProtoMember(3)]
	public ulong inviter_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string refuser_nickname; // 0x28

	// Methods

	// RVA: 0x2203FB8 Offset: 0x2203FB8 VA: 0x2203FB8
	public void .ctor() { }
}
