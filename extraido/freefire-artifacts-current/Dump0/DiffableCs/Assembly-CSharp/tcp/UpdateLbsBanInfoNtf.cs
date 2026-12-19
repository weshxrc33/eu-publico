// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class UpdateLbsBanInfoNtf // TypeDefIndex: 1923
{

	// Fields
	[ProtoMember(1)]
	public ELbs.BanOperation operation; // 0x10
	[ProtoMember(2)]
	public long ban_until; // 0x18
	[ProtoMember(3)]
	public uint ban_reason; // 0x20

	// Methods

	// RVA: 0x220A014 Offset: 0x220A014 VA: 0x220A014
	public void .ctor() { }
}
