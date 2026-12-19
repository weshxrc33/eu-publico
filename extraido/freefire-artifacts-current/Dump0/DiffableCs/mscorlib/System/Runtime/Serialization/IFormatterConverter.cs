// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[CLSCompliant(false)]
public interface IFormatterConverter // TypeDefIndex: 40724
{

	// Methods

	//  Slot: 0
	public abstract object Convert(object value, Type type);

	//  Slot: 1
	public abstract bool ToBoolean(object value);

	//  Slot: 2
	public abstract int ToInt32(object value);

	//  Slot: 3
	public abstract long ToInt64(object value);

	//  Slot: 4
	public abstract float ToSingle(object value);

	//  Slot: 5
	public abstract string ToString(object value);
}
