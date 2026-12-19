// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicPVS
public class DynamicPVSManager : MonoSingleton<DynamicPVSManager> // TypeDefIndex: 32171
{

	// Fields
	public static uint InvalidTicket; // 0x0
	private const string BINARY_VERSION = "version";
	private const string BINARY_AREA_BOUNDS = "-1";
	private Deserializer m_Deserializer; // 0x20
	private Indexer m_Indexer; // 0x28
	private SerializeData m_SerializeData; // 0x30
	private Transform m_Target; // 0x38
	private Dictionary<int, Bounds> m_AreaBounds; // 0x40
	private Vector3 m_LastTargetPos; // 0x48
	private int m_CurAreaID; // 0x54
	private Queue<DynamicPVSEventHandler> m_HandlerPool; // 0x58
	private Dictionary<uint, DynamicPVSEventHandler> m_Handlers; // 0x60
	private uint m_InternalTicket; // 0x68

	// Methods

	// RVA: 0x5538378 Offset: 0x5538378 VA: 0x5538378
	public static bool EnablePVS(string sceneName) { }

	// RVA: 0x55384B8 Offset: 0x55384B8 VA: 0x55384B8
	public bool InitData(string sceneName) { }

	// RVA: 0x5538AFC Offset: 0x5538AFC VA: 0x5538AFC
	public void Clear() { }

	// RVA: 0x5538B6C Offset: 0x5538B6C VA: 0x5538B6C Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x5538748 Offset: 0x5538748 VA: 0x5538748
	private bool InitVersion() { }

	// RVA: 0x5538864 Offset: 0x5538864 VA: 0x5538864
	private bool InitAreaBounds() { }

	// RVA: 0x5538C38 Offset: 0x5538C38 VA: 0x5538C38
	public void SetTarget(Transform target) { }

	// RVA: 0x5538CA0 Offset: 0x5538CA0 VA: 0x5538CA0
	public DynamicPVSEventHandler GetHandlerFromPool() { }

	// RVA: 0x5538DD0 Offset: 0x5538DD0 VA: 0x5538DD0
	public void ReturnHandlerToPool(DynamicPVSEventHandler handler) { }

	// RVA: 0x5538ED0 Offset: 0x5538ED0 VA: 0x5538ED0
	public uint Register(Transform root, Action<bool> callBack, Vector3 size, DynamicPVSType type = 0, float ignoreGroundHeight = 0, float boundsCenterOffset = 0) { }

	// RVA: 0x55391F0 Offset: 0x55391F0 VA: 0x55391F0
	public void UnRegister(uint ticket) { }

	// RVA: 0x553932C Offset: 0x553932C VA: 0x553932C
	private bool CheakAreas() { }

	// RVA: 0x5539700 Offset: 0x5539700 VA: 0x5539700
	private void OnLoadAreaDataFinish(byte[] bytes) { }

	// RVA: 0x5539790 Offset: 0x5539790 VA: 0x5539790
	private void Update() { }

	// RVA: 0x553A21C Offset: 0x553A21C VA: 0x553A21C
	public void .ctor() { }

	// RVA: 0x553A284 Offset: 0x553A284 VA: 0x553A284
	public void <>iFixBaseProxy_OnDestroy() { }
}
