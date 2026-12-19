// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class WorkShopLevelExpDataManager : SingletonModule<WorkShopLevelExpDataManager> // TypeDefIndex: 27543
{

	// Fields
	private List<WorkShopLevelExp> m_WorkShopLevelExpList; // 0x18
	private uint m_MaxLevel; // 0x20

	// Methods

	// RVA: 0x4E472DC Offset: 0x4E472DC VA: 0x4E472DC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E47520 Offset: 0x4E47520 VA: 0x4E47520
	public void ApplyServerData(List<WorkshopLevelExpDesc> res) { }

	// RVA: 0x4E47CC4 Offset: 0x4E47CC4 VA: 0x4E47CC4
	public List<WorkShopLevelExp> GetWorkShopLevelExpList() { }

	// RVA: 0x4E47D24 Offset: 0x4E47D24 VA: 0x4E47D24 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E47DD0 Offset: 0x4E47DD0 VA: 0x4E47DD0
	public bool CheckLevelIsMax(uint exp) { }

	// RVA: 0x4E47FE0 Offset: 0x4E47FE0 VA: 0x4E47FE0
	public WorkShopLevelExp GetDataByLevel(uint level) { }

	// RVA: 0x4E48184 Offset: 0x4E48184 VA: 0x4E48184
	public void GetLevelByExp(uint exp, out uint level1, out uint nextexp) { }

	// RVA: 0x4E48338 Offset: 0x4E48338 VA: 0x4E48338
	public WorkShopLevelExp GetMaxLevelData() { }

	// RVA: 0x4E4733C Offset: 0x4E4733C VA: 0x4E4733C
	private void LoadLocalData() { }

	// RVA: 0x4E48394 Offset: 0x4E48394 VA: 0x4E48394
	private int CompareLevelExp(WorkShopLevelExp a, WorkShopLevelExp b) { }

	// RVA: 0x4E47BA4 Offset: 0x4E47BA4 VA: 0x4E47BA4
	private void RebuildLevelCache() { }

	// RVA: 0x4E47900 Offset: 0x4E47900 VA: 0x4E47900
	private void ApplyDisplayData(WorkShopLevelExp data, WorkshopLevelExpDesc desc) { }

	// RVA: 0x4E47A5C Offset: 0x4E47A5C VA: 0x4E47A5C
	private void ApplyAwards(WorkShopLevelExp data, List<ExchangedAward> awards) { }

	// RVA: 0x4E4843C Offset: 0x4E4843C VA: 0x4E4843C
	private void ApplyAward(WorkShopLevelExp data, int index, ExchangedAward award) { }

	// RVA: 0x4E48538 Offset: 0x4E48538 VA: 0x4E48538
	public void .ctor() { }
}
