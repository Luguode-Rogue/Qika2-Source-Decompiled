using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200021E RID: 542
	public class FaceGen : IFaceGen
	{
		// Token: 0x06001FA8 RID: 8104 RVA: 0x0006DF88 File Offset: 0x0006C188
		private FaceGen()
		{
			this._raceNamesDictionary = new Dictionary<string, int>();
			this._raceNamesArray = MBAPI.IMBFaceGen.GetRaceIds().Split(new char[]
			{
				';'
			});
			for (int i = 0; i < this._raceNamesArray.Length; i++)
			{
				this._raceNamesDictionary[this._raceNamesArray[i]] = i;
			}
			this._monstersDictionary = new Dictionary<string, Monster>();
			this._monstersArray = new Monster[this._raceNamesArray.Length];
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x0006E00B File Offset: 0x0006C20B
		public static void CreateInstance()
		{
			FaceGen.SetInstance(new FaceGen());
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x0006E018 File Offset: 0x0006C218
		public Monster GetMonster(string monsterID)
		{
			Monster @object;
			if (!this._monstersDictionary.TryGetValue(monsterID, out @object))
			{
				@object = Game.Current.ObjectManager.GetObject<Monster>(monsterID);
				this._monstersDictionary[monsterID] = @object;
			}
			return @object;
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x0006E054 File Offset: 0x0006C254
		public Monster GetMonsterWithSuffix(int race, string suffix)
		{
			return this.GetMonster(this._raceNamesArray[race] + suffix);
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x0006E06C File Offset: 0x0006C26C
		public Monster GetBaseMonsterFromRace(int race)
		{
			if (race >= 0 && race < this._monstersArray.Length)
			{
				Monster monster = this._monstersArray[race];
				if (monster == null)
				{
					monster = Game.Current.ObjectManager.GetObject<Monster>(this._raceNamesArray[race]);
					this._monstersArray[race] = monster;
				}
				return monster;
			}
			Debug.FailedAssert("Monster race index is out of bounds: " + race, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\FaceGen.cs", "GetBaseMonsterFromRace", 65);
			return null;
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x0006E0DC File Offset: 0x0006C2DC
		public BodyProperties GetRandomBodyProperties(int race, bool isFemale, BodyProperties bodyPropertiesMin, BodyProperties bodyPropertiesMax, int hairCoverType, int seed, string hairTags, string beardTags, string tattooTags, float variationAmount)
		{
			return MBBodyProperties.GetRandomBodyProperties(race, isFemale, bodyPropertiesMin, bodyPropertiesMax, hairCoverType, seed, hairTags, beardTags, tattooTags, variationAmount);
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x0006E0FF File Offset: 0x0006C2FF
		void IFaceGen.GenerateParentBody(BodyProperties childBodyProperties, int race, ref BodyProperties motherBodyProperties, ref BodyProperties fatherBodyProperties)
		{
			MBBodyProperties.GenerateParentKey(childBodyProperties, race, ref motherBodyProperties, ref fatherBodyProperties);
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x0006E10B File Offset: 0x0006C30B
		void IFaceGen.SetHair(ref BodyProperties bodyProperties, int hair, int beard, int tattoo)
		{
			MBBodyProperties.SetHair(ref bodyProperties, hair, beard, tattoo);
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x0006E117 File Offset: 0x0006C317
		void IFaceGen.SetBody(ref BodyProperties bodyProperties, int build, int weight)
		{
			MBBodyProperties.SetBody(ref bodyProperties, build, weight);
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x0006E121 File Offset: 0x0006C321
		void IFaceGen.SetPigmentation(ref BodyProperties bodyProperties, int skinColor, int hairColor, int eyeColor)
		{
			MBBodyProperties.SetPigmentation(ref bodyProperties, skinColor, hairColor, eyeColor);
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x0006E12D File Offset: 0x0006C32D
		public BodyProperties GetBodyPropertiesWithAge(ref BodyProperties bodyProperties, float age)
		{
			return MBBodyProperties.GetBodyPropertiesWithAge(ref bodyProperties, age);
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x0006E136 File Offset: 0x0006C336
		public void GetParamsFromBody(ref FaceGenerationParams faceGenerationParams, BodyProperties bodyProperties, bool earsAreHidden, bool mouthIsHidden)
		{
			MBBodyProperties.GetParamsFromKey(ref faceGenerationParams, bodyProperties, earsAreHidden, mouthIsHidden);
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x0006E142 File Offset: 0x0006C342
		public BodyMeshMaturityType GetMaturityTypeWithAge(float age)
		{
			return MBBodyProperties.GetMaturityType(age);
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x0006E14A File Offset: 0x0006C34A
		public static void FlushFaceCache()
		{
			MBBodyProperties.FlushFaceCache();
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x0006E151 File Offset: 0x0006C351
		public int GetRaceCount()
		{
			return this._raceNamesArray.Length;
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x0006E15B File Offset: 0x0006C35B
		public int GetRaceOrDefault(string raceId)
		{
			return this._raceNamesDictionary[raceId];
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x0006E169 File Offset: 0x0006C369
		public string GetBaseMonsterNameFromRace(int race)
		{
			return this._raceNamesArray[race];
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x0006E173 File Offset: 0x0006C373
		public string[] GetRaceNames()
		{
			return (string[])this._raceNamesArray.Clone();
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x0006E185 File Offset: 0x0006C385
		public int[] GetHairIndicesByTag(int race, int curGender, float age, string tag)
		{
			return MBBodyProperties.GetHairIndicesByTag(race, curGender, age, tag);
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x0006E191 File Offset: 0x0006C391
		public int[] GetFacialIndicesByTag(int race, int curGender, float age, string tag)
		{
			return MBBodyProperties.GetFacialIndicesByTag(race, curGender, age, tag);
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x0006E19D File Offset: 0x0006C39D
		public int[] GetTattooIndicesByTag(int race, int curGender, float age, string tag)
		{
			return MBBodyProperties.GetTattooIndicesByTag(race, curGender, age, tag);
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x0006E1AC File Offset: 0x0006C3AC
		public float GetTattooZeroProbability(int race, int curGender, float age)
		{
			float result = 0f;
			MBBodyProperties.GetZeroProbabilities(race, curGender, age, ref result);
			return result;
		}

		// Token: 0x04000ACB RID: 2763
		private readonly Dictionary<string, int> _raceNamesDictionary;

		// Token: 0x04000ACC RID: 2764
		private readonly string[] _raceNamesArray;

		// Token: 0x04000ACD RID: 2765
		private readonly Dictionary<string, Monster> _monstersDictionary;

		// Token: 0x04000ACE RID: 2766
		private readonly Monster[] _monstersArray;
	}
}
