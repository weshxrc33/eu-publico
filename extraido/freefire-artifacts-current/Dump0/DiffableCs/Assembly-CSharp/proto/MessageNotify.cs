// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MessageNotify // TypeDefIndex: 6641
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint protocol; // 0x18
	[ProtoMember(3)]
	public uint ret; // 0x1C
	[ProtoMember(4)]
	public uint cmd; // 0x20
	[ProtoMember(5)]
	public byte[] content; // 0x28
	[ProtoMember(6)]
	public long reliable_notify_wait_time; // 0x30
	[ProtoMember(7)]
	public byte[] signature; // 0x38
	public object UnSerializeContent; // 0x40

	// Methods

	// RVA: 0x3A82FFC Offset: 0x3A82FFC VA: 0x3A82FFC
	public void .ctor() { }
}
