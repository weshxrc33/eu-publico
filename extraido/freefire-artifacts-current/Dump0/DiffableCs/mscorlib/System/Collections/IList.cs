// Dll : mscorlib.dll
// Namespace: System.Collections
[DefaultMember("Item")]
public interface IList : ICollection, IEnumerable // TypeDefIndex: 41314
{

	// Properties
	public abstract object Item { get; set; }
	public abstract bool IsReadOnly { get; }
	public abstract bool IsFixedSize { get; }

	// Methods

	//  Slot: 0
	public abstract object get_Item(int index);

	//  Slot: 1
	public abstract void set_Item(int index, object value);

	//  Slot: 2
	public abstract int Add(object value);

	//  Slot: 3
	public abstract bool Contains(object value);

	//  Slot: 4
	public abstract void Clear();

	//  Slot: 5
	public abstract bool get_IsReadOnly();

	//  Slot: 6
	public abstract bool get_IsFixedSize();

	//  Slot: 7
	public abstract int IndexOf(object value);

	//  Slot: 8
	public abstract void Insert(int index, object value);

	//  Slot: 9
	public abstract void Remove(object value);

	//  Slot: 10
	public abstract void RemoveAt(int index);
}
