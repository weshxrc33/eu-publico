// Dll : ECAPackage.dll
// Namespace: ECAPackage
public static class Float // TypeDefIndex: 44053
{

	// Methods

	// RVA: 0x7813C0C Offset: 0x7813C0C VA: 0x7813C0C
	public static float Parse(string s, int start = 0, bool EatPrefix = false) { }

	// RVA: 0x7813C30 Offset: 0x7813C30 VA: 0x7813C30
	public static float Parse(string s, ref int index, bool EatPrefix = false) { }

	// RVA: 0x7813F8C Offset: 0x7813F8C VA: 0x7813F8C
	private static bool ParseStart(ref Float.ParseState state, char c) { }

	// RVA: 0x7814130 Offset: 0x7814130 VA: 0x7814130
	private static bool ParseIntegerPart(ref Float.ParseState state, char c) { }

	// RVA: 0x78142DC Offset: 0x78142DC VA: 0x78142DC
	private static bool ParseFractionPart(ref Float.ParseState state, char c) { }

	// RVA: 0x781444C Offset: 0x781444C VA: 0x781444C
	private static bool ParseExpoSign(ref Float.ParseState state, char c) { }

	// RVA: 0x78145B0 Offset: 0x78145B0 VA: 0x78145B0
	private static bool ParseExpoPart(ref Float.ParseState state, char c) { }
}

// Dll : ECAPackage.dll
// Namespace: 
private struct ParseState // TypeDefIndex: 44051
{

	// Fields
	public bool EatPrefix; // 0x0
	public bool sign; // 0x1
	public uint integerPart; // 0x4
	public uint fractionPart; // 0x8
	public uint fractionCnt; // 0xC
	public uint expoPart; // 0x10
	public bool expoSign; // 0x14
	public Float.Parser parser; // 0x18

	// Methods

	// RVA: 0x7813E80 Offset: 0x7813E80 VA: 0x7813E80
	public bool Parse(char c) { }

	// RVA: 0x7813EAC Offset: 0x7813EAC VA: 0x7813EAC
	public float GetValue() { }
}

// Dll : ECAPackage.dll
// Namespace: 
private sealed class Parser : MulticastDelegate // TypeDefIndex: 44052
{

	// Methods

	// RVA: 0x7813DC4 Offset: 0x7813DC4 VA: 0x7813DC4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7814800 Offset: 0x7814800 VA: 0x7814800 Slot: 13
	public virtual bool Invoke(ref Float.ParseState state, char c);

	// RVA: 0x7814814 Offset: 0x7814814 VA: 0x7814814 Slot: 14
	public virtual IAsyncResult BeginInvoke(ref Float.ParseState state, char c, AsyncCallback callback, object object);

	// RVA: 0x7814900 Offset: 0x7814900 VA: 0x7814900 Slot: 15
	public virtual bool EndInvoke(ref Float.ParseState state, IAsyncResult result);
}
