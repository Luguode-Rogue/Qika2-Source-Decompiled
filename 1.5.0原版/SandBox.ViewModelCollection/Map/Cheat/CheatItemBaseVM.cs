using System;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Map.Cheat
{
	// Token: 0x0200004F RID: 79
	public abstract class CheatItemBaseVM : ViewModel
	{
		// Token: 0x060004E1 RID: 1249 RVA: 0x00012D83 File Offset: 0x00010F83
		public CheatItemBaseVM()
		{
		}

		// Token: 0x060004E2 RID: 1250
		public abstract void ExecuteAction();

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00012D8B File Offset: 0x00010F8B
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x00012D93 File Offset: 0x00010F93
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x04000274 RID: 628
		private string _name;
	}
}
