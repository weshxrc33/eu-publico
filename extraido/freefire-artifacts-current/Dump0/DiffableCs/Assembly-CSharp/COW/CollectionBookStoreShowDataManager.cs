// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionBookStoreShowDataManager : SingletonModule<CollectionBookStoreShowDataManager> // TypeDefIndex: 24774
{

	// Fields
	private Dictionary<uint, CollectionBookStoreShowData> m_dictIdToBookData; // 0x18

	// Methods

	// RVA: 0x44DF3CC Offset: 0x44DF3CC VA: 0x44DF3CC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44DF45C Offset: 0x44DF45C VA: 0x44DF45C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44DF554 Offset: 0x44DF554 VA: 0x44DF554
	public CollectionBookStoreShowData GetDataByBOOKID(uint bookID) { }

	// RVA: 0x44DF618 Offset: 0x44DF618 VA: 0x44DF618
	public bool IsNewStyleBook(uint bookID) { }

	// RVA: 0x44DF6A0 Offset: 0x44DF6A0 VA: 0x44DF6A0
	public void .ctor() { }
}
