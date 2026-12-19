// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisMapAreaItemController : UIBaseController // TypeDefIndex: 17966
{

	// Fields
	private UIHudMetropolisMapAreaItemView m_View; // 0xB0
	private bool m_ShowProgress; // 0xB8
	private UITimeLabelHelper m_TimeHelper; // 0xC0
	private UITimeLabelHelper m_DetailTimeHelper; // 0xC8
	private EOCMLAPAEPL m_Info; // 0xD0
	private bool m_IsSelected; // 0xD8

	// Properties
	public uint AreaID { get; }

	// Methods

	// RVA: 0x252B9F0 Offset: 0x252B9F0 VA: 0x252B9F0
	public uint get_AreaID() { }

	// RVA: 0x252E79C Offset: 0x252E79C VA: 0x252E79C
	public static ResourceID GetResourceID() { }

	// RVA: 0x252E848 Offset: 0x252E848 VA: 0x252E848 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x252BD04 Offset: 0x252BD04 VA: 0x252BD04
	public void SetAreaData(EOCMLAPAEPL info) { }

	// RVA: 0x252BF24 Offset: 0x252BF24 VA: 0x252BF24
	public void UpdateAreaState() { }

	// RVA: 0x252C4D4 Offset: 0x252C4D4 VA: 0x252C4D4
	public void UpdateAreaStateEndTime() { }

	// RVA: 0x252C888 Offset: 0x252C888 VA: 0x252C888
	public void UpdateAreaGame() { }

	// RVA: 0x252CC4C Offset: 0x252CC4C VA: 0x252CC4C
	public void SelectArea(bool select) { }

	// RVA: 0x252D07C Offset: 0x252D07C VA: 0x252D07C
	public void TrackArea(bool track) { }

	// RVA: 0x252ECAC Offset: 0x252ECAC VA: 0x252ECAC
	private void OnClickDetailBtn() { }

	// RVA: 0x252EDE0 Offset: 0x252EDE0 VA: 0x252EDE0
	private void OnClickTrackBtn() { }

	// RVA: 0x252EF58 Offset: 0x252EF58 VA: 0x252EF58
	public void Update() { }

	// RVA: 0x252F038 Offset: 0x252F038 VA: 0x252F038
	public void .ctor() { }

	// RVA: 0x252F0C0 Offset: 0x252F0C0 VA: 0x252F0C0
	public void <>iFixBaseProxy_OnUIInit() { }
}
