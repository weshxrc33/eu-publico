// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGenerateHudSettingsShareCodeReq // TypeDefIndex: 9524
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string version; // 0x10
	[ProtoMember(2)]
	public uint hud_index; // 0x18
	[ProtoMember(3)]
	public byte[] hud_settings; // 0x20

	// Methods

	// RVA: 0x3DADDB4 Offset: 0x3DADDB4 VA: 0x3DADDB4
	public void .ctor() { }
}
