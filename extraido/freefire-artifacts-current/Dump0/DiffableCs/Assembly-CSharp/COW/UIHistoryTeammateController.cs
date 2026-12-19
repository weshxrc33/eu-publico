// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHistoryTeammateController : UIBaseController // TypeDefIndex: 21064
{

	// Fields
	private UIBriefProfileInfoController m_CallSign; // 0xB0
	private UIHistoryTeammateView m_View; // 0xB8
	private BaseProfileInfo m_Info; // 0xC0

	// Methods

	// RVA: 0x33AD774 Offset: 0x33AD774 VA: 0x33AD774 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x33AD9A8 Offset: 0x33AD9A8 VA: 0x33AD9A8
	public void SetData(TeammateStats info, uint gameMode) { }

	[IDTag(1)]
	// RVA: 0x33ADE18 Offset: 0x33ADE18 VA: 0x33ADE18
	public void SetData(UGCPlayerStats stats, int[] scoreType, int ugcTemplateId) { }

	// RVA: 0x33ADD28 Offset: 0x33ADD28 VA: 0x33ADD28
	public void RefreshFriendBtnShow() { }

	// RVA: 0x33AE17C Offset: 0x33AE17C VA: 0x33AE17C
	private void OnAddFriendClick() { }

	// RVA: 0x33AE370 Offset: 0x33AE370 VA: 0x33AE370
	public static ResourceID GetResourceID() { }

	// RVA: 0x33AE41C Offset: 0x33AE41C VA: 0x33AE41C
	public void .ctor() { }

	// RVA: 0x33AE4A4 Offset: 0x33AE4A4 VA: 0x33AE4A4
	public void <>iFixBaseProxy_OnUIInit() { }
}
