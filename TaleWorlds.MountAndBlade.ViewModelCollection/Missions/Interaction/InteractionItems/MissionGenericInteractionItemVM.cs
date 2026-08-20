using System;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Missions.Interaction.InteractionItems
{
	// Token: 0x02000041 RID: 65
	public class MissionGenericInteractionItemVM : MissionInteractionItemBaseVM
	{
		// Token: 0x060005B2 RID: 1458 RVA: 0x000158F3 File Offset: 0x00013AF3
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject messageTextObj = this._messageTextObj;
			base.Message = ((messageTextObj != null) ? messageTextObj.ToString() : null);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00015913 File Offset: 0x00013B13
		public void SetData(TextObject message, bool isDisabled = false)
		{
			this._messageTextObj = message;
			base.IsDisabled = isDisabled;
			this.RefreshValues();
			this.OnSetData(message, isDisabled);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00015931 File Offset: 0x00013B31
		public void ResetData()
		{
			this._messageTextObj = null;
			base.IsDisabled = false;
			base.Message = string.Empty;
			base.IsDisplayed = false;
			this.OnResetData();
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00015959 File Offset: 0x00013B59
		protected virtual void OnSetData(TextObject message, bool isDisabled)
		{
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001595B File Offset: 0x00013B5B
		protected virtual void OnResetData()
		{
		}

		// Token: 0x04000292 RID: 658
		private TextObject _messageTextObj;
	}
}
