// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class BPUnlockSuccessNtf // TypeDefIndex: 1727
{

	// Fields
	[ProtoMember(1)]
	public uint unlock_status; // 0x10
	[ProtoMember(2)]
	public EElitePass.BPPurchaseReason reason; // 0x14

	// Methods

	// RVA: 0x220205C Offset: 0x220205C VA: 0x220205C
	public void .ctor() { }
}
