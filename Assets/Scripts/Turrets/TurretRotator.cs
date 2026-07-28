using UnityEngine;

public class TurretRotator : MonoBehaviour
{
    public RotatorAxis rotatorAxis;

    public void RotateTo(Vector3 targetPosition, Vector3 muzzleOrigin, float rotationSpeed)
    {
        Vector3 direction = targetPosition - muzzleOrigin;

        if (direction.sqrMagnitude < 0.001f)
            return;

        switch (rotatorAxis)
        {
            case RotatorAxis.Horizontal:
                RotateHorizontal(direction, rotationSpeed);
                break;

            case RotatorAxis.Vertical:
                RotateVertical(direction, rotationSpeed);
                break;

            case RotatorAxis.Both:
                RotateBoth(direction, rotationSpeed);
                break;
        }
    }

    private void RotateHorizontal(Vector3 direction, float rotationSpeed)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    private void RotateVertical(Vector3 direction, float rotationSpeed)
    {
        Vector3 localDirection = transform.parent.InverseTransformDirection(direction);

        float pitch = -Mathf.Atan2(localDirection.y, localDirection.z) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, 0f);

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    private void RotateBoth(Vector3 direction, float rotationSpeed)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }
}

public enum RotatorAxis
{
    Horizontal,
    Vertical,
    Both
}