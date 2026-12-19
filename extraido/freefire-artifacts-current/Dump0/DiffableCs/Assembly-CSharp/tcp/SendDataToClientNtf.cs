// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SendDataToClientNtf // TypeDefIndex: 1588
{

	// Fields
	[ProtoMember(1)]
	public byte[] anti_data; // 0x10
	[ProtoMember(2)]
	public uint data_len; // 0x18

	// Methods

	// RVA: 0x22009B4 Offset: 0x22009B4 VA: 0x22009B4
	public void .ctor() { }
}
