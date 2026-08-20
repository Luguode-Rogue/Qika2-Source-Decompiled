using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x02000072 RID: 114
	public class MissionFaceCacheView : MissionView
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x00020084 File Offset: 0x0001E284
		public MissionFaceCacheView()
		{
			this._totalFaceBudget = (NativeConfig.CharacterDetail + 1) * 100;
			this._randomGenerator = new MBFastRandom((uint)(Time.ApplicationTime * 73f));
			this._currentSimilarityThreshold = 25f;
			this._comprasionThresholdsWrtEmptyBudget = new KeyValuePair<float, float>[5];
			this._comprasionThresholdsWrtEmptyBudget[0] = new KeyValuePair<float, float>(0.2f, 100f);
			this._comprasionThresholdsWrtEmptyBudget[1] = new KeyValuePair<float, float>(0.4f, 200f);
			this._comprasionThresholdsWrtEmptyBudget[2] = new KeyValuePair<float, float>(0.6f, 450f);
			this._comprasionThresholdsWrtEmptyBudget[3] = new KeyValuePair<float, float>(0.8f, 750f);
			this._comprasionThresholdsWrtEmptyBudget[4] = new KeyValuePair<float, float>(1f, 5000f);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00020172 File Offset: 0x0001E372
		public override void OnPreMissionTick(float dt)
		{
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00020174 File Offset: 0x0001E374
		public override void OnBehaviorInitialize()
		{
			Mission.Current.OnComputeTroopBodyProperties += this.GetRandomBodyPropertyForTroop;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0002018C File Offset: 0x0001E38C
		public override void OnMissionScreenFinalize()
		{
			Mission.Current.OnComputeTroopBodyProperties -= this.GetRandomBodyPropertyForTroop;
			FaceGen.FlushFaceCache();
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x000201AC File Offset: 0x0001E3AC
		private float ComputeSimilarityOfFace(FaceGenerationParams f0, FaceGenerationParams f1, ArmorComponent.HairCoverTypes hairCover1, ArmorComponent.HairCoverTypes hairCover2, ArmorComponent.BeardCoverTypes beardCover1, ArmorComponent.BeardCoverTypes beardCover2)
		{
			float num = 0f;
			if (hairCover1 != hairCover2)
			{
				num += 1000000f;
			}
			if (beardCover1 != beardCover2)
			{
				num += 1000000f;
			}
			if (f0.CurrentBeard != f1.CurrentBeard)
			{
				num += 10f;
			}
			if (f0.CurrentHair != f1.CurrentHair)
			{
				num += 10f;
			}
			if (f0.CurrentEyebrow != f1.CurrentEyebrow)
			{
				num += 10f;
			}
			if (f0.CurrentRace != f1.CurrentRace)
			{
				num += 10f;
			}
			if (f0.CurrentGender != f1.CurrentGender)
			{
				num += 1000f;
			}
			if (f0.CurrentFaceTexture != f1.CurrentFaceTexture)
			{
				num += 10f;
			}
			if (f0.CurrentMouthTexture != f1.CurrentMouthTexture)
			{
				num += 5f;
			}
			if (f0.CurrentFaceTattoo != f1.CurrentFaceTattoo)
			{
				num += 250f;
			}
			float num2 = 32.5f;
			for (int i = 0; i < f0.KeyWeights.Length; i++)
			{
				num += MathF.Abs(f0.KeyWeights[i] - f1.KeyWeights[i]) * num2;
			}
			return num;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x000202C0 File Offset: 0x0001E4C0
		private int CheckForSimilarFacesFromCache(FaceGenerationParams newFaceGen, ArmorComponent.HairCoverTypes hairCoverType, ArmorComponent.BeardCoverTypes beardCoverType)
		{
			int num = -1;
			float num2 = 1E+09f;
			for (int i = 0; i < this._uniqueCacheIndex; i++)
			{
				float num3 = this.ComputeSimilarityOfFace(newFaceGen, this._alreadyAssignedFaces[i].FaceParamsForSimilarity, hairCoverType, this._alreadyAssignedFaces[i].HairCover, beardCoverType, this._alreadyAssignedFaces[i].BeardCover);
				if (num3 < this._currentSimilarityThreshold && this._randomGenerator.NextFloat() > this._currentRandomSwitchChance)
				{
					return i;
				}
				if (num2 < num3 && (this._randomGenerator.NextFloat() > this._currentRandomSwitchChance || num == -1))
				{
					num = i;
					num2 = num3;
				}
			}
			if (this._uniqueCacheIndex == this._totalFaceBudget)
			{
				return num;
			}
			return -1;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00020374 File Offset: 0x0001E574
		private void UpdateFaceSimilarityThreshold()
		{
			float num = (float)this._uniqueCacheIndex / (float)this._totalFaceBudget;
			float num2 = 0.4f;
			float num3 = 0.7f;
			float num4 = (num - num2) / (num3 - num2);
			num4 = MathF.Clamp(num4, 0f, 1f);
			this._currentRandomSwitchChance = 0.37f * num4;
			if (num < this._comprasionThresholdsWrtEmptyBudget[0].Key)
			{
				this._currentSimilarityThreshold = this._comprasionThresholdsWrtEmptyBudget[0].Value;
				this._currentRandomSwitchChance = 0f;
				return;
			}
			for (int i = 1; i < this._comprasionThresholdsWrtEmptyBudget.Count<KeyValuePair<float, float>>(); i++)
			{
				if (this._comprasionThresholdsWrtEmptyBudget[i].Key > num)
				{
					float value = this._comprasionThresholdsWrtEmptyBudget[i - 1].Value;
					float value2 = this._comprasionThresholdsWrtEmptyBudget[i].Value;
					float key = this._comprasionThresholdsWrtEmptyBudget[i - 1].Key;
					float key2 = this._comprasionThresholdsWrtEmptyBudget[i].Key;
					float num5 = (num - key) / (key2 - key);
					num5 = MathF.Clamp(num5, 0f, 1f);
					this._currentSimilarityThreshold = value + (value2 - value) * num5;
					return;
				}
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000204B8 File Offset: 0x0001E6B8
		private BodyProperties GetRandomBodyPropertyForTroop(AgentBuildData agentBuildData, BasicCharacterObject characterObject, Equipment equipment, int seed)
		{
			if (characterObject.IsHero)
			{
				return characterObject.GetBodyProperties(equipment, seed);
			}
			ArmorComponent.HairCoverTypes hairCoverType = equipment.HairCoverType;
			ArmorComponent.BeardCoverTypes beardCoverType = equipment.BeardCoverType;
			bool earsAreHidden = equipment.EarsAreHidden;
			bool mouthIsHidden = equipment.MouthIsHidden;
			BodyProperties bodyProperties = characterObject.GetBodyProperties(equipment, seed);
			FaceGenerationParams faceGenerationParams = default(FaceGenerationParams);
			MBBodyProperties.GetParamsFromKey(ref faceGenerationParams, bodyProperties, earsAreHidden, mouthIsHidden);
			int num = this.CheckForSimilarFacesFromCache(faceGenerationParams, hairCoverType, beardCoverType);
			if (num != -1)
			{
				BodyProperties result = new BodyProperties(bodyProperties.DynamicProperties, this._alreadyAssignedFaces[num].BodyProperties.StaticProperties);
				agentBuildData.FaceCacheId = this._alreadyAssignedFaces[num].CacheID;
				return result;
			}
			agentBuildData.FaceCacheId = this._uniqueCacheIndex;
			MissionFaceCacheView.CacheRecord item = default(MissionFaceCacheView.CacheRecord);
			item.BodyProperties = bodyProperties;
			item.CacheID = this._uniqueCacheIndex;
			item.FaceParamsForSimilarity = faceGenerationParams;
			item.HairCover = hairCoverType;
			item.BeardCover = beardCoverType;
			this._alreadyAssignedFaces.Add(item);
			this._uniqueCacheIndex++;
			this.UpdateFaceSimilarityThreshold();
			return bodyProperties;
		}

		// Token: 0x04000279 RID: 633
		private int _totalFaceBudget = 250;

		// Token: 0x0400027A RID: 634
		private int _uniqueCacheIndex;

		// Token: 0x0400027B RID: 635
		private float _currentSimilarityThreshold;

		// Token: 0x0400027C RID: 636
		private float _currentRandomSwitchChance;

		// Token: 0x0400027D RID: 637
		private KeyValuePair<float, float>[] _comprasionThresholdsWrtEmptyBudget;

		// Token: 0x0400027E RID: 638
		private List<MissionFaceCacheView.CacheRecord> _alreadyAssignedFaces = new List<MissionFaceCacheView.CacheRecord>();

		// Token: 0x0400027F RID: 639
		private MBFastRandom _randomGenerator;

		// Token: 0x020000DA RID: 218
		private struct CacheRecord
		{
			// Token: 0x040003D3 RID: 979
			public BodyProperties BodyProperties;

			// Token: 0x040003D4 RID: 980
			public int CacheID;

			// Token: 0x040003D5 RID: 981
			public FaceGenerationParams FaceParamsForSimilarity;

			// Token: 0x040003D6 RID: 982
			public ArmorComponent.HairCoverTypes HairCover;

			// Token: 0x040003D7 RID: 983
			public ArmorComponent.BeardCoverTypes BeardCover;
		}
	}
}
