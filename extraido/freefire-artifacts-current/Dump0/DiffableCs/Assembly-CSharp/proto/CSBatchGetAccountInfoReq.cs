// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchGetAccountInfoReq // TypeDefIndex: 7524
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] account_ids; // 0x10
	[ProtoMember(2)]
	public EAccount.CallSignSrc call_sign_src; // 0x18

	// Methods

	// RVA: 0x3A94054 Offset: 0x3A94054 VA: 0x3A94054
	public void .ctor() { }
}
