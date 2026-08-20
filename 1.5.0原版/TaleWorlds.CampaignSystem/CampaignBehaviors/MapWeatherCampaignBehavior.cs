using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000438 RID: 1080
	public class MapWeatherCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x060045A8 RID: 17832 RVA: 0x00151912 File Offset: 0x0014FB12
		public WeatherNode[] AllWeatherNodes
		{
			get
			{
				return this._weatherNodes;
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x060045A9 RID: 17833 RVA: 0x0015191A File Offset: 0x0014FB1A
		private int DimensionSquared
		{
			get
			{
				return Campaign.Current.DefaultWeatherNodeDimension * Campaign.Current.DefaultWeatherNodeDimension;
			}
		}

		// Token: 0x060045AA RID: 17834 RVA: 0x00151931 File Offset: 0x0014FB31
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunchedEvent));
		}

		// Token: 0x060045AB RID: 17835 RVA: 0x0015194C File Offset: 0x0014FB4C
		private void OnSessionLaunchedEvent(CampaignGameStarter obj)
		{
			this.InitializeTheBehavior();
			for (int i = 0; i < this.DimensionSquared; i++)
			{
				this.UpdateWeatherNodeWithIndex(i);
			}
		}

		// Token: 0x060045AC RID: 17836 RVA: 0x00151977 File Offset: 0x0014FB77
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<int>("_lastUpdatedNodeIndex", ref this._lastUpdatedNodeIndex);
		}

		// Token: 0x060045AD RID: 17837 RVA: 0x0015198C File Offset: 0x0014FB8C
		private void CreateAndShuffleDataIndicesDeterministic()
		{
			this._weatherNodeDataShuffledIndices = new int[this.DimensionSquared];
			for (int i = 0; i < this.DimensionSquared; i++)
			{
				this._weatherNodeDataShuffledIndices[i] = i;
			}
			MBFastRandom mbfastRandom = new MBFastRandom((uint)Campaign.Current.UniqueGameId.GetDeterministicHashCode());
			for (int j = 0; j < 20; j++)
			{
				for (int k = 0; k < this.DimensionSquared; k++)
				{
					int num = mbfastRandom.Next(this.DimensionSquared);
					int num2 = this._weatherNodeDataShuffledIndices[k];
					this._weatherNodeDataShuffledIndices[k] = this._weatherNodeDataShuffledIndices[num];
					this._weatherNodeDataShuffledIndices[num] = num2;
				}
			}
		}

		// Token: 0x060045AE RID: 17838 RVA: 0x00151A2C File Offset: 0x0014FC2C
		private void InitializeTheBehavior()
		{
			this.CreateAndShuffleDataIndicesDeterministic();
			this._weatherNodes = new WeatherNode[this.DimensionSquared];
			Vec2 terrainSize = Campaign.Current.MapSceneWrapper.GetTerrainSize();
			int defaultWeatherNodeDimension = Campaign.Current.DefaultWeatherNodeDimension;
			int num = defaultWeatherNodeDimension;
			int num2 = defaultWeatherNodeDimension;
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					bool flag = false;
					float a = (float)i / (float)defaultWeatherNodeDimension * terrainSize.X;
					float b = (float)j / (float)defaultWeatherNodeDimension * terrainSize.Y;
					Vec2 vec = new Vec2(a, b);
					int num3 = 0;
					while (num3 <= 4 && !flag)
					{
						for (int k = 0; k <= 4; k++)
						{
							CampaignVec2 campaignVec = new CampaignVec2(vec + new Vec2((float)(num3 * defaultWeatherNodeDimension) / 4f, (float)(k * defaultWeatherNodeDimension) / 4f), true);
							if (campaignVec.IsValid())
							{
								this._weatherNodes[i * defaultWeatherNodeDimension + j] = new WeatherNode(new CampaignVec2(vec, true));
								flag = true;
								break;
							}
						}
						num3++;
					}
				}
			}
			this.AddEventHandler();
		}

		// Token: 0x060045AF RID: 17839 RVA: 0x00151B48 File Offset: 0x0014FD48
		private void AddEventHandler()
		{
			long numTicks = Campaign.Current.Models.MapWeatherModel.WeatherUpdateFrequency.NumTicks - CampaignTime.Now.NumTicks % Campaign.Current.Models.MapWeatherModel.WeatherUpdateFrequency.NumTicks;
			this._weatherTickEvent = CampaignPeriodicEventManager.CreatePeriodicEvent(Campaign.Current.Models.MapWeatherModel.WeatherUpdateFrequency, new CampaignTime(numTicks));
			this._weatherTickEvent.AddHandler(new MBCampaignEvent.CampaignEventDelegate(this.WeatherUpdateTick));
		}

		// Token: 0x060045B0 RID: 17840 RVA: 0x00151BD9 File Offset: 0x0014FDD9
		private void WeatherUpdateTick(MBCampaignEvent campaignEvent, params object[] delegateParams)
		{
			this.UpdateWeatherNodeWithIndex(this._weatherNodeDataShuffledIndices[this._lastUpdatedNodeIndex]);
			this._lastUpdatedNodeIndex++;
			if (this._lastUpdatedNodeIndex == this._weatherNodes.Length)
			{
				this._lastUpdatedNodeIndex = 0;
			}
		}

		// Token: 0x060045B1 RID: 17841 RVA: 0x00151C14 File Offset: 0x0014FE14
		private void UpdateWeatherNodeWithIndex(int index)
		{
			WeatherNode weatherNode = this._weatherNodes[index];
			if (weatherNode != null)
			{
				MapWeatherModel.WeatherEvent currentWeatherEvent = weatherNode.CurrentWeatherEvent;
				MapWeatherModel.WeatherEvent weatherEvent = Campaign.Current.Models.MapWeatherModel.UpdateWeatherForPosition(weatherNode.Position, CampaignTime.Now);
				MapWeatherModel.WeatherEventEffectOnTerrain weatherEffectOnTerrainForPosition = Campaign.Current.Models.MapWeatherModel.GetWeatherEffectOnTerrainForPosition(weatherNode.Position.ToVec2());
				if (currentWeatherEvent != weatherEvent || weatherEffectOnTerrainForPosition == MapWeatherModel.WeatherEventEffectOnTerrain.Wet)
				{
					weatherNode.SetVisualDirty();
					return;
				}
				if (currentWeatherEvent == MapWeatherModel.WeatherEvent.Clear && MBRandom.NondeterministicRandomFloat < 0.1f)
				{
					weatherNode.SetVisualDirty();
				}
			}
		}

		// Token: 0x04001408 RID: 5128
		private WeatherNode[] _weatherNodes;

		// Token: 0x04001409 RID: 5129
		private MBCampaignEvent _weatherTickEvent;

		// Token: 0x0400140A RID: 5130
		private int[] _weatherNodeDataShuffledIndices;

		// Token: 0x0400140B RID: 5131
		private int _lastUpdatedNodeIndex;
	}
}
