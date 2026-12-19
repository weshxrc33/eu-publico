// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AdminGetRoomMmPoolReq // TypeDefIndex: 2157
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] tags; // 0x10
	[ProtoMember(2)]
	public List<string> workshop_codes; // 0x18
	[ProtoMember(3)]
	public uint grab_num; // 0x20

	// Methods

	// RVA: 0x220D500 Offset: 0x220D500 VA: 0x220D500
	public void .ctor() { }
}
