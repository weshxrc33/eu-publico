// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TweenTipsManager : SingletonModule<TweenTipsManager> // TypeDefIndex: 19350
{

	// Fields
	private const int MAX_TIPS = 6;
	private const int BASE_DEPTH = 900;
	private List<UICommonTweenTipsController> m_CachedCtrls; // 0x18
	private int m_RunnigIndex; // 0x20
	private int m_EmptyIndex; // 0x24
	private int m_CurrentDepth; // 0x28
	public string ReturnToLobbyTips; // 0x30

	// Methods

	// RVA: 0x2B8400C Offset: 0x2B8400C VA: 0x2B8400C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x2B84068 Offset: 0x2B84068 VA: 0x2B84068 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x2B840C8 Offset: 0x2B840C8 VA: 0x2B840C8
	public void Clear() { }

	// RVA: 0x2B84348 Offset: 0x2B84348 VA: 0x2B84348
	private UICommonTweenTipsController GetEmptyTipsController(int depth = 900) { }

	// RVA: 0x2B84920 Offset: 0x2B84920 VA: 0x2B84920
	public void ShowTipsByKey(string key, float holdOnTime = 0, int depth = 900, object[] formatArgs, bool recordBroadcastLog = false) { }

	[IDTag(0)]
	// RVA: 0x2B84C08 Offset: 0x2B84C08 VA: 0x2B84C08
	public void ShowTips(string tips, float holdOnTime = 0, int depth = 900) { }

	// RVA: 0x2B84AC4 Offset: 0x2B84AC4 VA: 0x2B84AC4
	private void ShowTipsInternal(string tips, float holdOnTime, int depth, string broadcastKey) { }

	[IDTag(1)]
	// RVA: 0x2B84F24 Offset: 0x2B84F24 VA: 0x2B84F24
	public void ShowTips(BaseItemInfo itemInfo) { }

	[IDTag(2)]
	// RVA: 0x2B8518C Offset: 0x2B8518C VA: 0x2B8518C
	public void ShowTips(string text, List<ResourceID> iconResList) { }

	// RVA: 0x2B85420 Offset: 0x2B85420 VA: 0x2B85420
	public void UpdateRunningIndex() { }

	// RVA: 0x2B854A8 Offset: 0x2B854A8 VA: 0x2B854A8
	public void ShowReturnToLobbyTips() { }

	// RVA: 0x2B855C8 Offset: 0x2B855C8 VA: 0x2B855C8
	public void .ctor() { }
}
