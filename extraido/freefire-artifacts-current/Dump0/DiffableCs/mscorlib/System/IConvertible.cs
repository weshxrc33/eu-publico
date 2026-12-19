// Dll : mscorlib.dll
// Namespace: System
[CLSCompliant(false)]
public interface IConvertible // TypeDefIndex: 40010
{

	// Methods

	//  Slot: 0
	public abstract TypeCode GetTypeCode();

	//  Slot: 1
	public abstract bool ToBoolean(IFormatProvider provider);

	//  Slot: 2
	public abstract char ToChar(IFormatProvider provider);

	//  Slot: 3
	public abstract sbyte ToSByte(IFormatProvider provider);

	//  Slot: 4
	public abstract byte ToByte(IFormatProvider provider);

	//  Slot: 5
	public abstract short ToInt16(IFormatProvider provider);

	//  Slot: 6
	public abstract ushort ToUInt16(IFormatProvider provider);

	//  Slot: 7
	public abstract int ToInt32(IFormatProvider provider);

	//  Slot: 8
	public abstract uint ToUInt32(IFormatProvider provider);

	//  Slot: 9
	public abstract long ToInt64(IFormatProvider provider);

	//  Slot: 10
	public abstract ulong ToUInt64(IFormatProvider provider);

	//  Slot: 11
	public abstract float ToSingle(IFormatProvider provider);

	//  Slot: 12
	public abstract double ToDouble(IFormatProvider provider);

	//  Slot: 13
	public abstract Decimal ToDecimal(IFormatProvider provider);

	//  Slot: 14
	public abstract DateTime ToDateTime(IFormatProvider provider);

	//  Slot: 15
	public abstract string ToString(IFormatProvider provider);

	//  Slot: 16
	public abstract object ToType(Type conversionType, IFormatProvider provider);
}
