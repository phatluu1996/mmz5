"""NUL - original antagonist design, GBA-scale (64x64 cell). Re-run to regenerate."""
import sys, math
sys.path.insert(0, "C:/Users/admin/.claude/skills/pixel-art-studio/scripts")
from pixelstudio import Sprite
from PIL import Image, ImageDraw
K='#1c1c4c'; V='#0a0820'
W=['#8488c0','#c4ccec','#fafaff']; G=['#a05c20','#f0b038','#fff0a0']
S=['#e0a090','#ffe4d0']; B=['#303870','#5060a8']; E=['#7040e0','#b898ff','#f4ecff']
s=Sprite(64,64,palette=[K,V]+W+G+S+B+E)
def part(p,c,o=K): s.polygon(p,c); s.contour(p,o)
def sh(p,c,only): s.polygon(p,c,only=only)
def mv(p,dx,dy): return [(x+dx,y+dy) for x,y in p]
def halo(x,y):
    s.circle(x,y,9,G[1]); s.circle(x,y,8,G[0])
    for a in (0,60,120,180,240,300):
        c,d=math.cos(math.radians(a-30)),math.sin(math.radians(a-30))
        s.px(round(x+9*c),round(y+9*d),G[2]); s.px(round(x+10*c),round(y+10*d),G[1])
def ribbon(x,y,ln,amp,ph,drop,light):
    pts=[]
    for i in range(ln):
        t=i/ln; pts.append((x-i, y+drop*t+amp*t*math.sin(ph-t*5)))
    for i,(a,b) in enumerate(pts):                 # outline pass
        w=max(1,round(3*(1-i/ln*.55))); s.rect(a,round(b)-1,a,round(b)+w,K)
    s.px(pts[-1][0]-1,round(pts[-1][1]),K)
    for i,(a,b) in enumerate(pts[:-1]):
        w=max(1,round(3*(1-i/ln*.55)))
        for k in range(w): s.px(a,round(b)+k, W[2] if light and k==0 else W[1] if k<w-1 or w==1 else W[0])
        if i%9==7: s.rect(a,round(b),a,round(b)+w-1,G[1])
def head(x,y):           # silver hair swept back, split fringe, gold ear crest
    part(mv([(3,2),(-1,3),(1,6),(-4,8),(0,10),(-3,14),(3,13),(6,13),(6,4)],x,y),W[0])
    s.line(x-1,y+8,x+2,y+8,W[1]); s.line(x,y+12,x+3,y+11,W[1]); s.line(x+1,y+4,x+3,y+4,W[1])
    part(mv([(5,5),(13,5),(13,10),(10,13),(8,13),(5,10)],x,y),S[1])
    s.line(x+7,y+11,x+9,y+12,S[0],only=S[1]); s.rect(x+6,y+8,x+6,y+10,S[0],only=S[1])
    s.line(x+8,y+9,x+9,y+9,K); s.px(x+12,y+9,K); s.px(x+9,y+10,E[0]); s.px(x+12,y+10,E[0])
    part(mv([(2,6),(3,2),(6,0),(10,0),(13,3),(14,7),(12,6),(11,8),(9,5),(7,9),(6,6),(4,8)],x,y),W[1])
    sh(mv([(3,5),(5,1),(9,1),(12,3),(9,4),(5,5)],x,y),W[2],W[1])
    s.line(x+9,y+1,x+9,y+4,W[0]); s.line(x+6,y+2,x+6,y+5,W[0]); s.px(x+11,y+4,W[0])
    s.rect(x+2,y+7,x+5,y+11,K); s.rect(x+3,y+8,x+4,y+10,G[1]); s.px(x+3,y+8,G[2])
    s.line(x+3,y+7,x+1,y+3,G[1]); s.px(x+3,y+6,G[2])
def torso(x,y):          # 11x15
    part(mv([(0,0),(10,0),(10,5),(8,10),(8,14),(2,14),(2,10),(0,5)],x,y),B[0])
    part(mv([(0,0),(11,0),(10,6),(6,8),(1,6)],x,y),W[1]); sh(mv([(1,1),(8,1),(6,4),(1,4)],x,y),W[2],W[1])
    s.circle(x+6,y+4,2,G[1],fill=True); s.circle(x+6,y+4,1,V,fill=True); s.px(x+5,y+2,G[2])
    s.line(x+3,y+10,x+6,y+10,B[1]); s.rect(x+2,y+12,x+8,y+13,G[1]); s.px(x+5,y+12,V)
def pad(x,y):
    part(mv([(0,2),(3,0),(7,1),(8,5),(1,6)],x,y),W[1]); sh(mv([(1,2),(3,1),(5,1),(4,3)],x,y),W[2],W[1]); s.line(x+1,y+5,x+7,y+4,G[1])
def boot(p,hi,cuff,c=1):
    part(p,W[c]); sh(hi,W[min(2,c+1)],W[c]); s.line(*cuff,G[1])

def idle(i):
    t=i/8*2*math.pi; b=round(1.2*math.sin(t)); y=b
    halo(30,14+round(1.2*math.sin(t-.9)))
    ribbon(27,25+y,21,4,t,5,False); ribbon(27,23+y,25,4,t+1.2,-1,True)
    part(mv([(27,37),(22,46),(19,51+round(math.sin(t))),(25,50),(29,52),(32,40)],0,y),W[0])
    # far arm, palm open
    part(mv([(24,29),(27,29),(25,34),(21,36),(20,33)],0,y),B[0])
    part(mv([(20,32),(24,34),(21,39),(17,38)],0,y),W[0]); s.line(19,34+y,22,36+y,G[1])
    part(mv([(16,38),(20,39),(19,42),(15,42)],0,y),W[1])
    # far leg (bent), near leg (straight, toes down)
    part(mv([(28,38),(32,38),(31,46),(27,46)],0,y),B[0])
    boot(mv([(26,45),(31,45),(29,54),(24,58),(25,50)],0,y),mv([(27,46),(29,46),(27,52),(26,52)],0,y),(27,46+y,30,46+y),0)
    part(mv([(32,38),(37,38),(38,46),(33,46)],0,y),B[0]); s.line(34,40+y,35,45+y,B[1])
    boot(mv([(32,45),(39,45),(38,53),(40,60),(36,58),(34,53)],0,y),mv([(33,46),(36,46),(36,56),(35,53)],0,y),(33,46+y,38,46+y))
    s.px(35,48+y,G[2])
    torso(27,24+y); pad(21,24+y)
    # sword (behind hand), held point-down
    p=mv([(46,42),(49,42),(49,57),(47,61),(46,57)],0,y); s.polygon(p,E[1]); s.contour(p,E[0]); s.line(47,43+y,47,58+y,E[2])
    part(mv([(38,28),(42,29),(45,34),(42,36),(38,32)],0,y),B[0])
    part(mv([(42,32),(46,33),(49,38),(45,40),(42,36)],0,y),W[1]); s.line(43,33+y,46,38+y,W[2]); s.line(46,38+y,48,37+y,G[1])
    part(mv([(45,38),(49,38),(50,41),(45,42)],0,y),W[2]); s.line(43,42+y,51,42+y,G[1]); s.line(43,43+y,51,43+y,G[0])
    pad(36,23+y)
    part(mv([(26,22),(36,21),(38,24),(34,26),(27,25)],0,y),W[1]); s.line(28,23+y,35,22+y,W[2]); s.line(29,25+y,34,25+y,W[0])
    head(26,8+y)

def slash():
    halo(31,17)
    ribbon(27,28,24,2,1,3,False); ribbon(27,26,26,2,2.5,-4,True)
    arc=[(34,20),(46,14),(57,21),(62,34),(60,47),(53,56),(56,44),(54,33),(47,25)]
    s.polygon(arc,E[0]); sh([(40,18),(47,15),(56,22),(61,34),(59,46),(57,40),(56,31),(49,23)],E[1],E[0]); sh([(45,15),(56,22),(61,35),(59,42),(58,32),(53,22)],E[2],E[1])
    part([(27,38),(20,44),(14,46),(19,50),(26,50),(31,42)],W[0])
    part([(24,38),(31,40),(24,49),(18,48)],B[0])
    boot([(18,46),(24,48),(20,55),(20,60),(9,60),(9,57),(14,54)],[(19,47),(21,48),(16,55),(14,56)],(18,48,22,49),0)
    part([(30,39),(36,37),(43,44),(39,49)],B[0]); s.line(34,40,39,45,B[1])
    boot([(37,44),(44,43),(44,54),(49,57),(49,60),(37,60),(38,53)],[(38,45),(41,45),(41,58),(39,58)],(38,45,43,44))
    part([(24,30),(27,30),(22,36),(17,37),(18,33)],B[0]); part([(18,32),(21,36),(14,40),(12,36)],W[0]); part([(10,36),(14,37),(13,41),(9,40)],W[1])
    torso(27,26); pad(21,27)
    part([(38,30),(43,33),(45,39),(41,39),(37,35)],B[0])
    part([(42,36),(47,37),(50,43),(46,45),(42,41)],W[1]); s.line(43,38,47,43,W[2]); s.line(47,43,49,42,G[1])
    bl=[(50,45),(53,44),(60,55),(60,59),(57,57)]; s.polygon(bl,E[1]); s.contour(bl,E[0]); s.line(52,46,58,56,E[2])
    part([(46,43),(51,43),(52,47),(47,48)],W[2]); s.line(48,48,54,43,G[1])
    pad(36,26); part([(26,24),(36,23),(38,26),(34,28),(27,27)],W[1]); s.line(28,25,35,24,W[2]); s.line(29,27,34,27,W[0]); head(27,10)

for i in range(8):
    if i: s.add_frame(copy=False)
    idle(i)
for f in s.frames: f.duration=110
s.tag('idle',1,8)
s.save_png('nul_idle_1x.png',frame=1); s.save_spritesheet('nul_idle_sheet.png',layout='horizontal')
s.save_gif('nul_idle.gif',scale=6,bg='#404868')
fs=[Image.open('nul_idle_1x.png').convert('RGBA')]
s.stats(); idle_s=s
s=Sprite(64,64,palette=[K,V]+W+G+S+B+E); slash(); s.save_png('nul_slash_1x.png'); s.stats()
im=Image.new('RGBA',(1160,640),'#404868'); d=ImageDraw.Draw(im)
for k,f in enumerate(('nul_idle_1x.png','nul_slash_1x.png')):
    a=Image.open(f).convert('RGBA'); im.alpha_composite(a.resize((576,576),0),(k*580,40)); im.alpha_composite(a,(8+k*580,8))
im.convert('RGB').save('nul_preview.png')

a=Image.open('nul_idle_sheet.png').convert('RGBA'); b=Image.new('RGBA',a.size,'#404868'); b.alpha_composite(a)
b.resize((a.width*3,a.height*3),0).convert('RGB').save('nul_idle_frames.png')
