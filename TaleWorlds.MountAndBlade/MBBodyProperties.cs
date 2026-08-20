using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001C2 RID: 450
	public static class MBBodyProperties
	{
		// Token: 0x06001950 RID: 6480 RVA: 0x0005385B File Offset: 0x00051A5B
		public static int GetNumEditableDeformKeys(int race, bool initialGender, int age)
		{
			return MBAPI.IMBFaceGen.GetNumEditableDeformKeys(race, initialGender, (float)age);
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0005386B File Offset: 0x00051A6B
		public static void GetParamsFromKey(ref FaceGenerationParams faceGenerationParams, BodyProperties bodyProperties, bool earsAreHidden, bool mouthHidden)
		{
			MBAPI.IMBFaceGen.GetParamsFromKey(ref faceGenerationParams, ref bodyProperties, earsAreHidden, mouthHidden);
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x0005387C File Offset: 0x00051A7C
		public static void GetParamsMax(int race, int curGender, int curAge, ref int hairNum, ref int beardNum, ref int faceTextureNum, ref int mouthTextureNum, ref int faceTattooNum, ref int soundNum, ref int eyebrowNum, ref float scale)
		{
			MBAPI.IMBFaceGen.GetParamsMax(race, curGender, (float)curAge, ref hairNum, ref beardNum, ref faceTextureNum, ref mouthTextureNum, ref faceTattooNum, ref soundNum, ref eyebrowNum, ref scale);
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x000538A6 File Offset: 0x00051AA6
		public static void GetZeroProbabilities(int race, int curGender, float curAge, ref float tattooZeroProbability)
		{
			MBAPI.IMBFaceGen.GetZeroProbabilities(race, curGender, curAge, ref tattooZeroProbability);
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x000538B6 File Offset: 0x00051AB6
		public static void ProduceNumericKeyWithParams(FaceGenerationParams faceGenerationParams, bool earsAreHidden, bool mouthIsHidden, ref BodyProperties bodyProperties)
		{
			MBAPI.IMBFaceGen.ProduceNumericKeyWithParams(ref faceGenerationParams, earsAreHidden, mouthIsHidden, ref bodyProperties);
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x000538C7 File Offset: 0x00051AC7
		public static void TransformFaceKeysToDefaultFace(ref FaceGenerationParams faceGenerationParams)
		{
			MBAPI.IMBFaceGen.TransformFaceKeysToDefaultFace(ref faceGenerationParams);
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x000538D4 File Offset: 0x00051AD4
		public static void ProduceNumericKeyWithDefaultValues(ref BodyProperties initialBodyProperties, bool earsAreHidden, bool mouthIsHidden, int race, int gender, int age)
		{
			MBAPI.IMBFaceGen.ProduceNumericKeyWithDefaultValues(ref initialBodyProperties, earsAreHidden, mouthIsHidden, race, gender, (float)age);
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x000538EC File Offset: 0x00051AEC
		public static BodyProperties GetRandomBodyProperties(int race, bool isFemale, BodyProperties bodyPropertiesMin, BodyProperties bodyPropertiesMax, int hairCoverType, int seed, string hairTags, string beardTags, string tatooTags, float variationAmount)
		{
			BodyProperties result = default(BodyProperties);
			MBAPI.IMBFaceGen.GetRandomBodyProperties(race, isFemale ? 1 : 0, ref bodyPropertiesMin, ref bodyPropertiesMax, hairCoverType, seed, hairTags, beardTags, tatooTags, variationAmount, ref result);
			return result;
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x00053928 File Offset: 0x00051B28
		public static DeformKeyData GetDeformKeyData(int keyNo, int race, int gender, int age)
		{
			DeformKeyData result = default(DeformKeyData);
			MBAPI.IMBFaceGen.GetDeformKeyData(keyNo, ref result, race, gender, (float)age);
			return result;
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x0005394F File Offset: 0x00051B4F
		public static int GetFaceGenInstancesLength(int race, int gender, int age)
		{
			return MBAPI.IMBFaceGen.GetFaceGenInstancesLength(race, gender, (float)age);
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x0005395F File Offset: 0x00051B5F
		public static bool EnforceConstraints(ref FaceGenerationParams faceGenerationParams)
		{
			return MBAPI.IMBFaceGen.EnforceConstraints(ref faceGenerationParams);
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x0005396C File Offset: 0x00051B6C
		public static float GetScaleFromKey(int race, int gender, BodyProperties bodyProperties)
		{
			return MBAPI.IMBFaceGen.GetScaleFromKey(race, gender, ref bodyProperties);
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0005397C File Offset: 0x00051B7C
		public static int GetHairColorCount(int race, int curGender, int age)
		{
			return MBAPI.IMBFaceGen.GetHairColorCount(race, curGender, (float)age);
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0005398C File Offset: 0x00051B8C
		public static List<uint> GetHairColorGradientPoints(int race, int curGender, int age)
		{
			int hairColorCount = MBBodyProperties.GetHairColorCount(race, curGender, age);
			List<uint> list = new List<uint>();
			Vec3[] array = new Vec3[hairColorCount];
			MBAPI.IMBFaceGen.GetHairColorGradientPoints(race, curGender, (float)age, array);
			foreach (Vec3 vec in array)
			{
				list.Add(MBMath.ColorFromRGBA(vec.x, vec.y, vec.z, 1f));
			}
			return list;
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x000539FB File Offset: 0x00051BFB
		public static int GetTatooColorCount(int race, int curGender, int age)
		{
			return MBAPI.IMBFaceGen.GetTatooColorCount(race, curGender, (float)age);
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x00053A0C File Offset: 0x00051C0C
		public static List<uint> GetTatooColorGradientPoints(int race, int curGender, int age)
		{
			int tatooColorCount = MBBodyProperties.GetTatooColorCount(race, curGender, age);
			List<uint> list = new List<uint>();
			Vec3[] array = new Vec3[tatooColorCount];
			MBAPI.IMBFaceGen.GetTatooColorGradientPoints(race, curGender, (float)age, array);
			foreach (Vec3 vec in array)
			{
				list.Add(MBMath.ColorFromRGBA(vec.x, vec.y, vec.z, 1f));
			}
			return list;
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x00053A7B File Offset: 0x00051C7B
		public static int GetSkinColorCount(int race, int curGender, int age)
		{
			return MBAPI.IMBFaceGen.GetSkinColorCount(race, curGender, (float)age);
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x00053A8B File Offset: 0x00051C8B
		public static BodyMeshMaturityType GetMaturityType(float age)
		{
			return (BodyMeshMaturityType)MBAPI.IMBFaceGen.GetMaturityType(age);
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x00053A98 File Offset: 0x00051C98
		public static void FlushFaceCache()
		{
			MBAPI.IMBFaceGen.FlushFaceCache();
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x00053AA4 File Offset: 0x00051CA4
		public static string[] GetRaceIds()
		{
			return MBAPI.IMBFaceGen.GetRaceIds().Split(new char[]
			{
				';'
			});
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x00053AC0 File Offset: 0x00051CC0
		public static int[] GetHairIndicesByTag(int race, int curGender, float age, string tag)
		{
			return MBAPI.IMBFaceGen.GetHairIndicesByTag(race, curGender, age, tag).Split(new char[]
			{
				','
			}).Where(delegate(string x)
			{
				int num;
				return int.TryParse(x, out num);
			}).Select(new Func<string, int>(int.Parse)).ToArray<int>();
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x00053B28 File Offset: 0x00051D28
		public static int[] GetFacialIndicesByTag(int race, int curGender, float age, string tag)
		{
			return MBAPI.IMBFaceGen.GetFacialIndicesByTag(race, curGender, age, tag).Split(new char[]
			{
				','
			}).Where(delegate(string x)
			{
				int num;
				return int.TryParse(x, out num);
			}).Select(new Func<string, int>(int.Parse)).ToArray<int>();
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x00053B90 File Offset: 0x00051D90
		public static int[] GetTattooIndicesByTag(int race, int curGender, float age, string tag)
		{
			return MBAPI.IMBFaceGen.GetTattooIndicesByTag(race, curGender, age, tag).Split(new char[]
			{
				','
			}).Where(delegate(string x)
			{
				int num;
				return int.TryParse(x, out num);
			}).Select(new Func<string, int>(int.Parse)).ToArray<int>();
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x00053BF8 File Offset: 0x00051DF8
		public static List<uint> GetSkinColorGradientPoints(int race, int curGender, int age)
		{
			int skinColorCount = MBBodyProperties.GetSkinColorCount(race, curGender, age);
			List<uint> list = new List<uint>();
			Vec3[] array = new Vec3[skinColorCount];
			MBAPI.IMBFaceGen.GetSkinColorGradientPoints(race, curGender, (float)age, array);
			foreach (Vec3 vec in array)
			{
				list.Add(MBMath.ColorFromRGBA(vec.x, vec.y, vec.z, 1f));
			}
			return list;
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x00053C68 File Offset: 0x00051E68
		public static List<bool> GetVoiceTypeUsableForPlayerData(int race, int curGender, float age, int voiceTypeCount)
		{
			bool[] array = new bool[voiceTypeCount];
			MBAPI.IMBFaceGen.GetVoiceTypeUsableForPlayerData(race, curGender, age, array);
			return new List<bool>(array);
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x00053C90 File Offset: 0x00051E90
		public static void SetHair(ref BodyProperties bodyProperties, int hair, int beard, int tattoo)
		{
			FaceGenerationParams faceGenerationParams = FaceGenerationParams.Create();
			MBBodyProperties.GetParamsFromKey(ref faceGenerationParams, bodyProperties, false, false);
			if (hair > -1)
			{
				faceGenerationParams.CurrentHair = hair;
			}
			if (beard > -1)
			{
				faceGenerationParams.CurrentBeard = beard;
			}
			if (tattoo > -1)
			{
				faceGenerationParams.CurrentFaceTattoo = tattoo;
			}
			MBBodyProperties.ProduceNumericKeyWithParams(faceGenerationParams, false, false, ref bodyProperties);
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x00053CE0 File Offset: 0x00051EE0
		public static void SetBody(ref BodyProperties bodyProperties, int build, int weight)
		{
			FaceGenerationParams faceGenerationParams = FaceGenerationParams.Create();
			MBBodyProperties.GetParamsFromKey(ref faceGenerationParams, bodyProperties, false, false);
			MBBodyProperties.ProduceNumericKeyWithParams(faceGenerationParams, false, false, ref bodyProperties);
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00053D14 File Offset: 0x00051F14
		public static void SetPigmentation(ref BodyProperties bodyProperties, int skinColor, int hairColor, int eyeColor)
		{
			FaceGenerationParams faceGenerationParams = FaceGenerationParams.Create();
			MBBodyProperties.GetParamsFromKey(ref faceGenerationParams, bodyProperties, false, false);
			MBBodyProperties.ProduceNumericKeyWithParams(faceGenerationParams, false, false, ref bodyProperties);
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x00053D4C File Offset: 0x00051F4C
		public static void GenerateParentKey(BodyProperties childBodyProperties, int race, ref BodyProperties motherBodyProperties, ref BodyProperties fatherBodyProperties)
		{
			FaceGenerationParams faceGenerationParams = FaceGenerationParams.Create();
			FaceGenerationParams faceGenerationParams2 = FaceGenerationParams.Create();
			FaceGenerationParams faceGenerationParams3 = FaceGenerationParams.Create();
			MBBodyProperties.GenerationType[] array = new MBBodyProperties.GenerationType[4];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (MBBodyProperties.GenerationType)MBRandom.RandomInt(2);
			}
			MBBodyProperties.GetParamsFromKey(ref faceGenerationParams, childBodyProperties, false, false);
			int faceGenInstancesLength = MBBodyProperties.GetFaceGenInstancesLength(race, faceGenerationParams.CurrentGender, (int)faceGenerationParams.CurrentAge);
			for (int j = 0; j < faceGenInstancesLength; j++)
			{
				DeformKeyData deformKeyData = MBBodyProperties.GetDeformKeyData(j, race, faceGenerationParams.CurrentGender, (int)faceGenerationParams.CurrentAge);
				if (deformKeyData.GroupId >= 0 && deformKeyData.GroupId != 0 && deformKeyData.GroupId != 5 && deformKeyData.GroupId != 6)
				{
					float num = MBRandom.RandomFloat * MathF.Min(faceGenerationParams.KeyWeights[j], 1f - faceGenerationParams.KeyWeights[j]);
					if (array[deformKeyData.GroupId - 1] == MBBodyProperties.GenerationType.FromMother)
					{
						faceGenerationParams3.KeyWeights[j] = faceGenerationParams.KeyWeights[j];
						faceGenerationParams2.KeyWeights[j] = faceGenerationParams.KeyWeights[j] + num;
					}
					else if (array[deformKeyData.GroupId - 1] == MBBodyProperties.GenerationType.FromFather)
					{
						faceGenerationParams2.KeyWeights[j] = faceGenerationParams.KeyWeights[j];
						faceGenerationParams3.KeyWeights[j] = faceGenerationParams.KeyWeights[j] + num;
					}
					else
					{
						faceGenerationParams3.KeyWeights[j] = faceGenerationParams.KeyWeights[j] + num;
						faceGenerationParams2.KeyWeights[j] = faceGenerationParams.KeyWeights[j] - num;
					}
				}
			}
			faceGenerationParams2.CurrentAge = faceGenerationParams.CurrentAge + (float)MBRandom.RandomInt(18, 25);
			float num2;
			faceGenerationParams2.SetRandomParamsExceptKeys(race, 0, (int)faceGenerationParams2.CurrentAge, out num2);
			faceGenerationParams2.CurrentFaceTattoo = 0;
			faceGenerationParams3.CurrentAge = faceGenerationParams.CurrentAge + (float)MBRandom.RandomInt(18, 22);
			float num3;
			faceGenerationParams3.SetRandomParamsExceptKeys(race, 1, (int)faceGenerationParams3.CurrentAge, out num3);
			faceGenerationParams3.CurrentFaceTattoo = 0;
			faceGenerationParams3.HeightMultiplier = faceGenerationParams2.HeightMultiplier * MBRandom.RandomFloatRanged(0.7f, 0.9f);
			if (faceGenerationParams3.CurrentHair == 0)
			{
				faceGenerationParams3.CurrentHair = 1;
			}
			float num4 = MBRandom.RandomFloat * MathF.Min(faceGenerationParams.CurrentSkinColorOffset, 1f - faceGenerationParams.CurrentSkinColorOffset);
			float num5 = MBRandom.RandomFloat * MathF.Min(faceGenerationParams.CurrentHairColorOffset, 1f - faceGenerationParams.CurrentHairColorOffset);
			int num6 = MBRandom.RandomInt(2);
			if (num6 == 1)
			{
				faceGenerationParams2.CurrentSkinColorOffset = faceGenerationParams.CurrentSkinColorOffset + num4;
				faceGenerationParams3.CurrentSkinColorOffset = faceGenerationParams.CurrentSkinColorOffset - num4;
			}
			else
			{
				faceGenerationParams2.CurrentSkinColorOffset = faceGenerationParams.CurrentSkinColorOffset - num4;
				faceGenerationParams3.CurrentSkinColorOffset = faceGenerationParams.CurrentSkinColorOffset + num4;
			}
			if (num6 == 1)
			{
				faceGenerationParams2.CurrentHairColorOffset = faceGenerationParams.CurrentHairColorOffset + num5;
				faceGenerationParams3.CurrentHairColorOffset = faceGenerationParams.CurrentHairColorOffset - num5;
			}
			else
			{
				faceGenerationParams2.CurrentHairColorOffset = faceGenerationParams.CurrentHairColorOffset - num5;
				faceGenerationParams3.CurrentHairColorOffset = faceGenerationParams.CurrentHairColorOffset + num5;
			}
			MBBodyProperties.ProduceNumericKeyWithParams(faceGenerationParams3, false, false, ref motherBodyProperties);
			MBBodyProperties.ProduceNumericKeyWithParams(faceGenerationParams2, false, false, ref fatherBodyProperties);
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x0005403C File Offset: 0x0005223C
		public static BodyProperties GetBodyPropertiesWithAge(ref BodyProperties bodyProperties, float age)
		{
			FaceGenerationParams faceGenerationParams = default(FaceGenerationParams);
			MBBodyProperties.GetParamsFromKey(ref faceGenerationParams, bodyProperties, false, false);
			faceGenerationParams.CurrentAge = age;
			BodyProperties result = default(BodyProperties);
			MBBodyProperties.ProduceNumericKeyWithParams(faceGenerationParams, false, false, ref result);
			return result;
		}

		// Token: 0x020004ED RID: 1261
		public enum GenerationType
		{
			// Token: 0x04001C86 RID: 7302
			FromMother,
			// Token: 0x04001C87 RID: 7303
			FromFather,
			// Token: 0x04001C88 RID: 7304
			Count
		}
	}
}
