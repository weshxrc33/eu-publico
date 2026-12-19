// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRefuseNtf // TypeDefIndex: 1811
{

	// Fields
	[ProtoMember(1)]
	public ulong refuser_account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string refuser_nickname; // 0x18
	[ProtoMember(3)]
	public uint reason; // 0x20

	// Methods

	// RVA: 0x220401C Offset: 0x220401C VA: 0x220401C
	public void .ctor() { }
}
