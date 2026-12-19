// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWeaponExpItemController : UIBaseController // TypeDefIndex: 23817
{

	// Fields
	protected UIWeaponExpItemView m_View; // 0xB0
	protected WeaponExpUpdateInfo m_Info; // 0xB8
	private CHJDJHMPOJG m_ItemData; // 0xC0
	private UIModelWeaponProficiency m_ModelWeaponExp; // 0xC8
	protected uint m_DelayCallId; // 0xD0
	protected const float ShowProgressDelayTime = 0.85;
	protected bool m_OnlyShowMax; // 0xD4
	protected uint m_NowExp; // 0xD8
	protected uint m_TargetExp; // 0xDC
	protected float m_NowProgressBarValue; // 0xE0
	protected float m_TargetProgressBarValue; // 0xE4
	protected bool m_IsUpdateProgress; // 0xE8
	private readonly List<string> m_LevelIconList; // 0xF0

	// Methods

	// RVA: 0x4120284 Offset: 0x4120284 VA: 0x4120284
	public static ResourceID GetResourceID() { }

	// RVA: 0x4120330 Offset: 0x4120330 VA: 0x4120330 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4120600 Offset: 0x4120600 VA: 0x4120600 Slot: 56
	public virtual void SetWeaponExpData(WeaponExpUpdateInfo info) { }

	// RVA: 0x4120D7C Offset: 0x4120D7C VA: 0x4120D7C Slot: 57
	protected virtual void UpdateIcon(int level) { }

	// RVA: 0x4120E9C Offset: 0x4120E9C VA: 0x4120E9C
	protected void UpdateGoPosBtn() { }

	// RVA: 0x4120F50 Offset: 0x4120F50 VA: 0x4120F50 Slot: 58
	protected virtual void OnGoPosBtnCLick() { }

	// RVA: 0x41210C0 Offset: 0x41210C0 VA: 0x41210C0 Slot: 59
	public virtual void ShowUpdateProgress() { }

	[IDTag(1)]
	// RVA: 0x4120B74 Offset: 0x4120B74 VA: 0x4120B74
	public float CalcProgressBarValue(float target, WeaponExpLevelDesc levelDesc) { }

	[IDTag(0)]
	// RVA: 0x4121258 Offset: 0x4121258 VA: 0x4121258
	public float CalcProgressBarValue(float target, uint downer_bound, uint upper_bound) { }

	// RVA: 0x411FEEC Offset: 0x411FEEC VA: 0x411FEEC
	public void DisableVFX() { }

	// RVA: 0x41212F8 Offset: 0x41212F8 VA: 0x41212F8
	private void Update() { }

	// RVA: 0x4121574 Offset: 0x4121574 VA: 0x4121574
	private void UpdateWeaponExpV1() { }

	// RVA: 0x4121390 Offset: 0x4121390 VA: 0x4121390
	private void UpdateWeaponExpV2() { }

	// RVA: 0x4120C1C Offset: 0x4120C1C VA: 0x4120C1C
	protected void ShowMax() { }

	// RVA: 0x4121894 Offset: 0x4121894 VA: 0x4121894
	private void UpdateRankLabel() { }

	// RVA: 0x411FB10 Offset: 0x411FB10 VA: 0x411FB10
	public void SetOnlyShowMax() { }

	// RVA: 0x4121A30 Offset: 0x4121A30 VA: 0x4121A30 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4121AF8 Offset: 0x4121AF8 VA: 0x4121AF8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4121E60 Offset: 0x4121E60 VA: 0x4121E60
	private void <ShowUpdateProgress>b__19_0() { }

	// RVA: 0x4121E6C Offset: 0x4121E6C VA: 0x4121E6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4121E74 Offset: 0x4121E74 VA: 0x4121E74
	public void <>iFixBaseProxy_OnUIDestory() { }
}
