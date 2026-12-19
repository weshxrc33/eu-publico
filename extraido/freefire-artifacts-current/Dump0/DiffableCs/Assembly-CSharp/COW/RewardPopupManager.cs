// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RewardPopupManager : SingletonModule<RewardPopupManager> // TypeDefIndex: 18480
{

	// Fields
	private const int MAX_ITEM_SHOWED_PER_POPUP = 5;
	private List<BaseItemInfo> m_CachedBaseItemInfo; // 0x18
	private RewardPopupData m_RewardData; // 0x20
	private int m_CurrentPopupIndex; // 0x28
	private int m_RewardItemCount; // 0x2C
	private bool m_Finished; // 0x30

	// Methods

	// RVA: 0x2795470 Offset: 0x2795470 VA: 0x2795470 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x279558C Offset: 0x279558C VA: 0x279558C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x27956A8 Offset: 0x27956A8 VA: 0x27956A8
	private void PopupNextRewards() { }

	// RVA: 0x2795A98 Offset: 0x2795A98 VA: 0x2795A98
	public void .ctor() { }
}
