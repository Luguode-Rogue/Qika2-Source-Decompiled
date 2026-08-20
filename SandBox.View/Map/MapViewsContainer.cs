using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using TaleWorlds.Core;

namespace SandBox.View.Map
{
	// Token: 0x0200005E RID: 94
	public class MapViewsContainer
	{
		// Token: 0x0600039C RID: 924 RVA: 0x0001CB28 File Offset: 0x0001AD28
		public MapViewsContainer()
		{
			this.MapViews = new ObservableCollection<MapView>();
			this._mapViewsCopyCache = this.MapViews.ToList<MapView>();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001CB4C File Offset: 0x0001AD4C
		public void Add(MapView mapView)
		{
			this.MapViews.Add(mapView);
			this._isViewListDirty = true;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001CB61 File Offset: 0x0001AD61
		public void Remove(MapView mapView)
		{
			this.MapViews.Remove(mapView);
			this._isViewListDirty = true;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001CB77 File Offset: 0x0001AD77
		public bool Contains(MapView mapView)
		{
			return this.MapViews.Contains(mapView);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001CB88 File Offset: 0x0001AD88
		public void Foreach(Action<MapView> action)
		{
			foreach (MapView mapView in this.GetMapViewsCopy())
			{
				if (!mapView.IsFinalized)
				{
					action(mapView);
				}
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001CBE4 File Offset: 0x0001ADE4
		public void ForeachReverse(Action<MapView> action)
		{
			List<MapView> mapViewsCopy = this.GetMapViewsCopy();
			for (int i = mapViewsCopy.Count - 1; i >= 0; i--)
			{
				if (!mapViewsCopy[i].IsFinalized)
				{
					action(mapViewsCopy[i]);
				}
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0001CC28 File Offset: 0x0001AE28
		public MapView ReturnFirstElementWithCondition(Func<MapView, bool> condition)
		{
			foreach (MapView mapView in this.GetMapViewsCopy())
			{
				if (!mapView.IsFinalized && condition(mapView))
				{
					return mapView;
				}
			}
			return null;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001CC8C File Offset: 0x0001AE8C
		public T GetMapViewWithType<T>() where T : MapView
		{
			foreach (MapView mapView in this.GetMapViewsCopy())
			{
				if (!mapView.IsFinalized && mapView is T)
				{
					return mapView as T;
				}
			}
			return default(T);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001CD04 File Offset: 0x0001AF04
		public TutorialContexts GetContextToChangeTo()
		{
			foreach (MapView mapView in this.GetMapViewsCopy())
			{
				if (!mapView.IsFinalized)
				{
					TutorialContexts tutorialContext = mapView.GetTutorialContext();
					if (tutorialContext != TutorialContexts.MapWindow)
					{
						return tutorialContext;
					}
				}
			}
			return TutorialContexts.MapWindow;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001CD6C File Offset: 0x0001AF6C
		public bool IsThereAnyViewIsEscaped()
		{
			return this.ReturnFirstElementWithCondition((MapView view) => view.IsEscaped()) != null;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001CD98 File Offset: 0x0001AF98
		public bool IsOpeningEscapeMenuOnFocusChangeAllowedForAll()
		{
			bool flag = true;
			foreach (MapView mapView in this.GetMapViewsCopy())
			{
				if (!mapView.IsFinalized)
				{
					flag &= mapView.IsOpeningEscapeMenuOnFocusChangeAllowed();
				}
			}
			return flag;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001CDF8 File Offset: 0x0001AFF8
		private List<MapView> GetMapViewsCopy()
		{
			if (this._isViewListDirty)
			{
				this._mapViewsCopyCache = this.MapViews.ToList<MapView>();
				this._isViewListDirty = false;
			}
			return this._mapViewsCopyCache;
		}

		// Token: 0x040001DB RID: 475
		public readonly ObservableCollection<MapView> MapViews;

		// Token: 0x040001DC RID: 476
		private List<MapView> _mapViewsCopyCache;

		// Token: 0x040001DD RID: 477
		private bool _isViewListDirty;
	}
}
