// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudWolfHPController : UIHudNameBaseController // TypeDefIndex: 22315
{

	// Fields
	private UIHudWolfHPView m_View; // 0x108
	private HMGPJFPFGNN m_BindAIID; // 0x110
	private NetworkAIPawn m_BindAI; // 0x128
	private float m_Counter; // 0x130
	private int m_LastDisplayedHP; // 0x134

	// Methods

	// RVA: 0x3A307A8 Offset: 0x3A307A8 VA: 0x3A307A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A3085C Offset: 0x3A3085C VA: 0x3A3085C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A30B34 Offset: 0x3A30B34 VA: 0x3A30B34 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x3A30B94 Offset: 0x3A30B94 VA: 0x3A30B94 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x3A30BF4 Offset: 0x3A30BF4 VA: 0x3A30BF4 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x3A30DA4 Offset: 0x3A30DA4 VA: 0x3A30DA4
	public void BindAI(HMGPJFPFGNN aiId) { }

	// RVA: 0x3A30EC8 Offset: 0x3A30EC8 VA: 0x3A30EC8
	public void UnbindAI() { }

	// RVA: 0x3A31018 Offset: 0x3A31018 VA: 0x3A31018
	public void OnHpChanged(int oldHP, int curHP, int maxHP) { }

	// RVA: 0x3A313A8 Offset: 0x3A313A8 VA: 0x3A313A8
	public void RefreshShowTime() { }

	// RVA: 0x3A31464 Offset: 0x3A31464 VA: 0x3A31464
	private void Update() { }

	// RVA: 0x3A315A4 Offset: 0x3A315A4 VA: 0x3A315A4
	private void TrySyncDeadWolfHp() { }

	// RVA: 0x3A31790 Offset: 0x3A31790 VA: 0x3A31790
	private void SyncHpFromBindAI() { }

	// RVA: 0x3A309F0 Offset: 0x3A309F0 VA: 0x3A309F0
	private void SetHpBarFill(float fillAmount) { }

	// RVA: 0x3A3132C Offset: 0x3A3132C VA: 0x3A3132C
	private void ClearAndHideHpBar() { }

	// RVA: 0x3A31A30 Offset: 0x3A31A30 VA: 0x3A31A30
	public void .ctor() { }

	// RVA: 0x3A31AB4 Offset: 0x3A31AB4 VA: 0x3A31AB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A31ABC Offset: 0x3A31ABC VA: 0x3A31ABC
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x3A31AC4 Offset: 0x3A31AC4 VA: 0x3A31AC4
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x3A31ACC Offset: 0x3A31ACC VA: 0x3A31ACC
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
