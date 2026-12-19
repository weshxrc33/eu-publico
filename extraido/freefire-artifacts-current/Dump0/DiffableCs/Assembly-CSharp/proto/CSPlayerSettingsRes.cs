// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerSettingsRes // TypeDefIndex: 7517
{

	// Fields
	[ProtoMember(1)]
	public byte[] settings; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string version; // 0x18
	[ProtoMember(3)]
	public SettingsTransferStatus transfer_status; // 0x20
	[ProtoMember(4)]
	public bool is_compressed; // 0x24
	[ProtoMember(5)]
	public int release_number; // 0x28

	// Methods

	// RVA: 0x3A93E58 Offset: 0x3A93E58 VA: 0x3A93E58
	public void .ctor() { }
}
