// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CPUInfo : CSVBaseData // TypeDefIndex: 11381
{

	// Fields
	public string cpu_name; // 0x10
	public string cpu_model; // 0x18
	public int quality; // 0x20
	public int cpu_type; // 0x24
	public string serial; // 0x28
	public string serial_ex; // 0x30

	// Methods

	// RVA: 0x47514FC Offset: 0x47514FC VA: 0x47514FC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4751648 Offset: 0x4751648 VA: 0x4751648 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x47516A0 Offset: 0x47516A0 VA: 0x47516A0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x47518C8 Offset: 0x47518C8 VA: 0x47518C8
	public static CPUInfo GetCPUInfo(string strCpuName) { }

	// RVA: 0x4751B58 Offset: 0x4751B58 VA: 0x4751B58
	public static bool isSnapdragon(string strCpuName, out string serial, out string model) { }

	// RVA: 0x4751D20 Offset: 0x4751D20 VA: 0x4751D20
	public static bool isMediatek(string strCpuName, out string serial, out string serial_ex, out string model) { }

	// RVA: 0x4751E9C Offset: 0x4751E9C VA: 0x4751E9C
	public static bool isHisilicon(string strCpuName, out string serial, out string model) { }

	// RVA: 0x4751FC4 Offset: 0x4751FC4 VA: 0x4751FC4
	public static bool isSamsung(string strCpuName, out string serial, out string model) { }

	// RVA: 0x47520EC Offset: 0x47520EC VA: 0x47520EC
	public static bool isUnisoc(string strCpuName, out string serial, out string model) { }

	// RVA: 0x4752580 Offset: 0x4752580 VA: 0x4752580
	public static int isSameCpu(CPUInfo left, CPUInfo right) { }

	// RVA: 0x4752690 Offset: 0x4752690 VA: 0x4752690
	public static int isSameCpuSerial(string left, string right) { }

	// RVA: 0x475223C Offset: 0x475223C VA: 0x475223C
	public static bool GetCPUSerial(string strCpuName, string flag, out string serial) { }

	// RVA: 0x4752898 Offset: 0x4752898 VA: 0x4752898
	public string WriteLine() { }

	// RVA: 0x4751AD0 Offset: 0x4751AD0 VA: 0x4751AD0
	public void .ctor() { }

	// RVA: 0x4752A98 Offset: 0x4752A98 VA: 0x4752A98
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x4752AA0 Offset: 0x4752AA0 VA: 0x4752AA0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4752AEC Offset: 0x4752AEC VA: 0x4752AEC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CPUType // TypeDefIndex: 11380
{

	// Fields
	public const int unknown = 0;
	public const int Snapdragon = 1;
	public const int Mediatek = 2;
	public const int Hisilicon = 3;
	public const int Samsung = 4;
	public const int Unisoc = 5;

	// Methods

	// RVA: 0x4752AF4 Offset: 0x4752AF4 VA: 0x4752AF4
	public void .ctor() { }
}
