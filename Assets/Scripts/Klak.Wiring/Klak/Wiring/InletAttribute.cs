using System;

namespace Klak.Wiring
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
	public class InletAttribute : Attribute
	{
	}
}
