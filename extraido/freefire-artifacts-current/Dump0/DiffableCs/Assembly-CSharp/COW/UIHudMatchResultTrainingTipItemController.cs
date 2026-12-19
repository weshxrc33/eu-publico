// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultTrainingTipItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21675
{

	// Fields
	private UIHudMatchResultTrainingTipItemView m_View; // 0xB0
	private MatchResultTrainingContent m_Content; // 0xB8
	private bool m_TrainingIslandDownloaded; // 0xBC
	private Action<uint> m_OnGo; // 0xC0

	// Methods

	// RVA: 0x36FDA7C Offset: 0x36FDA7C VA: 0x36FDA7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x36FDB30 Offset: 0x36FDB30 VA: 0x36FDB30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36FD7FC Offset: 0x36FD7FC VA: 0x36FD7FC
	public void SetData(MatchResultTrainingContent content, Action<uint> onGo, bool isLastItem) { }

	// RVA: 0x36FDF00 Offset: 0x36FDF00 VA: 0x36FDF00
	private void GetTrainingIslandState(out bool downloaded, out bool inGroup) { }

	// RVA: 0x36FDFE4 Offset: 0x36FDFE4 VA: 0x36FDFE4
	private bool CanGo() { }

	// RVA: 0x36FDDC4 Offset: 0x36FDDC4 VA: 0x36FDDC4
	private void RefreshButtons() { }

	// RVA: 0x36FE0AC Offset: 0x36FE0AC VA: 0x36FE0AC
	private void OnGoClick() { }

	// RVA: 0x36FE1BC Offset: 0x36FE1BC VA: 0x36FE1BC
	private void OnTipClick() { }

	// RVA: 0x36FE35C Offset: 0x36FE35C VA: 0x36FE35C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x36FE3E8 Offset: 0x36FE3E8 VA: 0x36FE3E8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x36FE46C Offset: 0x36FE46C VA: 0x36FE46C
	public void .ctor() { }

	// RVA: 0x36FE4F4 Offset: 0x36FE4F4 VA: 0x36FE4F4
	public void <>iFixBaseProxy_OnUIInit() { }
}
