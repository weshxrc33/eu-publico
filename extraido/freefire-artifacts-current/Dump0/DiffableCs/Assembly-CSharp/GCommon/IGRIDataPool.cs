// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IGRIDataPool : IRepDataPool // TypeDefIndex: 39113
{

	// Methods

	//  Slot: 0
	public abstract void AppendSize(int appendSize);

	//  Slot: 1
	public abstract void RegisterDataChangedHandlerInt8(uint varID, DataChangedHanlder<sbyte> onChange);

	//  Slot: 2
	public abstract void RegisterDataChangedHandlerUInt8(uint varID, DataChangedHanlder<byte> onChange);

	//  Slot: 3
	public abstract void RegisterDataChangedHandlerInt16(uint varID, DataChangedHanlder<short> onChange);

	//  Slot: 4
	public abstract void RegisterDataChangedHandlerUInt16(uint varID, DataChangedHanlder<ushort> onChange);

	//  Slot: 5
	public abstract void RegisterDataChangedHandlerInt32(uint varID, DataChangedHanlder<int> onChange);

	//  Slot: 6
	public abstract void RegisterDataChangedHandlerUInt32(uint varID, DataChangedHanlder<uint> onChange);

	//  Slot: 7
	public abstract void RegisterDataChangedHandlerInt64(uint varID, DataChangedHanlder<long> onChange);

	//  Slot: 8
	public abstract void RegisterDataChangedHandlerUInt64(uint varID, DataChangedHanlder<ulong> onChange);

	//  Slot: 9
	public abstract void RegisterDataChangedHandlerFloat32(uint varID, DataChangedHanlder<float> onChange);

	//  Slot: 10
	public abstract void RegisterDataChangedHandlerBool(uint varID, DataChangedHanlder<bool> onChange);
}
