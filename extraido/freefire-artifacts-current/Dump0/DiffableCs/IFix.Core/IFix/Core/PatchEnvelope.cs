// Dll : IFix.Core.dll
// Namespace: IFix.Core
public static class PatchEnvelope // TypeDefIndex: 43915
{

	// Fields
	private static readonly byte[] Magic; // 0x0
	private static readonly byte[] SignatureDomain; // 0x8

	// Methods

	// RVA: 0x87E74E4 Offset: 0x87E74E4 VA: 0x87E74E4
	public static byte[] CreateSignedData(byte[] payload) { }

	// RVA: 0x87E2D0C Offset: 0x87E2D0C VA: 0x87E2D0C
	public static byte[] ReadAndVerify(Stream input, PatchSignatureVerifier verifySignature) { }

	// RVA: 0x87E78C8 Offset: 0x87E78C8 VA: 0x87E78C8
	private static void ValidatePayload(byte[] payload) { }

	// RVA: 0x87E7948 Offset: 0x87E7948 VA: 0x87E7948
	private static byte[] ReadExact(BinaryReader reader, int count, string fieldName) { }

	// RVA: 0x87E7A1C Offset: 0x87E7A1C VA: 0x87E7A1C
	private static bool EqualBytes(byte[] left, byte[] right) { }

	// RVA: 0x87E7C1C Offset: 0x87E7C1C VA: 0x87E7C1C
	private static void .cctor() { }
}
