// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RecvAntiDataReq // TypeDefIndex: 1587
{

	// Fields
	[ProtoMember(1)]
	public byte[] anti_data; // 0x10
	[ProtoMember(2)]
	public uint data_len; // 0x18

	// Methods

	// RVA: 0x22009AC Offset: 0x22009AC VA: 0x22009AC
	public void .ctor() { }
}
