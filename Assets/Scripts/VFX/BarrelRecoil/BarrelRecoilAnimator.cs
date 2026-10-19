using UnityEngine;

public class BarrelRecoilAnimator : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float blendDuration = 0.02f;

    private static readonly int IdleState =
        Animator.StringToHash("Base Layer.Idle");

    private static readonly int FireAState =
        Animator.StringToHash("Base Layer.FireA");

    private static readonly int FireBState =
        Animator.StringToHash("Base Layer.FireB");

    [SerializeField]
    private Animator animator;
    private bool useFireA = true;

    [SerializeField]
    private BarrelTurretModule barrelModule;

    private void Awake()
    {
        barrelModule.OnShotPerformed += PlayShot;
    }

    public void PlayShot()
    {
        if (!isActiveAndEnabled || !animator.isActiveAndEnabled)
            return;

        int targetState = useFireA ? FireAState : FireBState;
        useFireA = !useFireA;

        animator.CrossFadeInFixedTime(targetState, blendDuration,
            0,      // Capa Base Layer.
            0f,     // Nueva reproducción desde el segundo cero.
            0f      // Transición desde su inicio.
        );
    }

    public void ResetRecoil()
    {
        useFireA = true;

        if (animator == null || !animator.isActiveAndEnabled)
            return;

        animator.Play(IdleState, 0, 0f);

        // Aplica inmediatamente la pose de reposo.
        animator.Update(0f);
    }
}
