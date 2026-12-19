// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChangeNameProfileController : UIChangeNameBaseController // TypeDefIndex: 16201
{

	// Fields
	private UIModelUser m_ModelUser; // 0x138
	private POAALEBDLMC m_UserData; // 0x140
	private RenameCostData m_CostData; // 0x148
	private bool m_RenameCardEnabled; // 0x150
	private bool m_HasRequestedRename; // 0x151

	// Methods

	// RVA: 0x1C83C2C Offset: 0x1C83C2C VA: 0x1C83C2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C83CD0 Offset: 0x1C83CD0 VA: 0x1C83CD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C844A8 Offset: 0x1C844A8 VA: 0x1C844A8 Slot: 14
	protected override void Awake() { }

	// RVA: 0x1C84540 Offset: 0x1C84540 VA: 0x1C84540 Slot: 80
	protected override void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x1C84630 Offset: 0x1C84630 VA: 0x1C84630 Slot: 81
	protected override bool CheckNicknameValid(string newName) { }

	// RVA: 0x1C848F4 Offset: 0x1C848F4 VA: 0x1C848F4
	private void OnDiamondBtnClick() { }

	// RVA: 0x1C84B94 Offset: 0x1C84B94 VA: 0x1C84B94
	private void OnCardBtnClick() { }

	// RVA: 0x1C83E9C Offset: 0x1C83E9C VA: 0x1C83E9C
	private void InitView() { }

	// RVA: 0x1C84DB0 Offset: 0x1C84DB0 VA: 0x1C84DB0
	private void RefreshInputNewName(string curName) { }

	// RVA: 0x1C84040 Offset: 0x1C84040 VA: 0x1C84040
	private void RefreshViewData() { }

	// RVA: 0x1C84EC0 Offset: 0x1C84EC0 VA: 0x1C84EC0 Slot: 82
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C8527C Offset: 0x1C8527C VA: 0x1C8527C Slot: 83
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C85318 Offset: 0x1C85318 VA: 0x1C85318
	public void .ctor() { }

	// RVA: 0x1C85320 Offset: 0x1C85320 VA: 0x1C85320
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C85328 Offset: 0x1C85328 VA: 0x1C85328
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x1C85330 Offset: 0x1C85330 VA: 0x1C85330
	public void <>iFixBaseProxy_RefreshBtnView(bool P0) { }

	// RVA: 0x1C85338 Offset: 0x1C85338 VA: 0x1C85338
	public bool <>iFixBaseProxy_CheckNicknameValid(string P0) { }

	// RVA: 0x1C85340 Offset: 0x1C85340 VA: 0x1C85340
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1C85348 Offset: 0x1C85348 VA: 0x1C85348
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16200
{

	// Fields
	public static readonly UIChangeNameProfileController.<>c <>9; // 0x0
	public static Predicate<Item> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x1C85350 Offset: 0x1C85350 VA: 0x1C85350
	private static void .cctor() { }

	// RVA: 0x1C853B4 Offset: 0x1C853B4 VA: 0x1C853B4
	public void .ctor() { }

	// RVA: 0x1C853BC Offset: 0x1C853BC VA: 0x1C853BC
	internal bool <RefreshViewData>b__14_0(Item item) { }
}
