// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class QuickMsgModeSettings // TypeDefIndex: 2375
{

	// Fields
	[ProtoMember(1)]
	public uint mode; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] list; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] roulette; // 0x20

	// Methods

	// RVA: 0x2313C48 Offset: 0x2313C48 VA: 0x2313C48
	public void .ctor() { }
}
