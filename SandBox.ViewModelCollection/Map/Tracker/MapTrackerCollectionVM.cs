using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.Tracker;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Map.Tracker
{
	// Token: 0x0200004A RID: 74
	public class MapTrackerCollectionVM : ViewModel
	{
		// Token: 0x0600049F RID: 1183 RVA: 0x000124BC File Offset: 0x000106BC
		public MapTrackerCollectionVM()
		{
			this.Trackers = new MBBindingList<MapTrackerItemVM>();
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000124CF File Offset: 0x000106CF
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.Trackers.Clear();
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000124E2 File Offset: 0x000106E2
		public bool HasTrackerFor(ITrackableCampaignObject trackable)
		{
			return this.GetTrackerFor(trackable) != null;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000124F0 File Offset: 0x000106F0
		public MapTrackerItemVM GetTrackerFor(ITrackableCampaignObject trackable)
		{
			for (int i = 0; i < this.Trackers.Count; i++)
			{
				if (this.Trackers[i].TrackedObject == trackable)
				{
					return this.Trackers[i];
				}
			}
			return null;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00012535 File Offset: 0x00010735
		public void AddTracker(MapTrackerItemVM tracker)
		{
			if (this.HasTrackerFor(tracker.TrackedObject))
			{
				Debug.FailedAssert("Trying to add a tracker that was already added", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Map\\Tracker\\MapTrackerCollectionVM.cs", "AddTracker", 43);
				return;
			}
			this.Trackers.Add(tracker);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00012568 File Offset: 0x00010768
		public void RemoveTrackerIfExists(ITrackableCampaignObject trackable)
		{
			MapTrackerItemVM trackerFor = this.GetTrackerFor(trackable);
			if (trackerFor != null)
			{
				this.Trackers.Remove(trackerFor);
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00012590 File Offset: 0x00010790
		public void Update()
		{
			for (int i = 0; i < this.Trackers.Count; i++)
			{
				this.Trackers[i].RefreshBinding();
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000125C4 File Offset: 0x000107C4
		public void UpdateProperties()
		{
			this.Trackers.ApplyActionOnAllItems(delegate(MapTrackerItemVM t)
			{
				t.UpdateProperties();
			});
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x000125F0 File Offset: 0x000107F0
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x000125F8 File Offset: 0x000107F8
		public MBBindingList<MapTrackerItemVM> Trackers
		{
			get
			{
				return this._trackers;
			}
			set
			{
				if (value != this._trackers)
				{
					this._trackers = value;
					base.OnPropertyChangedWithValue<MBBindingList<MapTrackerItemVM>>(value, "Trackers");
				}
			}
		}

		// Token: 0x04000257 RID: 599
		private MBBindingList<MapTrackerItemVM> _trackers;
	}
}
