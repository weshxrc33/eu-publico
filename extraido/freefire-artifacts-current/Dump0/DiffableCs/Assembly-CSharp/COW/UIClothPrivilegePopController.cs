// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClothPrivilegePopController : UIPopupWindowController // TypeDefIndex: 20158
{

	// Fields
	private UIClothPrivilegePopView m_View; // 0xF0
	private int BottomBorder; // 0xF8
	private int RightBorder; // 0xFC
	private uint m_ItemId; // 0x100
	private List<UIClothPrivilegeController> m_UIClothPrivilegeControllers; // 0x108
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x110

	// Methods

	// RVA: 0x2F6CAD8 Offset: 0x2F6CAD8 VA: 0x2F6CAD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F6CB84 Offset: 0x2F6CB84 VA: 0x2F6CB84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F6CD94 Offset: 0x2F6CD94 VA: 0x2F6CD94 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2F6CEE8 Offset: 0x2F6CEE8 VA: 0x2F6CEE8
	public void SetData(Vector3 pos, uint Id) { }

	// RVA: 0x2F6D5FC Offset: 0x2F6D5FC VA: 0x2F6D5FC
	private void SetPos(Vector3 target, int height, bool inCollectionTrial = false) { }

	// RVA: 0x2F6E06C Offset: 0x2F6E06C VA: 0x2F6E06C
	public void SetDataCloth(Vector3 pos, uint itemId) { }

	// RVA: 0x2F6F2F8 Offset: 0x2F6F2F8 VA: 0x2F6F2F8
	public void SetDataBundle(Vector3 pos, List<uint> id_list) { }

	// RVA: 0x2F706BC Offset: 0x2F706BC VA: 0x2F706BC
	public void SetDataEmote(Vector3 pos, uint Id) { }

	// RVA: 0x2F6F0E0 Offset: 0x2F6F0E0 VA: 0x2F6F0E0
	public int CalcBgHeigh() { }

	// RVA: 0x2F70B24 Offset: 0x2F70B24 VA: 0x2F70B24
	public void SetDataFlight(Vector3 pos, uint Id) { }

	// RVA: 0x2F71204 Offset: 0x2F71204 VA: 0x2F71204
	public void SetDataTransform(Vector3 pos, uint Id) { }

	// RVA: 0x2F71790 Offset: 0x2F71790 VA: 0x2F71790
	private void AddTransformKillTriggerPrivileges(uint itemId) { }

	// RVA: 0x2F71D58 Offset: 0x2F71D58 VA: 0x2F71D58
	public void SetDataSuperEmote(Vector3 pos, uint Id) { }

	// RVA: 0x2F72168 Offset: 0x2F72168 VA: 0x2F72168
	public void SetDataFinishMove(Vector3 pos, uint Id) { }

	// RVA: 0x2F72524 Offset: 0x2F72524 VA: 0x2F72524
	public void SetDataGroupAnim(Vector3 pos, uint Id) { }

	// RVA: 0x2F72988 Offset: 0x2F72988 VA: 0x2F72988
	public void SetDataBackpack(Vector3 pos, uint Id) { }

	// RVA: 0x2F730C8 Offset: 0x2F730C8 VA: 0x2F730C8
	public void SetDataByList(Vector3 pos, uint Id, List<ResourceID> iconList, List<string> descList, bool inCollectionTrial = false) { }

	// RVA: 0x2F73468 Offset: 0x2F73468 VA: 0x2F73468
	public void DisableGoToPrivilegePreviewBtn() { }

	// RVA: 0x2F734DC Offset: 0x2F734DC VA: 0x2F734DC
	private void OnGoToPrivilegeBtnClick() { }

	// RVA: 0x2F736D8 Offset: 0x2F736D8 VA: 0x2F736D8
	public void .ctor() { }

	// RVA: 0x2F7376C Offset: 0x2F7376C VA: 0x2F7376C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F73774 Offset: 0x2F73774 VA: 0x2F73774
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20157
{

	// Fields
	public static readonly UIClothPrivilegePopController.<>c <>9; // 0x0
	public static Predicate<EventClothEffectsData> <>9__11_0; // 0x8
	public static Predicate<EventClothEffectsData> <>9__12_0; // 0x10

	// Methods

	// RVA: 0x2F7377C Offset: 0x2F7377C VA: 0x2F7377C
	private static void .cctor() { }

	// RVA: 0x2F737E0 Offset: 0x2F737E0 VA: 0x2F737E0
	public void .ctor() { }

	// RVA: 0x2F737E8 Offset: 0x2F737E8 VA: 0x2F737E8
	internal bool <SetDataCloth>b__11_0(EventClothEffectsData effect) { }

	// RVA: 0x2F73808 Offset: 0x2F73808 VA: 0x2F73808
	internal bool <SetDataBundle>b__12_0(EventClothEffectsData effect) { }
}
