// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IRepDataPool // TypeDefIndex: 39111
{

	// Methods

	//  Slot: 0
	public abstract bool AddData(uint varID, sbyte initValue, DataChangedHanlder<sbyte> onChange);

	//  Slot: 1
	public abstract bool AddData(uint varID, byte initValue, DataChangedHanlder<byte> onChange);

	//  Slot: 2
	public abstract bool AddData(uint varID, short initValue, DataChangedHanlder<short> onChange);

	//  Slot: 3
	public abstract bool AddData(uint varID, ushort initValue, DataChangedHanlder<ushort> onChange);

	//  Slot: 4
	public abstract bool AddData(uint varID, int initValue, DataChangedHanlder<int> onChange);

	//  Slot: 5
	public abstract bool AddData(uint varID, uint initValue, DataChangedHanlder<uint> onChange);

	//  Slot: 6
	public abstract bool AddData(uint varID, long initValue, DataChangedHanlder<long> onChange);

	//  Slot: 7
	public abstract bool AddData(uint varID, ulong initValue, DataChangedHanlder<ulong> onChange);

	//  Slot: 8
	public abstract bool AddData(uint varID, float initValue, DataChangedHanlder<float> onChange);

	//  Slot: 9
	public abstract bool AddData(uint varID, bool initValue, DataChangedHanlder<bool> onChange);

	//  Slot: 10
	public abstract sbyte GetDataInt8(uint varID);

	//  Slot: 11
	public abstract byte GetDataUInt8(uint varID);

	//  Slot: 12
	public abstract short GetDataInt16(uint varID);

	//  Slot: 13
	public abstract ushort GetDataUInt16(uint varID);

	//  Slot: 14
	public abstract int GetDataInt32(uint varID);

	//  Slot: 15
	public abstract uint GetDataUInt32(uint varID);

	//  Slot: 16
	public abstract long GetDataInt64(uint varID);

	//  Slot: 17
	public abstract ulong GetDataUInt64(uint varID);

	//  Slot: 18
	public abstract bool GetDataBool(uint varID);

	//  Slot: 19
	public abstract float GetDataFloat32(uint varID);

	//  Slot: 20
	public abstract bool SetData(uint varID, byte newValue);

	//  Slot: 21
	public abstract bool SetData(uint varID, sbyte newValue);

	//  Slot: 22
	public abstract bool SetData(uint varID, short newValue);

	//  Slot: 23
	public abstract bool SetData(uint varID, ushort newValue);

	//  Slot: 24
	public abstract bool SetData(uint varID, int newValue);

	//  Slot: 25
	public abstract bool SetData(uint varID, uint newValue);

	//  Slot: 26
	public abstract bool SetData(uint varID, long newValue);

	//  Slot: 27
	public abstract bool SetData(uint varID, ulong newValue);

	//  Slot: 28
	public abstract bool SetData(uint varID, bool newValue);

	//  Slot: 29
	public abstract bool SetData(uint varID, float newValue);

	//  Slot: 30
	public abstract void SyncReplicationMsg(JENCKHDAKIP entityMsg);

	//  Slot: 31
	public abstract void SyncReplicationData(FastBinaryReader reader);

	//  Slot: 32
	public abstract void Clear();
}
