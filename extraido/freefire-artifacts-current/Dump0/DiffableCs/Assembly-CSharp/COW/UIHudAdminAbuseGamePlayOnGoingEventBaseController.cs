// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIHudAdminAbuseGamePlayOnGoingEventBaseController : UIBaseController // TypeDefIndex: 15736
{

	// Fields
	[CompilerGenerated]
	private int <Index>k__BackingField; // 0xAC
	[CompilerGenerated]
	private NFOCKODELJE <Data>k__BackingField; // 0xB0
	private int m_LastRemainingSeconds; // 0xB8
	private readonly List<UIStandardItemMiniController> m_RewardItems; // 0xC0
	[CompilerGenerated]
	private bool <IsItemVisible>k__BackingField; // 0xC8

	// Properties
	public int Index { get; set; }
	public NFOCKODELJE Data { get; set; }
	protected abstract UILabel CountDownLabel { get; }
	public bool IsItemVisible { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1A90A94 Offset: 0x1A90A94 VA: 0x1A90A94
	public int get_Index() { }

	[CompilerGenerated]
	// RVA: 0x1A90A9C Offset: 0x1A90A9C VA: 0x1A90A9C
	public void set_Index(int value) { }

	[CompilerGenerated]
	// RVA: 0x1A90AA4 Offset: 0x1A90AA4 VA: 0x1A90AA4
	public NFOCKODELJE get_Data() { }

	[CompilerGenerated]
	// RVA: 0x1A90AAC Offset: 0x1A90AAC VA: 0x1A90AAC
	private void set_Data(NFOCKODELJE value) { }

	//  Slot: 56
	protected abstract UILabel get_CountDownLabel();

	[CompilerGenerated]
	// RVA: 0x1A90AB4 Offset: 0x1A90AB4 VA: 0x1A90AB4
	public bool get_IsItemVisible() { }

	[CompilerGenerated]
	// RVA: 0x1A90ABC Offset: 0x1A90ABC VA: 0x1A90ABC
	private void set_IsItemVisible(bool value) { }

	// RVA: 0x1A8C620 Offset: 0x1A8C620 VA: 0x1A8C620
	public void SetVisible(bool visible) { }

	// RVA: 0x1A90AC4 Offset: 0x1A90AC4 VA: 0x1A90AC4 Slot: 57
	public virtual void RefreshData(object data) { }

	// RVA: 0x1A8CA74 Offset: 0x1A8CA74 VA: 0x1A8CA74
	public bool RefreshCountDown(float serverTime) { }

	// RVA: 0x1A90BD4 Offset: 0x1A90BD4 VA: 0x1A90BD4
	protected void RefreshRewards(COGOBFBPKKN data, UIGrid container) { }

	// RVA: 0x1A91390 Offset: 0x1A91390 VA: 0x1A91390 Slot: 58
	public virtual void OnItemCentered() { }

	// RVA: 0x1A913E4 Offset: 0x1A913E4 VA: 0x1A913E4 Slot: 59
	protected virtual void OnItemShow() { }

	// RVA: 0x1A91438 Offset: 0x1A91438 VA: 0x1A91438 Slot: 60
	protected virtual void OnItemHide() { }

	// RVA: 0x1A9148C Offset: 0x1A9148C VA: 0x1A9148C
	protected void .ctor() { }
}
