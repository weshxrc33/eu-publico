// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBigmapEventTimeNodeInfoController : UIBaseController // TypeDefIndex: 21144
{

	// Fields
	private UIHudBigmapEventTimeNodeInfoView m_View; // 0xB0
	private readonly List<UIHudBigmapEventTimeNodeItemController> m_Items; // 0xB8
	private readonly List<GameObject> m_ShrinkingNodes; // 0xC0
	private UIHudBigmapEventTimeNodeItemDetailController m_DetailController; // 0xC8
	private float m_MaxTime; // 0xD0
	private int m_ActiveItemCount; // 0xD4
	private const int REFRESH_FRAME_INTERVAL = 2;
	private int m_FramesUntilRefresh; // 0xD8
	private int m_LastGameTimeSeconds; // 0xDC

	// Methods

	// RVA: 0x340A84C Offset: 0x340A84C VA: 0x340A84C
	private void OnEnable() { }

	// RVA: 0x340A8B0 Offset: 0x340A8B0 VA: 0x340A8B0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x340A91C Offset: 0x340A91C VA: 0x340A91C
	public static ResourceID GetResourceID() { }

	// RVA: 0x340A9D0 Offset: 0x340A9D0 VA: 0x340A9D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x340ACBC Offset: 0x340ACBC VA: 0x340ACBC Slot: 40
	public override void Hide() { }

	// RVA: 0x340ADBC Offset: 0x340ADBC VA: 0x340ADBC
	public void SetViewData(int mapContainerWidth, bool showMapName = false) { }

	// RVA: 0x340B54C Offset: 0x340B54C VA: 0x340B54C
	private List<KeyValuePair<byte, uint>> CollectShrinkTimes() { }

	// RVA: 0x340BFCC Offset: 0x340BFCC VA: 0x340BFCC
	private void RefreshShrinkingNodes(List<KeyValuePair<byte, uint>> times, Vector3 progressStartPosition, Vector3 progressEndPosition) { }

	// RVA: 0x340B900 Offset: 0x340B900 VA: 0x340B900
	private void HideUnusedShrinkingNodes(int activeCount) { }

	// RVA: 0x340CAE0 Offset: 0x340CAE0 VA: 0x340CAE0
	private void Update() { }

	// RVA: 0x340B9D8 Offset: 0x340B9D8 VA: 0x340B9D8
	private void GetProgressPositions(float fallbackWidth, out Vector3 startPosition, out Vector3 endPosition) { }

	// RVA: 0x340CB8C Offset: 0x340CB8C VA: 0x340CB8C
	private void OnItemClick(BigmapEventTimeNodeClickContext context) { }

	// RVA: 0x340B344 Offset: 0x340B344 VA: 0x340B344
	private List<UIHudBigmapEventTimeNodeInfoController.EventTimeData> CollectEventTimes() { }

	// RVA: 0x340D1C8 Offset: 0x340D1C8 VA: 0x340D1C8
	private void AddEventTime(List<UIHudBigmapEventTimeNodeInfoController.EventTimeData> eventTimes, EUIHudBigmapEventTimeNodeType eventType, uint eventTime) { }

	// RVA: 0x340BBF8 Offset: 0x340BBF8 VA: 0x340BBF8
	private UIHudBigmapEventTimeNodeItemController GetItem(int index) { }

	// RVA: 0x340B794 Offset: 0x340B794 VA: 0x340B794
	private void HideUnusedItems(int activeCount) { }

	// RVA: 0x340C3B8 Offset: 0x340C3B8 VA: 0x340C3B8
	private void RefreshTimeProgress() { }

	// RVA: 0x340D618 Offset: 0x340D618 VA: 0x340D618
	public void .ctor() { }

	// RVA: 0x340D730 Offset: 0x340D730 VA: 0x340D730
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x340D738 Offset: 0x340D738 VA: 0x340D738
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x340D740 Offset: 0x340D740 VA: 0x340D740
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class EventTimeData // TypeDefIndex: 21142
{

	// Fields
	public EUIHudBigmapEventTimeNodeType EventType; // 0x10
	public uint OpenTime; // 0x14

	// Methods

	// RVA: 0x340D330 Offset: 0x340D330 VA: 0x340D330
	public void .ctor(EUIHudBigmapEventTimeNodeType eventType, uint openTime) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21143
{

	// Fields
	public static readonly UIHudBigmapEventTimeNodeInfoController.<>c <>9; // 0x0
	public static Comparison<KeyValuePair<byte, uint>> <>9__16_0; // 0x8

	// Methods

	// RVA: 0x340D748 Offset: 0x340D748 VA: 0x340D748
	private static void .cctor() { }

	// RVA: 0x340D7AC Offset: 0x340D7AC VA: 0x340D7AC
	public void .ctor() { }

	// RVA: 0x340D7B4 Offset: 0x340D7B4 VA: 0x340D7B4
	internal int <CollectShrinkTimes>b__16_0(KeyValuePair<byte, uint> a, KeyValuePair<byte, uint> b) { }
}
