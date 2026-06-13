
using Godot;
namespace Rougelite.Characters.HappyBoo;

public partial class HappyBoo : Node2D{

	private AnimationPlayer animator;

    public override void _Ready()
    {
        animator = GetNode<AnimationPlayer>("AnimationPlayer");
    }
	public void PlayIdleAnimation()
	{
		animator.Play("idle");
	}

	public void PlayWalkAnimation()
	{
		animator.Play("walk");
	}

}
