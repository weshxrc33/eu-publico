// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBESubTypeNodeItemController : UIBaseController // TypeDefIndex: 13861
{

	// Fields
	private UIHudBESubTypeNodeItemView m_View; // 0xB0
	private bool m_IsExpand; // 0xB8
	private List<MAOFBECDGKJ> m_Children; // 0xC0
	public Action FunctionalBtnCallback; // 0xC8
	public PBEMPAAJHEH parent; // 0xD0
	public int RawDataCount; // 0xD8
	private bool m_IsFirstTimeInited; // 0xDC
	public string BlockSubType; // 0xE0
	private int m_CurrentInitIndexInDataList; // 0xE8
	private bool m_IsLastReposFail; // 0xEC
	private bool m_LastReposFailExpand; // 0xED

	// Properties
	public bool IsInitFinished { get; }
	public int CurrentInitIndexInDataList { get; set; }
	public bool IsExpand { get; }

	// Methods

	// RVA: 0x6C6AA44 Offset: 0x6C6AA44 VA: 0x6C6AA44
	public bool get_IsInitFinished() { }

	// RVA: 0x6C6AAA8 Offset: 0x6C6AAA8 VA: 0x6C6AAA8
	public int get_CurrentInitIndexInDataList() { }

	// RVA: 0x6C6AB00 Offset: 0x6C6AB00 VA: 0x6C6AB00
	public void set_CurrentInitIndexInDataList(int value) { }

	// RVA: 0x6C6AB60 Offset: 0x6C6AB60 VA: 0x6C6AB60
	public bool get_IsExpand() { }

	// RVA: 0x6C6ABB8 Offset: 0x6C6ABB8 VA: 0x6C6ABB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x6C6AC5C Offset: 0x6C6AC5C VA: 0x6C6AC5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6C6AFDC Offset: 0x6C6AFDC VA: 0x6C6AFDC
	public void AddItem(MAOFBECDGKJ block) { }

	// RVA: 0x6C6B140 Offset: 0x6C6B140 VA: 0x6C6B140
	public void RemoveItem(MAOFBECDGKJ block) { }

	// RVA: 0x6C6B1E0 Offset: 0x6C6B1E0 VA: 0x6C6B1E0
	public void ClearItems() { }

	// RVA: 0x6C6B288 Offset: 0x6C6B288 VA: 0x6C6B288
	public List<MAOFBECDGKJ> GetBlocks() { }

	// RVA: 0x6C6B2E0 Offset: 0x6C6B2E0 VA: 0x6C6B2E0
	private void OnArrowClick() { }

	// RVA: 0x6C6B80C Offset: 0x6C6B80C VA: 0x6C6B80C
	private void OnEnable() { }

	// RVA: 0x6C6B348 Offset: 0x6C6B348 VA: 0x6C6B348
	public void SetExpand(bool expand, bool forceInitBlocks = false) { }

	// RVA: 0x6C6BA00 Offset: 0x6C6BA00 VA: 0x6C6BA00
	public void ShowToturial(TutorialEventEnum tutorialEvent) { }

	// RVA: 0x6C6BCE4 Offset: 0x6C6BCE4 VA: 0x6C6BCE4
	public void SetName(string key) { }

	// RVA: 0x6C6BDA8 Offset: 0x6C6BDA8 VA: 0x6C6BDA8
	public string GetName() { }

	// RVA: 0x6C6BE10 Offset: 0x6C6BE10 VA: 0x6C6BE10
	public void SetFunctionalBtnCallback(Action callback) { }

	// RVA: 0x6C6B8C0 Offset: 0x6C6B8C0 VA: 0x6C6B8C0
	private void TopCurrentTab() { }

	// RVA: 0x6C6AEF0 Offset: 0x6C6AEF0 VA: 0x6C6AEF0
	private void RefreshFunctionalBtn() { }

	// RVA: 0x6C6BE80 Offset: 0x6C6BE80 VA: 0x6C6BE80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6C6BF38 Offset: 0x6C6BF38 VA: 0x6C6BF38
	private void <OnUIInit>b__17_0() { }

	// RVA: 0x6C6BF54 Offset: 0x6C6BF54 VA: 0x6C6BF54
	public void <>iFixBaseProxy_OnUIInit() { }
}
