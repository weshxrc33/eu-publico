// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public enum SettingsTransferStatus // TypeDefIndex: 10226
{

	// Fields
	public int value__; // 0x0
	public const SettingsTransferStatus NONE = 0;
	public const SettingsTransferStatus NOTFOUNDBYACCOUNT = 1;
	public const SettingsTransferStatus NOTEXISTSAMEVERSION = 2;
	public const SettingsTransferStatus FOUNDSAMEVERSION = 3;
	public const SettingsTransferStatus UPLOADVERSIONERR = 4;
}
