using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x02000086 RID: 134
	[EngineClass("rglScript_component")]
	public abstract class ScriptComponent : NativeObject
	{
		// Token: 0x06000C2F RID: 3119 RVA: 0x0000D93A File Offset: 0x0000BB3A
		protected ScriptComponent()
		{
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0000D942 File Offset: 0x0000BB42
		internal ScriptComponent(UIntPtr pointer)
		{
			base.Construct(pointer);
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x0000D951 File Offset: 0x0000BB51
		public string GetName()
		{
			return EngineApplicationInterface.IScriptComponent.GetName(base.Pointer);
		}
	}
}
