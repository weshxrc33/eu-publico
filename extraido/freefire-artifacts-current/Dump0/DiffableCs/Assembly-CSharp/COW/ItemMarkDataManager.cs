// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ItemMarkDataManager : SingletonModule<ItemMarkDataManager> // TypeDefIndex: 11602
{

	// Fields
	private Dictionary<uint, InGameAccumulationCD> m_GradientCdDic; // 0x18
	private Dictionary<string, InGameItemMarkData> m_ItemMarkDataDic; // 0x20
	private List<int> m_ImportantMarkObjectTypes; // 0x28
	private CSVAsyncDataMap<uint, ItemMarkPointUIStyleData> m_ItemMarkPointUIStyleDataMap; // 0x30
	public float[] BtnClickEndCheckMoment; // 0x38
	public float[] BtnClickLastClickTimes; // 0x40
	public float[] BtnClickNowCd; // 0x48
	public List<float>[] m_BtnTypeClickTimesLists; // 0x50

	// Methods

	// RVA: 0x4B454CC Offset: 0x4B454CC VA: 0x4B454CC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4B461A4 Offset: 0x4B461A4 VA: 0x4B461A4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4B463B4 Offset: 0x4B463B4 VA: 0x4B463B4
	public ItemMarkPointUIStyleData GetItemMarkPointUIStyleData(uint id) { }

	// RVA: 0x4B46478 Offset: 0x4B46478 VA: 0x4B46478
	public InGameAccumulationCD FindGradientCdDataByBtnType(uint btnType) { }

	// RVA: 0x4B4653C Offset: 0x4B4653C VA: 0x4B4653C
	public InGameItemMarkData FindItemMarkDataByType(string type) { }

	// RVA: 0x4B45D34 Offset: 0x4B45D34 VA: 0x4B45D34
	private void BuildImportantMarkObjectTypes() { }

	// RVA: 0x4B4661C Offset: 0x4B4661C VA: 0x4B4661C
	public List<int> GetImportantMarkObjectTypes() { }

	// RVA: 0x4B4629C Offset: 0x4B4629C VA: 0x4B4629C
	public void ResetBtnClickTime() { }

	// RVA: 0x4B46674 Offset: 0x4B46674 VA: 0x4B46674
	public float GetBtnLastClickTime(ItemMarkDataManager.EBtnType btnType) { }

	[IDTag(0)]
	// RVA: 0x4B466F0 Offset: 0x4B466F0 VA: 0x4B466F0
	public bool BtnNotInCD(ItemMarkDataManager.EBtnType type) { }

	[IDTag(1)]
	// RVA: 0x4B46824 Offset: 0x4B46824 VA: 0x4B46824
	public bool BtnNotInCD(ItemMarkDataManager.EBtnType type, out float time) { }

	// RVA: 0x4B4696C Offset: 0x4B4696C VA: 0x4B4696C
	public float BtnClickToResetCD(ItemMarkDataManager.EBtnType type) { }

	// RVA: 0x4B46D6C Offset: 0x4B46D6C VA: 0x4B46D6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBtnType // TypeDefIndex: 11601
{

	// Fields
	public int value__; // 0x0
	public const ItemMarkDataManager.EBtnType MarkPinBtn = 1;
	public const ItemMarkDataManager.EBtnType MarkBigMap = 2;
	public const ItemMarkDataManager.EBtnType QuickMessageBtn = 3;
	public const ItemMarkDataManager.EBtnType AutoEnemyMarkByResponseChatBtn = 4;
	public const ItemMarkDataManager.EBtnType RoutePlanningMark = 5;
	public const ItemMarkDataManager.EBtnType MarkQuickChat = 6;
	public const ItemMarkDataManager.EBtnType ObserverQuickMessageBtn = 7;
	public const ItemMarkDataManager.EBtnType Upper = 8;
}
