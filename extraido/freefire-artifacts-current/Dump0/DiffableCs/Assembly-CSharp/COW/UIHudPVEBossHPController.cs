// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPVEBossHPController : UIBaseController // TypeDefIndex: 18376
{

	// Fields
	private const int CONST_HPMaxLayerNum = 5;
	private int m_CurHPLayerIndex; // 0xAC
	private UIHudPVEBossHPView m_View; // 0xB0

	// Methods

	// RVA: 0x2748F4C Offset: 0x2748F4C VA: 0x2748F4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2748FF8 Offset: 0x2748FF8 VA: 0x2748FF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27493E4 Offset: 0x27493E4 VA: 0x27493E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2749690 Offset: 0x2749690 VA: 0x2749690
	private void OnBossSpawn(bool flag) { }

	// RVA: 0x2749728 Offset: 0x2749728 VA: 0x2749728
	private void OnBossDead(ulong value) { }

	// RVA: 0x27497C0 Offset: 0x27497C0 VA: 0x27497C0
	private void OnBossHPChanged(UiPveBossHpChangedContext ctx) { }

	// RVA: 0x2749944 Offset: 0x2749944 VA: 0x2749944
	private void CheckHPLayerChange(int preLayerIndex, int curLayerIndex) { }

	// RVA: 0x2749B60 Offset: 0x2749B60 VA: 0x2749B60
	private void OnBossColorChanged(bool isSpecialPhase) { }

	// RVA: 0x2749BC4 Offset: 0x2749BC4 VA: 0x2749BC4
	public void .ctor() { }

	// RVA: 0x2749C5C Offset: 0x2749C5C VA: 0x2749C5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2749C64 Offset: 0x2749C64 VA: 0x2749C64
	public void <>iFixBaseProxy_OnUIDestory() { }
}
