using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Map
{
	// Token: 0x02000045 RID: 69
	public class MapEventVisualsVM : ViewModel
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x00011F89 File Offset: 0x00010189
		public MapEventVisualsVM(Camera mapCamera)
		{
			this._mapCamera = mapCamera;
			this.MapEvents = new MBBindingList<MapEventVisualItemVM>();
			this.UpdateMapEventsAuxPredicate = new TWParallel.ParallelForAuxPredicate(this.UpdateMapEventsAux);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00011FC0 File Offset: 0x000101C0
		private void UpdateMapEventsAux(int startInclusive, int endExclusive)
		{
			for (int i = startInclusive; i < endExclusive; i++)
			{
				this.MapEvents[i].ParallelUpdatePosition();
				this.MapEvents[i].DetermineIsVisibleOnMap();
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00011FFC File Offset: 0x000101FC
		public void Update(float dt)
		{
			TWParallel.For(0, this.MapEvents.Count, this.UpdateMapEventsAuxPredicate, 16);
			for (int i = 0; i < this.MapEvents.Count; i++)
			{
				this.MapEvents[i].UpdateBindingProperties();
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00012049 File Offset: 0x00010249
		public void OnMapEventVisibilityChanged(MapEvent mapEvent)
		{
			if (this._eventToVisualMap.ContainsKey(mapEvent))
			{
				this._eventToVisualMap[mapEvent].UpdateProperties();
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001206C File Offset: 0x0001026C
		public void OnMapEventStarted(MapEvent mapEvent)
		{
			if (!this._eventToVisualMap.ContainsKey(mapEvent))
			{
				if (!this.IsMapEventSettlementRelated(mapEvent))
				{
					MapEventVisualItemVM mapEventVisualItemVM = new MapEventVisualItemVM(this._mapCamera, mapEvent);
					this._eventToVisualMap.Add(mapEvent, mapEventVisualItemVM);
					this.MapEvents.Add(mapEventVisualItemVM);
					mapEventVisualItemVM.UpdateProperties();
				}
				return;
			}
			if (!this.IsMapEventSettlementRelated(mapEvent))
			{
				this._eventToVisualMap[mapEvent].UpdateProperties();
				return;
			}
			MapEventVisualItemVM item = this._eventToVisualMap[mapEvent];
			this.MapEvents.Remove(item);
			this._eventToVisualMap.Remove(mapEvent);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00012100 File Offset: 0x00010300
		public void OnMapEventEnded(MapEvent mapEvent)
		{
			if (this._eventToVisualMap.ContainsKey(mapEvent))
			{
				MapEventVisualItemVM item = this._eventToVisualMap[mapEvent];
				this.MapEvents.Remove(item);
				this._eventToVisualMap.Remove(mapEvent);
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00012142 File Offset: 0x00010342
		private bool IsMapEventSettlementRelated(MapEvent mapEvent)
		{
			return mapEvent.MapEventSettlement != null;
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0001214D File Offset: 0x0001034D
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00012155 File Offset: 0x00010355
		public MBBindingList<MapEventVisualItemVM> MapEvents
		{
			get
			{
				return this._mapEvents;
			}
			set
			{
				if (this._mapEvents != value)
				{
					this._mapEvents = value;
					base.OnPropertyChangedWithValue<MBBindingList<MapEventVisualItemVM>>(value, "MapEvents");
				}
			}
		}

		// Token: 0x04000246 RID: 582
		private readonly Camera _mapCamera;

		// Token: 0x04000247 RID: 583
		private readonly Dictionary<MapEvent, MapEventVisualItemVM> _eventToVisualMap = new Dictionary<MapEvent, MapEventVisualItemVM>();

		// Token: 0x04000248 RID: 584
		private readonly TWParallel.ParallelForAuxPredicate UpdateMapEventsAuxPredicate;

		// Token: 0x04000249 RID: 585
		private MBBindingList<MapEventVisualItemVM> _mapEvents;
	}
}
