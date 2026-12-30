# Generate a self-contained gallery from the application's --test-play --samples output.
param(
    [string]$Source = (Join-Path $PSScriptRoot '..'),
    [string]$Samples = (Get-Location).Path,
    [string]$Destination = (Join-Path (Get-Location).Path 'Spellbook.html')
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$roster = Get-Content -LiteralPath (Join-Path $Source 'Effects.cs') -Encoding utf8 -Raw
$originals = @(Get-Content -LiteralPath (Join-Path $Samples 'spell-index.json') -Encoding utf8 -Raw | ConvertFrom-Json)
$variants = @(Get-Content -LiteralPath (Join-Path $Samples 'spell-variants.json') -Encoding utf8 -Raw | ConvertFrom-Json)
$entries = $originals + $variants
if (@($variants | Where-Object Owner -eq 50).Count -ne $originals.Count) { throw "Incomplete recall deck" }
function Get-RosterValues([string]$Name) {
    $field = [regex]::Match($roster, ('(?s)string\[\]\s+' + $Name + '\s*=\s*(\[.*?\])\s*;'))
    if (!$field.Success) { throw "Roster.$Name not found" }
    ConvertFrom-Json -InputObject $field.Groups[1].Value
}
$names = @(Get-RosterValues Names)
$keys = @(Get-RosterValues Keys)
$pinyin = @()
$visitors = Join-Path $Source 'VisitorPanel.cs'
if (Test-Path -LiteralPath $visitors) {
    $panel = Get-Content -LiteralPath $visitors -Encoding utf8 -Raw
    $pinyin = [regex]::Match($panel,'(?s)pinyin\s*=\s*"""(.*?)"""').Groups[1].Value.Trim() -split '\s+'
}
$posts = @{ High = '中上方'; Center = '正中央'; Roving = '分段走位' }
$observations = @{}
foreach ($line in Get-Content -LiteralPath (Join-Path $Source 'SPELL-MOTION.md') -Encoding utf8) {
    $parts = @($line.Split('|') | ForEach-Object { $_.Trim() })
    if ($parts.Count -eq 6 -and $parts[2] -in @('走位','定点')) {
        $observations[($parts[1] -split ' · ',2)[1]] = @($parts[3],$parts[4])
    }
}
$byId = @{}
foreach ($original in $originals) { $byId[$original.Id] = $observations[$original.Name] }
if (!$entries.Count) { throw 'Run --test-play --samples first' }
$index = @{}
$cards = foreach ($entry in $entries) {
    $owner = [int]$entry.Owner
    $id = $entry.Id
    $post = $posts[$entry.Post]
    if ($index.ContainsKey($id) -or !$post -or !$names[$owner]) { throw "Invalid card $id" }
    $index[$id] = $true
    $notes = $byId[($id -replace '^Guest\d+-','')]
    if (!$notes -or $entry.Track.Count -ne $entry.AttackTicks) { throw "Missing track or motion notes for $id" }
    $ticks = @($entry.Ticks)
    if ($ticks.Count -ne 4 -or $ticks[0] -ne 19) { throw "Invalid gallery timing for $id" }
    $frames = foreach ($tick in $ticks) {
        $file = Join-Path $Samples "transparent/spell-$id-$tick.png"
        $bytes = [IO.File]::ReadAllBytes($file)
        if ($bytes.Length -lt 32 -or [BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A') { throw "Invalid sample $file" }
        [Convert]::ToBase64String($bytes)
    }
    [ordered]@{
        id = $id; name = $names[$owner]; key = $keys[$owner]
        py = if ($pinyin.Count -eq $names.Count) { $pinyin[$owner] } else { '' }
        title = $entry.Name; post = $post; tier = $entry.Tier; aim = $entry.Targeting
        variant = $id.StartsWith('Guest')
        recalled = if ($null -ne $entry.RecalledFrom) { $names[$entry.RecalledFrom] } else { '' }
        hint = $entry.Hint; images = $frames; ticks = $ticks
        track = $entry.Track; first = $entry.StartTick; move = $notes[0]; targeting = $notes[1]
        attack = $entry.AttackTicks; tail = $entry.TailTicks; duration = $entry.Duration
    }
}
$json = ConvertTo-Json -InputObject @($cards) -Depth 5 -Compress
$html = @'
<!doctype html>
<html lang="zh-Hans">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; img-src data:; style-src 'unsafe-inline'; script-src 'unsafe-inline'; base-uri 'none'">
<title>符卡图鉴 · 桌上幻想乡</title>
<style>
*{box-sizing:border-box}
:root{color-scheme:dark;--line:#41456c;--ink:#f9f1ef;--muted:#abaecb;--gold:#ffda94;--pink:#ff92ae;--panel:#1b1e37;--dark:#101125;--mono:Consolas,monospace}
body{margin:0;color:var(--ink);font:15px/1.45 "Microsoft YaHei UI","PingFang SC",sans-serif;background:radial-gradient(ellipse at 65% 0,#2b2649,transparent 65%),var(--dark)}
body:before{content:"";inset:0;position:fixed;z-index:-1;opacity:.35;background-image:radial-gradient(#62618f .8px,transparent 1px);background-size:8px 8px}
header,main,footer{width:min(96%,1520px);margin:auto}
header,footer,.row,.meta,.frames,.controls{display:flex;align-items:center;gap:12px}
header{height:72px;gap:16px}
h1,h2,p{margin:0}
h1{font-size:22px;letter-spacing:.12em;color:var(--gold)}
header span{font-size:14px;letter-spacing:.15em}
header small{margin-left:auto;color:var(--muted);font-size:14px}
main{display:grid;grid-template-columns:minmax(254px,21.5%) minmax(0,1fr);gap:18px}
aside,article{background:var(--panel);border:1px solid var(--line);box-shadow:0 4px 0 #0c0c1f;min-width:0}
aside{display:flex;flex-direction:column;padding:14px 0 6px;min-height:0;border-top:3px solid var(--pink)}
button,input,select{font:inherit;color:inherit;border:1px solid var(--line);background:#262945;min-width:0;border-radius:0}
button,select{cursor:pointer}
button:hover,select:hover{background:#393854;border-color:#aca1ca}
button:focus-visible,input:focus,select:focus{outline:2px solid var(--gold);outline-offset:-2px}
input,select{margin:0 12px 10px;padding:8px 10px;font-size:14px}
input{background:var(--dark)}
input::placeholder{color:var(--muted)}
.row{padding:3px 14px 9px;color:var(--muted);font-size:13px;justify-content:space-between}
.row button{border:0;background:none;padding:0;color:var(--gold)}
.row button:hover{text-decoration:underline}
nav{overflow-y:auto;flex:1;height:0;min-height:0;scrollbar-color:#6a5e8d var(--panel);scrollbar-width:thin;overscroll-behavior:contain}
nav button{position:relative;text-align:left;display:block;width:100%;padding:10px 12px 10px 42px;background:transparent;border:none;border-left:3px solid transparent}
nav b,nav small{display:block}
nav b{color:#dbdcf1;font-size:14px}
nav small{font-size:13px;color:var(--muted);margin-top:3px}
nav i{position:absolute;left:12px;top:14px;font:13px var(--mono);color:#969bbb}
nav button[aria-pressed=true]{background:#473452;border-left-color:var(--gold)}
nav button[aria-pressed=true] b,nav button[aria-pressed=true] i{color:var(--gold)}
nav button[aria-pressed=true] small{color:var(--ink)}
article{border-top:3px solid var(--gold);padding:0 16px 14px}
.meta{min-height:64px;flex-wrap:wrap;gap:8px 14px;padding:10px 0}
#who{color:var(--pink);font-weight:bold}
#who::before{content:"◆";font-size:11px;margin-right:8px;color:var(--gold)}
h2{font-size:clamp(17px,1.4vw,23px)}
#post{margin-left:auto;color:var(--gold);font-size:13px}
#backdrop{font-size:13px;min-height:30px;padding:4px 12px;color:var(--gold)}
#view{display:block;padding:0;width:100%;background:#283047;border:1px solid #515a7e;cursor:zoom-in}
#view,#large{background-color:#283047}
#view img{display:block;width:100%;height:min(51vw,calc(100dvh - 308px),684px);min-height:315px;object-fit:contain}
.controls{margin:13px 0 10px;justify-content:space-between}
.controls button{min-height:37px;padding:6px 14px;font-size:14px}
.frames{gap:6px}
.frames button[aria-pressed=true]{background:var(--gold);border-color:var(--gold);font-weight:bold;color:#24203c}
#route{border-top:1px solid var(--line);margin:10px 0 0;padding-top:8px;color:#e2ddf5;font-size:14px}
#route summary{cursor:pointer;color:var(--gold)}
.explain{display:flex;gap:16px;flex-wrap:wrap;padding:10px 0 0}
.explain>div:first-child{flex:1 1 195px;max-width:285px}
.explain>div:last-child{flex:2 1 290px}
#map{background:#121329;border:1px solid var(--line);display:block;width:100%}
#scrub{display:block;width:100%;margin:8px 0;padding:0;accent-color:var(--pink);cursor:ew-resize}
#phase{font:13px var(--mono);color:var(--gold)}
#route p+p{margin-top:8px}
#note{color:#d2d4ed;font-size:14px}
#note::before{content:"✦";color:var(--pink);margin:0 8px 0 3px}
footer{color:var(--muted);justify-content:space-between;padding:15px 0 18px;flex-wrap:wrap;font-size:13px}
kbd{font:13px var(--mono);padding:0 3px;color:var(--gold)}
dialog{border:1px solid var(--gold);background:var(--dark);max-width:98vw;max-height:98dvh;padding:6px;color:var(--ink)}
dialog::backdrop{background:#08071bee}
dialog img{width:min(95vw,146dvh);display:block;cursor:zoom-out}
dialog button{padding:4px 12px;margin-left:auto}
dialog .row{padding:7px 4px 0}
[hidden]{display:none!important}
#empty{padding:30px 16px;text-align:center;color:var(--muted)}
@media(max-width:1050px){main{gap:10px}.controls{gap:5px}.controls button{font-size:13px;padding:6px 9px}.frames{gap:3px}article{padding:0 10px 12px}}
.facets{display:grid;grid-template-columns:1fr 1fr;padding:0 12px 9px;gap:8px}
.facets select{width:100%;margin:0;padding:8px 4px}
@media(max-width:830px){
header{height:58px;gap:8px}header span{display:none}h1{font-size:18px}header small{font-size:12px}
main{display:flex;flex-direction:column}article{order:-1}aside{height:370px}.meta{min-height:50px;gap:4px 10px}
#view img{height:auto;min-height:0}.controls{flex-wrap:wrap;justify-content:space-between}
.frames{width:100%;order:-1}.frames button{flex:1}#note{font-size:13px}
footer{gap:5px}.controls>button{flex:1}h2{font-size:16px}#post{font-size:12px}
}
</style>
<header>
<svg width="39" height="35" viewBox="0 0 39 35" aria-hidden="true" shape-rendering="crispEdges">
<path fill="#ff92ae" d="M2 4h35v4H2zM8 8h4v26H8zM27 8h4v26h-4zM4 14h31v3H4zM18 7h3v7h-3z"/>
<path fill="#ffda94" d="M0 1h39v3H0zM6 31h8v3H6zM25 31h8v3h-8z"/></svg>
<span>桌上幻想乡</span><h1>符卡图鉴</h1><small id="summary"></small>
</header>
<main>
<aside>
<input id="find" type="search" aria-label="搜索人物或符卡" placeholder="姓名、拼音、英文名或符卡名" autocomplete="off">
<select id="filter" aria-label="选择施法者"><option value="">全部施法者</option></select>
<button id="recall" style="margin:0 12px 10px;color:var(--gold)" aria-pressed="false">切换到古明地觉的「想起」</button>
<div class="facets"><select id="tier" aria-label="选择难度"><option value="">全部难度</option></select>
<select id="aim" aria-label="选择狙击类型"><option value="">全部弹幕</option><option value="any">含狙击</option></select></div>
<div class="row"><span id="count"></span><button id="reset">清空筛选</button></div>
<nav id="list" aria-label="符卡列表"></nav>
<p id="empty" hidden>没有符合条件的符卡</p>
</aside>
<article>
<div class="meta" aria-live="polite"><span id="who"></span><h2 id="title"></h2><span id="post"></span><button id="backdrop" aria-label="切换深色、浅色或双色背景">深色底</button></div>
<button id="view" title="放大查看" aria-label="放大当前静帧"><img id="shot" alt="" width="1152" height="684"></button>
<div class="controls"><button id="prev">◀　上一张</button><div class="frames" id="frames" role="group" aria-label="静帧时刻">
<button>宣告</button><button>8.2 秒</button><button>11.2 秒</button><button>13.8 秒</button>
</div><button id="next">下一张　▶</button></div>
<p id="note"></p>
<details id="route">
<summary>查看实测走位与瞄准依据</summary>
<div class="explain"><div>
<svg id="map" viewBox="0 0 1152 684" role="img" aria-label="本场施法者的飞行路线">
<path d="M0 171H1152M0 342H1152M0 513H1152M288 0V684M576 0V684M864 0V684" stroke="#343958" stroke-width="4"/>
<polyline id="trail" fill="none" stroke="#9092b8" stroke-width="9" stroke-linejoin="round"/>
<polyline id="past" fill="none" stroke="#ffda94" stroke-width="10" stroke-linejoin="round"/>
<circle id="pin" r="26" stroke="#fff" stroke-width="6" fill="#ed5080"/>
</svg>
<input type="range" id="scrub" min="0" step="1" aria-label="拖动查看施法者位置">
<output for="scrub" id="phase"></output></div>
<div><p id="movement"></p><p id="aiming"></p><p style="color:var(--muted);font-size:13px">文字时间取自参考录像。拖动滑块只查看本场的走位，上方静帧保持不变。</p></div>
</div></details>
</article>
</main>
<footer><span>静帧保留实际透明度。点右上角的底色按钮可切换底色。</span>
<span><kbd>↑ ↓</kbd>切换符卡　<kbd>← →</kbd>切换静帧　<kbd>/</kbd>搜索　点击画面放大</span></footer>
<dialog id="zoom" aria-label="静帧大图"><img id="large" alt=""><div class="row"><span id="caption"></span><button id="close">关闭　Esc</button></div></dialog>
<script id="deck" type="application/json">__CARDS__</script>
<script>
const $ = id => document.getElementById(id);
const cards = JSON.parse($('deck').textContent);
$('deck').remove();
const actors = [...new Set(cards.map(c=>c.name))];
const originals = cards.filter(c=>!c.variant);
const frameButtons = [...$('frames').children];
const number = n => String(n+1).padStart(2,'0');
const simplify = str => str.normalize('NFKC').toLowerCase().replace(/[\s·「」]/g,'');
let selected = cards.find(c=>c.id==='SubterraneanRose') || cards[0], frame = 2, visible = cards;
const backgrounds=[['深色底','#283047'],['浅色底','#faf6ee'],['双色底','linear-gradient(90deg,#1a1c32 50%,#faf6ee 50%)']];
let shade=0;
$('backdrop').onclick=()=>{
    shade=(shade+1)%backgrounds.length;
    $('backdrop').textContent=backgrounds[shade][0];
    for(const id of ['view','large']) $(id).style.background=backgrounds[shade][1];
};
for(const key of ['tier','aim']) for(const text of new Set(cards.map(c=>c[key]))) $(key).add(new Option(text,text));
$('summary').textContent = actors.length+' 位施法者　/　'+originals.length+' 张符卡';
for(const name of actors) $('filter').add(new Option(name,name));
for(const [i,c] of cards.entries()){
    const b = c.button = document.createElement('button');
    c.text = simplify([c.name,c.title,c.key,c.py,c.hint,c.tier,c.aim,c.post].join('|'));
    for(const [tag,text] of [['i',number(i<originals.length?i:i-originals.length)],['b',c.recalled?'想起 · '+c.recalled:c.name],['small',c.title]]){
        const el = document.createElement(tag); el.textContent = text; b.append(el);
    }
    b.onclick = () => selectCard(c);
    $('list').append(b);
}
function showPoint(i){
    const [x,y]=selected.track[i];
    $('pin').setAttribute('cx',x);
    $('pin').setAttribute('cy',y);
    $('past').setAttribute('points',selected.track.slice(0,i+1).join(' '));
    $('phase').textContent='出招 '+(i/10).toFixed(1)+' 秒　'+(i+1)+' / '+selected.track.length+' 拍';
}
$('scrub').oninput=()=>showPoint(+$('scrub').value);
function showFrame(i){
    const pos=Math.max(0,Math.min(selected.track.length-1,selected.ticks[(i+4)%4]-selected.first));
    $('scrub').value=String(pos);
    showPoint(pos);
    frame = (i+4)%4;
    frameButtons.forEach((b,j)=>{
        b.setAttribute('aria-pressed',String(j===frame));
        if(j) b.textContent=(selected.ticks[j]/10).toFixed(1)+' 秒';
    });
    const src='data:image/png;base64,'+selected.images[frame];
    const description = selected.name+'　'+selected.title+'　'+frameButtons[frame].textContent;
    $('shot').src=src; $('shot').alt=description;
    if($('zoom').open){
        $('large').src=src; $('large').alt=description; $('caption').textContent=description;
    }
}
function selectCard(c){
    selected = c;
    $('movement').textContent=c.move;
    $('aiming').textContent=c.targeting;
    $('trail').setAttribute('points',c.track.join(' '));
    $('scrub').max=String(c.track.length-1);
    for(const item of cards) item.button.setAttribute('aria-pressed',String(item===c));
    for(const key of ['title','post']) $(key).textContent = c[key];
    $('who').textContent=c.name; $('note').textContent=(c.recalled?'原使用者 '+c.recalled+'　·　':'')+c.tier+'　·　'+c.aim+'　·　弹幕 '+((c.attack+c.tail)/10).toFixed(1)+' 秒　·　含进退场 '+(c.duration/10).toFixed(1)+' 秒　·　'+c.hint;
    $('count').textContent='符卡 '+(visible.indexOf(c)+1)+' / '+visible.length;
    const list=$('list'), area=list.getBoundingClientRect(), rect=c.button.getBoundingClientRect();
    if(rect.top < area.top || rect.bottom > area.bottom) list.scrollTop += rect.top-area.top-(area.height-rect.height)/2;
    if(list.contains(document.activeElement)) c.button.focus({preventScroll:true});
    showFrame(frame);
}
function apply(){
    const term=simplify($('find').value), owner=$('filter').value;
    const tier=$('tier').value, aim=$('aim').value;
    const recall=owner==='古明地觉';
    $('recall').textContent=recall?'返回原符卡':'切换到古明地觉的「想起」';
    $('recall').setAttribute('aria-pressed',String(recall));
    visible=cards.filter(c=>{
        const matchesAim=!aim || (aim==='any' ? c.aim!=='无狙击' : c.aim===aim);
        const text = recall ? simplify(c.recalled)+'|'+c.text : c.text;
        const match = owner ? owner===c.name : (!c.variant || (term && simplify([c.name,c.key,c.py,'想起'].slice(0,c.recalled?4:3).join('|')).includes(term)));
        c.button.hidden=!match || (tier && c.tier!==tier) || !matchesAim || !text.includes(term);
        return !c.button.hidden;
    });
    const none=visible.length===0;
    $('empty').hidden=!none;
    $('prev').disabled=$('next').disabled=visible.length<2;
    if(none) $('count').textContent='0 张匹配 · 保留当前预览';
    else selectCard(visible.includes(selected)?selected:visible[0]);
}
function move(step){
    if(visible.length) selectCard(visible[(visible.indexOf(selected)+step+visible.length)%visible.length]);
}
$('find').oninput=$('filter').onchange=$('tier').onchange=$('aim').onchange=apply;
$('recall').onclick=()=>{
    const key=selected.id.replace(/^Guest\d+-/,'');
    const recall=$('filter').value!=='古明地觉';
    $('find').value=$('tier').value=$('aim').value='';
    $('filter').value=recall?'古明地觉':'';
    selected=cards.find(c=>c.id===(recall?'Guest50-':'')+key) || selected;
    apply();
};
$('reset').onclick=()=>{ $('find').value=$('filter').value=$('tier').value=$('aim').value=''; apply() };
frameButtons.forEach((b,i)=>b.onclick=()=>showFrame(i));
$('prev').onclick=()=>move(-1); $('next').onclick=()=>move(1);
$('view').onclick=()=>{ $('zoom').showModal(); showFrame(frame) };
$('large').onclick=$('close').onclick=()=>$('zoom').close();
document.addEventListener('keydown',e=>{
    if(e.isComposing || e.altKey || e.ctrlKey || e.metaKey) return;
    if(e.target.tagName==='SELECT' || e.target===$('scrub')) return;
    if(e.target===$('find')){
        if(e.key==='Enter') $('find').blur();
        if(!['ArrowUp','ArrowDown'].includes(e.key)) return;
    }
    switch(e.key){
        case 'ArrowUp':move(-1);break;
        case 'ArrowDown':move(1);break;
        case 'ArrowLeft':showFrame(frame-1);break;
        case 'ArrowRight':showFrame(frame+1);break;
        case '/':if(!$('zoom').open){ $('find').focus(); $('find').select() }break;
        default:return;
    }
    e.preventDefault();
});
apply();
</script>
</html>
'@
$html = $html.Replace('__CARDS__', $json.Replace('<','\u003c'))
[IO.File]::WriteAllText($Destination, $html, [Text.UTF8Encoding]::new($false))
Write-Output "$Destination  $($originals.Count) originals + $($variants.Count) variants / $(($cards.Count * $ticks.Count)) stills / $([IO.FileInfo]::new($Destination).Length) bytes"
