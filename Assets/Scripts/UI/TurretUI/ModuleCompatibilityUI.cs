using UnityEngine;

public class ModuleCompatibilityUI : MonoBehaviour
{
    [SerializeField]
    private GameObject compatibleParent;

    [SerializeField]
    private GameObject incompatibleParent;

    [SerializeField]
    private GameObject powerWarning;

    [SerializeField]
    private GameObject weightWarning;

    [SerializeField]
    private GameObject mountPointWarning;

    public void LoadCompatibilityData(ModuleValidationResult validationResult)
    {
        if (validationResult.Valid)
        {
            incompatibleParent.SetActive(false);
            compatibleParent.SetActive(true);
        }
        else
        {
            incompatibleParent.SetActive(true);
            compatibleParent.SetActive(false);

            if (!validationResult.AcceptsPower)
            {
                powerWarning.SetActive(true);
            }
            else
            {
                powerWarning.SetActive(false);
            }

            if (!validationResult.AcceptsWeight)
            {
                weightWarning.SetActive(true);
            }
            else
            {
                weightWarning.SetActive(false);
            }

            if (!validationResult.AvailableMountPoint)
            {
                mountPointWarning.SetActive(true);
            }
            else
            {
                mountPointWarning.SetActive(false);
            }
        }
    }
}
