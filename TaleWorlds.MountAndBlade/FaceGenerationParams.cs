using System;
using System.Runtime.InteropServices;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000220 RID: 544
	[EngineStruct("Face_generation_params", false, null)]
	public struct FaceGenerationParams
	{
		// Token: 0x06001FC0 RID: 8128 RVA: 0x0006E2C0 File Offset: 0x0006C4C0
		public static FaceGenerationParams Create()
		{
			FaceGenerationParams result;
			result.Seed = 0;
			result.CurrentBeard = 0;
			result.CurrentHair = 0;
			result.CurrentEyebrow = 0;
			result.IsHairFlipped = false;
			result.CurrentRace = 0;
			result.CurrentGender = 0;
			result.CurrentFaceTexture = 0;
			result.CurrentMouthTexture = 0;
			result.CurrentFaceTattoo = 0;
			result.CurrentVoice = 0;
			result.HairFilter = 0;
			result.BeardFilter = 0;
			result.TattooFilter = 0;
			result.FaceTextureFilter = 0;
			result.TattooZeroProbability = 0f;
			result.KeyWeights = new float[320];
			result.CurrentAge = 0f;
			result.CurrentWeight = 0f;
			result.CurrentBuild = 0f;
			result.CurrentSkinColorOffset = 0f;
			result.CurrentHairColorOffset = 0f;
			result.CurrentEyeColorOffset = 0f;
			result.FaceDirtAmount = 0f;
			result.CurrentFaceTattooColorOffset1 = 0f;
			result.HeightMultiplier = 0f;
			result.VoicePitch = 0f;
			result.UseCache = false;
			result.UseGpuMorph = false;
			result.Padding2 = false;
			result.FaceCacheId = 0;
			return result;
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x0006E3FC File Offset: 0x0006C5FC
		public void SetRaceGenderAndAdjustParams(int race, int gender, int curAge)
		{
			this.CurrentGender = gender;
			this.CurrentRace = race;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			float num8 = 0f;
			MBBodyProperties.GetParamsMax(race, gender, curAge, ref num, ref num2, ref num3, ref num4, ref num7, ref num6, ref num5, ref num8);
			this.CurrentHair = MBMath.ClampInt(this.CurrentHair, 0, num - 1);
			this.CurrentBeard = MBMath.ClampInt(this.CurrentBeard, 0, num2 - 1);
			this.CurrentFaceTexture = MBMath.ClampInt(this.CurrentFaceTexture, 0, num3 - 1);
			this.CurrentMouthTexture = MBMath.ClampInt(this.CurrentMouthTexture, 0, num4 - 1);
			this.CurrentFaceTattoo = MBMath.ClampInt(this.CurrentFaceTattoo, 0, num7 - 1);
			this.CurrentVoice = MBMath.ClampInt(this.CurrentVoice, 0, num6 - 1);
			this.VoicePitch = MBMath.ClampFloat(this.VoicePitch, 0f, 1f);
			this.CurrentEyebrow = MBMath.ClampInt(this.CurrentEyebrow, 0, num5 - 1);
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x0006E4F8 File Offset: 0x0006C6F8
		public void SetRandomParamsExceptKeys(int race, int gender, int minAge, out float scale)
		{
			int maxValue = 0;
			int maxValue2 = 0;
			int maxValue3 = 0;
			int maxValue4 = 0;
			int maxValue5 = 0;
			int maxValue6 = 0;
			int maxValue7 = 0;
			scale = 0f;
			MBBodyProperties.GetParamsMax(race, gender, minAge, ref maxValue, ref maxValue2, ref maxValue3, ref maxValue4, ref maxValue7, ref maxValue6, ref maxValue5, ref scale);
			this.CurrentHair = MBRandom.RandomInt(maxValue);
			this.CurrentBeard = MBRandom.RandomInt(maxValue2);
			this.CurrentFaceTexture = MBRandom.RandomInt(maxValue3);
			this.CurrentMouthTexture = MBRandom.RandomInt(maxValue4);
			this.CurrentFaceTattoo = MBRandom.RandomInt(maxValue7);
			this.CurrentVoice = MBRandom.RandomInt(maxValue6);
			this.VoicePitch = MBRandom.RandomFloat;
			this.CurrentEyebrow = MBRandom.RandomInt(maxValue5);
			this.CurrentSkinColorOffset = MBRandom.RandomFloat;
			this.CurrentHairColorOffset = MBRandom.RandomFloat;
			this.CurrentEyeColorOffset = MBRandom.RandomFloat;
			this.CurrentFaceTattooColorOffset1 = MBRandom.RandomFloat;
			this.HeightMultiplier = MBRandom.RandomFloat;
		}

		// Token: 0x04000ADC RID: 2780
		public int Seed;

		// Token: 0x04000ADD RID: 2781
		public int CurrentBeard;

		// Token: 0x04000ADE RID: 2782
		public int CurrentHair;

		// Token: 0x04000ADF RID: 2783
		public int CurrentEyebrow;

		// Token: 0x04000AE0 RID: 2784
		public int CurrentRace;

		// Token: 0x04000AE1 RID: 2785
		public int CurrentGender;

		// Token: 0x04000AE2 RID: 2786
		public int CurrentFaceTexture;

		// Token: 0x04000AE3 RID: 2787
		public int CurrentMouthTexture;

		// Token: 0x04000AE4 RID: 2788
		public int CurrentFaceTattoo;

		// Token: 0x04000AE5 RID: 2789
		public int CurrentVoice;

		// Token: 0x04000AE6 RID: 2790
		public int HairFilter;

		// Token: 0x04000AE7 RID: 2791
		public int BeardFilter;

		// Token: 0x04000AE8 RID: 2792
		public int TattooFilter;

		// Token: 0x04000AE9 RID: 2793
		public int FaceTextureFilter;

		// Token: 0x04000AEA RID: 2794
		public float TattooZeroProbability;

		// Token: 0x04000AEB RID: 2795
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 320)]
		public float[] KeyWeights;

		// Token: 0x04000AEC RID: 2796
		public float CurrentAge;

		// Token: 0x04000AED RID: 2797
		public float CurrentWeight;

		// Token: 0x04000AEE RID: 2798
		public float CurrentBuild;

		// Token: 0x04000AEF RID: 2799
		public float CurrentSkinColorOffset;

		// Token: 0x04000AF0 RID: 2800
		public float CurrentHairColorOffset;

		// Token: 0x04000AF1 RID: 2801
		public float CurrentEyeColorOffset;

		// Token: 0x04000AF2 RID: 2802
		public float FaceDirtAmount;

		// Token: 0x04000AF3 RID: 2803
		public float CurrentFaceTattooColorOffset1;

		// Token: 0x04000AF4 RID: 2804
		public float HeightMultiplier;

		// Token: 0x04000AF5 RID: 2805
		public float VoicePitch;

		// Token: 0x04000AF6 RID: 2806
		[MarshalAs(UnmanagedType.U1)]
		public bool IsHairFlipped;

		// Token: 0x04000AF7 RID: 2807
		[MarshalAs(UnmanagedType.U1)]
		public bool UseCache;

		// Token: 0x04000AF8 RID: 2808
		[MarshalAs(UnmanagedType.U1)]
		public bool UseGpuMorph;

		// Token: 0x04000AF9 RID: 2809
		[MarshalAs(UnmanagedType.U1)]
		public bool Padding2;

		// Token: 0x04000AFA RID: 2810
		public int FaceCacheId;
	}
}
