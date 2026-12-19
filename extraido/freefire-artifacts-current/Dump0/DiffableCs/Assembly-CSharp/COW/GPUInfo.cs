// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GPUInfo : CSVBaseData // TypeDefIndex: 11501
{

	// Fields
	public string gpu_name; // 0x10
	public int quality; // 0x18
	public int gpu_type; // 0x1C
	public string serial; // 0x20
	public string serial_ex; // 0x28

	// Methods

	// RVA: 0x49B6AA8 Offset: 0x49B6AA8 VA: 0x49B6AA8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49B6BC8 Offset: 0x49B6BC8 VA: 0x49B6BC8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x49B6DA8 Offset: 0x49B6DA8 VA: 0x49B6DA8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49B6E00 Offset: 0x49B6E00 VA: 0x49B6E00
	public static GPUInfo GetGPUInfo(string strGpuName) { }

	// RVA: 0x49B70BC Offset: 0x49B70BC VA: 0x49B70BC
	public static bool isAdreno(string strGpuName, out string serial, out string suffix) { }

	// RVA: 0x49B741C Offset: 0x49B741C VA: 0x49B741C
	public static bool isImmortalis(string strGpuName, out string serial, out string suffix) { }

	// RVA: 0x49B71C4 Offset: 0x49B71C4 VA: 0x49B71C4
	public static bool isMali(string strGpuName, out string serial, out string suffix) { }

	// RVA: 0x49B7524 Offset: 0x49B7524 VA: 0x49B7524
	public static bool isIMG_BXM(string strGpuName, out string serial, out string suffix) { }

	// RVA: 0x49B72CC Offset: 0x49B72CC VA: 0x49B72CC
	public static bool isPowerVR(string strGpuName, out string serial, out string suffix) { }

	// RVA: 0x49B7674 Offset: 0x49B7674 VA: 0x49B7674
	public static bool isXclipse(string strGpuName, out string serial, out string suffix) { }

	// RVA: 0x49B777C Offset: 0x49B777C VA: 0x49B777C
	public static bool GetSerialAndSuffix(string strGpuName, int index, out string serial, out string suffix) { }

	// RVA: 0x49B79F8 Offset: 0x49B79F8 VA: 0x49B79F8
	public static int isSameGpu(GPUInfo left, GPUInfo right) { }

	// RVA: 0x49B7AB0 Offset: 0x49B7AB0 VA: 0x49B7AB0
	public static bool isSameGpuSerial(string left, string right) { }

	// RVA: 0x49B7B78 Offset: 0x49B7B78 VA: 0x49B7B78
	public string WriteLine() { }

	// RVA: 0x49B7034 Offset: 0x49B7034 VA: 0x49B7034
	public void .ctor() { }

	// RVA: 0x49B7D40 Offset: 0x49B7D40 VA: 0x49B7D40
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x49B7D48 Offset: 0x49B7D48 VA: 0x49B7D48
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x49B7D50 Offset: 0x49B7D50 VA: 0x49B7D50
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GPUType // TypeDefIndex: 11500
{

	// Fields
	public const int unknown = 0;
	public const int Adreno = 1;
	public const int Immortalis = 2;
	public const int Mali = 3;
	public const int IMG_BXM = 4;
	public const int PowerVR = 6;
	public const int Xclipse = 7;

	// Methods

	// RVA: 0x49B7D9C Offset: 0x49B7D9C VA: 0x49B7D9C
	public void .ctor() { }
}
