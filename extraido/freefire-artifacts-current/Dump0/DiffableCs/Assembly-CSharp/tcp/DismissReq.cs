// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class DismissReq // TypeDefIndex: 1668
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public ulong dismisser_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string clan_name; // 0x20

	// Methods

	// RVA: 0x2201698 Offset: 0x2201698 VA: 0x2201698
	public void .ctor() { }
}
