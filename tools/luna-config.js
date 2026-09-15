// luna.json'u Editor KAPALIYKEN günceller (Playworks penceresi açıkken dosyayı yeniden yazar).
//   node tools/luna-config.js
// - Tests klasörü Playworks derlemesinden çıkar (NUnit yok).
// - Assets/DragonTower/Resources altındaki bütün dosyalar includes'a girer (Playworks
//   yalnızca sahnede kullanılanları paketliyor; Resources.Load edilenler yoksa null).
// - Resources dokuları küçültülmez/quantize edilmez (normal map ve desen bozulmasın).
// - Gerçek zamanlı gölge açık; Runtime Analysis stripping kapalı (URP sınıfları ve yumuşak
//   gölge varyantı ilk build'lerde atılıyordu, Tower Pop playworks-spike.md deneme 13–14).
const fs = require('fs');
const path = require('path');

const ROOT = path.join(__dirname, '..', 'DragonTower');
const FILE = path.join(ROOT, 'luna.json');
const RES = 'Assets/DragonTower/Resources';

function walk(dir, out) {
  if (!fs.existsSync(dir)) return out;
  for (const name of fs.readdirSync(dir)) {
    const full = path.join(dir, name);
    if (fs.statSync(full).isDirectory()) walk(full, out);
    else if (!name.endsWith('.meta') && !name.endsWith('.txt')) out.push(path.relative(ROOT, full).split(path.sep).join('/'));
  }
  return out;
}

if (!fs.existsSync(FILE)) {
  console.error('luna.json yok: önce Editor\'ü açıp Playworks penceresini bir kez aç.');
  process.exit(1);
}
const json = JSON.parse(fs.readFileSync(FILE, 'utf8').replace(/^﻿/, ''));
const unity = json.unity;

if (!unity.scripts.excludes.includes('**/DragonTower/Tests/')) unity.scripts.excludes.push('**/DragonTower/Tests/');

const resources = walk(path.join(ROOT, RES), []).sort();
unity.assets.includes = unity.assets.includes.filter(p => !p.startsWith(RES + '/')).concat(resources);

const overrides = json.assets.rules.texture.overrides;
for (const tex of resources.filter(p => /\.(png|jpg)$/i.test(p))) {
  const rule = { maxWidth: 1024, maxHeight: 1024, format: 'png32', compression: 'none', quality: 65, script: '', ext: '', name: tex };
  const i = overrides.findIndex(o => o.name === tex);
  if (i >= 0) overrides[i] = rule; else overrides.push(rule);
}

unity.enableRealtimeShadows = true;
unity.disableRuntimeAnalysisForCode = true;
unity.disableRuntimeAnalysisForShaders = true;

fs.writeFileSync(FILE, JSON.stringify(json, null, 4) + '\n');
console.log('luna.json güncellendi: ' + resources.length + ' Resources dosyası, Tests hariç, gölge açık, RA kapalı.');
