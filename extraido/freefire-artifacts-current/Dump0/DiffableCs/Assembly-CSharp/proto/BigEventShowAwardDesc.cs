// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventShowAwardDesc // TypeDefIndex: 10540
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public AwardDesc award; // 0x18
	[ProtoMember(3)]
	public ELottery.RareType rare_type; // 0x20
	[ProtoMember(4)]
	public uint cdnid; // 0x24
	[DefaultValue("")]
	[ProtoMember(5)]
	public string cdnloc; // 0x28
	[ProtoMember(6)]
	public BigEventShowAwardDesc.ShowType show_type; // 0x30

	// Methods

	// RVA: 0x3FB87F8 Offset: 0x3FB87F8 VA: 0x3FB87F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ShowType // TypeDefIndex: 10539
{

	// Fields
	public int value__; // 0x0
	public const BigEventShowAwardDesc.ShowType ShowTypeNone = 0;
	public const BigEventShowAwardDesc.ShowType ShowTypeWarmUpReward = 1;
	public const BigEventShowAwardDesc.ShowType ShowTypeBasicReward = 2;
	public const BigEventShowAwardDesc.ShowType ShowTypeRandomReward = 3;
	public const BigEventShowAwardDesc.ShowType ShowTypeBigPrizeReward = 4;
}
