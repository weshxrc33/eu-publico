// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCDatabaseOperationRequest : IUGCObjectPoolItem // TypeDefIndex: 38462
{

	// Fields
	public uint ReqId; // 0x10
	public bool IsDone; // 0x14
	public EUGCDatabaseOperationType OperationType; // 0x18
	public FDBLGEFGMIB ErrorCode; // 0x1C
	public object Result; // 0x20

	// Methods

	// RVA: 0x6FEFC4C Offset: 0x6FEFC4C VA: 0x6FEFC4C
	public void Init(uint reqId, EUGCDatabaseOperationType operationType) { }

	// RVA: 0x6FEFE88 Offset: 0x6FEFE88 VA: 0x6FEFE88 Slot: 4
	public void Reset() { }

	// RVA: 0x6FEFEFC Offset: 0x6FEFEFC VA: 0x6FEFEFC
	public List<object> SerializeList(JIEBAOPFLAM data) { }

	// RVA: 0x6FEF04C Offset: 0x6FEF04C VA: 0x6FEF04C
	public JIEBAOPFLAM ConvertToUGCDatabaseData(object value) { }

	// RVA: 0x6FF09FC Offset: 0x6FF09FC VA: 0x6FF09FC
	internal static bool TryDecodeExactNumber(JIEBAOPFLAM data, out ExactNumber exact) { }

	// RVA: 0x6FF0C08 Offset: 0x6FF0C08 VA: 0x6FF0C08
	private UGCSimpleValue UGCDatabaseDataToSimpleValue(JIEBAOPFLAM data) { }

	// RVA: 0x6FF1140 Offset: 0x6FF1140 VA: 0x6FF1140
	public void .ctor() { }
}
