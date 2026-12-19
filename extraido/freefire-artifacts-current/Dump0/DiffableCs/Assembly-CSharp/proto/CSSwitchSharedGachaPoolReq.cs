// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSwitchSharedGachaPoolReq // TypeDefIndex: 10059
{

	// Fields
	[ProtoMember(1)]
	public CSSwitchSharedGachaPoolReq.SwitchType switch_type; // 0x10
	[ProtoMember(2)]
	public uint chest_id; // 0x14
	[ProtoMember(3)]
	public uint chest_sub_id; // 0x18
	[ProtoMember(4)]
	public bool is_prime; // 0x1C

	// Methods

	// RVA: 0x3DB9E00 Offset: 0x3DB9E00 VA: 0x3DB9E00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SwitchType // TypeDefIndex: 10058
{

	// Fields
	public int value__; // 0x0
	public const CSSwitchSharedGachaPoolReq.SwitchType SwitchType_None = 0;
	public const CSSwitchSharedGachaPoolReq.SwitchType SwitchType_FirstJoin = 1;
	public const CSSwitchSharedGachaPoolReq.SwitchType SwitchType_FirstSwitch = 2;
	public const CSSwitchSharedGachaPoolReq.SwitchType SwitchType_CD = 3;
	public const CSSwitchSharedGachaPoolReq.SwitchType SwitchType_PoolEmpty = 4;
	public const CSSwitchSharedGachaPoolReq.SwitchType SwitchType_GuaranteedEmpty = 5;
	public const CSSwitchSharedGachaPoolReq.SwitchType SwitchType_GuaranteedTierItemEmpty = 8;
	public const CSSwitchSharedGachaPoolReq.SwitchType SwitchType_BubbleRatioBad = 9;
}
