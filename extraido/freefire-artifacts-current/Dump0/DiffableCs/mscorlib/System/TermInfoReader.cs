// Dll : mscorlib.dll
// Namespace: System
internal class TermInfoReader // TypeDefIndex: 40212
{

	// Fields
	private int boolSize; // 0x10
	private int numSize; // 0x14
	private int strOffsets; // 0x18
	private byte[] buffer; // 0x20
	private int booleansOffset; // 0x28
	private int intOffset; // 0x2C

	// Methods

	// RVA: 0x8BD0138 Offset: 0x8BD0138 VA: 0x8BD0138
	public void .ctor(string term, string filename) { }

	// RVA: 0x8BD0414 Offset: 0x8BD0414 VA: 0x8BD0414
	public void .ctor(string term, byte[] buffer) { }

	// RVA: 0x8BD7CD8 Offset: 0x8BD7CD8 VA: 0x8BD7CD8
	private void DetermineVersion(short magic) { }

	// RVA: 0x8BD7A98 Offset: 0x8BD7A98 VA: 0x8BD7A98
	private void ReadHeader(byte[] buffer, ref int position) { }

	// RVA: 0x8BD7C18 Offset: 0x8BD7C18 VA: 0x8BD7C18
	private void ReadNames(byte[] buffer, ref int position) { }

	// RVA: 0x8BD0FC0 Offset: 0x8BD0FC0 VA: 0x8BD0FC0
	public int Get(TermInfoNumbers number) { }

	// RVA: 0x8BD0E80 Offset: 0x8BD0E80 VA: 0x8BD0E80
	public string Get(TermInfoStrings tstr) { }

	// RVA: 0x8BD60EC Offset: 0x8BD60EC VA: 0x8BD60EC
	public byte[] GetStringBytes(TermInfoStrings tstr) { }

	// RVA: 0x8BD7D80 Offset: 0x8BD7D80 VA: 0x8BD7D80
	private short GetInt16(byte[] buffer, int offset) { }

	// RVA: 0x8BD7DD4 Offset: 0x8BD7DD4 VA: 0x8BD7DD4
	private string GetString(byte[] buffer, int offset) { }

	// RVA: 0x8BD7E70 Offset: 0x8BD7E70 VA: 0x8BD7E70
	private byte[] GetStringBytes(byte[] buffer, int offset) { }
}
