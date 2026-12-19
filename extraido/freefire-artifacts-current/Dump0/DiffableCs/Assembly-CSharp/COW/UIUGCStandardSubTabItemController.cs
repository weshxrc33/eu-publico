// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCStandardSubTabItemController : UIUGCStandardTabBaseItemController // TypeDefIndex: 23777
{

	// Fields
	private UIUGCStandardSubTabItemView m_View; // 0xC0
	public const string CLICK_ANIM_NAME = "UIStandardTabItemRemake_Click";
	public const string ENTER_ANIM_NAME = "UIFX_UGC_SubTab_Open";
	public const string DISAPPEAR_ANIM_NAME = "UIFX_UGC_SubTab_Close";
	private bool m_NeedToPlayAnim; // 0xC8
	private uint m_AfterAnimDelayCall; // 0xCC
	private int m_WidgetHeight; // 0xD0

	// Methods

	// RVA: 0x4101A64 Offset: 0x4101A64 VA: 0x4101A64
	public static ResourceID GetResourceID() { }

	// RVA: 0x4101B10 Offset: 0x4101B10 VA: 0x4101B10 Slot: 60
	public override int WidgetHeight() { }

	// RVA: 0x4101BA8 Offset: 0x4101BA8 VA: 0x4101BA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4101E34 Offset: 0x4101E34 VA: 0x4101E34
	public void SetViewData(UGCStandardTabItemViewData data) { }

	// RVA: 0x4102080 Offset: 0x4102080 VA: 0x4102080
	public void OnBtnClick() { }

	// RVA: 0x4102104 Offset: 0x4102104 VA: 0x4102104
	protected void PlayTabItemClickAnimation() { }

	// RVA: 0x41021D0 Offset: 0x41021D0 VA: 0x41021D0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4102288 Offset: 0x4102288 VA: 0x4102288
	private void Update() { }

	// RVA: 0x41023C4 Offset: 0x41023C4 VA: 0x41023C4 Slot: 58
	public override void Disappear() { }

	// RVA: 0x4102570 Offset: 0x4102570 VA: 0x4102570 Slot: 59
	public override void Appear() { }

	// RVA: 0x4102824 Offset: 0x4102824 VA: 0x4102824 Slot: 56
	public override void OnSelected() { }

	// RVA: 0x4102988 Offset: 0x4102988 VA: 0x4102988 Slot: 57
	public override void OnUnSelected() { }

	// RVA: 0x4102AE8 Offset: 0x4102AE8 VA: 0x4102AE8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4102BF8 Offset: 0x4102BF8 VA: 0x4102BF8
	private void <SetViewData>b__10_0() { }

	[CompilerGenerated]
	// RVA: 0x4102C2C Offset: 0x4102C2C VA: 0x4102C2C
	private void <Disappear>b__15_0() { }

	// RVA: 0x4102E78 Offset: 0x4102E78 VA: 0x4102E78
	public int <>iFixBaseProxy_WidgetHeight() { }

	// RVA: 0x4102F30 Offset: 0x4102F30 VA: 0x4102F30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4102F38 Offset: 0x4102F38 VA: 0x4102F38
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x4102F40 Offset: 0x4102F40 VA: 0x4102F40
	public void <>iFixBaseProxy_Disappear() { }

	// RVA: 0x4102FF8 Offset: 0x4102FF8 VA: 0x4102FF8
	public void <>iFixBaseProxy_Appear() { }

	// RVA: 0x41030B0 Offset: 0x41030B0 VA: 0x41030B0
	public void <>iFixBaseProxy_OnSelected() { }

	// RVA: 0x410310C Offset: 0x410310C VA: 0x410310C
	public void <>iFixBaseProxy_OnUnSelected() { }
}
