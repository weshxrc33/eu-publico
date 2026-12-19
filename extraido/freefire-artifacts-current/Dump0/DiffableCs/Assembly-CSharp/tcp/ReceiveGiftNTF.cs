// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ReceiveGiftNTF // TypeDefIndex: 2236
{

	// Fields
	[ProtoMember(1)]
	public ulong sender; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x18
	[ProtoMember(3)]
	public uint item_id; // 0x1C
	[ProtoMember(4)]
	public uint cnt; // 0x20
	[ProtoMember(5)]
	public ulong mail_id; // 0x28

	// Methods

	// RVA: 0x220E4A8 Offset: 0x220E4A8 VA: 0x220E4A8
	public void .ctor() { }
}
