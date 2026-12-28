// What an entity is. Enemies use it to choose targets, and Entity.Die() uses it
// to decide what happens on death.
public enum EntityType
{
    Player,
    Building,
    Reactor,
    Shield,
    Enemy
}
