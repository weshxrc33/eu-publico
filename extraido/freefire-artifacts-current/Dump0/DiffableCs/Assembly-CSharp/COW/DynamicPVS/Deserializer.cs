// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicPVS
public class Deserializer // TypeDefIndex: 32170
{

	// Fields
	private MemoryStream m_MemoryStream; // 0x10
	private BinaryReader m_BinaryReader; // 0x18
	private SerializeData m_SerializeData; // 0x20
	private string m_SceneName; // 0x28
	private const int k_CachePoolSize = 1;
	private Queue<KeyValuePair<int, ResourceID>> m_ResIDCache; // 0x30
	private Queue<KeyValuePair<ResourceID, byte[]>> m_BinaryCache; // 0x38
	private uint m_AsyncLoadingTicket; // 0x40
	private ResourceID m_AsyncLoadResID; // 0x44
	private Action<byte[]> m_AsyncLoadCallBack; // 0x48

	// Methods

	// RVA: 0x5536A60 Offset: 0x5536A60 VA: 0x5536A60
	public void Init(string sceneName) { }

	// RVA: 0x5536AD8 Offset: 0x5536AD8 VA: 0x5536AD8
	public void Clear() { }

	// RVA: 0x5536E80 Offset: 0x5536E80 VA: 0x5536E80
	public byte[] LoadBytes(ResourceID resId) { }

	// RVA: 0x55370D4 Offset: 0x55370D4 VA: 0x55370D4
	public void LoadBytesAsync(ResourceID resId, Action<byte[]> callBack) { }

	// RVA: 0x5537460 Offset: 0x5537460 VA: 0x5537460
	public void OnAsyncLoadCallBack(byte[] bytes) { }

	// RVA: 0x553758C Offset: 0x553758C VA: 0x553758C
	private void DelegateAsyncLoadBinary(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x5536D8C Offset: 0x5536D8C VA: 0x5536D8C
	public void CancelAsyncLoad() { }

	// RVA: 0x5536C88 Offset: 0x5536C88 VA: 0x5536C88
	public void ReleaseResID(ResourceID resId) { }

	[IDTag(1)]
	// RVA: 0x5537818 Offset: 0x5537818 VA: 0x5537818
	public ResourceID GetResourceID(int key) { }

	[IDTag(0)]
	// RVA: 0x5537AEC Offset: 0x5537AEC VA: 0x5537AEC
	public ResourceID GetResourceID(string key) { }

	// RVA: 0x5537C24 Offset: 0x5537C24 VA: 0x5537C24
	public void ReadAreaBounds(byte[] bytes, ref Dictionary<int, Bounds> areaBounds) { }

	// RVA: 0x5538004 Offset: 0x5538004 VA: 0x5538004
	public SerializeData ReadSerializeData(byte[] bytes) { }

	// RVA: 0x5538254 Offset: 0x5538254 VA: 0x5538254
	public void .ctor() { }
}
