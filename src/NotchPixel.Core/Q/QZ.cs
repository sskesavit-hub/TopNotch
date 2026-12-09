using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;
using W;

namespace Q;

public static class QZ
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o ws = new o();

		public static Func<(string Path, DateTime Written), DateTime> wY;

		internal DateTime o__dup612((string Path, DateTime Written) f)
		{
			return f.Written;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public CaptureKind wL;

		internal bool o((string Path, DateTime Written) f)
		{
			return QZ.o__dup604(Path.GetFileName(f.Path), wL == CaptureKind.Recording) == wL;
		}

		internal QX v__dup655((string Path, DateTime Written) f)
		{
			return new QX(f.Path, wL, f.Written);
		}
	}

	public const string Zp = "Snip ";

	private static readonly string[] Zg = new string[6]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xC(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fE(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fW(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fk(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fB(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fX()
	};

	private static readonly string[] Za = new string[4]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fZ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fN(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fl(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fC()
	};

	public static CaptureKind? o__dup604(string P_0, bool P_1)
	{
		string extension = Path.GetExtension(P_0);
		if (P_1)
		{
			if (!Za.Contains(extension, StringComparer.OrdinalIgnoreCase))
			{
				return null;
			}
			return CaptureKind.Recording;
		}
		if (!Zg.Contains(extension, StringComparer.OrdinalIgnoreCase))
		{
			return null;
		}
		return P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fR(), StringComparison.OrdinalIgnoreCase) ? CaptureKind.Snip : CaptureKind.Screenshot;
	}

	public static string o__dup605(DateTime P_0)
	{
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fR() + P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fQ(), CultureInfo.InvariantCulture) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xC();
	}

	public static IReadOnlyList<QX> o__dup606(CaptureKind P_0, IEnumerable<(string Path, DateTime Written)> files, int P_2)
	{
		List<QX> list = new List<QX>();
		list.AddRange(from f in (from f in files
				where o__dup604(Path.GetFileName(f.Path), P_0 == CaptureKind.Recording) == P_0
				orderby f.Written descending
				select f).Take(P_2)
			select new QX(f.Path, P_0, f.Written));
		return new _003C_003Ez__ReadOnlyList<QX>(list);
	}
}
public static class Qz
{
	private static class o
	{
		public static readonly string fC = o__dup669(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bb());

		public static readonly string fM = o__dup669(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bj());

		public static readonly string fD = o__dup669(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bn());

		private static string o__dup669(string P_0)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bq() + P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bi();
		}
	}

	[CompilerGenerated]
	private static class v
	{
		public static Func<char, bool> fF;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R fx = new R();

		public static Func<QJ, bool> fp;

		internal bool o(QJ P_0)
		{
			return !P_0.Q();
		}

		internal string o()
		{
			return Qz.o__dup665(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bJ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bm()) + Qz.o__dup665(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bz(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bG());
		}
	}

	public const int CQ = 5;

	private const int CE = 320;

	private const string CW = "#0A84FF";

	private static readonly Lazy<string> Ck = new Lazy<string>(() => o__dup665(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bJ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bm()) + o__dup665(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bz(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bG()));

	private const string CB = ":root{--ink:#0c0c0e;--ink-2:#131316;--line:#26262c;--paper:#efede8;--paper-2:#b9b6ae;--muted:#7d7b76;--ok:#30d158;\n--body:\"Geist\",\"Segoe UI Variable Text\",-apple-system,system-ui,sans-serif;--mono:\"Geist Mono\",ui-monospace,\"SF Mono\",Menlo,Consolas,monospace}\n*{box-sizing:border-box}html{-webkit-text-size-adjust:100%;background:var(--ink)}\nbody{margin:0;background:var(--ink);color:var(--paper);font:16px/1.55 var(--body);-webkit-font-smoothing:antialiased}\nmain{max-width:520px;margin:0 auto;padding:max(14px,env(safe-area-inset-top)) 22px max(36px,env(safe-area-inset-bottom))}\nsvg{width:18px;height:18px;flex:none}\n.island{margin:0 auto 36px;width:max-content;max-width:100%;display:flex;align-items:center;gap:10px;height:36px;padding:0 18px 0 14px;border-radius:999px;background:#000;box-shadow:0 0 0 1px #ffffff12,0 20px 40px -20px #000}\n.island b{font:500 12px/1 var(--mono);letter-spacing:.1em;text-transform:uppercase;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}\n.dot{width:7px;height:7px;border-radius:50%;background:var(--ok);flex:none;animation:beat 2.6s ease-in-out infinite}\n@keyframes beat{0%,100%{box-shadow:0 0 0 0 #30d15866}50%{box-shadow:0 0 0 5px #30d15800}}\n.kicker{margin:0 0 12px;font:12px/1 var(--mono);letter-spacing:.22em;text-transform:uppercase;color:var(--muted)}\nh1{margin:0 0 30px;font-size:clamp(34px,10.5vw,46px);line-height:1.02;letter-spacing:-.045em;font-weight:700;overflow-wrap:anywhere}\nh1 span{color:var(--paper-2)}\n.note{display:flex;align-items:center;gap:10px;margin:-14px 0 26px;font:12px/1.4 var(--mono);letter-spacing:.14em;text-transform:uppercase;color:var(--ok)}\nsection{border-top:1px solid var(--line);padding:18px 0 24px}\n.label{display:flex;align-items:baseline;gap:14px;margin:0 0 4px;font:11.5px/1 var(--mono);letter-spacing:.2em;text-transform:uppercase;color:var(--muted)}\n.label b{font-weight:500;color:var(--paper)}.label .end{margin-left:auto}.label a{color:var(--paper-2);text-decoration:none}\n.hint,.empty{margin:10px 0 0;font:12.5px/1.6 var(--mono);color:var(--muted)}.empty{margin-bottom:4px}\n.row{display:grid;grid-template-columns:minmax(0,1fr) auto;column-gap:16px;align-items:center;padding:15px 0;border-bottom:1px solid var(--line);color:inherit;text-decoration:none;-webkit-tap-highlight-color:transparent}\n.row:last-child{border-bottom:0;padding-bottom:4px}\n.name{font-size:17px;font-weight:600;letter-spacing:-.015em;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}\n.meta{grid-column:1;margin-top:3px;font:11.5px/1 var(--mono);letter-spacing:.12em;text-transform:uppercase;color:var(--muted)}\n.go{grid-column:2;grid-row:1/span 2;width:42px;height:42px;border-radius:50%;display:grid;place-items:center;box-shadow:inset 0 0 0 1px var(--line);transition:background .2s,color .2s}\n.row:active .go{background:var(--paper);color:var(--ink)}.row.dim .name{color:var(--muted)}\n.btn{display:flex;align-items:center;justify-content:center;gap:10px;width:100%;height:52px;margin:16px 0 0;border:0;border-radius:999px;font:600 16px/1 var(--body);letter-spacing:-.01em;cursor:pointer;-webkit-appearance:none;appearance:none;transition:transform .2s,opacity .2s}\n.btn:active{transform:scale(.985)}.btn:disabled{opacity:.5}\n.paper{background:var(--paper);color:var(--ink)}.accent{background:var(--accent);color:var(--on-accent);margin-top:10px}\n.paper input{position:absolute;width:1px;height:1px;opacity:0}\n.js #up .accent{display:none}.js #up.ready .accent{display:flex}\n.bar{height:2px;margin:14px 0 0;background:var(--line);border-radius:2px;overflow:hidden}.bar i{display:block;height:100%;width:0;background:var(--accent);transition:width .2s}\n.clip{display:grid;grid-template-columns:minmax(0,1fr) auto;gap:16px;align-items:start;padding:15px 0;border-bottom:1px solid var(--line)}\n.clip:last-child{border-bottom:0;padding-bottom:4px}\n.clip p{margin:0;font-size:15px;line-height:1.5;white-space:pre-wrap;overflow-wrap:anywhere;display:-webkit-box;-webkit-line-clamp:4;-webkit-box-orient:vertical;overflow:hidden}\n.copy{height:32px;padding:0 14px;border:0;border-radius:999px;background:transparent;box-shadow:inset 0 0 0 1px var(--line);color:var(--paper);font:500 11px/1 var(--mono);letter-spacing:.16em;text-transform:uppercase;cursor:pointer}\n.copy.done{color:var(--ok);box-shadow:inset 0 0 0 1px #30d15855}\n.src{position:absolute;left:-9999px;width:1px;height:1px;opacity:0}\ntextarea{display:block;width:100%;margin:14px 0 0;min-height:104px;padding:14px 16px;border:0;border-radius:20px;background:var(--ink-2);box-shadow:inset 0 0 0 1px var(--line);color:var(--paper);font:16px/1.5 var(--body);resize:vertical;outline:0}\ntextarea:focus{box-shadow:inset 0 0 0 1px var(--accent)}textarea::placeholder{color:var(--muted)}\nfooter{border-top:1px solid var(--line);padding-top:18px;font:11.5px/1.7 var(--mono);color:var(--muted)}";

	private const string CX = "(function(){\ndocument.documentElement.className+=' js';\nvar form=document.getElementById('up');\nif(form){var input=form.querySelector('input[type=file]'),picked=document.getElementById('picked'),bar=form.querySelector('.bar'),fill=bar.querySelector('i'),btn=form.querySelector('button'),first=picked.textContent;\ninput.addEventListener('change',function(){var n=input.files.length;picked.textContent=n===0?first:n===1?input.files[0].name+' picked':n+' files picked';form.classList.toggle('ready',n>0);});\nform.addEventListener('submit',function(e){if(!window.XMLHttpRequest||!window.FormData||input.files.length===0)return;e.preventDefault();\nvar x=new XMLHttpRequest();x.open('POST',form.getAttribute('action'));bar.hidden=false;btn.disabled=true;btn.textContent='Sending';\nvar t0=Date.now(),last=t0,lastBytes=0,rate=0;\nfunction mb(b){return b>=1073741824?(b/1073741824).toFixed(2)+' GB':b>=1048576?(b/1048576).toFixed(1)+' MB':Math.max(1,Math.round(b/1024))+' KB';}\nfunction left(s){s=Math.ceil(s);return s<60?s+' s left':s<3600?Math.floor(s/60)+' min '+(s%60)+' s left':Math.floor(s/3600)+' h '+Math.floor(s%3600/60)+' min left';}\nx.upload.onprogress=function(ev){if(!ev.lengthComputable)return;var now=Date.now(),share=ev.loaded/ev.total;fill.style.width=(share*100)+'%';\nif(ev.loaded>=ev.total){btn.textContent='Saving on the PC';picked.textContent=mb(ev.total)+' sent in '+left((now-t0)/1000).replace(' left','')+'. Saving on the PC';return;}\nif(now-last<400)return;var r=(ev.loaded-lastBytes)/((now-last)/1000);rate=rate?rate*0.7+r*0.3:r;last=now;lastBytes=ev.loaded;\nbtn.textContent='Sending '+Math.floor(share*100)+'%';\npicked.textContent=mb(ev.loaded)+' of '+mb(ev.total)+' · '+mb(rate)+'/s'+(rate>0?' · '+left((ev.total-ev.loaded)/rate):'');};\nx.onload=function(){document.open();document.write(x.responseText);document.close();};\nx.onerror=function(){btn.disabled=false;btn.textContent='Send to the PC';bar.hidden=true;picked.textContent='Could not send. Is the code still open on the PC?';};\nx.send(new FormData(form));});}\ndocument.addEventListener('click',function(e){var b=e.target.closest?e.target.closest('.copy'):null;if(!b)return;\nvar src=b.parentNode.querySelector('.src'),text=src.value,ok=false;\nfunction done(){b.classList.add('done');b.textContent='Copied';setTimeout(function(){b.classList.remove('done');b.textContent='Copy';},1600);}\nfunction select(){src.focus();src.select();src.setSelectionRange(0,text.length);\ntry{ok=document.execCommand('copy');}catch(e){}src.blur();if(ok)done();else b.textContent='Hold the text';}\nif(navigator.clipboard&&window.isSecureContext){navigator.clipboard.writeText(text).then(done,select);return;}\nselect();});\nvar box=document.getElementById('clips');\nif(box&&window.fetch&&window.JSON){var last=null,misses=0,closed=false;\nfunction renumber(){var n=0;document.querySelectorAll('main>section').forEach(function(s){if(s.hidden)return;var l=s.querySelector('.label>span');if(l){n++;l.textContent=(n<10?'0':'')+n;}});}\nfunction draw(list){box.querySelectorAll('.clip').forEach(function(c){c.remove();});\nlist.forEach(function(text){var c=document.createElement('div'),p=document.createElement('p'),b=document.createElement('button'),src=document.createElement('textarea');\nc.className='clip';p.textContent=text.length>320?text.slice(0,320)+'…':text;b.type='button';b.className='copy';b.textContent='Copy';\nsrc.className='src';src.setAttribute('aria-hidden','true');src.tabIndex=-1;src.value=text;c.appendChild(p);c.appendChild(b);c.appendChild(src);box.appendChild(c);});\nbox.hidden=list.length===0;renumber();}\nfunction next(){if(!closed)setTimeout(ask,misses>3?6000:2000);}\nfunction ask(){if(document.hidden){next();return;}\nfetch('clips',{cache:'no-store'}).then(function(r){if(r.status===404){closed=true;return null;}return r.ok?r.text():null;})\n.then(function(t){misses=0;if(typeof t==='string'&&t!==last){last=t;try{draw(JSON.parse(t));}catch(e){}}next();})\n.catch(function(){misses++;next();});}\nnext();}\n})();";

	public static string o__dup656(IReadOnlyList<QJ> P_0, string P_1 = "", Qm? extras = null)
	{
		if ((object)extras == null)
		{
			extras = Qm.CR;
		}
		string text = (v__dup667(extras.R()) ? extras.R() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QH());
		StringBuilder stringBuilder = new StringBuilder(98304);
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cF()).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cx()).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cp())
			.Append(Ck.Value)
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cg())
			.Append(text)
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ca())
			.Append(o__dup663(text))
			.Append('}')
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ce())
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ct());
		o__dup657(stringBuilder, extras.v(), P_1);
		int num = 1;
		o__dup659(stringBuilder, P_0, num++);
		o__dup660(stringBuilder, num++);
		IReadOnlyList<string> readOnlyList = extras.QdB ?? Array.Empty<string>();
		o__dup662(stringBuilder, readOnlyList, (readOnlyList.Count > 0) ? num++ : num);
		v__dup666(stringBuilder, num);
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cw());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cf()).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cA()).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cd());
		return stringBuilder.ToString();
	}

	private static void o__dup657(StringBuilder P_0, string P_1, string P_2)
	{
		string value = ((P_1.Length > 0) ? R__dup668(P_1) : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cO());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cH()).Append(value).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cU());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cc());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ch()).Append(value).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cI());
		if (P_2.Length > 0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cu()).Append(Qz.o.fD).Append(R__dup668(P_2))
				.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cS());
		}
	}

	private static void o__dup658(StringBuilder P_0, int P_1, string P_2, string P_3 = "")
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cK()).Append(P_1.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P())).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cV())
			.Append(P_2)
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cs());
		if (P_3.Length > 0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cY()).Append(P_3).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cL());
		}
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cy());
	}

	private static void o__dup659(StringBuilder P_0, IReadOnlyList<QJ> P_1, int P_2)
	{
		int num = Enumerable.Count(P_1, (QJ qJ2) => !qJ2.Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cr());
		o__dup658(P_0, P_2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cT(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cq());
		if (P_1.Count == 0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ci());
		}
		else if (num > 1)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cb()).Append(num).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cj());
		}
		for (int num2 = 0; num2 < P_1.Count; num2++)
		{
			QJ qJ = P_1[num2];
			if (qJ.Q())
			{
				P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cn()).Append(R__dup668(qJ.v())).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cJ());
				continue;
			}
			string text = Path.GetExtension(qJ.v()).TrimStart('.');
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cm()).Append(num2).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cz())
				.Append(R__dup668(qJ.v()))
				.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cG())
				.Append(R__dup668(qJ.v()))
				.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cP());
			int length = text.Length;
			if (length > 0 && length <= 5)
			{
				P_0.Append(R__dup668(text)).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ho());
			}
			P_0.Append(o__dup664(qJ.R())).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hv()).Append(Qz.o.fC)
				.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hR());
		}
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hQ());
	}

	private static void o__dup660(StringBuilder P_0, int P_1)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cr());
		o__dup658(P_0, P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hE(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hW()).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hk()).Append(Qz.o.fM)
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hB())
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hX())
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hZ())
			.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hN());
	}

	public static string o__dup661(IReadOnlyList<string>? clips)
	{
		if (clips != null && clips.Count != 0)
		{
			return JsonSerializer.Serialize(clips.Take(5).ToArray());
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hl();
	}

	private static void o__dup662(StringBuilder P_0, IReadOnlyList<string> P_1, int P_2)
	{
		P_0.Append((P_1.Count > 0) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hM() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hC());
		o__dup658(P_0, P_2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hD(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		int num = Math.Min(P_1.Count, 5);
		for (int i = 0; i < num; i++)
		{
			string text = P_1[i];
			string text2 = ((text.Length > 320) ? (text.Substring(0, 320) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.df()) : text);
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hF()).Append(R__dup668(text2)).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cS())
				.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hx())
				.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hp())
				.Append(R__dup668(text))
				.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hg());
		}
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hQ());
	}

	private static void v__dup666(StringBuilder P_0, int P_1)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cr());
		o__dup658(P_0, P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ha(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.he()).Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ht());
	}

	private static string o__dup663(string P_0)
	{
		return Wa.o(new Wp(Convert.ToByte(P_0.Substring(1, 2), 16), Convert.ToByte(P_0.Substring(3, 2), 16), Convert.ToByte(P_0.Substring(5, 2), 16)), Wa.gn).v().ToString();
	}

	private static bool v__dup667(string P_0)
	{
		if (P_0.Length == 7 && P_0[0] == '#')
		{
			return P_0.Skip(1).All(Uri.IsHexDigit);
		}
		return false;
	}

	public static string R__dup668(string P_0)
	{
		return WebUtility.HtmlEncode(P_0);
	}

	public static string o__dup664(long P_0)
	{
		if (P_0 < 1048576)
		{
			if (P_0 < 1024)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hw());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler2.AppendFormatted((double)P_0 / 1024.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
			defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hf());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		if (P_0 < 1073741824)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler3.AppendFormatted((double)P_0 / 1048576.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hA());
			defaultInterpolatedStringHandler3.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hd());
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler4.AppendFormatted((double)P_0 / 1073741824.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eQ());
		defaultInterpolatedStringHandler4.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hO());
		return defaultInterpolatedStringHandler4.ToStringAndClear();
	}

	private static string o__dup665(string P_0, string P_1)
	{
		using Stream stream = typeof(Qz).Assembly.GetManifestResourceStream(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hH() + P_1);
		if (stream == null)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hU() + P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hc() + Convert.ToBase64String(memoryStream.ToArray()) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hh();
	}
}
