// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerSettingsReq // TypeDefIndex: 7516
{

	// Fields
	[ProtoMember(1)]
	public byte[] settings; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string version; // 0x18
	[ProtoMember(3)]
	public SettingsTransferStatus transfer_status; // 0x20
	[ProtoMember(4)]
	public int release_number; // 0x24
	[ProtoMember(5)]
	public bool force_update; // 0x28

	// Methods

	// RVA: 0x3A93DF4 Offset: 0x3A93DF4 VA: 0x3A93DF4
	public void .ctor() { }
}
