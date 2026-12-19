// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
internal interface IRegFormCallback // TypeDefIndex: 39758
{

	// Methods

	//  Slot: 0
	public abstract void onRegFormCompleted(string regFormRetJson);

	//  Slot: 1
	public abstract void onRegFormShown();

	//  Slot: 2
	public abstract void onRegFormClosed(int closeType);

	//  Slot: 3
	public abstract void onGetUserVerificationInfo(string retJson);

	//  Slot: 4
	public abstract void onGetIdentificationFormRequirement(string retJson);

	//  Slot: 5
	public abstract void onBindGuardianEmail(string retJson);
}
