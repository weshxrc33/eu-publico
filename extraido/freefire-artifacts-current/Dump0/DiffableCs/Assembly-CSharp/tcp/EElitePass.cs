// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EElitePass // TypeDefIndex: 1720
{

	// Methods

	// RVA: 0x2201ECC Offset: 0x2201ECC VA: 0x2201ECC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1717
{

	// Fields
	public int value__; // 0x0
	public const EElitePass.Proto Proto_NONE = 0;
	public const EElitePass.Proto Proto_CHALLENGE_COMPLETE_NTF = 1;
	public const EElitePass.Proto Proto_ACCOUNT_EP_LEVEL_UP = 2;
	public const EElitePass.Proto Proto_QUEST_COMPLETE_NTF = 3;
	public const EElitePass.Proto Proto_CHALLENGE_UPDATE_NTF = 4;
	public const EElitePass.Proto Proto_RECEIVE_PREMIUMPASS_NTF = 5;
	public const EElitePass.Proto Proto_ACCOUNT_EXP_CHANGE_NTF = 6;
	public const EElitePass.Proto Proto_BP_UNLOCK_SUCCESS_NTF = 7;
	public const EElitePass.Proto Proto_EP_DAILY_CHALLENGE = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1718
{

	// Fields
	public int value__; // 0x0
	public const EElitePass.ErrCode ErrCode_SUSS = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BPPurchaseReason // TypeDefIndex: 1719
{

	// Fields
	public int value__; // 0x0
	public const EElitePass.BPPurchaseReason BPPurchaseReason_NONE = 0;
	public const EElitePass.BPPurchaseReason BPPurchaseReason_IAP = 1;
	public const EElitePass.BPPurchaseReason BPPurchaseReason_SUBSCRIBE = 2;
	public const EElitePass.BPPurchaseReason BPPurchaseReason_EPCARD = 3;
}
