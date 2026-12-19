// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class BountyRepairingRankController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16049
{

	// Fields
	private UIHUDBountyRepairRankView m_View; // 0xB0
	private uint localPlayerPoint; // 0xB8
	private UIModelMatch m_MatchModel; // 0xC0
	private bool m_IsLockRepair; // 0xC8

	// Methods

	// RVA: 0x1BF05CC Offset: 0x1BF05CC VA: 0x1BF05CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BF0670 Offset: 0x1BF0670 VA: 0x1BF0670 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BF0A9C Offset: 0x1BF0A9C VA: 0x1BF0A9C
	private void InitItemContent(BountyRepairingItem item) { }

	// RVA: 0x1BF0B84 Offset: 0x1BF0B84 VA: 0x1BF0B84 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1BF0CDC Offset: 0x1BF0CDC VA: 0x1BF0CDC
	private void OnRepairRankChange(UiBountyRepairrankContext ctx) { }

	// RVA: 0x1BF0F18 Offset: 0x1BF0F18 VA: 0x1BF0F18 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1BF0F9C Offset: 0x1BF0F9C VA: 0x1BF0F9C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1BF10A8 Offset: 0x1BF10A8 VA: 0x1BF10A8
	public void LockTeleportMachine() { }

	// RVA: 0x1BF10FC Offset: 0x1BF10FC VA: 0x1BF10FC
	public void .ctor() { }

	// RVA: 0x1BF1184 Offset: 0x1BF1184 VA: 0x1BF1184
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BF118C Offset: 0x1BF118C VA: 0x1BF118C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
