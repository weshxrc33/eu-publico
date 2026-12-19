// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("")]
public class UIItemReference : MonoBehaviour // TypeDefIndex: 39377
{

	// Fields
	public List<UIItemVariable> Items; // 0x20
	private Dictionary<string, UIItemVariable> m_ItemDict; // 0x28

	// Methods

	// RVA: -1 Offset: -1
	public T GetItem<T>(string itemName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DC9E8 Offset: 0x79DC9E8 VA: 0x79DC9E8
	|-UIItemReference.GetItem<object>
	*/

	// RVA: 0x72EBB3C Offset: 0x72EBB3C VA: 0x72EBB3C
	private void CacheItem() { }

	// RVA: 0x72EBE9C Offset: 0x72EBE9C VA: 0x72EBE9C
	private bool HasCached() { }

	// RVA: 0x72EBEAC Offset: 0x72EBEAC VA: 0x72EBEAC
	public void .ctor() { }
}
