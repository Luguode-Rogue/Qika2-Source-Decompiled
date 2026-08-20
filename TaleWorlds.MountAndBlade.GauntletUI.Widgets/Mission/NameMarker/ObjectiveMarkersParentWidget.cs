using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.NameMarker
{
	// Token: 0x020000F8 RID: 248
	public class ObjectiveMarkersParentWidget : Widget
	{
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x00023923 File Offset: 0x00021B23
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x0002392B File Offset: 0x00021B2B
		public float MinDistanceToFocus { get; set; }

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00023934 File Offset: 0x00021B34
		public ObjectiveMarkersParentWidget(UIContext context) : base(context)
		{
			this._markers = new List<ObjectiveMarkerWidget>();
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00023948 File Offset: 0x00021B48
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			float end = this.IsMarkersEnabled ? this.TargetAlphaValue : 0f;
			float amount = MathF.Clamp(dt * 10f, 0f, 1f);
			base.AlphaFactor = Mathf.Lerp(base.AlphaFactor, end, amount);
			base.Children.Sort(new ObjectiveMarkersParentWidget.MarkerRenderOrderComparer());
			this._markers.Sort(new ObjectiveMarkersParentWidget.MarkerPositionComparer());
			this.UpdateMarkerCombinations();
			this.UpdateMarkerFocus();
			for (int i = 0; i < this._markers.Count; i++)
			{
				this._markers[i].Update(dt);
			}
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x000239F0 File Offset: 0x00021BF0
		private void UpdateMarkerCombinations()
		{
			for (int i = 0; i < this._markers.Count; i++)
			{
				this._markers[i].CombinedSiblingsCount = 0;
				this._markers[i].IsMainCombinationMarker = false;
			}
			for (int j = 0; j < this._markers.Count; j++)
			{
				ObjectiveMarkerWidget objectiveMarkerWidget = this._markers[j];
				if (!objectiveMarkerWidget.IsCombinedWithOtherMarkers && objectiveMarkerWidget.IsMarkerActive && objectiveMarkerWidget.IsMarkerEnabled)
				{
					Vec2 combinedAveragePosition;
					List<ObjectiveMarkerWidget> list = this.FindClosestMarkersToCombine(objectiveMarkerWidget, out combinedAveragePosition);
					objectiveMarkerWidget.CombinedSiblingsCount = list.Count;
					objectiveMarkerWidget.IsMainCombinationMarker = (list.Count > 0);
					if (objectiveMarkerWidget.IsCombinedWithOtherMarkers)
					{
						objectiveMarkerWidget.CombinedAveragePosition = combinedAveragePosition;
					}
					for (int k = 0; k < list.Count; k++)
					{
						list[k].CombinedSiblingsCount = list.Count;
						list[k].CombinedAveragePosition = combinedAveragePosition;
						list[k].IsMainCombinationMarker = false;
					}
				}
			}
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00023AF8 File Offset: 0x00021CF8
		private void UpdateMarkerFocus()
		{
			float num;
			ObjectiveMarkerWidget objectiveMarkerWidget = this.FindClosestMarkerToFocus(base.EventManager.PageSize * 0.5f, out num);
			if (objectiveMarkerWidget != this._lastFocusedWidget)
			{
				if (this._lastFocusedWidget != null)
				{
					this._lastFocusedWidget.IsFocused = false;
				}
				this._lastFocusedWidget = objectiveMarkerWidget;
				if (this._lastFocusedWidget != null)
				{
					this._lastFocusedWidget.IsFocused = true;
				}
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00023B60 File Offset: 0x00021D60
		private ObjectiveMarkerWidget FindClosestMarkerToFocus(Vec2 screenPosition, out float distanceSquared)
		{
			ObjectiveMarkerWidget result = null;
			distanceSquared = this.MinDistanceToFocus * this.MinDistanceToFocus;
			for (int i = 0; i < this._markers.Count; i++)
			{
				ObjectiveMarkerWidget objectiveMarkerWidget = this._markers[i];
				if (objectiveMarkerWidget.IsInScreenBoundaries)
				{
					float num = objectiveMarkerWidget.Position.DistanceSquared(screenPosition);
					if (num < distanceSquared)
					{
						distanceSquared = num;
						result = objectiveMarkerWidget;
					}
				}
			}
			return result;
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00023BC8 File Offset: 0x00021DC8
		private List<ObjectiveMarkerWidget> FindClosestMarkersToCombine(ObjectiveMarkerWidget marker, out Vec2 averageScreenPosition)
		{
			List<ObjectiveMarkerWidget> list = new List<ObjectiveMarkerWidget>();
			averageScreenPosition = marker.Position;
			for (int i = 0; i < this._markers.Count; i++)
			{
				if (this._markers[i] != marker && this._markers[i].IsInScreenBoundaries && !this._markers[i].IsCombinedWithOtherMarkers && this._markers[i].IsMarkerActive && this._markers[i].IsMarkerEnabled && marker.Position.Distance(this._markers[i].Position) < this.MaxDistanceToCombineMarkers)
				{
					averageScreenPosition += this._markers[i].Position;
					list.Add(this._markers[i]);
				}
			}
			averageScreenPosition /= (float)(list.Count + 1);
			return list;
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00023CE0 File Offset: 0x00021EE0
		private void OnMarkersChanged(Widget widget, string eventName, object[] args)
		{
			ObjectiveMarkerWidget item;
			if (args.Length == 1 && (item = (args[0] as ObjectiveMarkerWidget)) != null)
			{
				if (eventName == "ItemAdd")
				{
					this._markers.Add(item);
					return;
				}
				if (eventName == "ItemRemove")
				{
					this._markers.Remove(item);
				}
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00023D33 File Offset: 0x00021F33
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x00023D3B File Offset: 0x00021F3B
		public bool IsMarkersEnabled
		{
			get
			{
				return this._isMarkersEnabled;
			}
			set
			{
				if (this._isMarkersEnabled != value)
				{
					this._isMarkersEnabled = value;
					base.OnPropertyChanged(value, "IsMarkersEnabled");
				}
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00023D59 File Offset: 0x00021F59
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x00023D61 File Offset: 0x00021F61
		public float TargetAlphaValue
		{
			get
			{
				return this._targetAlphaValue;
			}
			set
			{
				if (this._targetAlphaValue != value)
				{
					this._targetAlphaValue = value;
					base.OnPropertyChanged(value, "TargetAlphaValue");
				}
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x00023D7F File Offset: 0x00021F7F
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x00023D87 File Offset: 0x00021F87
		public float MaxDistanceToCombineMarkers
		{
			get
			{
				return this._maxDistanceToCombineMarkers;
			}
			set
			{
				if (this._maxDistanceToCombineMarkers != value)
				{
					this._maxDistanceToCombineMarkers = value;
					base.OnPropertyChanged(value, "MaxDistanceToCombineMarkers");
				}
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00023DA5 File Offset: 0x00021FA5
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x00023DB0 File Offset: 0x00021FB0
		[Editor(false)]
		public Widget MarkersContainer
		{
			get
			{
				return this._markersContainer;
			}
			set
			{
				if (value != this._markersContainer)
				{
					if (this._markersContainer != null)
					{
						this._markersContainer.EventFire += this.OnMarkersChanged;
					}
					this._markersContainer = value;
					if (this._markersContainer != null)
					{
						this._markersContainer.EventFire += this.OnMarkersChanged;
					}
					base.OnPropertyChanged<Widget>(value, "MarkersContainer");
				}
			}
		}

		// Token: 0x040005DE RID: 1502
		private List<ObjectiveMarkerWidget> _markers;

		// Token: 0x040005DF RID: 1503
		private ObjectiveMarkerWidget _lastFocusedWidget;

		// Token: 0x040005E0 RID: 1504
		private bool _isMarkersEnabled;

		// Token: 0x040005E1 RID: 1505
		private float _targetAlphaValue;

		// Token: 0x040005E2 RID: 1506
		private float _maxDistanceToCombineMarkers;

		// Token: 0x040005E3 RID: 1507
		private Widget _markersContainer;

		// Token: 0x020001C1 RID: 449
		private class MarkerPositionComparer : IComparer<ObjectiveMarkerWidget>
		{
			// Token: 0x06001559 RID: 5465 RVA: 0x00039F98 File Offset: 0x00038198
			public int Compare(ObjectiveMarkerWidget x, ObjectiveMarkerWidget y)
			{
				return x.Position.x.CompareTo(y.Position.x);
			}
		}

		// Token: 0x020001C2 RID: 450
		private class MarkerRenderOrderComparer : IComparer<Widget>
		{
			// Token: 0x0600155B RID: 5467 RVA: 0x00039FCC File Offset: 0x000381CC
			public int Compare(Widget x, Widget y)
			{
				ObjectiveMarkerWidget objectiveMarkerWidget = x as ObjectiveMarkerWidget;
				ObjectiveMarkerWidget objectiveMarkerWidget2 = y as ObjectiveMarkerWidget;
				int num = (objectiveMarkerWidget == null).CompareTo(objectiveMarkerWidget2 == null);
				if (num != 0)
				{
					return num;
				}
				int num2 = objectiveMarkerWidget.IsMainCombinationMarker.CompareTo(objectiveMarkerWidget2.IsMainCombinationMarker);
				if (num2 != 0)
				{
					return num2;
				}
				int num3 = objectiveMarkerWidget.CombinedSiblingsCount.CompareTo(objectiveMarkerWidget2.CombinedSiblingsCount);
				if (num3 != 0)
				{
					return num3;
				}
				return objectiveMarkerWidget.Position.x.CompareTo(objectiveMarkerWidget2.Position.x);
			}
		}
	}
}
