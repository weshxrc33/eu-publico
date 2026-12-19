// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DefaultMember("Item")]
public class MutableString // TypeDefIndex: 39009
{

	// Fields
	public static bool FallbackToSb; // 0x0
	public static bool FallbackToEncodingGetString; // 0x1
	public static bool FallbackToEncodingGetStringIfNotCompleted; // 0x2
	private string m_str; // 0x10
	private int m_Cap; // 0x18
	private int m_Length; // 0x1C
	private StringBuilder m_sb; // 0x20
	private int* p_length; // 0x28
	private char* p_chars; // 0x30

	// Properties
	public char Item { get; set; }
	public int Length { get; set; }
	public int Capacity { get; }

	// Methods

	// RVA: 0x71AC6A0 Offset: 0x71AC6A0 VA: 0x71AC6A0
	public void .ctor(int cap, bool fallback = false, bool canFallback = true) { }

	// RVA: 0x71AC85C Offset: 0x71AC85C VA: 0x71AC85C
	public char get_Item(int i) { }

	// RVA: 0x71AC88C Offset: 0x71AC88C VA: 0x71AC88C
	public void set_Item(int i, char value) { }

	// RVA: 0x71AC8BC Offset: 0x71AC8BC VA: 0x71AC8BC
	public int get_Length() { }

	// RVA: 0x71AC8D8 Offset: 0x71AC8D8 VA: 0x71AC8D8
	public void set_Length(int value) { }

	// RVA: 0x71AC8F4 Offset: 0x71AC8F4 VA: 0x71AC8F4
	public int get_Capacity() { }

	// RVA: 0x71AC8FC Offset: 0x71AC8FC VA: 0x71AC8FC
	public void Clear() { }

	// RVA: 0x71AC91C Offset: 0x71AC91C VA: 0x71AC91C Slot: 3
	public override string ToString() { }

	// RVA: 0x71AC984 Offset: 0x71AC984 VA: 0x71AC984
	private void UpdateStrLength() { }

	// RVA: 0x71AC9F0 Offset: 0x71AC9F0 VA: 0x71AC9F0
	public string AquireString() { }

	// RVA: 0x71ACAA0 Offset: 0x71ACAA0 VA: 0x71ACAA0
	public void EnsureSpace(int additionalCnt) { }

	// RVA: 0x71AC7E0 Offset: 0x71AC7E0 VA: 0x71AC7E0
	protected void SetCap(int cap) { }

	// RVA: 0x71ACC54 Offset: 0x71ACC54 VA: 0x71ACC54
	public void Append(char c) { }

	// RVA: 0x71ACCD8 Offset: 0x71ACCD8 VA: 0x71ACCD8
	public void Append(char* cs, int charCount) { }

	// RVA: 0x71ACE10 Offset: 0x71ACE10 VA: 0x71ACE10
	public void Append(byte[] cs, int startIndex, int charCount) { }

	// RVA: 0x71ACF5C Offset: 0x71ACF5C VA: 0x71ACF5C
	public void Append(byte* cs, int charCount) { }

	// RVA: 0x71AD094 Offset: 0x71AD094 VA: 0x71AD094
	public void Append(byte* cs, int startIndex, int charCount) { }

	// RVA: 0x71AD1D8 Offset: 0x71AD1D8 VA: 0x71AD1D8
	public void Append(string s) { }

	// RVA: 0x71AD2B0 Offset: 0x71AD2B0 VA: 0x71AD2B0
	public void Append(string s, int startIndex, int charCount) { }

	// RVA: 0x71AD398 Offset: 0x71AD398 VA: 0x71AD398
	internal void Append(byte* bytes, int byteCount, Encoding encoding) { }

	// RVA: 0x71AD488 Offset: 0x71AD488 VA: 0x71AD488
	public void Append(byte[] bs, int start, int count, Encoding encoding) { }

	// RVA: 0x71AD6DC Offset: 0x71AD6DC VA: 0x71AD6DC
	public void Append(int num) { }

	// RVA: 0x71ADA1C Offset: 0x71ADA1C VA: 0x71ADA1C
	public void Append(float valueF, int accuracy = 2) { }

	// RVA: 0x71ADFBC Offset: 0x71ADFBC VA: 0x71ADFBC
	public void AppendMinOrSec(int min) { }

	// RVA: 0x71AE0D8 Offset: 0x71AE0D8 VA: 0x71AE0D8
	public void AppendMinAndSec(int min, int sec) { }

	// RVA: 0x71AE188 Offset: 0x71AE188 VA: 0x71AE188
	public static void SetLabelText(UILabel label, MutableString s) { }

	// RVA: 0x71AE1D8 Offset: 0x71AE1D8 VA: 0x71AE1D8
	private static void .cctor() { }
}
