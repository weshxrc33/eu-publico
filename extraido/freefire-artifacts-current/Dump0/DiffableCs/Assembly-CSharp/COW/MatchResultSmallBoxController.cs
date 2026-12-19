// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class MatchResultSmallBoxController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17773
{

	// Fields
	private MatchResultSmallBoxView m_View; // 0xB0
	private UIModelRankYearReward m_ModelRankYearReward; // 0xB8
	private bool m_HasReceivedRankYearInfo; // 0xC0
	private bool m_IsShowingWeeklyLimitTip; // 0xC1

	// Methods

	// RVA: 0x243C788 Offset: 0x243C788 VA: 0x243C788
	public static ResourceID GetResourceID() { }

	// RVA: 0x243C83C Offset: 0x243C83C VA: 0x243C83C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x243CA6C Offset: 0x243CA6C VA: 0x243CA6C
	public void SetResultData() { }

	// RVA: 0x243CB54 Offset: 0x243CB54 VA: 0x243CB54
	private void RefreshRewardInfo() { }

	// RVA: 0x243D1AC Offset: 0x243D1AC VA: 0x243D1AC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x243D2A8 Offset: 0x243D2A8 VA: 0x243D2A8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x243D334 Offset: 0x243D334 VA: 0x243D334
	public void .ctor() { }

	// RVA: 0x243D3BC Offset: 0x243D3BC VA: 0x243D3BC
	public void <>iFixBaseProxy_OnUIInit() { }
}
