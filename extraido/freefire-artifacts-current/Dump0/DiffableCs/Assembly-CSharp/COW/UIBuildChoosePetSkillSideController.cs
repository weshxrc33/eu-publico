// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildChoosePetSkillSideController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19936
{

	// Fields
	private uint m_SkillNum; // 0xF0
	private int m_LastClickIndex; // 0xF4
	private bool m_IsFirstTimeOpen; // 0xF8
	private List<PetInfo> m_PetInfoList; // 0x100
	private UIBuildChoosePetSkillSideView m_View; // 0x108
	private UIModelPet m_ModelPet; // 0x110
	private UIModelLoadout m_ModelLoadout; // 0x118
	private bool m_IsCSBPMode; // 0x120
	private const float CSBP_TOP_OFFSET = 42;
	private const float CSBP_BOTTOM_OFFSET = 36;
	private const float CSBP_ARROW_EXTRA_OFFSET = 5;
	private const float CSBP_CLIPREGION_EXTRA_HEIGHT = 5;
	private const float CSBP_CLIPREGION_CENTER_OFFSET = 2.5;
	private Vector3 m_OriginalScrollViewPosition; // 0x124
	private Vector3 m_OriginalPetSkillListPosition; // 0x130
	private Vector3 m_OriginalRightArrowButtonPosition; // 0x13C
	private Vector3 m_OriginalBgPosition; // 0x148
	private Vector3 m_OriginalBgScale; // 0x154
	private Vector3 m_OriginalBgColliderCenter; // 0x160
	private Vector3 m_OriginalBgColliderSize; // 0x16C
	private Vector4 m_OriginalClipRegion; // 0x178

	// Properties
	public bool IsCSBPMode { get; set; }

	// Methods

	// RVA: 0x2E53708 Offset: 0x2E53708 VA: 0x2E53708
	public bool get_IsCSBPMode() { }

	// RVA: 0x2E53768 Offset: 0x2E53768 VA: 0x2E53768
	public void set_IsCSBPMode(bool value) { }

	// RVA: 0x2E537D0 Offset: 0x2E537D0 VA: 0x2E537D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E53DBC Offset: 0x2E53DBC VA: 0x2E53DBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E53E68 Offset: 0x2E53E68 VA: 0x2E53E68 Slot: 14
	protected override void Awake() { }

	// RVA: 0x2E53ED8 Offset: 0x2E53ED8 VA: 0x2E53ED8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2E53F80 Offset: 0x2E53F80 VA: 0x2E53F80 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x2E53FE8 Offset: 0x2E53FE8 VA: 0x2E53FE8
	private void BuildCloseSide() { }

	// RVA: 0x2E53C88 Offset: 0x2E53C88 VA: 0x2E53C88
	private void InitPetSkillTemplate() { }

	// RVA: 0x2E540B8 Offset: 0x2E540B8 VA: 0x2E540B8
	private void GetSkillList() { }

	// RVA: 0x2E544B0 Offset: 0x2E544B0 VA: 0x2E544B0
	private void PetInfoListRefresh(List<PetInfo> petInfoList, bool flag = false) { }

	// RVA: 0x2E548B8 Offset: 0x2E548B8 VA: 0x2E548B8
	private void Refresh() { }

	// RVA: 0x2E54AC0 Offset: 0x2E54AC0 VA: 0x2E54AC0
	public void RefreshListDataNotScroll() { }

	// RVA: 0x2E54920 Offset: 0x2E54920 VA: 0x2E54920
	public void SetData() { }

	// RVA: 0x2E54A28 Offset: 0x2E54A28 VA: 0x2E54A28
	public void ScrollToItem() { }

	// RVA: 0x2E5591C Offset: 0x2E5591C VA: 0x2E5591C
	public void SetClickIndex(int index) { }

	// RVA: 0x2E55984 Offset: 0x2E55984 VA: 0x2E55984 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E55AAC Offset: 0x2E55AAC VA: 0x2E55AAC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	[IteratorStateMachine]
	// RVA: 0x2E54F78 Offset: 0x2E54F78 VA: 0x2E54F78
	private IEnumerator DisableDragUntilAnimationComplete() { }

	// RVA: 0x2E55028 Offset: 0x2E55028 VA: 0x2E55028
	private void ApplyCSBPLayout() { }

	// RVA: 0x2E55B64 Offset: 0x2E55B64 VA: 0x2E55B64
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2E55D00 Offset: 0x2E55D00 VA: 0x2E55D00
	private UITable2.IUITable2Item <InitPetSkillTemplate>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x2E55EFC Offset: 0x2E55EFC VA: 0x2E55EFC
	private UITable2.IUITable2Item <InitPetSkillTemplate>b__31_1() { }

	[CompilerGenerated]
	// RVA: 0x2E56004 Offset: 0x2E56004 VA: 0x2E56004
	private bool <GetSkillList>b__32_0(PetInfo a) { }

	// RVA: 0x2E56070 Offset: 0x2E56070 VA: 0x2E56070
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E56078 Offset: 0x2E56078 VA: 0x2E56078
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x2E56080 Offset: 0x2E56080 VA: 0x2E56080
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2E56088 Offset: 0x2E56088 VA: 0x2E56088
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SkillTemplateType // TypeDefIndex: 19934
{

	// Fields
	public int value__; // 0x0
	public const UIBuildChoosePetSkillSideController.SkillTemplateType SkillItem = 0;
	public const UIBuildChoosePetSkillSideController.SkillTemplateType SplitLine = 1;
	public const UIBuildChoosePetSkillSideController.SkillTemplateType ActiveEquipped = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DisableDragUntilAnimationComplete>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19935
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBuildChoosePetSkillSideController <>4__this; // 0x20
	private UIScrollView <scrollView>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2E55B38 Offset: 0x2E55B38 VA: 0x2E55B38
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2E56090 Offset: 0x2E56090 VA: 0x2E56090 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2E56094 Offset: 0x2E56094 VA: 0x2E56094 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2E562E8 Offset: 0x2E562E8 VA: 0x2E562E8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2E562F0 Offset: 0x2E562F0 VA: 0x2E562F0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2E56330 Offset: 0x2E56330 VA: 0x2E56330 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
