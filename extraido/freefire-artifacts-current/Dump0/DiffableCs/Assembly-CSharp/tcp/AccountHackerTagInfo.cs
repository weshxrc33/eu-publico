// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountHackerTagInfo // TypeDefIndex: 2285
{

	// Fields
	[ProtoMember(1)]
	public uint hacker_tag; // 0x10
	[ProtoMember(2)]
	public long hackerpool_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string ban_type; // 0x20

	// Methods

	// RVA: 0x220E958 Offset: 0x220E958 VA: 0x220E958
	public void .ctor() { }
}
