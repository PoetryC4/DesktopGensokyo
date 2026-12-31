# Build an offline, read-only wave viewer from --test-play --samples.
[CmdletBinding()]
param(
    [string]$Samples = (Get-Location).Path,
    [string]$Destination = (Join-Path (Get-Location).Path 'Wavebook.html')
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$Samples = (Resolve-Path -LiteralPath $Samples).ProviderPath
$Destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)
if ([IO.Path]::GetExtension($Destination) -ne '.html') { throw 'Choose an .html destination.' }

# Same order as WaveRoute.Stages. A wave can also be previewed by itself.
$stages = @(
    @{ name='红魔馆'; place='红魔馆大图书馆'; from='红魔乡 · 四面'; boss='帕秋莉'; card='日符「皇家烈焰」'; keys=@('Fur','Books','Lasers') }
    @{ name='地狱的月面'; place='地狱的月面'; from='绀珠传 · 五面'; boss='克劳恩皮丝'; card='狱炎「擦弹的狱意」'; keys=@('Sunflowers','Crossfire','Ota','StarRings') }
    @{ name='静谧之海'; place='静谧之海'; from='绀珠传 · 六面'; boss='纯狐'; card='纯符「纯粹的弹幕地狱」'; keys=@('Revenge','Crossing','Meteor') }
)
$notes = @{
    Fur='第一批毛玉从右侧绕向上方，第二批又在中途多转了一弯。它们边飞边打双速扇形米弹。看后半段，来客击破停驻的妖精时，整屏的弹会一起消掉。'
    Books='六本绿书在偏左的固定位置逐本出现。每本约隔 0.83 秒翻页，十五向绿玉成对散开，快慢两层逐渐拉开。打掉书，已经离手的弹环还在。'
    Lasers='先看两本红书齐放的三层弹环，再看三对妖精减速布阵。妖精飞走后，阵眼先放两圈针弹，再落下激光。赶在布阵前打掉妖精，才能给自己多留一条缝。'
    Sunflowers='白星散开刹停后向下落。光玉则逐对停在外圈，依次点亮激光。中央的妖精每对跳转约 137.5°，前一批开始收束时，后面的光玉还在路上。'
    Crossfire='两翼的妖精斜着切进来。先看八向黄米如何径直伸成短激光，再看十二向绿米在两侧如何反向拐弯。光尾也在移动，等它过去就能穿行。'
    Ota='蓝星先连成长弧，红星随后分节展开。盯住相邻两截星链的端点，缺口会边下沉边横移。这一段所有人都得自己钻缝。'
    StarRings='小妖精从中间分列，边下潜边减速。先看黄绿星环交错，再看绿星加速越过黄星。提前击破引来八颗瞄准来客的大星，间距先拉开再稳定。'
    Revenge='前三批在上方逗留后向上退去，击破才会反击。后两队从两翼先后绕回，活着就会瞄准发出粉色中玉。来客绕到上方，下一发也会跟着朝上打。'
    Crossing='每批在先头怨灵入场时记住目标位置。整队先缓行再冲过那个点。蓝鳞弹只向下散开，来客躲到顶端也不会跟着拐弯。'
    Meteor='每道蓝雨都是十一颗米弹，从柱头开始逐颗露出。约九秒后加上红星狙，越下越密。每颗星发射时取准，沿直线匀速穿过桌面。'
}
$raw = @(Get-Content -LiteralPath (Join-Path $Samples 'waves.json') -Raw -Encoding utf8 | ConvertFrom-Json)
$expected = @($stages | ForEach-Object { $_.keys })
if ($raw.Count -ne $expected.Count) { throw 'Incomplete wave gallery. Run --test-play --samples first.' }
$byKey = @{}
foreach ($wave in $raw) {
    $id = [string]$wave.Key
    if ($expected -cnotcontains $id -or $byKey.ContainsKey($id)) { throw "Unexpected wave key $id" }
    $byKey[$id] = $wave
}

# Frame indices are relative to the wave's first beat. The prelude and
# post-wave scoring are excluded. Peak counts come from the full test run.
$deck = foreach ($stage in $stages) {
    foreach ($id in $stage.keys) {
        $entry = $byKey[$id]
        $ticks = @($entry.Frames)
        if ($entry.Place -ne $stage.place -or !$entry.Name -or !$entry.Hint -or
            $ticks.Count -ne 6 -or $entry.Beats -le 0 -or $entry.peak -lt 0 -or $entry.Defeated -lt 0) {
            throw "Invalid metadata for $id"
        }
        $last = -1
        $pngs = foreach ($tick in $ticks) {
            if (($tick -isnot [int] -and $tick -isnot [long]) -or $tick -le $last -or $tick -ge $entry.Beats) {
                throw "Invalid beat $tick for $id"
            }
            $last = $tick
            $path = Join-Path $Samples "wave-$id-$tick.png"
            $data = [IO.File]::ReadAllBytes($path)
            if ($data.Length -lt 45 -or [BitConverter]::ToString($data,0,8) -ne '89-50-4E-47-0D-0A-1A-0A' -or
                [BitConverter]::ToString($data,$data.Length-8,8) -ne '49-45-4E-44-AE-42-60-82') { throw "Invalid PNG $path" }
            [Convert]::ToBase64String($data)
        }
        [ordered]@{
            id=$id; name=$entry.Name; place=$entry.Place; hint=$entry.Hint; note=$notes[$id]
            beats=$entry.Beats; peak=$entry.peak; defeated=$entry.Defeated; frames=$ticks; images=$pngs
        }
    }
}
$json = ConvertTo-Json -InputObject @{stages=$stages; deck=@($deck)} -Depth 6 -Compress
$html = @'
<!doctype html>
<html lang="zh-Hans">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; img-src data:; style-src 'unsafe-inline'; script-src 'unsafe-inline'; base-uri 'none'">
<title>道中图鉴 · 桌上幻想乡</title>
<style>
*{box-sizing:border-box}
:root{color-scheme:dark;--ink:#faf1ec;--muted:#b6b6d4;--line:#41456c;--paper:#1b1e37;--dark:#101125;--pink:#ff92ae;--gold:#ffda94;--mint:#90ebd7;--mono:Consolas,monospace}
body{margin:0;font:15px/1.55 "Microsoft YaHei UI","PingFang SC",sans-serif;color:var(--ink);background:radial-gradient(ellipse at 65% 0,#2b2649,transparent 68%),var(--dark)}
body:before{content:"";position:fixed;inset:0;z-index:-1;background:radial-gradient(#62618f .8px,transparent 1px) 0 0/8px 8px;opacity:.32}
header,main,footer{width:min(96%,1460px);margin:auto}
header,footer,.line,.head,.copy,.mark,.rail,.navline{display:flex;align-items:center;gap:12px}
header{height:68px;letter-spacing:.1em}header small{margin-left:auto;color:var(--muted);font-size:14px}
h1,h2,h3,p{margin:0}h1{font-size:22px;letter-spacing:.14em;color:var(--gold)}
main{display:grid;grid-template-columns:clamp(262px,22vw,325px) minmax(0,1fr);gap:16px}
article,aside{background:var(--paper);border:1px solid var(--line);min-width:0;box-shadow:0 4px 0 #0b0c1f}
aside{display:flex;flex-direction:column;border-top:3px solid var(--pink)}
article{border-top:3px solid var(--gold);padding:0 16px 14px}
button,select{font:inherit;color:inherit;border:1px solid var(--line);background:#262945;border-radius:0;cursor:pointer;min-width:0}
button:hover,select:hover{background:#393854;border-color:#aca1ca}
button:focus-visible,select:focus-visible,summary:focus-visible{outline:2px solid var(--gold);outline-offset:-2px}
button{padding:5px 10px}
.mark{height:56px;justify-content:space-between;padding:0 16px;border-bottom:1px solid var(--line);color:var(--gold)}
.mark small{font-size:13px;color:var(--muted)}
nav{flex:1;display:flex;flex-direction:column;justify-content:space-evenly;padding:0 0 10px}
h3{font-size:14px;color:var(--pink);letter-spacing:.06em;font-weight:600;padding:10px 14px 4px}

.navline{width:100%;padding:7px 15px 7px 22px;gap:10px;text-align:left;background:transparent;border:0;border-left:3px solid transparent}
.navline small{color:var(--muted);font:14px var(--mono);margin-left:auto}
.navline i{width:6px;height:6px;display:block;transform:rotate(45deg);background:#606089}
.navline[aria-pressed=true]{background:#453453;border-color:var(--gold);color:var(--gold)}
.navline[aria-pressed=true] i{background:var(--gold);box-shadow:0 0 9px #fac35a9c}
.navline[aria-pressed=true] small{color:var(--ink)}
.guide{padding:10px 16px;border-top:1px solid var(--line);font-size:13px;color:var(--muted)}
.guide p+p{margin-top:4px}.guide b{color:var(--mint)}
kbd,code{font:14px var(--mono),"Microsoft YaHei UI",sans-serif;color:var(--gold)}
.head{min-height:56px;flex-wrap:wrap;gap:6px 14px;padding:8px 0}
#where{font-size:14px;color:var(--pink);font-weight:600}#where:before{content:"◆";color:var(--gold);margin-right:8px;font-size:11px}
h2{font-size:clamp(18px,1.45vw,23px)}
#stats{margin-left:auto;font-size:13px;color:var(--muted);font-variant-numeric:tabular-nums}
#view{width:100%;border-color:#515a7e;background:radial-gradient(#3b405c .7px,transparent .8px) 0 0/9px 9px,#161a30;display:block;padding:0;cursor:zoom-in}
#view img{display:block;width:100%;height:min(49vw,clamp(270px,100dvh - 437px,684px));object-fit:contain}
.rail{gap:8px;margin:12px 0}
.rail>button{align-self:stretch;width:32px;padding:0;font:24px var(--mono);color:var(--gold)}
#film{display:grid;flex:1;grid-template-columns:repeat(6,minmax(0,1fr));gap:7px}
#film button{padding:0;overflow:hidden;background:#242840;color:var(--muted)}
#film img{width:100%;height:clamp(40px,7dvh,68px);display:block;object-fit:contain}
#film span{display:block;padding:2px 1px;font:14px/1.4 var(--mono);background:#15182d}
#film button[aria-pressed=true],#film button:hover{border-color:var(--gold)}
#film button[aria-pressed=true] span{background:var(--gold);color:#24203c;font-weight:700}
.line{justify-content:space-between;flex-wrap:wrap;gap:4px 14px}
#hint{color:var(--mint);font-size:15px;font-weight:600}
#phase{font:14px var(--mono);color:var(--gold)}
#note{color:#d8dbf4;font-size:14px;min-height:3.1em;margin-top:4px}
.trials{display:grid;grid-template-columns:minmax(0,.9fr) minmax(0,1.1fr);gap:12px;border-top:1px solid var(--line);margin-top:10px;padding-top:10px}
.copy{gap:8px;padding-bottom:5px;flex-wrap:wrap}.copy span{font-size:13px;color:var(--pink)}
.copy button{font-size:13px;margin-left:auto;padding:3px 9px;color:var(--gold)}
.copy code{font-size:15px;user-select:all}.trials p{font-size:13px;color:var(--muted);text-wrap:balance}
footer{padding:13px 0 18px;font-size:13px;color:var(--muted);justify-content:space-between;flex-wrap:wrap;gap:4px 10px}
dialog{border:1px solid var(--gold);background:var(--dark);color:var(--ink);max-width:98vw;max-height:98dvh;padding:7px}
dialog::backdrop{background:#08071be8}dialog img{width:min(95vw,146dvh);display:block;cursor:zoom-out}dialog .line{padding-top:5px}
#mobile{display:none}
@media(min-width:1081px) and (max-height:820px){
 header{height:56px}.mark{height:50px}.guide{padding:6px 15px}.rail{margin:9px 0}
 footer{padding:7px 0}.trials{margin-top:6px}
}
@media(max-width:1080px){
 main{gap:10px}article{padding:0 10px 10px}.rail{gap:5px}#film{gap:4px}
 .trials{display:block}.trials p{margin-bottom:8px}#stats{width:100%}.head{gap:0 8px}.navline{padding:7px 12px}
}
@media(max-width:830px){
 header{height:55px;gap:9px}header span{display:none}header small{font-size:12px;letter-spacing:0}h1{font-size:18px}header svg{width:30px}
 main{display:block}aside{margin-bottom:9px}.mark,nav,.guide{display:none}#mobile{display:block;width:100%;padding:8px}
 #view img{height:auto}#film img{height:auto}#film span{font-size:12px}#film{gap:2px}
 .rail>button{width:21px}.rail{margin:8px 0;gap:4px}.trials{padding-top:8px}
 #note{min-height:0}.copy{gap:6px}.copy code{font-size:14px}.head{min-height:60px}
}
</style>
<header>
<svg width="39" height="35" viewBox="0 0 39 35" aria-hidden="true" shape-rendering="crispEdges">
<path fill="#ff92ae" d="M2 4h35v4H2zM8 8h4v26H8zM27 8h4v26h-4zM4 14h31v3H4zM18 7h3v7h-3z"/>
<path fill="#ffda94" d="M0 1h39v3H0zM6 31h8v3H6zM25 31h8v3h-8z"/></svg>
<span>桌上幻想乡</span><h1>道中图鉴</h1><small id="summary"></small>
</header>
<main>
<aside>
<div class="mark"><b>道中目录</b><small>出弹时长</small></div>
<nav id="menu" aria-label="各面道中阵法"></nav>
<select id="mobile" aria-label="选择道中阵法"></select>
<div class="guide"><p><b>看弹源</b>　留意妖精转弯和翻书的瞬间。带薄荷色尾迹的是来客的迎击弹。</p>
<p>试放名单用 <code>play wave list</code>，连续道中用 <code>play stage list</code>。</p></div>
</aside>
<article>
<div class="head" aria-live="polite"><span id="where"></span><h2 id="title"></h2><span id="stats"></span></div>
<button id="view" aria-label="放大当前静帧" title="点击放大"><img id="shot" alt=""></button>
<div class="rail">
<button id="prev" aria-label="上一帧">‹</button><div id="film" role="group" aria-label="按阵法开始后的时间选择静帧"></div><button id="next" aria-label="下一帧">›</button>
</div>
<div class="line"><p id="hint"></p><output id="phase" aria-live="polite"></output></div>
<p id="note"></p>
<div class="trials">
<div><div class="copy"><span>单段试放</span><code id="wave"></code><button id="copyWave">复制</button></div>
<p>按 <kbd>Ctrl + Alt + G</kbd> 打开调试台，粘贴后回车。用 <code>play cancel</code> 结束试放。</p></div>
<div><div class="copy"><span>连续道中</span><code id="stage"></code><button id="copyStage">复制</button></div>
<p id="finale"></p></div>
</div>
</article>
</main>
<footer>
<span>程序渲染的实测静帧，非录屏。每拍 0.1 秒。峰值只计本局同屏敌弹，不含激光和迎击弹。</span>
<span><kbd>↑ ↓</kbd> 换阵法　<kbd>← →</kbd> 换帧　<kbd>1–6</kbd> 选帧　点击画面放大</span>
</footer>
<dialog id="zoom" aria-label="道中静帧大图"><img id="large" alt=""><div class="line"><button id="back">上一帧</button><span id="caption"></span><button id="forward">下一帧</button><button id="close">关闭　Esc</button></div></dialog>
<script id="data" type="application/json">__WAVE_DATA__</script>
<script>
const $=id=>document.getElementById(id);
const {deck,stages}=JSON.parse($('data').textContent);
$('data').remove();
const seconds=t=>(t/10).toFixed(1);
const png=bytes=>'data:image/png;base64,'+bytes;
const pad=n=>String(n).padStart(2,'0');
$('summary').textContent=deck.length+' 组阵法 · '+stages.length+' 条路线 · '+deck.reduce((n,w)=>n+w.frames.length,0)+' 帧';
const rows=[],film=[];
let wave,frame;
const copyTimers=new WeakMap();
async function copyCommand(code,button){
  let copied=false;
  const command=code.textContent;
  try{
    await navigator.clipboard.writeText(command);
    copied=true;
  }catch{
    const range=document.createRange();
    range.selectNodeContents(code);
    const selection=window.getSelection();
    selection.removeAllRanges();selection.addRange(range);
    try{copied=document.execCommand('copy')}catch{}
    if(copied)selection.removeAllRanges();
  }
  if(code.textContent!==command)return;
  clearTimeout(copyTimers.get(button));
  button.textContent=copied?'已复制':'按 Ctrl+C';
  copyTimers.set(button,setTimeout(()=>button.textContent='复制',1800));
}
$('copyWave').onclick=()=>copyCommand($('wave'),$('copyWave'));
$('copyStage').onclick=()=>copyCommand($('stage'),$('copyStage'));
for(const stage of stages){
  const section=document.createElement('section');
  const heading=document.createElement('h3');
  heading.textContent=stage.from+'　'+stage.name;
  section.append(heading);
  const group=document.createElement('optgroup');
  group.label=stage.from+' · '+stage.name;
  for(const id of stage.keys){
    const w=deck.find(item=>item.id===id);
    const row=document.createElement('button');
    row.className='navline';
    const length=document.createElement('small');
    length.textContent=seconds(w.beats)+' s';
    row.append(document.createElement('i'),w.name,length);
    row.onclick=()=>selectWave(w);
    rows.push(row);
    section.append(row);
    group.append(new Option(w.name+'　'+length.textContent,id));
  }
  $('menu').append(section);
  $('mobile').append(group);
}
$('mobile').onchange=()=>selectWave(deck.find(w=>w.id===$('mobile').value));
for(let i=0;i<deck[0].frames.length;i++){
  const b=document.createElement('button'), img=document.createElement('img'), time=document.createElement('span');
  img.alt='';
  b.append(img,time);b.onclick=()=>showFrame(i);$('film').append(b);
  film.push({b,img,time});
}
function showFrame(n){
  frame=(n+film.length)%film.length;
  film.forEach(({b},i)=>b.setAttribute('aria-pressed',i===frame));
  const tick=wave.frames[frame], text=wave.name+' · '+seconds(tick)+' 秒';
  $('shot').src=film[frame].img.src;
  $('shot').alt=text;
  $('phase').textContent=pad(frame+1)+' / '+pad(film.length)+'　'+seconds(tick)+' 秒';
  if($('zoom').open){
    $('large').src=$('shot').src;$('large').alt=text;$('caption').textContent=text;
  }
  try{history.replaceState(null,'','#'+wave.id+'/'+tick)}catch{}
}
function selectWave(w,index=3){
  wave=w;
  const stage=stages.find(s=>s.keys.includes(w.id));
  rows.forEach((row,i)=>row.setAttribute('aria-pressed',w===deck[i]));
  $('mobile').value=w.id;
  $('where').textContent=w.place;
  $('title').textContent=w.name;
  $('hint').textContent=w.hint;
  $('note').textContent=w.note;
  $('stats').textContent='出弹 '+seconds(w.beats)+' 秒　峰值 '+w.peak.toLocaleString('zh-CN')+' 发　击破 '+w.defeated+' 只';
  $('wave').textContent='play wave '+w.name;
  $('stage').textContent='play stage '+stage.name;
  const path=deck.filter(item=>stage.keys.includes(item.id)).map(item=>item.name);
  $('finale').textContent=path.join(' → ')+' → '+stage.boss+' · '+stage.card;
  for(const which of ['copyStage','copyWave']){
    const b=$(which);clearTimeout(copyTimers.get(b));b.textContent='复制';
    b.setAttribute('aria-label',which==='copyStage'?'复制连续道中指令':'复制单段试放指令');
  }
  film.forEach(({b,img,time},i)=>{
    img.src=png(w.images[i]);
    time.textContent=seconds(w.frames[i])+' s';
    b.setAttribute('aria-label','第 '+(i+1)+' 帧，'+seconds(w.frames[i])+' 秒');
  });
  showFrame(index);
}
$('prev').onclick=$('back').onclick=()=>showFrame(frame-1);
$('next').onclick=$('forward').onclick=()=>showFrame(frame+1);
$('view').onclick=()=>{$('zoom').showModal();showFrame(frame)};
$('close').onclick=$('large').onclick=()=>$('zoom').close();
document.addEventListener('keydown',e=>{
  if(e.isComposing||e.metaKey||e.ctrlKey||e.altKey||e.target===$('mobile'))return;
  const i=deck.indexOf(wave);
  if(e.key==='ArrowDown')selectWave(deck[(i+1)%deck.length]);
  else if(e.key==='ArrowUp')selectWave(deck[(i+deck.length-1)%deck.length]);
  else if(e.key==='ArrowLeft')showFrame(frame-1);
  else if(e.key==='ArrowRight')showFrame(frame+1);
  else if(/^[1-6]$/.test(e.key))showFrame(Number(e.key)-1);
  else return;
  e.preventDefault();
});
const [key,tick]=location.hash.slice(1).split('/');
const initial=deck.find(item=>item.id===(key==='StarChains'?'Ota':key)) || deck.find(item=>item.id==='Ota') || deck[0];
const at=initial.frames.indexOf(Number(tick));
selectWave(initial,at>=0?at:3);
</script>
</html>
'@
$html = $html.Replace('__WAVE_DATA__',$json.Replace('<','\u003c'))
[IO.File]::WriteAllText($Destination,$html,[Text.UTF8Encoding]::new($false))
Write-Output "$Destination  $($raw.Count) waves / $($stages.Count) routes / $($raw.Count*6) stills / $([IO.FileInfo]::new($Destination).Length) bytes"
