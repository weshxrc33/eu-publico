// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RevenueEntranceShowDataManager : SingletonModule<RevenueEntranceShowDataManager> // TypeDefIndex: 24991
{

	// Fields
	private Dictionary<uint, uint> m_TypePriorityDict; // 0x18
	private byte m_RevenueEntranceChangeIsValid; // 0x20
	private const byte Flag_RevenueEntranceABTest = 1;
	private const byte Flag_RevenueEntranceInTeamShowABTest = 2;
	public const uint TAG_COLOR_YELLOW = 285147322;
	public const uint TAG_COLOR_RED = 285159288;
	private static readonly int[] RevenueEntranceTypePriorit; // 0x0

	// Methods

	// RVA: 0x457B45C Offset: 0x457B45C VA: 0x457B45C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x457B590 Offset: 0x457B590 VA: 0x457B590 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x457B628 Offset: 0x457B628 VA: 0x457B628
	public uint GetEntrancePriority(ERevenueEntranceType type) { }

	// RVA: 0x457B710 Offset: 0x457B710 VA: 0x457B710
	public void ProcessRevenueRes(CSGetRevenueEntranceShowDescRes descs) { }

	// RVA: 0x457B928 Offset: 0x457B928 VA: 0x457B928
	public void .ctor() { }

	// RVA: 0x457B9D0 Offset: 0x457B9D0 VA: 0x457B9D0
	private static void .cctor() { }
}
