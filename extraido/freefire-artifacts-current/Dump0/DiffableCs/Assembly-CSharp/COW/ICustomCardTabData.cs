// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface ICustomCardTabData // TypeDefIndex: 14856
{

	// Properties
	public abstract int Index { get; }
	public abstract bool RedState { get; }
	public abstract Action<int> onSelected { get; set; }
	public abstract Action<bool> onRedState { get; set; }

	// Methods

	//  Slot: 0
	public abstract int get_Index();

	//  Slot: 1
	public abstract bool get_RedState();

	//  Slot: 2
	public abstract Action<int> get_onSelected();

	//  Slot: 3
	public abstract void set_onSelected(Action<int> value);

	//  Slot: 4
	public abstract Action<bool> get_onRedState();

	//  Slot: 5
	public abstract void set_onRedState(Action<bool> value);

	//  Slot: 6
	public abstract string GetTabName();

	//  Slot: 7
	public abstract void Init(int index);

	//  Slot: 8
	public abstract void Clear();
}
