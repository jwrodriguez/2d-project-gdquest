using Godot;
using Rougelite.Characters.HappyBoo;
using System;

public partial class Player : CharacterBody2D
{

    private HappyBoo happyBoo;
    public override void _Ready()
    {
        happyBoo = GetNode<HappyBoo>("HappyBoo");
    }
    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("move_left","move_right","move_up","move_down");

        Velocity = direction * 600;
        MoveAndSlide();

        if(Velocity.Length() > 0)
        {
            happyBoo.PlayWalkAnimation();
        } else {
            happyBoo.PlayIdleAnimation();
        }
    }

}
