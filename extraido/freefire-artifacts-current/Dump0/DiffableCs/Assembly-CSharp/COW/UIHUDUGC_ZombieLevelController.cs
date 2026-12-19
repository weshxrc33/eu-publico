// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_ZombieLevelController : UIHUDUGC_InternalHudController // TypeDefIndex: 22224
{

	// Fields
	private UIHUDUGC_ZombieLevelView m_View; // 0xC8
	private UGCZombieLevelHudRepItem m_ViewData; // 0xD0
	private List<UIHUDUGC_ZombieLevelItemController> m_ItemList; // 0xD8
	private bool m_LongPressed; // 0xE0
	private int m_SpeedUp; // 0xE4
	private int m_JumpUp; // 0xE8
	private List<InfectionZombieGrowUpData> m_DataList; // 0xF0
	private int levelOldValue; // 0xF8

	// Methods

	// RVA: 0x39C46CC Offset: 0x39C46CC VA: 0x39C46CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x39C4778 Offset: 0x39C4778 VA: 0x39C4778 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39C4CFC Offset: 0x39C4CFC VA: 0x39C4CFC Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x39C4ED8 Offset: 0x39C4ED8 VA: 0x39C4ED8 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x39C4F68 Offset: 0x39C4F68 VA: 0x39C4F68
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x39C51B0 Offset: 0x39C51B0 VA: 0x39C51B0
	private void SetTotalLevel(int cur) { }

	// RVA: 0x39C5678 Offset: 0x39C5678 VA: 0x39C5678
	private void SetCurrentLevel(int cur) { }

	// RVA: 0x39C5A88 Offset: 0x39C5A88 VA: 0x39C5A88
	private void Update() { }

	// RVA: 0x39C5CBC Offset: 0x39C5CBC VA: 0x39C5CBC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39C5D9C Offset: 0x39C5D9C VA: 0x39C5D9C
	private void <OnUIInit>b__8_0(bool press) { }

	// RVA: 0x39C5DA4 Offset: 0x39C5DA4 VA: 0x39C5DA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39C5DAC Offset: 0x39C5DAC VA: 0x39C5DAC
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x39C5DB4 Offset: 0x39C5DB4 VA: 0x39C5DB4
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 22223
{

	// Fields
	public int cur; // 0x10
	public int identity; // 0x14

	// Methods

	// RVA: 0x39C5A80 Offset: 0x39C5A80 VA: 0x39C5A80
	public void .ctor() { }

	// RVA: 0x39C5DBC Offset: 0x39C5DBC VA: 0x39C5DBC
	internal bool <SetCurrentLevel>b__0(InfectionZombieGrowUpData x) { }
}
