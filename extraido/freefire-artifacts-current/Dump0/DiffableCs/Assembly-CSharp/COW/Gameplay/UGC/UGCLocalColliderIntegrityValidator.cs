// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCLocalColliderIntegrityValidator // TypeDefIndex: 33285
{

	// Fields
	private const string COLLIDER_COMMON_NAME = ".ColliderCommon_";

	// Methods

	// RVA: 0x58F421C Offset: 0x58F421C VA: 0x58F421C
	public static UGCLocalColliderIntegrityValidator.Result Validate(KDFKENAAPJP resContentData, KMNIGEHBLMD downloadDesc) { }

	// RVA: 0x58F43C0 Offset: 0x58F43C0 VA: 0x58F43C0
	private static List<UGCLocalColliderIntegrityValidator.FileToValidate> CollectFilesToValidate(KDFKENAAPJP resContentData, KMNIGEHBLMD downloadDesc, out UGCLocalColliderIntegrityValidator.Result error) { }

	// RVA: 0x58F4E18 Offset: 0x58F4E18 VA: 0x58F4E18
	private static UGCLocalColliderIntegrityValidator.Result ValidateFiles(List<UGCLocalColliderIntegrityValidator.FileToValidate> files) { }

	// RVA: 0x58F4D74 Offset: 0x58F4D74 VA: 0x58F4D74
	private static UGCLocalColliderIntegrityValidator.Result CreateSuccessResult() { }

	// RVA: 0x58F4C1C Offset: 0x58F4C1C VA: 0x58F4C1C
	private static UGCLocalColliderIntegrityValidator.Result CreateFailureResult(UGCLocalColliderIntegrityValidator.FileToValidate file, UGCLocalColliderIntegrityValidator.EErrorType errorType, string actualSHA1, string errorMessage) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EErrorType // TypeDefIndex: 33282
{

	// Fields
	public int value__; // 0x0
	public const UGCLocalColliderIntegrityValidator.EErrorType None = 0;
	public const UGCLocalColliderIntegrityValidator.EErrorType MissingFile = 1;
	public const UGCLocalColliderIntegrityValidator.EErrorType HashMismatch = 2;
	public const UGCLocalColliderIntegrityValidator.EErrorType ReadFailed = 3;
	public const UGCLocalColliderIntegrityValidator.EErrorType InvalidMetadata = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Result // TypeDefIndex: 33283
{

	// Fields
	public bool Success; // 0x10
	public UGCLocalColliderIntegrityValidator.EErrorType ErrorType; // 0x14
	public string FileName; // 0x18
	public string ExpectedSHA1; // 0x20
	public string ActualSHA1; // 0x28
	public string ErrorMessage; // 0x30

	// Methods

	// RVA: 0x58F537C Offset: 0x58F537C VA: 0x58F537C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FileToValidate // TypeDefIndex: 33284
{

	// Fields
	public string FileName; // 0x10
	public string FullPath; // 0x18
	public string ExpectedSHA1; // 0x20

	// Methods

	// RVA: 0x58F5374 Offset: 0x58F5374 VA: 0x58F5374
	public void .ctor() { }
}
