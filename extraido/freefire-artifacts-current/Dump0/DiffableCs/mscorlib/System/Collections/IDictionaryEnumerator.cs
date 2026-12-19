// Dll : mscorlib.dll
// Namespace: System.Collections
public interface IDictionaryEnumerator : IEnumerator // TypeDefIndex: 41310
{

	// Properties
	public abstract object Key { get; }
	public abstract object Value { get; }
	public abstract DictionaryEntry Entry { get; }

	// Methods

	//  Slot: 0
	public abstract object get_Key();

	//  Slot: 1
	public abstract object get_Value();

	//  Slot: 2
	public abstract DictionaryEntry get_Entry();
}
