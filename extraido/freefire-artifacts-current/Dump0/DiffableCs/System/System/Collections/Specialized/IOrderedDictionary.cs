// Dll : System.dll
// Namespace: System.Collections.Specialized
[DefaultMember("Item")]
public interface IOrderedDictionary : IDictionary, ICollection, IEnumerable // TypeDefIndex: 43277
{

	// Properties
	public abstract object Item { get; set; }

	// Methods

	//  Slot: 0
	public abstract object get_Item(int index);

	//  Slot: 1
	public abstract void set_Item(int index, object value);

	//  Slot: 2
	public abstract IDictionaryEnumerator GetEnumerator();

	//  Slot: 3
	public abstract void Insert(int index, object key, object value);

	//  Slot: 4
	public abstract void RemoveAt(int index);
}
