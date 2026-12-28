using System;
using System.Linq;
using GraVTEngine;
using UnityEngine;

/// <summary>
/// TinyObject is a class representing the smallest objects graVT can simulate. Size is not meant to be taken literally
/// here, because technically both a grain of sand and a space rocket can be TinyObjects. You should use TinyObject for
/// physics objects that use dynamic position simulation by accounting for forces, especially gravity. TinyObjects do
/// not emit a gravitational field of their own.
/// </summary>
public class TinyObject : MonoBehaviour, IBoundingBox
{
    /// <summary>
    /// Reference to the World2D in which the TinyObject is being simulated. Meant to be automatically injected by the World2D.
    /// </summary>
    public World2D world2D;
    private const float RadiansToDegrees = 180f / Mathf.PI;

    [Tooltip("Toggle to true, to make the object draw it's bounds")] [SerializeField]
    private bool debugDraw = false;
    
    [Tooltip("Object mass in kg")] [SerializeField]
    private float mass;

    [Tooltip("Object moment of inertia in kg * m^2")] [SerializeField]
    private float momentOfInertia;

    [Tooltip("The collider of the object. This will be used to calculate it's moment of inertia")] [SerializeField]
    private Collider2D[] colliders;
    
    private Vector2 _centerOfMassOffset =  Vector2.zero;
    private Vector2 _linearVelocity;
    private float _angularVelocity;
    
    /// <summary>
    /// Applies a force vector to the object at it's center.
    /// </summary>
    /// <param name="force">The force vector to apply, in Newtons</param>
    public void ApplyForce(Vector2 force)
    {
        _linearVelocity += (force * Time.fixedDeltaTime) / mass;
    }

    /// <summary>
    /// Applies a force vector to the object, with an offset from its center.
    /// </summary>
    /// <param name="force">The force vector to apply, in Newtons.</param>
    /// <param name="offset">The offset of the force vector, in meters.</param>
    public void ApplyForce(Vector2 force, Vector2 offset)
    {
        ApplyForce(force);
        ApplyTorque(offset.magnitude * force.magnitude * Mathf.Sin( Vector2.SignedAngle(offset, force) * Mathf.Deg2Rad ));
    }

    /// <summary>
    /// Applies torque to the object.
    /// </summary>
    /// <param name="torque">The amount of torque to apply, in Newton-metres</param>
    public void ApplyTorque(float torque)
    {
        _angularVelocity += (torque / momentOfInertia) * Time.fixedDeltaTime;
    }

    /// <summary>
    /// Returns the bounds encompassing the object's collider.
    /// </summary>
    /// <returns>Bounds2D representing the smallest AABB that contains the object's collider.</returns>
    public Bounds2D GetBounds()
    {
        Bounds bounds3D = GetBounds3D();
        return new Bounds2D(bounds3D.center, bounds3D.size);
    }

    public Bounds GetBounds3D()
    {
        Bounds bounds3D = colliders[0].bounds;
        for (int i = 1; i < colliders.Length; i++)
        {
            bounds3D.Encapsulate((colliders[i].bounds));
        }

        return bounds3D;
    }
    
    public void OnCollide()
    {
        // TODO: Implement this
        throw new NotImplementedException();
    }
    
    private void OnEnable()
    {
    }
    
    private void Start()
    {
    }

    private void Awake()
    {
        if (colliders.Length == 0)
        {
            Debug.Log("Colliders not set. Assigning automatically.");
            colliders = GetComponents<Collider2D>();
        }
        _centerOfMassOffset = CalculateCenterOfMassOffset();
        // Calculate the moment of inertia based on the colliders
        float massPerCollider = mass / colliders.Length;
        foreach (Collider2D collider in colliders)
        {
            momentOfInertia += MomentOfInteriaSolver.Solve(collider, massPerCollider) +
                               massPerCollider *
                               (collider.offset - _centerOfMassOffset).sqrMagnitude;
        }
    }
    
    private void FixedUpdate()
    {
        gameObject.transform.Translate(_linearVelocity * Time.fixedDeltaTime, Space.World);
        gameObject.transform.Rotate(0, 0, (_angularVelocity * Time.fixedDeltaTime * RadiansToDegrees));
        if (debugDraw)
        {
            Bounds bounds3d = GetBounds3D();
            Vector3 min = bounds3d.min;
            Vector3 max = bounds3d.max;
            Vector3 tr = new Vector3(max.x, min.y, min.z);
            Vector3 bl = new Vector3(min.x, max.y, min.z);
            Debug.DrawLine(min, tr, Color.red);
            Debug.DrawLine(min, bl, Color.red);
            Debug.DrawLine(bl, max, Color.red);
            Debug.DrawLine(tr, max, Color.red);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if(debugDraw && colliders.Length > 1)
        {
            Bounds bounds3d = GetBounds3D();
            Gizmos.DrawWireCube(bounds3d.center, bounds3d.size);
        }
    }
    
    private Vector2 CalculateCenterOfMassOffset()
    {
        float massPerCollider = mass / colliders.Length;
        Vector2 centerOfMass = Vector2.zero;
        foreach (Collider2D collider in colliders)
        {
            centerOfMass += collider.offset * massPerCollider;
        }

        return centerOfMass / mass;
    }
}
