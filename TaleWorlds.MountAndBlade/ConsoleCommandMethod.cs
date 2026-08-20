using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000326 RID: 806
	[AttributeUsage(AttributeTargets.Method)]
	public class ConsoleCommandMethod : Attribute
	{
		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x000B2278 File Offset: 0x000B0478
		// (set) Token: 0x06002DFD RID: 11773 RVA: 0x000B2280 File Offset: 0x000B0480
		public string CommandName { get; private set; }

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06002DFE RID: 11774 RVA: 0x000B2289 File Offset: 0x000B0489
		// (set) Token: 0x06002DFF RID: 11775 RVA: 0x000B2291 File Offset: 0x000B0491
		public string Description { get; private set; }

		// Token: 0x06002E00 RID: 11776 RVA: 0x000B229A File Offset: 0x000B049A
		public ConsoleCommandMethod(string commandName, string description)
		{
			this.CommandName = commandName;
			this.Description = description;
		}
	}
}
