// One-time migration of the legacy projectile assets. Safe to rerun after completion.
// Run from the Unity project root: node Tools/MigrateProjectileCombat.cjs
const fs = require('fs');
const path = require('path');
const crypto = require('crypto');
const root = process.cwd();
if (!fs.existsSync(path.join(root, 'ProjectSettings/ProjectVersion.txt'))) throw Error('Run from the Unity project root.');
const read = p => fs.readFileSync(p, 'utf8').replace(/\r\n/g, '\n');
const write = (p, s) => fs.writeFileSync(p, s);
const walk = dir => fs.readdirSync(dir, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(dir, e.name)) : [path.join(dir, e.name)]);
const guid = p => read(p + '.meta').match(/^guid: (\w+)/m)[1];
const scriptGuid = name => guid('Assets/Scripts/' + name + '.cs');
const scriptOf = s => s.match(/m_Script:.*guid: (\w+)/)?.[1];
const scalar = (s, key, fallback = 0) => Number(s.match(new RegExp('^  ' + key + ': ([^\\n]+)', 'm'))?.[1] ?? fallback);
const refs = (s, key) => [...(s.match(new RegExp('^  ' + key + ':\\n((?:  -[^\\n]*\\n)*)', 'm'))?.[1] ?? '').matchAll(/guid: (\w+)/g)].map(m => m[1]);
const ref = id => '{fileID: 11400000, guid: ' + id + ', type: 2}';
const list = (name, ids) => '  ' + name + ':' + (ids.length ? '\n' + ids.map(id => '  - ' + ref(id)).join('\n') + '\n' : ' []\n');
const files = walk('Assets');
const assets = new Map(files.filter(p => p.endsWith('.asset') && fs.existsSync(p + '.meta')).map(p => [guid(p), { p, s: read(p) }]));
const projectileScript = scriptGuid('Projectiles/ProjectileDefinition');
const moduleScript = scriptGuid('Modules/ModuleDefinition');
const handScript = scriptGuid('HandWeapons/HandWeaponDefinition');
const damageScript = scriptGuid('Projectiles/DirectHitType');
const explosionScript = scriptGuid('Projectiles/ExplosiveHitType');
const dotScript = scriptGuid('Projectiles/HitEffects/DamageOverTimeEffect');
const slowScript = scriptGuid('Projectiles/HitEffects/SlowEffect');
const stunScript = scriptGuid('Projectiles/HitEffects/StunEffect');
const statScript = scriptGuid('Turrets/StatContribution');
const projectiles = new Map([...assets].filter(([,a]) => scriptOf(a.s) === projectileScript && /^  effects:/m.test(a.s)));
if (!projectiles.size) { console.log('Projectile combat assets already migrated.'); process.exit(0); }
const statIds = { ShotsPerMinute:9, ProjectileSpeed:10, ProjectilePiercings:11, DirectDamage:12, ExplosionDamage:13, ExplosionRadius:14, DoTDamage:15, DoTDuration:16, SlowAmount:17, SlowDuration:18, StunDuration:19 };
const canonical = script => [...assets].find(([,a]) => scriptOf(a.s) === script)?.[0];
const directId = canonical(damageScript);
const effectCanonical = new Map([[dotScript, canonical(dotScript)], [slowScript, canonical(slowScript)], [stunScript, canonical(stunScript)]]);
function meta(p) {
    if (!fs.existsSync(p + '.meta')) write(p + '.meta', 'fileFormatVersion: 2\nguid: ' + crypto.randomBytes(16).toString('hex') + '\nNativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 11400000\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n');
    return guid(p);
}
function statAsset(dir, name, value) {
    const p = path.join(dir, 'Combat' + name + '.asset');
    write(p, '%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!114 &11400000\nMonoBehaviour:\n  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n  m_GameObject: {fileID: 0}\n  m_Enabled: 1\n  m_EditorHideFlags: 0\n  m_Script: {fileID: 11500000, guid: ' + statScript + ', type: 3}\n  m_Name: Combat' + name + '\n  m_EditorClassIdentifier:\n  statType: ' + statIds[name] + '\n  flatValue: ' + value + '\n  valueMultiplier: 0\n  wearEffect: 0\n');
    return meta(p);
}
function resolve(projectile) {
    const types = new Set(), effects = new Set(), stats = {};
    let targetLayers = 256;
    const add = (key, n) => { stats[key] = (stats[key] || 0) + n; };
    function visit(id, explosive = false) {
        const a = assets.get(id);
        if (!a) throw Error('Missing impact asset ' + id);
        const script = scriptOf(a.s);
        if (script === damageScript) {
            if (!explosive) types.add(directId);
            add(explosive ? 'ExplosionDamage' : 'DirectDamage', scalar(a.s, 'damage'));
        } else if (script === explosionScript) {
            if (explosive) throw Error('Nested explosions need an explicit migration: ' + a.p);
            types.add(id);
            stats.ExplosionRadius = scalar(a.s, 'explosionRadius');
            targetLayers = Number(a.s.match(/m_Bits: (\d+)/)?.[1] ?? 256);
            refs(a.s, 'explosionEffects').forEach(child => visit(child, true));
        } else if (effectCanonical.has(script)) {
            effects.add(effectCanonical.get(script));
            if (script === dotScript) {
                add('DoTDamage', scalar(a.s, 'TotalDamage'));
                stats.DoTDuration = Math.max(stats.DoTDuration || 0, scalar(a.s, 'TotalTime'));
            } else if (script === slowScript) {
                stats.SlowAmount = Math.max(stats.SlowAmount || 0, scalar(a.s, 'speed'));
                stats.SlowDuration = Math.max(stats.SlowDuration || 0, scalar(a.s, 'duration'));
            } else {
                stats.StunDuration = Math.max(stats.StunDuration || 0, scalar(a.s, 'duration'));
            }
        } else throw Error('Unknown impact asset ' + a.p);
    }
    refs(projectile.s, 'effects').forEach(id => visit(id));
    if (!types.size && effects.size) types.add(directId);
    stats.ProjectileSpeed = scalar(projectile.s, 'speed');
    stats.ProjectilePiercings = scalar(projectile.s, 'piercings');
    return { types: [...types], effects: [...effects], stats, targetLayers };
}
const report = [];
const migratedModules = new Set();
const prefabFiles = files.filter(p => p.endsWith('.prefab'));
for (const p of prefabFiles) {
    let s = read(p);
    const projectileId = s.match(/^  projectileDefinition:.*guid: (\w+)/m)?.[1];
    const definitionId = s.match(/^  definition:.*guid: (\w+)/m)?.[1];
    const module = assets.get(definitionId);
    if (!projectiles.has(projectileId) || !module || scriptOf(module.s) !== moduleScript) continue;
    const result = resolve(projectiles.get(projectileId));
    result.stats.ShotsPerMinute = scalar(s, 'shotsPerMinute', 60);
    if (!migratedModules.has(definitionId)) {
        const statRefs = Object.entries(result.stats).map(([name, value]) => statAsset(path.dirname(module.p), name, value));
        let updated = module.s.replace(/(^  statsContributions:\n(?:  -[^\n]*\n)*)/m, '$1' + statRefs.map(id => '  - ' + ref(id) + '\n').join(''));
        updated += list('hitTypes', result.types) + list('hitEffects', result.effects);
        write(module.p, updated);
        migratedModules.add(definitionId);
        report.push(path.basename(module.p) + ': ' + JSON.stringify(result.stats));
    }
    s = s.replace(/^  shotsPerMinute:.*\n/gm, '');
    // All new fields belong to the weapon component, alongside its projectile definition.
    s = s.replace(/(^  projectileDefinition:.*\n)/m, '$1  targetLayers:\n    serializedVersion: 2\n    m_Bits: ' + result.targetLayers + '\n');
    write(p, s);
}
// FPS had no projectile configuration. Use the existing machine-gun representation
// and explicit pistol values, retaining the original cadence and magazine.
const pistolProjectile = [...projectiles].find(([,a]) => /projectileName: Machine Gun Bullet/.test(a.s))?.[0];
for (const [,a] of assets) {
    if (scriptOf(a.s) !== handScript) continue;
    let s = a.s.replace(/^  shotsPerMinute:.*\n/m, '');
    s += '  projectileDefinition: ' + ref(pistolProjectile) + '\n  fireStats:\n    shotsPerMinute: ' + scalar(a.s, 'shotsPerMinute', 600) + '\n    range: 100\n    projectileSpeed: 50\n    projectilePiercings: 0\n    directDamage: 10\n    explosionDamage: 0\n    explosionRadius: 0\n    dotDamage: 0\n    dotDuration: 0\n    slowAmount: 0\n    slowDuration: 0\n    stunDuration: 0\n' + list('hitTypes', [directId]) + list('hitEffects', []) + '  targetLayers:\n    serializedVersion: 2\n    m_Bits: 256\n';
    write(a.p, s);
}
for (const [,a] of projectiles) {
    write(a.p, a.s.replace(/^  effects:\n(?:  -[^\n]*\n)*/m, '').replace(/^  (speed|lifetime|piercings):.*\n/gm, ''));
}
for (const [,a] of assets) {
    const script = scriptOf(a.s);
    if ([damageScript, explosionScript, dotScript, slowScript, stunScript].includes(script)) {
        let s = a.s.replace(/^  explosionEffects:\n(?:  -[^\n]*\n)*/m, '').replace(/^  (damage|explosionRadius|TotalDamage|TotalTime|speed|duration):.*\n/gm, '').replace(/^  enemyLayer:\n    serializedVersion:.*\n    m_Bits:.*\n/m, '');
        write(a.p, s);
    }
}
// Projectile prefabs no longer own a definition; the shooter passes their presentation snapshot.
const projectileComponentScript = scriptGuid('Projectiles/Projectile');
const poolScript = scriptGuid('Projectiles/ProjectilePool');
for (const p of prefabFiles) {
    let s = read(p);
    const blocks = s.split(/(?=^--- !u!)/m);
    const removedIds = [];
    const updated = blocks.filter(block => {
        if (scriptOf(block) !== poolScript) return true;
        removedIds.push(block.match(/^--- !u!114 &(-?\d+)/)?.[1]);
        return false;
    }).map(block => scriptOf(block) === projectileComponentScript ? block.replace(/^  projectileDefinition:.*\n/m, '') : block).join('');
    s = updated;
    for (const id of removedIds) s = s.replace(new RegExp('^  - component: \\{fileID: ' + id + '\\}\\n', 'm'), '');
    if (s !== read(p)) write(p, s);
}
// Remove converted effect assets that no longer have any serialized consumers.
let serialized = walk('Assets').filter(p => /\.(asset|prefab|unity)$/.test(p));
for (const [id,a] of assets) {
    if (![damageScript, explosionScript, dotScript, slowScript, stunScript].includes(scriptOf(a.s))) continue;
    if (!serialized.some(p => p !== a.p && fs.existsSync(p) && read(p).includes(id))) {
        fs.unlinkSync(a.p);
        fs.unlinkSync(a.p + '.meta');
    }
}
console.log('Migrated ' + migratedModules.size + ' weapon modules.\n' + report.join('\n'));

