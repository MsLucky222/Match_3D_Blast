using UnityEngine;
public interface ICollectable
{
    ToyData ToyData { get; }
    Transform Transform { get;}
    Rigidbody Rigidbody {get;}
}
