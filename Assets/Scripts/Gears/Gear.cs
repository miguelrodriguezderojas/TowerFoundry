using System.Collections.Generic;
using UnityEngine;

public class Gear : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    [SerializeField] private float acceleration = 35f;

    [SerializeField] private float maxSpeed = 12f;

    [SerializeField] private float stopDistance = 0.1f;

    private Transform target;

    private bool attracted;

    [HideInInspector]
    public LinkedListNode<Gear> activeNode;

    private void FixedUpdate()
    {
        if (!attracted || target == null)
            return;

        Vector3 offset = target.position - rb.position;
        float distance = offset.magnitude;

        if (distance <= stopDistance)
            return;

        Vector3 desiredVelocity = offset.normalized * maxSpeed;

        rb.linearVelocity = Vector3.MoveTowards(
            rb.linearVelocity,
            desiredVelocity,
            acceleration * Time.fixedDeltaTime);
    }

    public void StartAttraction(Transform attractionTarget)
    {
        if (attracted)
            return;

        attracted = true;
        target = attractionTarget;

        rb.useGravity = false;
    }

    public void StopAttraction()
    {
        attracted = false;
        target = null;

        rb.useGravity = true;
    }

    public void ResetRigidbody()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}