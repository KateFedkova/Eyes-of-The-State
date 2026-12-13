namespace EyesOfTheState.Enemies.States
{
    /// <summary>
    /// One behaviour of a guard (patrol, chase, search...). Plain C# class owned by <see cref="EnemyBrain"/>.
    /// States decide their own transitions and switch through <see cref="EnemyBrain.ChangeState"/>.
    /// </summary>
    public interface IEnemyState
    {
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}
