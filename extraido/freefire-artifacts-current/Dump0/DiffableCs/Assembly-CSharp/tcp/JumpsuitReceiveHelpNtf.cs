// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class JumpsuitReceiveHelpNtf // TypeDefIndex: 1931
{

	// Fields
	[ProtoMember(1)]
	public ulong helper_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string helper_name; // 0x18
	[ProtoMember(3)]
	public long help_time; // 0x20

	// Methods

	// RVA: 0x220A0A0 Offset: 0x220A0A0 VA: 0x220A0A0
	public void .ctor() { }
}
