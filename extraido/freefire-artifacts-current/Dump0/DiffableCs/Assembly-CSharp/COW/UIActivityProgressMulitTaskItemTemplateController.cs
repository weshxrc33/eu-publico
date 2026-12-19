// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityProgressMulitTaskItemTemplateController : UIActivityOperationCdnController, IUIScoreActivityTask, IUIActivityTask // TypeDefIndex: 15402
{

	// Fields
	[CompilerGenerated]
	private uint <TemplateGroupId>k__BackingField; // 0xAC
	private List<ClientActivityDesc> m_DescList; // 0xB0
	private UIActivityProgressMulitTaskItemTemplateView m_View; // 0xB8
	private UIModelActivity m_Model; // 0xC0
	private UIStandardItemMiniController m_ScoreItem; // 0xC8
	private EActivity.State m_State; // 0xD0
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0xD4
	private uint DelayCallID; // 0xD8
	private uint m_CountdownTickId; // 0xDC
	private bool m_Complete; // 0xE0
	private UIButton m_OperationBtn; // 0xE8
	private UIButton m_OperationBtn1; // 0xF0
	private UIButton m_OperationBtn2; // 0xF8
	private UIActivityOperationCdnController.OperationCdnGo m_Op; // 0x100
	private UIActivityOperationCdnController.OperationCdnGo m_Op1; // 0x178
	private UIActivityOperationCdnController.OperationCdnGo m_Op2; // 0x1F0
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x268

	// Properties
	public uint TemplateGroupId { get; set; }
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1982D40 Offset: 0x1982D40 VA: 0x1982D40
	public uint get_TemplateGroupId() { }

	[CompilerGenerated]
	// RVA: 0x1982D48 Offset: 0x1982D48 VA: 0x1982D48
	public void set_TemplateGroupId(uint value) { }

	// RVA: 0x1982D50 Offset: 0x1982D50 VA: 0x1982D50 Slot: 70
	public EActivity.State GetState() { }

	// RVA: 0x1982DA8 Offset: 0x1982DA8 VA: 0x1982DA8 Slot: 61
	public uint GetRewardActivityId() { }

	// RVA: 0x1980944 Offset: 0x1980944 VA: 0x1980944
	public Vector3 GetRewardPostion() { }

	// RVA: 0x1982F7C Offset: 0x1982F7C VA: 0x1982F7C Slot: 57
	public GameObject get_RootObject() { }

	// RVA: 0x1982FD8 Offset: 0x1982FD8 VA: 0x1982FD8 Slot: 60
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x1983030 Offset: 0x1983030 VA: 0x1983030 Slot: 59
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1983038 Offset: 0x1983038 VA: 0x1983038 Slot: 58
	public bool get_ShowModel() { }

	// RVA: 0x1983040 Offset: 0x1983040 VA: 0x1983040
	public static ResourceID GetResourceID() { }

	// RVA: 0x19830EC Offset: 0x19830EC VA: 0x19830EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19834A4 Offset: 0x19834A4 VA: 0x19834A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1983744 Offset: 0x1983744 VA: 0x1983744 Slot: 65
	public void PlayShowAnimation(int index) { }

	// RVA: 0x19838C8 Offset: 0x19838C8 VA: 0x19838C8 Slot: 64
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x1983B7C Offset: 0x1983B7C VA: 0x1983B7C
	private void BuildOperationCdnGos() { }

	// RVA: 0x1983E40 Offset: 0x1983E40 VA: 0x1983E40
	private void ApplyMissionBgCdn() { }

	[IDTag(0)]
	// RVA: 0x1984A68 Offset: 0x1984A68 VA: 0x1984A68 Slot: 66
	public void Reload() { }

	// RVA: 0x1984078 Offset: 0x1984078 VA: 0x1984078
	public void RefreshItemState() { }

	// RVA: 0x1984C24 Offset: 0x1984C24 VA: 0x1984C24
	private void ShowSubTaskOperations(bool showSecondTask) { }

	// RVA: 0x1984EB0 Offset: 0x1984EB0 VA: 0x1984EB0 Slot: 62
	public void ResetUI() { }

	// RVA: 0x1984F04 Offset: 0x1984F04 VA: 0x1984F04
	protected void OnOperate1() { }

	// RVA: 0x1985010 Offset: 0x1985010 VA: 0x1985010
	protected void OnOperate2() { }

	// RVA: 0x198511C Offset: 0x198511C VA: 0x198511C
	protected void OnOperate() { }

	// RVA: 0x1985324 Offset: 0x1985324 VA: 0x1985324 Slot: 69
	public void SetScrollView(UIScrollView scrollView) { }

	[IDTag(1)]
	// RVA: 0x1985420 Offset: 0x1985420 VA: 0x1985420 Slot: 56
	public void Reload(bool complete) { }

	// RVA: 0x1984AC0 Offset: 0x1984AC0 VA: 0x1984AC0
	private void StartCountdownTick(ulong startTime) { }

	// RVA: 0x1983690 Offset: 0x1983690 VA: 0x1983690
	private void StopCountdownTick() { }

	// RVA: 0x19854C0 Offset: 0x19854C0 VA: 0x19854C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19854C8 Offset: 0x19854C8 VA: 0x19854C8
	private void <PlayShowAnimation>b__33_0() { }

	// RVA: 0x19854F4 Offset: 0x19854F4 VA: 0x19854F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19854FC Offset: 0x19854FC VA: 0x19854FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 15401
{

	// Fields
	public ulong startTime; // 0x10
	public UIActivityProgressMulitTaskItemTemplateController <>4__this; // 0x18

	// Methods

	// RVA: 0x19854B8 Offset: 0x19854B8 VA: 0x19854B8
	public void .ctor() { }

	// RVA: 0x1985504 Offset: 0x1985504 VA: 0x1985504
	internal void <StartCountdownTick>b__0() { }
}
