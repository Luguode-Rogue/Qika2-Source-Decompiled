using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Handlers;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Map
{
	// Token: 0x02000100 RID: 256
	public class StormManager : ICustomSystemManager
	{
		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x0008C230 File Offset: 0x0008A430
		public MBReadOnlyList<Storm> SpawnedStorms
		{
			get
			{
				return this._spawnedStorms;
			}
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0008C238 File Offset: 0x0008A438
		public StormManager()
		{
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.CampaignTick));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0008C284 File Offset: 0x0008A484
		private void HourlyTick()
		{
			for (int i = 0; i < this._spawnedStorms.Count; i++)
			{
				this._spawnedStorms[i].HourlyTick();
			}
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0008C2B8 File Offset: 0x0008A4B8
		private void CampaignTick(float campaignDt)
		{
			if (campaignDt > 0f)
			{
				for (int i = this._spawnedStorms.Count - 1; i >= 0; i--)
				{
					Storm storm = this._spawnedStorms[i];
					if (storm.IsReadyToBeFinalized)
					{
						storm.SetVisualDirty();
						this._spawnedStorms.RemoveAt(i);
					}
					else
					{
						storm.Tick(campaignDt);
					}
				}
				this.StormCollisionTick();
			}
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x0008C31C File Offset: 0x0008A51C
		private void StormCollisionTick()
		{
			for (int i = 0; i < this._spawnedStorms.Count; i++)
			{
				for (int j = i + 1; j < this._spawnedStorms.Count; j++)
				{
					Storm storm = this._spawnedStorms[i];
					Storm storm2 = this._spawnedStorms[j];
					if (storm.CurrentPosition.Distance(storm2.CurrentPosition) < storm.EffectRadius + storm2.EffectRadius)
					{
						((storm.EffectRadius > storm2.EffectRadius) ? storm2 : storm).ForceDeactivate();
					}
				}
			}
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0008C3AC File Offset: 0x0008A5AC
		public void CreateStormAtPosition(Vec2 position)
		{
			Storm storm = new Storm(position, NavalDLCManager.Instance.GameModels.MapStormModel.GetSpawnedStormTypeForPosition(position));
			this._spawnedStorms.Add(storm);
			NavalDLCEvents.Instance.OnStormCreated(storm);
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x0008C3EC File Offset: 0x0008A5EC
		public void CreateStormAtPosition(Vec2 position, Storm.StormTypes stormType)
		{
			Storm storm = new Storm(position, stormType);
			this._spawnedStorms.Add(storm);
			NavalDLCEvents.Instance.OnStormCreated(storm);
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x0008C418 File Offset: 0x0008A618
		public void OnAfterLoad()
		{
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.CampaignTick));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			for (int i = 0; i < this._spawnedStorms.Count; i++)
			{
				this._spawnedStorms[i].OnAfterLoad();
			}
		}

		// Token: 0x04000AEC RID: 2796
		[SaveableField(10)]
		private MBList<Storm> _spawnedStorms = new MBList<Storm>();

		// Token: 0x04000AED RID: 2797
		public bool DebugVisualsEnabled;

		// Token: 0x04000AEE RID: 2798
		public bool DebugVisualsStopped;
	}
}
