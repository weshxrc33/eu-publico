// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ReplicationDataPoolUnsafe // TypeDefIndex: 39117
{

	// Fields
	protected ReplicationDataUnsafe[] m_Datas; // 0x10
	protected int m_MaxVarCount; // 0x18
	protected Dictionary<uint, DataChangedHanlder<sbyte>> m_Int8Handlers; // 0x20
	protected Dictionary<uint, DataChangedHanlder<byte>> m_UInt8Handlers; // 0x28
	protected Dictionary<uint, DataChangedHanlder<short>> m_Int16Handlers; // 0x30
	protected Dictionary<uint, DataChangedHanlder<ushort>> m_UInt16Handlers; // 0x38
	protected Dictionary<uint, DataChangedHanlder<int>> m_Int32Handlers; // 0x40
	protected Dictionary<uint, DataChangedHanlder<uint>> m_UInt32Handlers; // 0x48
	protected Dictionary<uint, DataChangedHanlder<long>> m_Int64Handlers; // 0x50
	protected Dictionary<uint, DataChangedHanlder<ulong>> m_UInt64Handlers; // 0x58
	protected Dictionary<uint, DataChangedHanlder<float>> m_Float32Handlers; // 0x60
	protected Dictionary<uint, DataChangedHanlder<bool>> m_BoolHandlers; // 0x68

	// Methods

	// RVA: 0x71EAE84 Offset: 0x71EAE84 VA: 0x71EAE84
	public void .ctor(int maxVarCount) { }

	// RVA: 0x71EB198 Offset: 0x71EB198 VA: 0x71EB198 Slot: 4
	public void AppendSize(int appendSize) { }

	// RVA: 0x71EB240 Offset: 0x71EB240 VA: 0x71EB240 Slot: 5
	public void Clear() { }

	// RVA: 0x71EB4B0 Offset: 0x71EB4B0 VA: 0x71EB4B0
	private bool CheckVarID(uint varID) { }

	// RVA: 0x71EB4C4 Offset: 0x71EB4C4 VA: 0x71EB4C4
	private bool CheckExistence(uint varID) { }

	// RVA: 0x71EB500 Offset: 0x71EB500 VA: 0x71EB500 Slot: 6
	public bool AddData(uint varID, sbyte initValue, DataChangedHanlder<sbyte> onChange) { }

	// RVA: 0x71EB6E8 Offset: 0x71EB6E8 VA: 0x71EB6E8 Slot: 7
	public bool AddData(uint varID, byte initValue, DataChangedHanlder<byte> onChange) { }

	// RVA: 0x71EB8D4 Offset: 0x71EB8D4 VA: 0x71EB8D4 Slot: 8
	public bool AddData(uint varID, short initValue, DataChangedHanlder<short> onChange) { }

	// RVA: 0x71EBAC0 Offset: 0x71EBAC0 VA: 0x71EBAC0 Slot: 9
	public bool AddData(uint varID, ushort initValue, DataChangedHanlder<ushort> onChange) { }

	// RVA: 0x71EBCAC Offset: 0x71EBCAC VA: 0x71EBCAC Slot: 10
	public bool AddData(uint varID, int initValue, DataChangedHanlder<int> onChange) { }

	// RVA: 0x71EBE98 Offset: 0x71EBE98 VA: 0x71EBE98 Slot: 11
	public bool AddData(uint varID, uint initValue, DataChangedHanlder<uint> onChange) { }

	// RVA: 0x71EC084 Offset: 0x71EC084 VA: 0x71EC084 Slot: 12
	public bool AddData(uint varID, long initValue, DataChangedHanlder<long> onChange) { }

	// RVA: 0x71EC270 Offset: 0x71EC270 VA: 0x71EC270 Slot: 13
	public bool AddData(uint varID, ulong initValue, DataChangedHanlder<ulong> onChange) { }

	// RVA: 0x71EC45C Offset: 0x71EC45C VA: 0x71EC45C Slot: 14
	public bool AddData(uint varID, float initValue, DataChangedHanlder<float> onChange) { }

	// RVA: 0x71EC63C Offset: 0x71EC63C VA: 0x71EC63C Slot: 15
	public bool AddData(uint varID, bool initValue, DataChangedHanlder<bool> onChange) { }

	// RVA: 0x71EC828 Offset: 0x71EC828 VA: 0x71EC828 Slot: 16
	public void RegisterDataChangedHandlerInt8(uint varID, DataChangedHanlder<sbyte> onChange) { }

	// RVA: 0x71EC9B4 Offset: 0x71EC9B4 VA: 0x71EC9B4 Slot: 17
	public void RegisterDataChangedHandlerUInt8(uint varID, DataChangedHanlder<byte> onChange) { }

	// RVA: 0x71ECB40 Offset: 0x71ECB40 VA: 0x71ECB40 Slot: 18
	public void RegisterDataChangedHandlerInt16(uint varID, DataChangedHanlder<short> onChange) { }

	// RVA: 0x71ECCCC Offset: 0x71ECCCC VA: 0x71ECCCC Slot: 19
	public void RegisterDataChangedHandlerUInt16(uint varID, DataChangedHanlder<ushort> onChange) { }

	// RVA: 0x71ECE58 Offset: 0x71ECE58 VA: 0x71ECE58 Slot: 20
	public void RegisterDataChangedHandlerInt32(uint varID, DataChangedHanlder<int> onChange) { }

	// RVA: 0x71ECFE4 Offset: 0x71ECFE4 VA: 0x71ECFE4 Slot: 21
	public void RegisterDataChangedHandlerUInt32(uint varID, DataChangedHanlder<uint> onChange) { }

	// RVA: 0x71ED170 Offset: 0x71ED170 VA: 0x71ED170 Slot: 22
	public void RegisterDataChangedHandlerInt64(uint varID, DataChangedHanlder<long> onChange) { }

	// RVA: 0x71ED2FC Offset: 0x71ED2FC VA: 0x71ED2FC Slot: 23
	public void RegisterDataChangedHandlerUInt64(uint varID, DataChangedHanlder<ulong> onChange) { }

	// RVA: 0x71ED488 Offset: 0x71ED488 VA: 0x71ED488 Slot: 24
	public void RegisterDataChangedHandlerFloat32(uint varID, DataChangedHanlder<float> onChange) { }

	// RVA: 0x71ED614 Offset: 0x71ED614 VA: 0x71ED614 Slot: 25
	public void RegisterDataChangedHandlerBool(uint varID, DataChangedHanlder<bool> onChange) { }

	// RVA: 0x71ED7A0 Offset: 0x71ED7A0 VA: 0x71ED7A0
	public void* GetData(uint varID) { }

	// RVA: 0x71ED7F8 Offset: 0x71ED7F8 VA: 0x71ED7F8 Slot: 26
	public sbyte GetDataInt8(uint varID) { }

	// RVA: 0x71ED85C Offset: 0x71ED85C VA: 0x71ED85C Slot: 27
	public byte GetDataUInt8(uint varID) { }

	// RVA: 0x71ED8B8 Offset: 0x71ED8B8 VA: 0x71ED8B8 Slot: 28
	public short GetDataInt16(uint varID) { }

	// RVA: 0x71ED91C Offset: 0x71ED91C VA: 0x71ED91C Slot: 29
	public ushort GetDataUInt16(uint varID) { }

	// RVA: 0x71ED978 Offset: 0x71ED978 VA: 0x71ED978 Slot: 30
	public int GetDataInt32(uint varID) { }

	// RVA: 0x71ED9D4 Offset: 0x71ED9D4 VA: 0x71ED9D4 Slot: 31
	public uint GetDataUInt32(uint varID) { }

	// RVA: 0x71EDA30 Offset: 0x71EDA30 VA: 0x71EDA30 Slot: 32
	public long GetDataInt64(uint varID) { }

	// RVA: 0x71EDA8C Offset: 0x71EDA8C VA: 0x71EDA8C Slot: 33
	public ulong GetDataUInt64(uint varID) { }

	// RVA: 0x71EDAE8 Offset: 0x71EDAE8 VA: 0x71EDAE8 Slot: 34
	public bool GetDataBool(uint varID) { }

	// RVA: 0x71EDB4C Offset: 0x71EDB4C VA: 0x71EDB4C Slot: 35
	public float GetDataFloat32(uint varID) { }

	// RVA: 0x71EDBA0 Offset: 0x71EDBA0 VA: 0x71EDBA0 Slot: 36
	public bool SetData(uint varID, byte newValue) { }

	// RVA: 0x71EDCA8 Offset: 0x71EDCA8 VA: 0x71EDCA8 Slot: 37
	public bool SetData(uint varID, sbyte newValue) { }

	// RVA: 0x71EDDB0 Offset: 0x71EDDB0 VA: 0x71EDDB0 Slot: 38
	public bool SetData(uint varID, short newValue) { }

	// RVA: 0x71EDEB8 Offset: 0x71EDEB8 VA: 0x71EDEB8 Slot: 39
	public bool SetData(uint varID, ushort newValue) { }

	// RVA: 0x71EDFC0 Offset: 0x71EDFC0 VA: 0x71EDFC0 Slot: 40
	public bool SetData(uint varID, int newValue) { }

	// RVA: 0x71EE0C8 Offset: 0x71EE0C8 VA: 0x71EE0C8 Slot: 41
	public bool SetData(uint varID, uint newValue) { }

	// RVA: 0x71EE1D0 Offset: 0x71EE1D0 VA: 0x71EE1D0 Slot: 42
	public bool SetData(uint varID, long newValue) { }

	// RVA: 0x71EE2D8 Offset: 0x71EE2D8 VA: 0x71EE2D8 Slot: 43
	public bool SetData(uint varID, ulong newValue) { }

	// RVA: 0x71EE3E0 Offset: 0x71EE3E0 VA: 0x71EE3E0 Slot: 44
	public bool SetData(uint varID, bool newValue) { }

	// RVA: 0x71EE4F4 Offset: 0x71EE4F4 VA: 0x71EE4F4 Slot: 45
	public bool SetData(uint varID, float newValue) { }

	// RVA: 0x71EE608 Offset: 0x71EE608 VA: 0x71EE608 Slot: 46
	public void SyncReplicationMsg(JENCKHDAKIP entityMsg) { }

	// RVA: 0x71EE60C Offset: 0x71EE60C VA: 0x71EE60C Slot: 47
	public void SyncReplicationData(FastBinaryReader reader) { }
}
