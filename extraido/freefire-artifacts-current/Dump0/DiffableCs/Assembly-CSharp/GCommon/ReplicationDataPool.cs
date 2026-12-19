// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ReplicationDataPool // TypeDefIndex: 39110
{

	// Fields
	protected ReplicationData[] m_Datas; // 0x10
	protected int m_MaxVarCount; // 0x18
	protected object[] m_Handlers; // 0x20

	// Methods

	// RVA: 0x71E7490 Offset: 0x71E7490 VA: 0x71E7490
	public void .ctor(int maxVarCount) { }

	// RVA: 0x71E7508 Offset: 0x71E7508 VA: 0x71E7508 Slot: 4
	public void AppendSize(int appendSize) { }

	// RVA: 0x71E7604 Offset: 0x71E7604 VA: 0x71E7604 Slot: 5
	public void Clear() { }

	// RVA: 0x71E7648 Offset: 0x71E7648 VA: 0x71E7648 Slot: 6
	public void SyncReplicationMsg(JENCKHDAKIP entityMsg) { }

	// RVA: 0x71E848C Offset: 0x71E848C VA: 0x71E848C Slot: 7
	public void SyncReplicationData(FastBinaryReader reader) { }

	// RVA: 0x71E8904 Offset: 0x71E8904 VA: 0x71E8904
	private bool CheckVarID(uint varID) { }

	// RVA: 0x71E8918 Offset: 0x71E8918 VA: 0x71E8918
	private bool CheckExistence(uint varID) { }

	// RVA: 0x71E8954 Offset: 0x71E8954 VA: 0x71E8954 Slot: 8
	public bool AddData(uint varID, sbyte initValue, DataChangedHanlder<sbyte> onChange) { }

	// RVA: 0x71E8AE4 Offset: 0x71E8AE4 VA: 0x71E8AE4 Slot: 9
	public bool AddData(uint varID, byte initValue, DataChangedHanlder<byte> onChange) { }

	// RVA: 0x71E8C78 Offset: 0x71E8C78 VA: 0x71E8C78 Slot: 10
	public bool AddData(uint varID, short initValue, DataChangedHanlder<short> onChange) { }

	// RVA: 0x71E8E0C Offset: 0x71E8E0C VA: 0x71E8E0C Slot: 11
	public bool AddData(uint varID, ushort initValue, DataChangedHanlder<ushort> onChange) { }

	// RVA: 0x71E8FA0 Offset: 0x71E8FA0 VA: 0x71E8FA0 Slot: 12
	public bool AddData(uint varID, int initValue, DataChangedHanlder<int> onChange) { }

	// RVA: 0x71E9134 Offset: 0x71E9134 VA: 0x71E9134 Slot: 13
	public bool AddData(uint varID, uint initValue, DataChangedHanlder<uint> onChange) { }

	// RVA: 0x71E92C8 Offset: 0x71E92C8 VA: 0x71E92C8 Slot: 14
	public bool AddData(uint varID, long initValue, DataChangedHanlder<long> onChange) { }

	// RVA: 0x71E945C Offset: 0x71E945C VA: 0x71E945C Slot: 15
	public bool AddData(uint varID, ulong initValue, DataChangedHanlder<ulong> onChange) { }

	// RVA: 0x71E95F0 Offset: 0x71E95F0 VA: 0x71E95F0 Slot: 16
	public bool AddData(uint varID, float initValue, DataChangedHanlder<float> onChange) { }

	// RVA: 0x71E9790 Offset: 0x71E9790 VA: 0x71E9790 Slot: 17
	public bool AddData(uint varID, bool initValue, DataChangedHanlder<bool> onChange) { }

	// RVA: 0x71E9924 Offset: 0x71E9924 VA: 0x71E9924 Slot: 18
	public void RegisterDataChangedHandlerInt8(uint varID, DataChangedHanlder<sbyte> onChange) { }

	// RVA: 0x71E9AC0 Offset: 0x71E9AC0 VA: 0x71E9AC0 Slot: 19
	public void RegisterDataChangedHandlerUInt8(uint varID, DataChangedHanlder<byte> onChange) { }

	// RVA: 0x71E9C5C Offset: 0x71E9C5C VA: 0x71E9C5C Slot: 20
	public void RegisterDataChangedHandlerInt16(uint varID, DataChangedHanlder<short> onChange) { }

	// RVA: 0x71E9DF8 Offset: 0x71E9DF8 VA: 0x71E9DF8 Slot: 21
	public void RegisterDataChangedHandlerUInt16(uint varID, DataChangedHanlder<ushort> onChange) { }

	// RVA: 0x71E9F94 Offset: 0x71E9F94 VA: 0x71E9F94 Slot: 22
	public void RegisterDataChangedHandlerInt32(uint varID, DataChangedHanlder<int> onChange) { }

	// RVA: 0x71EA130 Offset: 0x71EA130 VA: 0x71EA130 Slot: 23
	public void RegisterDataChangedHandlerUInt32(uint varID, DataChangedHanlder<uint> onChange) { }

	// RVA: 0x71EA2CC Offset: 0x71EA2CC VA: 0x71EA2CC Slot: 24
	public void RegisterDataChangedHandlerInt64(uint varID, DataChangedHanlder<long> onChange) { }

	// RVA: 0x71EA468 Offset: 0x71EA468 VA: 0x71EA468 Slot: 25
	public void RegisterDataChangedHandlerUInt64(uint varID, DataChangedHanlder<ulong> onChange) { }

	// RVA: 0x71EA604 Offset: 0x71EA604 VA: 0x71EA604 Slot: 26
	public void RegisterDataChangedHandlerFloat32(uint varID, DataChangedHanlder<float> onChange) { }

	// RVA: 0x71EA7A0 Offset: 0x71EA7A0 VA: 0x71EA7A0 Slot: 27
	public void RegisterDataChangedHandlerBool(uint varID, DataChangedHanlder<bool> onChange) { }

	// RVA: 0x71EA93C Offset: 0x71EA93C VA: 0x71EA93C Slot: 28
	public sbyte GetDataInt8(uint varID) { }

	// RVA: 0x71EA99C Offset: 0x71EA99C VA: 0x71EA99C Slot: 29
	public byte GetDataUInt8(uint varID) { }

	// RVA: 0x71EA9F4 Offset: 0x71EA9F4 VA: 0x71EA9F4 Slot: 30
	public short GetDataInt16(uint varID) { }

	// RVA: 0x71EAA54 Offset: 0x71EAA54 VA: 0x71EAA54 Slot: 31
	public ushort GetDataUInt16(uint varID) { }

	// RVA: 0x71EAAAC Offset: 0x71EAAAC VA: 0x71EAAAC Slot: 32
	public int GetDataInt32(uint varID) { }

	// RVA: 0x71EAB04 Offset: 0x71EAB04 VA: 0x71EAB04 Slot: 33
	public uint GetDataUInt32(uint varID) { }

	// RVA: 0x71EAB5C Offset: 0x71EAB5C VA: 0x71EAB5C Slot: 34
	public long GetDataInt64(uint varID) { }

	// RVA: 0x71EABB4 Offset: 0x71EABB4 VA: 0x71EABB4 Slot: 35
	public ulong GetDataUInt64(uint varID) { }

	// RVA: 0x71EAC0C Offset: 0x71EAC0C VA: 0x71EAC0C Slot: 36
	public bool GetDataBool(uint varID) { }

	// RVA: 0x71EAC6C Offset: 0x71EAC6C VA: 0x71EAC6C Slot: 37
	public float GetDataFloat32(uint varID) { }

	// RVA: 0x71E7AC4 Offset: 0x71E7AC4 VA: 0x71E7AC4 Slot: 38
	public bool SetData(uint varID, byte newValue) { }

	// RVA: 0x71E79A8 Offset: 0x71E79A8 VA: 0x71E79A8 Slot: 39
	public bool SetData(uint varID, sbyte newValue) { }

	// RVA: 0x71E8330 Offset: 0x71E8330 VA: 0x71E8330 Slot: 40
	public bool SetData(uint varID, short newValue) { }

	// RVA: 0x71E8224 Offset: 0x71E8224 VA: 0x71E8224 Slot: 41
	public bool SetData(uint varID, ushort newValue) { }

	// RVA: 0x71E7BD0 Offset: 0x71E7BD0 VA: 0x71E7BD0 Slot: 42
	public bool SetData(uint varID, int newValue) { }

	// RVA: 0x71E7CDC Offset: 0x71E7CDC VA: 0x71E7CDC Slot: 43
	public bool SetData(uint varID, uint newValue) { }

	// RVA: 0x71E8118 Offset: 0x71E8118 VA: 0x71E8118 Slot: 44
	public bool SetData(uint varID, long newValue) { }

	// RVA: 0x71E800C Offset: 0x71E800C VA: 0x71E800C Slot: 45
	public bool SetData(uint varID, ulong newValue) { }

	// RVA: 0x71E7DE8 Offset: 0x71E7DE8 VA: 0x71E7DE8 Slot: 46
	public bool SetData(uint varID, bool newValue) { }

	// RVA: 0x71E7EF4 Offset: 0x71E7EF4 VA: 0x71E7EF4 Slot: 47
	public bool SetData(uint varID, float newValue) { }
}
