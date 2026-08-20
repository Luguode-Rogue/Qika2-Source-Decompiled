using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.Map
{
	// Token: 0x02000030 RID: 48
	public class MapAnchorTrackerVM : ViewModel
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x000144DE File Offset: 0x000126DE
		public MapAnchorTrackerVM(Action onMoveCameraToPosition)
		{
			this._onMoveCameraToPosition = onMoveCameraToPosition;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000144ED File Offset: 0x000126ED
		public void ExecuteGoToPosition()
		{
			Action onMoveCameraToPosition = this._onMoveCameraToPosition;
			if (onMoveCameraToPosition == null)
			{
				return;
			}
			onMoveCameraToPosition();
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x000144FF File Offset: 0x000126FF
		public void ExecuteShowTooltip()
		{
			AnchorPoint anchor = MobileParty.MainParty.Anchor;
			if (anchor != null && anchor.IsValid)
			{
				InformationManager.ShowTooltip(typeof(AnchorPoint), new object[]
				{
					MobileParty.MainParty.Anchor
				});
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001453B File Offset: 0x0001273B
		public void ExecuteHideTooltip()
		{
			InformationManager.HideTooltip();
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00014542 File Offset: 0x00012742
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0001454A File Offset: 0x0001274A
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				if (value != this._isVisible)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00014568 File Offset: 0x00012768
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00014570 File Offset: 0x00012770
		[DataSourceProperty]
		public float PositionX
		{
			get
			{
				return this._positionX;
			}
			set
			{
				if (value != this._positionX)
				{
					this._positionX = value;
					base.OnPropertyChangedWithValue(value, "PositionX");
				}
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0001458E File Offset: 0x0001278E
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00014596 File Offset: 0x00012796
		[DataSourceProperty]
		public float PositionY
		{
			get
			{
				return this._positionY;
			}
			set
			{
				if (value != this._positionY)
				{
					this._positionY = value;
					base.OnPropertyChangedWithValue(value, "PositionY");
				}
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x000145B4 File Offset: 0x000127B4
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x000145BC File Offset: 0x000127BC
		[DataSourceProperty]
		public float PositionW
		{
			get
			{
				return this._positionW;
			}
			set
			{
				if (value != this._positionW)
				{
					this._positionW = value;
					base.OnPropertyChangedWithValue(value, "PositionW");
				}
			}
		}

		// Token: 0x040001B0 RID: 432
		private readonly Action _onMoveCameraToPosition;

		// Token: 0x040001B1 RID: 433
		private bool _isVisible;

		// Token: 0x040001B2 RID: 434
		private float _positionX;

		// Token: 0x040001B3 RID: 435
		private float _positionY;

		// Token: 0x040001B4 RID: 436
		private float _positionW;
	}
}
