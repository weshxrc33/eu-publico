// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class LightFeatureNtf // TypeDefIndex: 1589
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string feature_name; // 0x10
	[ProtoMember(2)]
	public byte[] feature_data; // 0x18
	[ProtoMember(3)]
	public uint data_len; // 0x20
	[ProtoMember(4)]
	public uint data_crc; // 0x24

	// Methods

	// RVA: 0x22009BC Offset: 0x22009BC VA: 0x22009BC
	public void .ctor() { }
}
