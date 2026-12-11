"""NUL at in-game size (64x64 cell, feet on y=63). Original design, drawn part by part."""
import sys, math
sys.path.insert(0, "C:/Users/admin/.claude/skills/pixel-art-studio/scripts")
from pixelstudio import Sprite
from PIL import Image, ImageDraw
C=dict(a='#505cac',b='#8c9cdc',c='#d8e4f8',w='#ffffff',g='#a86010',o='#f0b020',y='#ffe888',
       n='#201c58',m='#484890',s='#f8d8b8',r='#d89888',v='#7838d8',l='#c890ff')
s=Sprite(64,64,palette=list(C.values()))
def put(x,y,g):
    for j,row in enumerate(g.strip('\n').split('\n')):
        for i,ch in enumerate(row):
            if ch!='.': s.px(x+i,y+j,C[ch])
HEAD="""
....aabbbb...
..aabcwwwcb..
.abcwwwcwwcb.
abcwwcbwwcbwb
abcwcbawcbssb
.abcbogbssss.
aabbooysnnsn.
.abaggosvssv.
..ab.arssss..
......nrss...
"""
COLLAR="""
..abcccwwb
.abccwwwcb
abbaabccba
"""
TORSO="""
.abccwwwwwb.
abccwgoogwcb
abccgnnoygcb
.abcgnnoogb.
..abcggogba.
...nabbban..
...nnmmmn...
...nmmmmn...
..gooyooog..
"""
RPAD="""
..bccb.
.bcwwcb
bcwwwcb
abccccb
aoyyyoa
"""
RARM="""
.nnnnn.
nmmmmnn
.abccb.
abcwwcb
abcwccb
.goyog.
nnmmmn.
nmcmcmn
nmbmbmn
.nnnnn.
"""
FPAD="""
.nabba.
nabwwca
nbwwwcb
nabccca
nggooyg
.nnnnn.
"""
UARM="""
nmmn.
nmmmn
nmmmn
.nmmn
..nnn
"""
FARM="""
..aaabgo
.abwwcoy
abwwwcoy
aabccbgo
.aaaaag.
"""
FIST="""
..nnnn.
.nmbcwn
nmmnnbn
nmmbcwn
nmmnnbn
.nmbcn.
..nnn..
"""
BACK="""
..nnnnn.
.nnabbcc
nnabccwc
nabbccwc
nabbcccb
nabbbccb
.nabbbba
.nnaabaa
..nnaaan
"""
HIPS="""
nnmmmmnn..
nmmmbmmnn.
nnmmbmmmnn
.nnmbmmmnn
..nnnnnn..
"""
RLEG="""
.......nnmmmmn
......nmmmmmn.
.....nmmmmmn..
.....nmmmnn...
......abwwb...
.....abcwwcb..
.....abcwccb..
....abcwwcb...
....abcwccb...
...goyyyog....
...abgooga....
..aabcccb.....
..abcwwcb.....
.abcwwwccb....
.abcwwcccb....
.aabcccccb....
.nmmbbbmmn....
..nnnnnnn.....
"""
FLEG="""
nmmmmn.........
nnmmmmnn.......
.nnmmmmmnn.....
...nnmmmmmn....
.....nnmmmn....
.....abwwcb....
.....abcwcb....
.....abcwcb....
.....abcwcb....
.....abcccb....
......abccb....
.....goyyyog...
.....aggooga...
....aabccccb...
....abcwwwccb..
....abccwwwccb.
....aabccccccb.
.....nmmbbbbmmn
.....nnnnnnnnnn
"""
def ribbon(x,y,n,rise,ph):
    for i in range(n):
        t=i/n; yy=round(y-rise*t+1.3*t*math.sin(ph-t*3.5)); w=3 if t<.45 else 2 if t<.85 else 1
        for k in range(w): s.px(x-i,yy+k,C['w' if k==0 and w>1 else 'a' if k==w-1 else 'c'])
        if i in (6,7): s.px(x-i,yy,C['y']); s.px(x-i,yy+1,C['o']); s.px(x-i,yy+w-1,C['g'])
def frame(i):
    t=i/6*2*math.pi; b=1 if i in (2,3,4) else 0       # torso breathes 1px, feet stay planted
    d=1 if i in (3,4,5) else 0                          # hands lag a frame
    # halo arc behind the head
    cx,cy=38,33-b
    for a in range(105,325,3):
        s.px(round(cx+8*math.cos(math.radians(a))),round(cy+8*math.sin(math.radians(a))),C['o' if 190<a<290 else 'g'])
    for a in (150,195,240,285): s.px(round(cx+9*math.cos(math.radians(a))),round(cy+9*math.sin(math.radians(a))),C['y'])
    ribbon(31,35-b,18,5,t); ribbon(30,36-b,20,1,t+1.5)
    # coat tail
    s.polygon([(26,45),(31,46),(31,51),(30+(i//3),55)],C['b']); s.line(28,47,30+(i//3),55,C['a']); s.line(31,47,31,52,C['c'])
    put(16,46,RLEG); put(32,44,FLEG); put(27,45,HIPS); put(24,37-b,BACK)
    put(28,37-b,TORSO); 
    put(18,39-d,RARM); put(19,35-b,RPAD)
    put(38,41-b,UARM); put(39,42-b,FARM); put(45,39-b,FIST); put(37,37-b,FPAD)
    put(30,35-b,COLLAR); put(33,27-b,HEAD)
for i in range(6):
    if i: s.add_frame(copy=False)
    frame(i)
for f in s.frames: f.duration=130
s.tag('idle',1,6); s.stats()
s.save_png('nul_small_1x.png',frame=1); s.save_spritesheet('nul_small_sheet.png',layout='horizontal')
s.save_gif('nul_small.gif',scale=8,bg='#404868'); s.save_silhouette('silhouette_small.png')
a=Image.open('nul_small_1x.png').convert('RGBA'); print('bbox',a.getbbox())
im=Image.new('RGBA',(640,640),'#404868'); im.alpha_composite(a.resize((640,640),0)); im.alpha_composite(a,(4,4)); im.convert('RGB').save('nul_small_preview.png')
a=Image.open('nul_small_sheet.png').convert('RGBA'); b=Image.new('RGBA',a.size,'#404868'); b.alpha_composite(a)
b.resize((a.width*4,a.height*4),0).convert('RGB').save('nul_small_frames.png')
