"""Run with Python 3 from any directory after a fresh Unity web build."""
from pathlib import Path
import re
web=Path(__file__).resolve().parents[1]/'Build/Web'
p=web/'index.html'
s=p.read_text(encoding='utf8')
if 'id="modes"' in s:
    raise SystemExit('Quality controls already installed')
s=s.replace('</head>',"""<style>
body{background:#060f1f;color:#d5f3ff;font-family:Arial,sans-serif}
#unity-canvas{display:block;outline:none}
#unity-footer{display:flex;align-items:center;gap:12px;padding-top:9px}
#unity-logo-title-footer{filter:invert(1);margin-right:auto}
#unity-build-title{font-size:14px}
#startup{font-size:12px;color:#b8cfe2}
#unity-footer{flex-wrap:wrap;justify-content:center}
#unity-fullscreen-button{cursor:pointer}
@media(max-width:850px){#startup{display:none}}
#unity-fullscreen-button{order:3}
#modes{display:flex;gap:3px;border:1px solid #28425b;border-radius:7px;padding:3px}
#modes a{color:#b8cfe2;font-size:13px;padding:7px 12px;text-decoration:none;border-radius:4px}
#modes a[aria-current],#modes a:hover{background:#5cf3d8;color:#08162b}
@media(max-width:670px){#unity-build-title,#unity-logo-title-footer{display:none}}
</style></head>""").replace('<div id="unity-logo-title-footer"></div>',"""<div id="unity-logo-title-footer"></div>
<output id="startup">Loading...</output>
<nav id="modes" aria-label="Graphics quality" title="Switching quality restarts the game">
<a href="?lite=1">Lite</a><a href="?balanced=1">Balanced</a><a href="?hd=1">HD</a>
</nav>""")
a=s.index('      // By default, Unity keeps')
b=s.index('      // If you would like all file writes',a)
s=s[:a]+"""      const params = new URLSearchParams(location.search);
      const mode = params.get('lite')==='1'?0:params.get('hd')==='1'?2:1;
      const choices=document.querySelectorAll('#modes a');
      choices[mode].setAttribute('aria-current','page');
      for (const link of choices) link.onclick=()=>confirm('Switching quality restarts the game. Continue?');
      config.devicePixelRatio = [0.50,0.80,1][mode];
      document.querySelector('#unity-fullscreen-button').title='Full screen';
""" +s[b:]
s=re.sub('canvas.style.width = .*?;', 'canvas.style.width = "min(96vw, 153vh, 1280px)";',s)
s=re.sub('canvas.style.height = .*?;', 'canvas.style.height = "min(54vw, 86.0625vh, 720px)";',s)
# Version the player assets together so a cached player cannot load another version's data.
for suffix in ['data','framework.js','loader.js','wasm']:
    s=s.replace('/Web.'+suffix+'"','/Web.'+suffix+'?v=1.2"')
s=s.replace('document.querySelector("#unity-loading-bar").style.display = "none";', '''document.querySelector("#unity-loading-bar").style.display = "none";
                canvas.focus({preventScroll:true});
                const seconds=(performance.now()/1000).toFixed(1);
                document.querySelector('#startup').textContent='Ready in '+seconds+' s';
                // Keep F3 available for Unity diagnostics when the canvas has focus.
                canvas.addEventListener('keydown',event=>{
                  if(event.key==='F3')event.preventDefault();
                });''')
p.write_text(s,encoding='utf8')
