// Dll : mscorlib.dll
// Namespace: System.Collections
[DefaultMember("Item")]
public interface IDictionary : ICollection, IEnumerable // TypeDefIndex: 41309
{

	// Properties
	public abstract object Item { get; set; }
	public abstract ICollection Keys { get; }
	public abstract ICollection Values { get; }
	public abstract bool IsReadOnly { get; }
	public abstract bool IsFixedSize { get; }

	// Methods

	//  Slot: 0
	public abstract object get_Item(object key);

	//  Slot: 1
	public abstract void set_Item(object key, object value);

	//  Slot: 2
	public abstract ICollection get_Keys();

	//  Slot: 3
	public abstract ICollection get_Values();

	//  Slot: 4
	public abstract bool Contains(object key);

	//  Slot: 5
	public abstract void Add(object key, object value);

	//  Slot: 6
	public abstract void Clear();

	//  Slot: 7
	public abstract bool get_IsReadOnly();

	//  Slot: 8
	public abstract bool get_IsFixedSize();

	//  Slot: 9
	public abstract IDictionaryEnumerator GetEnumerator();

	//  Slot: 10
	public abstract void Remove(object key);
}
