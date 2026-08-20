using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200024B RID: 587
	public interface IFaceGeneratorHandler
	{
		// Token: 0x060021E7 RID: 8679
		void ChangeToBodyCamera();

		// Token: 0x060021E8 RID: 8680
		void ChangeToEyeCamera();

		// Token: 0x060021E9 RID: 8681
		void ChangeToNoseCamera();

		// Token: 0x060021EA RID: 8682
		void ChangeToMouthCamera();

		// Token: 0x060021EB RID: 8683
		void ChangeToFaceCamera();

		// Token: 0x060021EC RID: 8684
		void ChangeToHairCamera();

		// Token: 0x060021ED RID: 8685
		void RefreshCharacterEntity();

		// Token: 0x060021EE RID: 8686
		void MakeVoice();

		// Token: 0x060021EF RID: 8687
		void MakeVoiceDelayed();

		// Token: 0x060021F0 RID: 8688
		void SetFacialAnimation(string faceAnimation, bool loop);

		// Token: 0x060021F1 RID: 8689
		void Done();

		// Token: 0x060021F2 RID: 8690
		void Cancel();

		// Token: 0x060021F3 RID: 8691
		void UndressCharacterEntity();

		// Token: 0x060021F4 RID: 8692
		void DressCharacterEntity();

		// Token: 0x060021F5 RID: 8693
		void DefaultFace();
	}
}
