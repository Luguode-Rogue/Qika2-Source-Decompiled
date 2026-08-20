using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Missions.Interaction.InteractionItems
{
	// Token: 0x02000043 RID: 67
	public abstract class MissionInteractionItemBaseVM : ViewModel
	{
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00015990 File Offset: 0x00013B90
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00015998 File Offset: 0x00013B98
		public bool IsDisplayed { get; internal set; }

		// Token: 0x060005BB RID: 1467 RVA: 0x000159A1 File Offset: 0x00013BA1
		public MissionInteractionItemBaseVM()
		{
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x000159A9 File Offset: 0x00013BA9
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x000159B1 File Offset: 0x00013BB1
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				if (value != this._isDisabled)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x000159CF File Offset: 0x00013BCF
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x000159D7 File Offset: 0x00013BD7
		[DataSourceProperty]
		public string Message
		{
			get
			{
				return this._message;
			}
			set
			{
				if (value != this._message)
				{
					this._message = value;
					base.OnPropertyChangedWithValue<string>(value, "Message");
				}
			}
		}

		// Token: 0x04000295 RID: 661
		private bool _isDisabled;

		// Token: 0x04000296 RID: 662
		private string _message;
	}
}
