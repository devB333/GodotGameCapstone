using System;
using Godot;
using System.Collections.Generic;

public partial class GlobalStateParentTypes : Node
{

	public Dictionary<Type, List<IStateParent>> StateParentTypeMap;
	public GlobalStateParentTypes instance { get; private set;}
	
	public override void _EnterTree()// this will need to load from worldState serialization system as well
	{
		instance = this;
		this.StateParentTypeMap = new Dictionary<Type, List<IStateParent>>();
	}
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
}
