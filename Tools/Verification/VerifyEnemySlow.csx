if (UnityEditor.EditorApplication.isPlaying || UnityEditor.EditorApplication.isCompiling)
    throw new System.InvalidOperationException("Run verification outside Play Mode after compilation finishes.");
var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
var results = new System.Collections.Generic.List<string>();
void Check(bool condition, string message) { if (!condition) throw new System.Exception(message); results.Add(message); }
void Expire(MovementSlow slow) { typeof(MovementSlow).GetField("<ExpiresAt>k__BackingField", flags).SetValue(slow, UnityEngine.Time.time - 1f); }
var settings = UnityEngine.Resources.Load<EnemySlowVisualSettings>("EnemySlowVisualSettings");
Check(settings != null && settings.frostMaterial != null && settings.particleMaterial != null, "Settings and materials included");
foreach (var material in new[] { settings.frostMaterial, settings.particleMaterial })
    Check(UnityEditor.ShaderUtil.GetShaderMessages(material.shader).Length == 0, material.name + " shader compiles");
foreach (string name in new[] { "ScoutEnemy", "RollingEnemy", "CrabEnemy", "CrabBoss" })
{
    var preview = new UnityEditor.PreviewRenderUtility();
    var definition = UnityEngine.ScriptableObject.CreateInstance<EnemyDefinition>();
    definition.moveSpeed = 8f;
    try
    {
        var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/Prefabs/Enemies/" + name + ".prefab");
        var go = UnityEngine.Object.Instantiate(prefab);
        preview.AddSingleGO(go);
        var enemy = go.GetComponent<Enemy>();
        enemy.enabled = false;
        enemy.Agent.enabled = false;
        typeof(Enemy).GetField("enemyDefinition", flags).SetValue(enemy, definition);
        var movement = new EnemyMovement(enemy, default(SpawnDirection));
        Check(UnityEngine.Mathf.Approximately(enemy.Agent.speed, 8f), name + " spawn restores base speed");
        var visuals = go.AddComponent<EnemySlowVisuals>();
        visuals.Bind(movement);
        var originals = go.GetComponentsInChildren<UnityEngine.Renderer>(true).Where(r => r.gameObject.name != "Slow Frost Overlay" && !(r is UnityEngine.ParticleSystemRenderer)).ToArray();
        var originalMaterials = originals.Select(r => r.sharedMaterials).ToArray();
        var weak = new MovementSlow(25f, 10f);
        var strong = new MovementSlow(75f, 10f);
        var expired = new MovementSlow(60f, 10f);
        movement.AddSlowMovement(weak);
        movement.AddSlowMovement(expired);
        movement.AddSlowMovement(strong);
        Check(UnityEngine.Mathf.Approximately(enemy.Agent.speed, 2f), name + " strongest slow removes 75% speed");
        Expire(expired);
        movement.Tick();
        Check(movement.SlowPercent == 75f, name + " expired weaker slow has no effect");
        Expire(strong);
        movement.Tick();
        Check(movement.SlowPercent == 25f && enemy.Agent.speed == 6f, name + " strongest expiry falls back to live weaker slow");
        Expire(weak);
        movement.Tick();
        Check(movement.SlowPercent == 0f && enemy.Agent.speed == 8f, name + " last expiry restores speed");
        Check((float)typeof(EnemySlowVisuals).GetField("targetOpacity", flags).GetValue(visuals) == 0f, name + " expiry clears visual target");
        movement.AddSlowMovement(new MovementSlow(50f, 10f));
        var overlay = (EnemyFrostOverlay)typeof(EnemySlowVisuals).GetField("frost", flags).GetValue(visuals);
        overlay.SetOpacity(settings.frostOpacity);
        var ice = go.GetComponentInChildren<UnityEngine.ParticleSystem>(true);
        ice.Simulate(0.2f, false, false, true);
        Check(ice.particleCount > 0, name + " application emits ice fragments");
        var overlays = go.GetComponentsInChildren<UnityEngine.Renderer>(true).Where(r => r.gameObject.name == "Slow Frost Overlay").ToArray();
        Check(overlays.Any(r => r.enabled), name + " frost surface enabled");
        Check(originals.Select((r, i) => r.sharedMaterials.SequenceEqual(originalMaterials[i])).All(x => x), name + " original materials unchanged");

        // Render an isolated before/after comparison without changing the user's scene.
        var bounds = originals[0].bounds;
        foreach (var renderer in originals) bounds.Encapsulate(renderer.bounds);
        float radius = UnityEngine.Mathf.Max(bounds.extents.magnitude, 0.5f);
        preview.camera.transform.position = bounds.center + new UnityEngine.Vector3(1f, 0.65f, -1f).normalized * radius * 3.2f;
        preview.camera.transform.LookAt(bounds.center);
        preview.camera.nearClipPlane = 0.01f;
        preview.camera.farClipPlane = radius * 12f;
        preview.camera.fieldOfView = 35f;
        preview.camera.clearFlags = UnityEngine.CameraClearFlags.SolidColor;
        preview.camera.backgroundColor = new UnityEngine.Color(0.055f, 0.07f, 0.09f);
        preview.lights[0].intensity = 1.2f;
        preview.lights[0].transform.rotation = UnityEngine.Quaternion.Euler(40f, 30f, 0f);
        preview.lights[1].intensity = 0.7f;
        preview.ambientColor = UnityEngine.Color.gray;
        foreach (bool frozen in new[] { false, true })
        {
            overlay.SetOpacity(frozen ? settings.frostOpacity : 0f);
            ice.GetComponent<UnityEngine.ParticleSystemRenderer>().enabled = frozen;
            preview.BeginStaticPreview(new UnityEngine.Rect(0, 0, 640, 640));
            preview.Render(true);
            var image = preview.EndStaticPreview();
            System.IO.File.WriteAllBytes("Temp/" + name + (frozen ? "-slow.png" : "-normal.png"), image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);
        }
        visuals.ResetForPool();
        Check(overlays.All(r => !r.enabled) && ice.particleCount == 0, name + " pool reset clears frost and particles");
        int childCount = go.GetComponentsInChildren<UnityEngine.Renderer>(true).Length;
        visuals.Bind(movement);
        Check(go.GetComponentsInChildren<UnityEngine.Renderer>(true).Length == childCount, name + " reuse creates no extra renderers");
        visuals.ResetForPool();
    }
    finally { preview.Cleanup(); UnityEngine.Object.DestroyImmediate(definition); }
}
System.IO.File.WriteAllLines("Temp/EnemySlowVerification.txt", results);
return new { passed = results.Count, results = results.ToArray() };
