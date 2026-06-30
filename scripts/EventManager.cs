using Godot;
using System;

public partial class EventManager : Node
{

	public static event Action<Glove> GloveSelectChanged;

	public static void EmitGloveSelectChanged(Glove glove)
	{
		GloveSelectChanged.Invoke(glove);
	}

	public void Emit()
	{
		
	}

}
