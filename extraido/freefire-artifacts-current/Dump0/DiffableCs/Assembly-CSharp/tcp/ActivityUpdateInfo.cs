// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ActivityUpdateInfo // TypeDefIndex: 1580
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint data; // 0x14
	[ProtoMember(3)]
	public uint state; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string context; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] multi_states; // 0x28

	// Methods

	// RVA: 0x22008A4 Offset: 0x22008A4 VA: 0x22008A4
	public void .ctor() { }
}
