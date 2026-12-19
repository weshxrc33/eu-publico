// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GiftRewardPopupManager : SingletonModule<GiftRewardPopupManager> // TypeDefIndex: 18477
{

	// Fields
	private List<GiftRewardPopupData> m_GiftMailList; // 0x18
	private int m_CurrentPopupIndex; // 0x20
	private int m_GiftMailCount; // 0x24
	public bool m_Finished; // 0x28

	// Methods

	// RVA: 0x2794D54 Offset: 0x2794D54 VA: 0x2794D54 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x2794DB0 Offset: 0x2794DB0 VA: 0x2794DB0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x2794E60 Offset: 0x2794E60 VA: 0x2794E60
	public void ShowAwardList(List<GiftRewardPopupData> data) { }

	// RVA: 0x2794F54 Offset: 0x2794F54 VA: 0x2794F54
	public void PopupNextRewards(object[] data) { }

	// RVA: 0x2795140 Offset: 0x2795140 VA: 0x2795140
	public void .ctor() { }
}
