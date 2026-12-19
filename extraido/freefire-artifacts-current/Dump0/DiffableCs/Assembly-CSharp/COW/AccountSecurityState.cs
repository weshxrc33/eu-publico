// Dll : Assembly-CSharp.dll
// Namespace: COW
public enum AccountSecurityState // TypeDefIndex: 26712
{

	// Fields
	public int value__; // 0x0
	public const AccountSecurityState None = 0;
	public const AccountSecurityState Guest = 1;
	public const AccountSecurityState BindPlatformOnly = 2;
	public const AccountSecurityState WaitforBind = 3;
	public const AccountSecurityState WaitforUnbind = 4;
	public const AccountSecurityState WaitforRebind = 5;
	public const AccountSecurityState AllBindingInLock = 6;
	public const AccountSecurityState AllBinding = 7;
}
