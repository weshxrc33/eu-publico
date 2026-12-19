// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class SendUDPPacketRequest // TypeDefIndex: 6447
{

	// Fields
	[ProtoMember(1)]
	public uint messageID; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string messageTypeName; // 0x18
	[ProtoMember(3)]
	public byte[] messageBytes; // 0x20
	[ProtoMember(4)]
	public byte sendOption; // 0x28

	// Methods

	// RVA: 0x3983DD8 Offset: 0x3983DD8 VA: 0x3983DD8
	public void .ctor() { }
}
