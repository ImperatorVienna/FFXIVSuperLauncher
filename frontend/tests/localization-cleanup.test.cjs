const {test}=require('node:test');const assert=require('node:assert/strict');const fs=require('node:fs');const vm=require('node:vm');const path=require('node:path');
const root=path.resolve(__dirname,'../..');
test('all literal Chinese About and setup labels have complete translations',()=>{
 const ctx={window:{}};vm.runInNewContext(fs.readFileSync(path.join(root,'prototypes/electron-ui/locales.js'),'utf8'),ctx);
 const source=['about.js','setup.js','steam-input.js'].map(name=>fs.readFileSync(path.join(root,'prototypes/electron-ui',name),'utf8')).join('\n');
 for(const [,label] of source.matchAll(/'([^'\n]*[\u4e00-\u9fff][^'\n]*)'/g)){
  if(label==='日本語'||label.includes('<')||label.includes('=>'))continue; // Native language names stay untranslated.
  const translations=ctx.window.previewStrings[label];assert.ok(translations,`Missing: ${label}`);
  assert.equal(translations.length,5);for(const value of translations){assert.ok(value);assert.deepEqual([...value.matchAll(/\{(\w+)\}/g)].map(m=>m[1]).sort(),[...label.matchAll(/\{(\w+)\}/g)].map(m=>m[1]).sort());}
 }
});
test('cleanup result templates substitute numbers in every UI language',()=>{
 const ctx={window:{},document:{documentElement:{}}};for(const name of ['locales.js','i18n.js'])vm.runInNewContext(fs.readFileSync(path.join(root,'prototypes/electron-ui',name),'utf8'),ctx);
 for(const language of ['English','Deutsch','Français','日本語','简体中文','繁體中文']){
  ctx.window.previewI18n.set(language);const text=ctx.window.previewI18n.t('已清理 {count} 个文件，释放 {size} MiB；跳过 {skipped} 项。',{count:2,size:'1.5',skipped:0});
  assert.ok(text.includes('2')&&text.includes('1.5')&&text.includes('0'));assert.ok(!text.includes('{'));
 }
});

test('all six catalogs preserve placeholders, language order and English fallback',()=>{
 const ctx={window:{},document:{documentElement:{}}};for(const name of ['locales.js','i18n.js'])vm.runInNewContext(fs.readFileSync(path.join(root,'prototypes/electron-ui',name),'utf8'),ctx);
 const api=ctx.window.previewI18n;
 assert.deepEqual(Object.values(api.languages),['en','de','fr','ja','zh-CN','zh-TW']);
 assert.equal(api.t('游戏'),'Game');api.set('unsupported');assert.equal(api.t('游戏'),'Game');
 const slots=s=>[...s.matchAll(/\{(\w+)\}/g)].map(m=>m[1]).sort();
 for(const [key,values]of Object.entries(ctx.window.previewStrings)){
  assert.equal(values.length,5,key);for(const value of values){assert.ok(value.trim(),key);assert.deepEqual(slots(value),slots(key),key);}
 }
 for(const lang of Object.values(api.languages)){
  const catalog=JSON.parse(fs.readFileSync(path.join(root,'src/XIVLauncher.Linux/Resources/Locales',lang+'.json'),'utf8'));
  const en=JSON.parse(fs.readFileSync(path.join(root,'src/XIVLauncher.Linux/Resources/Locales/en.json'),'utf8'));
  assert.deepEqual(Object.keys(catalog).sort(),Object.keys(en).sort());for(const [key,value]of Object.entries(catalog))assert.deepEqual(slots(value),slots(key),key);
 }
});
