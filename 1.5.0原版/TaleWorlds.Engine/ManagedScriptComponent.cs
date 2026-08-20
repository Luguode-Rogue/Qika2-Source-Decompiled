using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x0200005B RID: 91
	[EngineClass("rglManaged_script_component")]
	public sealed class ManagedScriptComponent : ScriptComponent
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x000081D1 File Offset: 0x000063D1
		public ScriptComponentBehavior ScriptComponentBehavior
		{
			get
			{
				return EngineApplicationInterface.IScriptComponent.GetScriptComponentBehavior(base.Pointer);
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x000081E3 File Offset: 0x000063E3
		public void SetVariableEditorWidgetStatus(string field, bool enabled)
		{
			EngineApplicationInterface.IScriptComponent.SetVariableEditorWidgetStatus(base.Pointer, field, enabled);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x000081F7 File Offset: 0x000063F7
		public void SetVariableEditorWidgetValue(string field, RglScriptFieldType fieldType, double value)
		{
			EngineApplicationInterface.IScriptComponent.SetVariableEditorWidgetValue(base.Pointer, field, fieldType, value);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0000820C File Offset: 0x0000640C
		private ManagedScriptComponent()
		{
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00008214 File Offset: 0x00006414
		internal ManagedScriptComponent(UIntPtr pointer) : base(pointer)
		{
		}
	}
}
