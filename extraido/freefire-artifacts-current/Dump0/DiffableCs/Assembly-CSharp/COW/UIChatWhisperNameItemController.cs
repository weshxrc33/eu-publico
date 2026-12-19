// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatWhisperNameItemController : UIEasyListItemController, ITipsDelegate // TypeDefIndex: 20009
{

	// Fields
	private UIChatWhisperNameItemView m_View; // 0xC8
	private ChatWhisperNameData m_WhisperData; // 0xD0
	private Vector3 m_DefaultRankScale; // 0xD8
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xE8
	private GameObject m_PrimeAvatarFrame; // 0xF0
	private ResourceID m_AvatarFrameRes; // 0xF8

	// Methods

	// RVA: 0x2EB040C Offset: 0x2EB040C VA: 0x2EB040C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EB04B8 Offset: 0x2EB04B8 VA: 0x2EB04B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EB083C Offset: 0x2EB083C VA: 0x2EB083C
	private void OnDeleteClick() { }

	// RVA: 0x2EB0948 Offset: 0x2EB0948 VA: 0x2EB0948 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2EB09F0 Offset: 0x2EB09F0 VA: 0x2EB09F0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2EB1C28 Offset: 0x2EB1C28 VA: 0x2EB1C28 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2EB1DD0 Offset: 0x2EB1DD0 VA: 0x2EB1DD0 Slot: 64
	private void COW.ITipsDelegate.OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2EB1ABC Offset: 0x2EB1ABC VA: 0x2EB1ABC
	private void RefreshUnreadTips() { }

	// RVA: 0x2EB172C Offset: 0x2EB172C VA: 0x2EB172C
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x2EB1E64 Offset: 0x2EB1E64 VA: 0x2EB1E64
	public void .ctor() { }

	// RVA: 0x2EB1ED4 Offset: 0x2EB1ED4 VA: 0x2EB1ED4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EB1EDC Offset: 0x2EB1EDC VA: 0x2EB1EDC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2EB1EE4 Offset: 0x2EB1EE4 VA: 0x2EB1EE4
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}
