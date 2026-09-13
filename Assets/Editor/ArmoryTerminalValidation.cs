using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Isolated commerce, per-instance ammunition and rendered layout checks.</summary>
public static class ArmoryTerminalValidation
{
    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
    static FieldInfo Field(object target,string name)
    {
        for(var type=target.GetType();type!=null;type=type.BaseType)
        { var field=type.GetField(name,Fields); if(field!=null)return field; }
        throw new MissingFieldException(name);
    }
    static T Get<T>(object target,string name)=>(T)Field(target,name).GetValue(target);
    static void Set(object target,string name,object value)=>Field(target,name).SetValue(target,value);
    static void Call(object target,string name,params object[] args)
    {
        for(var type=target.GetType();type!=null;type=type.BaseType)
        {var method=type.GetMethod(name,Fields|BindingFlags.DeclaredOnly);if(method!=null){method.Invoke(target,args);return;}}
        throw new MissingMethodException(name);
    }
    static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}

    [MenuItem("Tools/Tower Foundry/Validate armory terminal")]
    public static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode first.");
        var source=Object.FindAnyObjectByType<ArmoryUI>(FindObjectsInactive.Include);
        Check(source!=null,"Open SampleScene first.");
        var scene=EditorSceneManager.NewPreviewScene();
        var oldEconomy=PlayerEconomy.Instance;var oldInventory=PlayerInventory.Instance;var oldPlayer=Player.Instance;
        var oldManager=HandWeaponManager.Instance;
        var economyProperty=typeof(PlayerEconomy).GetProperty("Instance",BindingFlags.Static|BindingFlags.Public);
        GameObject Make(string name,params Type[] components){var go=new GameObject(name,components);SceneManager.MoveGameObjectToScene(go,scene);return go;}
        try
        {
            var economy=Make("Validation funds").AddComponent<PlayerEconomy>();economyProperty.SetValue(null,economy);economy.Add(1000);
            var inventory=Make("Validation inventory").AddComponent<PlayerInventory>();PlayerInventory.Instance=inventory;
            var slots=Enumerable.Range(0,9).Select(i=>new InventorySlot(i)).ToList();Set(inventory,"inventorySlots",slots);
            var player=Make("Validation player").AddComponent<Player>();Player.Instance=player;
            HandWeaponManager.Instance=Make("Validation weapon manager").AddComponent<HandWeaponManager>();
            var canvas=Make("Validation canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            var camera=Make("Validation camera",typeof(Camera)).GetComponent<Camera>();camera.transform.position=new Vector3(0,0,-100);camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.065f,.078f);camera.orthographic=true;camera.orthographicSize=540;camera.nearClipPlane=.1f;camera.farClipPlane=1000;camera.scene=scene;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=100;
            var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var clone=Object.Instantiate(source.gameObject,canvas.transform,false);clone.SetActive(true);var ui=clone.GetComponent<ArmoryUI>();
            Call(ui,"Awake");Call(ui,"OnEnable");
            foreach(var card in Get<List<HandWeaponCard>>(ui,"weaponCards")) Call(card,"Awake");
            var armory=Make("Validation Armory").AddComponent<Armory>();Set(armory,"armoryUI",ui);Call(armory,"Start");
            ui.LoadEquippedWeapons();player.OpenUI(ui);
            Check(Get<GameObject>(ui,"emptyEquippedState").activeSelf,"Empty inventory state missing");
            Capture(camera,ui,1920,1080,"empty-1920x1080");

            var definition=AssetDatabase.LoadAssetAtPath<HandWeaponDefinition>("Assets/Scripts/HandWeapons/Definitions/AssaultRifleDefinition.asset");
            HandWeapon Weapon(HandWeaponDefinition d,int slot,int loaded,int reserve)
            {
                var w=Object.Instantiate(d.prefab);SceneManager.MoveGameObjectToScene(w.gameObject,scene);w.gameObject.SetActive(false);w.inventorySlotIndex=slot;
                Set(w,"currentAmmoInMagazine",loaded);Set(w,"currentAmmoReserve",reserve);slots[slot].SetSlotItem(w);return w;
            }
            // Two copies of the same definition must still own distinct ammunition.
            var first=Weapon(definition,0,37,60);var second=Weapon(definition,1,5,0);
            var rocket=Weapon(AssetDatabase.LoadAssetAtPath<HandWeaponDefinition>("Assets/Scripts/HandWeapons/Definitions/RocketLauncherDefinition.asset"),2,0,0);
            ui.LoadEquippedWeapons();var cards=Get<List<EquippedWeaponCard>>(ui,"equippedWeapons");
            foreach(var card in cards)Call(card,"Awake");
            Check(cards.Count==3,"Equipped weapon count mismatch");Check(!Get<GameObject>(ui,"emptyEquippedState").activeSelf,"Empty state not hidden");
            Check(Get<TextMeshProUGUI>(cards[0],"currentAmmo").text.StartsWith("37 "),"Loaded ammo missing");
            Check(Get<TextMeshProUGUI>(cards[0],"reserveAmmo").text.StartsWith("60 "),"Reserve missing");
            Check(Get<TextMeshProUGUI>(cards[1],"ammoStatus").text=="LOW AMMUNITION","Low ammo state missing");
            Check(Get<TextMeshProUGUI>(cards[2],"ammoStatus").text=="NO AMMUNITION","Empty ammo state missing");
            int before=economy.AvailableBalance;var identities=cards.ToArray();
            Get<Button>(cards[0],"buyButton").onClick.Invoke();
            Check(first.GetAmmoInReserve()==60+definition.magazineSize,"Magazine not added to weapon reserve");
            Check(first.GetAmmoInMagazine()==37 && second.GetAmmoInReserve()==0,"Another weapon or loaded magazine changed");
            Check(economy.AvailableBalance==before-definition.magazinePrice,"Magazine debit mismatch");
            Check(Get<TextMeshProUGUI>(cards[0],"reserveAmmo").text.StartsWith((60+definition.magazineSize)+" "),"Ammo did not refresh immediately");
            Check(Get<TextMeshProUGUI>(cards[0],"purchaseStatus").text=="MAGAZINE ADDED","Success feedback missing");
            Check(cards.SequenceEqual(identities),"Purchase rebuilt the equipped UI");
            Check(Get<GameObject>(ui,"layout").activeSelf,"Magazine purchase closed terminal");
            Capture(camera,ui,1920,1080,"terminal-1920x1080");
            Capture(camera,ui,1280,1024,"terminal-1280x1024");
            Capture(camera,ui,1280,720,"terminal-1280x720");
            // Existing weapon-update event is bound to this exact instance.
            Set(first,"currentAmmoInMagazine",36);
            var updated=Get<Action<HandWeapon>>(first,"OnWeaponUpdated");Check(updated!=null,"Weapon update event not subscribed");updated.Invoke(first);
            Check(Get<TextMeshProUGUI>(cards[0],"currentAmmo").text.StartsWith("36 "),"Weapon update event did not refresh ammo");
            economy.TrySpend(economy.AvailableBalance);
            Check(cards.All(c=>!Get<Button>(c,"buyButton").interactable),"Unaffordable magazine remains enabled");
            Check(Get<List<HandWeaponCard>>(ui,"weaponCards").All(c=>!Get<Button>(c,"weaponButton").interactable),"Unaffordable weapon remains enabled");
            before=first.GetAmmoInReserve();Call(armory,"TryBuyMagazine",first);
            Check(first.GetAmmoInReserve()==before,"Failed purchase changed ammo");
            Check(Get<TextMeshProUGUI>(ui,"currentBalance").text=="0","Balance label stale");
            Capture(camera,ui,1920,1080,"insufficient-funds");
            economy.Add(1000);Check(Get<Button>(cards[0],"buyButton").interactable,"Balance recovery did not enable action");
            // Overflow: all nine slots; preserve names and scroll access.
            for(int i=3;i<9;i++)Weapon(definition,i,10+i,20+i);
            // Clear immediately in this editor-only test; runtime destroys at end of frame.
            foreach(var c in cards.ToArray()){Call(c,"OnDisable");Object.DestroyImmediate(c.gameObject);}cards.Clear();
            ui.LoadEquippedWeapons();cards=Get<List<EquippedWeaponCard>>(ui,"equippedWeapons");
            Check(cards.Count==9,"Full inventory not represented");
            Check(Get<List<HandWeaponCard>>(ui,"weaponCards").All(c=>!Get<Button>(c,"weaponButton").interactable),"Full inventory permits weapon purchases");
            Capture(camera,ui,1920,1080,"full-inventory");
            var scroll=ui.GetComponentsInChildren<ScrollRect>(true).Single(s=>s.name=="AmmoScroll");
            Check(scroll.content.rect.height>scroll.viewport.rect.height,"Equipped list does not overflow into scroll");
            scroll.verticalNormalizedPosition=0;Capture(camera,ui,1920,1080,"full-inventory-scrolled");
            Check(scroll.content.anchoredPosition.y>0,"Equipped scroll did not move");
            Get<Button>(ui,"closeButton").onClick.Invoke();Check(!Get<GameObject>(ui,"layout").activeSelf,"X close failed");
            player.OpenUI(ui);Get<Button>(ui,"backdropCloseButton").onClick.Invoke();Check(!Get<GameObject>(ui,"layout").activeSelf,"Backdrop close failed");
            foreach(var card in cards)Call(card,"OnDisable");
            Check(Get<Action<HandWeapon>>(first,"OnWeaponUpdated")==null,"Weapon subscription leaked on disable");
            VerifyReferences(clone);
            foreach(var path in new[]{"Assets/Prefabs/UI/Armory/WeaponCard.prefab","Assets/Prefabs/UI/Armory/EquippedWeaponCard.prefab"})VerifyReferences(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            Debug.Log("PASS: Armory references, empty/full inventory, independent ammo instances, magazine debit and immediate refresh, event refresh/cleanup, funds gating/recovery, scroll overflow, X/backdrop close, 1920x1080, 1280x1024, 1280x720.");
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);economyProperty.SetValue(null,oldEconomy);PlayerInventory.Instance=oldInventory;Player.Instance=oldPlayer;HandWeaponManager.Instance=oldManager;
        }
    }

    static void VerifyReferences(GameObject root)
    {
        foreach(var c in root.GetComponentsInChildren<Component>(true))
        {
            Check(c!=null,"Missing script: "+root.name);var p=new SerializedObject(c).GetIterator();
            while(p.Next(true))if(p.propertyType==SerializedPropertyType.ObjectReference)
                Check(p.objectReferenceValue!=null||p.objectReferenceEntityIdValue==default,"Broken reference: "+c.name+"/"+p.propertyPath);
        }
    }

    static void Capture(Camera camera,ArmoryUI ui,int width,int height,string name)
    {
        Directory.CreateDirectory("Docs/ArmoryTerminal");
        var target=new RenderTexture(width,height,24);var previous=RenderTexture.active;
        try
        {
            camera.targetTexture=target;camera.Render();
            for(int i=0;i<3;i++)
            {
                Canvas.ForceUpdateCanvases();
                foreach(var fit in ui.GetComponentsInChildren<WorkbenchTerminalFit>(true))Call(fit,"Fit");
                foreach(var rt in ui.GetComponentsInChildren<RectTransform>(true).Reverse())LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
                foreach(var scroll in ui.GetComponentsInChildren<ScrollRect>(true))Call(scroll,"LateUpdate");
                camera.Render();
            }
            var corners=new Vector3[4];ui.transform.Find("Parent/RaycastBlocker/Armory").GetComponent<RectTransform>().GetWorldCorners(corners);
            var min=camera.WorldToScreenPoint(corners[0]);var max=camera.WorldToScreenPoint(corners[2]);
            Check(min.x>=0&&min.y>=0&&max.x<=width&&max.y<=height,"Terminal clipped at "+width+"x"+height);
            var market=ui.GetComponentsInChildren<GridLayoutGroup>(true).Single();
            Check(market.cellSize.x*2+market.spacing.x<=((RectTransform)market.transform.parent).rect.width+.1f,"Market columns clipped");
            RenderTexture.active=target;var png=new Texture2D(width,height,TextureFormat.RGB24,false);png.ReadPixels(new Rect(0,0,width,height),0,0);png.Apply();File.WriteAllBytes("Docs/ArmoryTerminal/"+name+".png",png.EncodeToPNG());Object.DestroyImmediate(png);
        }
        finally{camera.targetTexture=null;RenderTexture.active=previous;Object.DestroyImmediate(target);}
    }
}
