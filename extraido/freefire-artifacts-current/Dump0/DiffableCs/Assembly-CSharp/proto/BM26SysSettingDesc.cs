// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BM26SysSettingDesc // TypeDefIndex: 11122
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string region_unlock1; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string region_unlock2; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string region_unlock3; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string region_unlock4; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string region_unlock5; // 0x38
	[ProtoMember(7)]
	public uint bgm_change_id; // 0x40

	// Methods

	// RVA: 0x41B1F78 Offset: 0x41B1F78 VA: 0x41B1F78
	public void .ctor() { }
}
