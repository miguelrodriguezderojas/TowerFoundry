using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MountPointsUI : MonoBehaviour
{
    [SerializeField]
    private MountPointUI mountPointPrefab;

    [SerializeField]
    private Transform prefabParent;

    [SerializeField]
    private GameObject emptyListDescription;

    private List<MountPointUI> mountPointList = new List<MountPointUI>();

    public void LoadMountPoints(List<Anchorage> emptyAnchorages, TurretModule previewModule)
    {
        LoadMountPointsList(emptyAnchorages);
        SelectPreviewMountPoint(previewModule);
    }

    private void LoadMountPointsList(List<Anchorage> emptyAnchorages)
    {
        ClearMountPointList();

        if (emptyAnchorages != null && emptyAnchorages.Count > 0)
        {
            emptyListDescription.gameObject.SetActive(false);

            foreach (Anchorage anchorage in emptyAnchorages)
            {
                MountPointUI mountPointUI = Instantiate(mountPointPrefab, prefabParent);
                mountPointUI.LoadMountPoint(anchorage.fittingModule);
                mountPointList.Add(mountPointUI);
            }
        }
        else
        {
            emptyListDescription.gameObject.SetActive(true);
        }
    }

    private void ClearMountPointList()
    {
        GameObjectUtilities.DestroyAllChildren(prefabParent);
        mountPointList.Clear();
    }

    private void SelectPreviewMountPoint(TurretModule previewModule)
    {
        if (previewModule == null)
            return;

        ModuleType previewType = previewModule.GetModuleType();

        MountPointUI selectedMountPoint = mountPointList.FirstOrDefault(x => x.GetMountPointType() == previewType);

        if (selectedMountPoint == null)
            return;

        SelectMountPoint(selectedMountPoint);
    }

    private void SelectMountPoint(MountPointUI selectedMountPoint)
    {
        foreach(MountPointUI mountPoint in mountPointList)
        {
            mountPoint.UnselectMountPoint();
        }

        selectedMountPoint.SelectMountPoint();
    }
}
