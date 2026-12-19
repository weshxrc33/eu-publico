// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class PackedResconfUrls // TypeDefIndex: 39224
{

	// Fields
	public const uint Magic = 274132788;
	public const uint Version = 1;
	public PackedStrings m_PackedStrs; // 0x10
	public int CompactOffset; // 0x18
	public int PackedCount; // 0x1C
	public int CompactEnd; // 0x20
	public int NonCompactEnd; // 0x24
	public int OverwriteCount; // 0x28
	public List<string> AdditionalUrls; // 0x30
	public List<string> AdditionalCompactUrls; // 0x38

	// Methods

	// RVA: 0x728EC80 Offset: 0x728EC80 VA: 0x728EC80
	public void PrintSize(string label) { }

	// RVA: 0x728EC84 Offset: 0x728EC84 VA: 0x728EC84
	public void Release() { }

	// RVA: 0x728EC94 Offset: 0x728EC94 VA: 0x728EC94
	private void UpdateCnt() { }

	// RVA: 0x728ECCC Offset: 0x728ECCC VA: 0x728ECCC
	public void AddUrl(bool compact, string url) { }

	// RVA: 0x728EDAC Offset: 0x728EDAC VA: 0x728EDAC
	public void OverwriteUrl(int index, bool compact, string url) { }

	// RVA: 0x728EEAC Offset: 0x728EEAC VA: 0x728EEAC
	public string GetUrl(int index, bool compact) { }

	// RVA: 0x728EFB0 Offset: 0x728EFB0 VA: 0x728EFB0
	public static PackedResconfUrls Deserialize(byte[] bs, ref int p) { }

	// RVA: 0x728F1D4 Offset: 0x728F1D4 VA: 0x728F1D4
	public static PackedResconfUrls DeserializeLazy(PackedStringsFile.BlobReader r, PackedStringsFile file) { }

	// RVA: 0x728F124 Offset: 0x728F124 VA: 0x728F124
	public void .ctor() { }
}
