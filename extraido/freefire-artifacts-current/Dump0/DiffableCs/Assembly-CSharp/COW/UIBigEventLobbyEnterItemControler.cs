// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventLobbyEnterItemControler : UIEasyListItemController // TypeDefIndex: 15446
{

	// Fields
	private UIBigEventLobbyEnterItemView m_View; // 0xC8
	private ulong m_StartTimeStamp; // 0xD0
	private ulong m_EndTimeStamp; // 0xD8
	private BigEventEntryDesc m_ViewData; // 0xE0
	private CustomEventEntryDesc m_ViewDataTemplate; // 0xE8
	private uint m_EntryId; // 0xF0
	private string m_StartTime; // 0xF8
	private string m_EndTime; // 0x100
	private string m_AwardIcon; // 0x108
	private string m_AwardBgCdn; // 0x110
	private bool m_IsPushShow; // 0x118
	private string m_GoPos; // 0x120
	private string m_SubGoPos; // 0x128
	private string m_WebUrl; // 0x130

	// Methods

	// RVA: 0x19CD828 Offset: 0x19CD828 VA: 0x19CD828
	public static ResourceID GetResourceID() { }

	// RVA: 0x19CD8CC Offset: 0x19CD8CC VA: 0x19CD8CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19CDB54 Offset: 0x19CDB54 VA: 0x19CDB54 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x19CDBB0 Offset: 0x19CDBB0 VA: 0x19CDBB0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19CDD40 Offset: 0x19CDD40 VA: 0x19CDD40 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x19CDD9C Offset: 0x19CDD9C VA: 0x19CDD9C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x19CE1E4 Offset: 0x19CE1E4 VA: 0x19CE1E4
	private void RefreshView() { }

	// RVA: 0x19CECB0 Offset: 0x19CECB0 VA: 0x19CECB0 Slot: 64
	protected virtual void OnGotoBtnClick() { }

	// RVA: 0x19CF248 Offset: 0x19CF248 VA: 0x19CF248
	private void OnNotifyCheckboxChange() { }

	// RVA: 0x19CF3AC Offset: 0x19CF3AC VA: 0x19CF3AC
	public void .ctor() { }

	// RVA: 0x19CF3B4 Offset: 0x19CF3B4 VA: 0x19CF3B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19CF3BC Offset: 0x19CF3BC VA: 0x19CF3BC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x19CF3C4 Offset: 0x19CF3C4 VA: 0x19CF3C4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19CF3CC Offset: 0x19CF3CC VA: 0x19CF3CC
	public void <>iFixBaseProxy_OnUIClose() { }
}
