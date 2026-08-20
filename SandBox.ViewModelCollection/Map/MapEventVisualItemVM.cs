using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Map
{
	// Token: 0x02000046 RID: 70
	public class MapEventVisualItemVM : ViewModel
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00012173 File Offset: 0x00010373
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0001217B File Offset: 0x0001037B
		public MapEvent MapEvent { get; private set; }

		// Token: 0x06000481 RID: 1153 RVA: 0x00012184 File Offset: 0x00010384
		public MapEventVisualItemVM(Camera mapCamera, MapEvent mapEvent)
		{
			this._mapCamera = mapCamera;
			this.MapEvent = mapEvent;
			this._mapEventPositionCache = mapEvent.Position;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000121A6 File Offset: 0x000103A6
		public void UpdateProperties()
		{
			this.EventType = (int)SandBoxUIHelper.GetMapEventVisualTypeFromMapEvent(this.MapEvent);
			this._isAVisibleEvent = this.MapEvent.IsVisible;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000121CC File Offset: 0x000103CC
		public void ParallelUpdatePosition()
		{
			this._latestX = 0f;
			this._latestY = 0f;
			this._latestW = 0f;
			if (this._mapEventPositionCache != this.MapEvent.Position)
			{
				this._mapEventPositionCache = this.MapEvent.Position;
			}
			MBWindowManager.WorldToScreenInsideUsableArea(this._mapCamera, this._mapEventPositionCache.AsVec3() + new Vec3(0f, 0f, 1.5f, -1f), ref this._latestX, ref this._latestY, ref this._latestW);
			this._bindPosition = new Vec2(this._latestX, this._latestY);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00012281 File Offset: 0x00010481
		public void DetermineIsVisibleOnMap()
		{
			this._bindIsVisibleOnMap = (this._latestW > 0f && this._mapCamera.Position.z < 200f && this._isAVisibleEvent);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x000122B6 File Offset: 0x000104B6
		public void UpdateBindingProperties()
		{
			this.Position = this._bindPosition;
			this.IsVisibleOnMap = this._bindIsVisibleOnMap;
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x000122D0 File Offset: 0x000104D0
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x000122D8 File Offset: 0x000104D8
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (this._position != value)
				{
					this._position = value;
					base.OnPropertyChangedWithValue(value, "Position");
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x000122FB File Offset: 0x000104FB
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x00012303 File Offset: 0x00010503
		public int EventType
		{
			get
			{
				return this._eventType;
			}
			set
			{
				if (this._eventType != value)
				{
					this._eventType = value;
					base.OnPropertyChangedWithValue(value, "EventType");
				}
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00012321 File Offset: 0x00010521
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x00012329 File Offset: 0x00010529
		public bool IsVisibleOnMap
		{
			get
			{
				return this._isVisibleOnMap;
			}
			set
			{
				if (this._isVisibleOnMap != value)
				{
					this._isVisibleOnMap = value;
					base.OnPropertyChangedWithValue(value, "IsVisibleOnMap");
				}
			}
		}

		// Token: 0x0400024B RID: 587
		private Camera _mapCamera;

		// Token: 0x0400024C RID: 588
		private bool _isAVisibleEvent;

		// Token: 0x0400024D RID: 589
		private CampaignVec2 _mapEventPositionCache;

		// Token: 0x0400024E RID: 590
		private const float CameraDistanceCutoff = 200f;

		// Token: 0x0400024F RID: 591
		private Vec2 _bindPosition;

		// Token: 0x04000250 RID: 592
		private bool _bindIsVisibleOnMap;

		// Token: 0x04000251 RID: 593
		private float _latestX;

		// Token: 0x04000252 RID: 594
		private float _latestY;

		// Token: 0x04000253 RID: 595
		private float _latestW;

		// Token: 0x04000254 RID: 596
		private Vec2 _position;

		// Token: 0x04000255 RID: 597
		private int _eventType;

		// Token: 0x04000256 RID: 598
		private bool _isVisibleOnMap;
	}
}
