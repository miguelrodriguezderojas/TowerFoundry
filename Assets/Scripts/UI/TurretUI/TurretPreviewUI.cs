using ProjectZima.PolygonModularTurretsPack;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TurretPreviewUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI turretName;

    [SerializeField]
    private TextMeshProUGUI turretStatus;

    [SerializeField]
    private TextMeshProUGUI turretStatusDescription;

    [SerializeField]
    private CompoundStatUI weightStat;

    [SerializeField]
    private CompoundStatUI powerStat;

    [SerializeField]
    private MountPointsUI mountPoints;

    [SerializeField]
    private ConditionUI conditionUI;

    [SerializeField]
    private TextMeshProUGUI repairCost;

    public void LoadPreviewData(Turret turret)
    {
        LoadName(turret.turretDefinition.turretName);

        LoadStatus(turret.GetTurretStatus());

        LoadWeight(turret.turretStats.GetStatOfType(TurretStatType.Weight), turret.turretStats.GetStatOfType(TurretStatType.MaxWeight));

        LoadPower(turret.turretStats.GetStatOfType(TurretStatType.PowerConsumption), turret.turretStats.GetStatOfType(TurretStatType.PowerGeneration));

        LoadMountPoints(turret.GetEmptyAnchorages(), turret.PreviewModule);

        LoadCondition(turret.GetCurrentCondition());

        LoadRepairCost(turret);
    }

    private void LoadName(string turretName)
    {
        this.turretName.text = turretName;
    }

    private void LoadStatus(TurretStatus status)
    {
        turretStatus.text = GetTurretStatus(status);
        turretStatus.color = GetStatusColor(status);

        turretStatusDescription.text = GetStatusDescription(status);
        turretStatusDescription.color = GetStatusColor(status);

        if (turretStatusDescription.text == "")
        {
            turretStatusDescription.gameObject.SetActive(false);
        }
        else
        {
            turretStatusDescription.gameObject.SetActive(true);
        }
    }

    private string GetTurretStatus(TurretStatus status)
    {
        string statusText = status.ToString();

        switch (status)
        {
            case TurretStatus.Blocked:
                statusText = "Locked";
                break;

            case TurretStatus.Available:
                statusText = "Incomplete";
                break;

            case TurretStatus.Active:
                statusText = "Active";
                break;
        }

        return statusText;
    }

    private string GetStatusDescription(TurretStatus status)
    {
        string statusDescription = "";

        switch (status)
        {
            case TurretStatus.Blocked:
                statusDescription = "Unlock at the lab console";
                break;

            case TurretStatus.Available:
                statusDescription = "Missing required modules";
                break;
        }

        return statusDescription;
    }

    private Color GetStatusColor(TurretStatus status)
    {
        Color statusColor = UIColors.Primary;

        switch (status)
        {
            case TurretStatus.Blocked:
                statusColor = UIColors.Invalid;
                break;

            case TurretStatus.Available:
                statusColor = UIColors.Primary;
                break;

            case TurretStatus.Active:
                statusColor = UIColors.Valid;
                break;
        }

        return statusColor;
    }

    private void LoadWeight(TurretStat weight, TurretStat maxWeight)
    {
        weightStat.LoadCompoundStatData(weight, maxWeight);
    }

    private void LoadPower(TurretStat power, TurretStat maxPower)
    {
        powerStat.LoadCompoundStatData(power, maxPower);
    }

    private void LoadMountPoints(List<Anchorage> anchorages, TurretModule previewModule)
    {
        mountPoints.LoadMountPoints(anchorages, previewModule);
    }

    private void LoadCondition(float condition)
    {
        conditionUI.LoadCondition(condition);
    }

    private void LoadRepairCost(Turret turret)
    {
        repairCost.text = turret.GetTotalRepairCost().ToString();
    }
}
