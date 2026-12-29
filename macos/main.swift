// Yuntu Tech — native player for the layered artwork in a keyboard pet project.
import AppKit
import CoreGraphics

struct Rig: Decodable {
    let title, anatomy: String
    let head, joy, face, neck, body, shoulder: [CGFloat]
    let arm: [CGFloat]?
    let hands: [[CGFloat]]?
    let palette: [String]
    let expressions: [[CGFloat]]
    let facesSheet: String?
}
let folder = Bundle.main.resourceURL!
let rig = try JSONDecoder().decode(Rig.self, from: Data(contentsOf: folder.appendingPathComponent("rig.json")))
func sprite(_ key: String, _ rect: [CGFloat]) -> NSImage {
    let atlas = NSImage(contentsOf: folder.appendingPathComponent(key + ".png"))!
    let part = atlas.cgImage(forProposedRect:nil,context:nil,hints:nil)!.cropping(to:CGRect(x:rect[0],y:rect[1],width:rect[2],height:rect[3]))!
    return NSImage(cgImage:part,size:NSSize(width:rect[2],height:rect[3]))
}
let palette = rig.palette.map { code -> NSColor in
    let v = Int(code.dropFirst(),radix:16)!
    return NSColor(srgbRed:CGFloat(v >> 16)/255, green:CGFloat((v >> 8)&255)/255, blue:CGFloat(v&255)/255, alpha:1)
}
let app = NSApplication.shared
let petWindow = NSPanel(contentRect:NSRect(x:0,y:0,width:320,height:268),styleMask:[.borderless,.nonactivatingPanel],backing:.buffered,defer:false)
let status = NSStatusBar.system.statusItem(withLength:NSStatusItem.squareLength)
let petMenu = NSMenu()
class Player: NSView {
    override var isFlipped:Bool {true}
    let torso = sprite("parts",rig.body)
    let faces = [sprite("parts",rig.head),sprite("parts",rig.joy)] + rig.expressions.map{sprite(rig.facesSheet == "parts" ? "parts":"faces",$0)}
    let arms = rig.hands?.map{sprite("hands",$0)} ?? [sprite("parts",rig.arm!)]
    var t:CGFloat=0, gx:CGFloat=0, gy:CGFloat=0, paused=false, linked=false
    var lastHit:CGFloat = -10, lastTap:CGFloat = -10, demoUntil:CGFloat = -10
    var side=0, face=0, fixed = -1
    var anchor=NSPoint.zero, origin=NSPoint.zero
    var moved=false
    func hit(){lastHit=t;side=1-side}
    func tick(){
        if paused {return}
        t += 1/30
        let mouse=linked ? NSEvent.mouseLocation : NSPoint.zero
        let demo=t<demoUntil
        let x=demo ? sin(t*3) : linked ? max(-1,min(1,(mouse.x-petWindow.frame.midX)/360)):0
        let y=demo ? cos(t*2) : linked ? max(-1,min(1,(petWindow.frame.midY-mouse.y)/360)):0
        gx += (x-gx)*0.18;gy += (y-gy)*0.18
        // Query activity age only. No event tap, key codes, typed text, or storage.
        if t-lastHit>0.11 && (demo || (linked && CGEventSource.secondsSinceLastEventType(.combinedSessionState,eventType:.keyDown)<0.045)){hit()}
        needsDisplay=true
    }
    func box(_ x:CGFloat,_ y:CGFloat,_ w:CGFloat,_ h:CGFloat,_ r:CGFloat,_ c:Int){
        palette[c].setFill();NSBezierPath(roundedRect:NSRect(x:x,y:y,width:w,height:h),xRadius:r,yRadius:r).fill()
    }
    func art(_ image:NSImage,_ x:CGFloat,_ y:CGFloat,_ w:CGFloat,_ h:CGFloat){
        image.draw(in:NSRect(x:x,y:y,width:w,height:h),from:.zero,operation:.sourceOver,fraction:1,respectFlipped:true,hints:nil)
    }
    override func draw(_ rect:NSRect) {
        let c=NSGraphicsContext.current!.cgContext
        c.clear(bounds);c.saveGState();defer{c.restoreGState()}
        c.scaleBy(x:bounds.width/900,y:bounds.height/754)
        let breath=sin(t*2.5)*4, age=t-lastHit, hit=age<0.20 ? sin(age*CGFloat.pi/0.20):0
        let scale:CGFloat=565/rig.body[2]
        c.saveGState();c.clip(to:CGRect(x:0,y:0,width:900,height:566))
        art(torso,447+(rig.body[0]-rig.neck[0])*scale,394+breath+(rig.body[1]-rig.neck[1])*scale,565,rig.body[3]*scale);c.restoreGState()
        box(20,534,860,192,45,3);box(25,522,850,191,43,0)
        box(40,535,820,163,38,1);box(48,542,804,149,35,0)
        box(77,561,95,112,46,2);box(121,562,6,49,3,0);box(116,577,16,24,8,4)
        for row in 0..<4 {for k in 0..<12 {
            if row==3 && (4...8).contains(k){continue}
            let xx=CGFloat(193+52*k+row*4), yy=CGFloat(555+32*row)
            let active=hit>0 && row==1 && k==(side==0 ? 2:8)
            let w:CGFloat=row==3 && k==3 ? 305:45
            box(xx,yy+5,w,24,6,3);box(xx,yy+(active ? 4:0),w,24,6,active ? 4 : k==0 || k==11 ? 1:2)
            box(xx+w/2-6,yy+10,12,3,1,0)
        }}
        for i in 0...1 {
            let left=i==0, sign:CGFloat=left ? -1:1, grip=left && age>0.8
            let sx=447+sign*rig.shoulder[0], sy=394+breath+rig.shoulder[1]
            let ax:CGFloat=grip ? 133 : left ? 307:638
            let ay:CGFloat=596+(i==side ? 18*hit:0)
            let w:CGFloat=arms.count==1 ? 109:114
            let length=hypot(ax-sx,ay-sy)
            c.saveGState();c.translateBy(x:ax,y:ay);c.rotate(by:-atan2(ax-sx,ay-sy))
            if !left {c.scaleBy(x:-1,y:1)}
            art(arms[grip && arms.count>1 ? 1:0],-w/2,-length-29,w,length+48)
            c.restoreGState()
        }
        let f=fixed>=0 ? fixed : t-lastTap<1.3 ? face : age<0.38 ? 2:t.truncatingRemainder(dividingBy:4)<0.12 ? 1:0
        let z=min(538/rig.head[2],404/max(1,rig.face[1]-rig.head[1]))
        c.translateBy(x:447+gx*25,y:427+gy*12+breath+hit*4)
        c.rotate(by:gx*0.12+sin(t*1.4)*0.025)
        art(faces[f],(rig.head[0]-rig.face[0])*z,(rig.head[1]-rig.face[1])*z,rig.head[2]*z,rig.head[3]*z)
    }
    override func mouseDown(with event:NSEvent){anchor=NSEvent.mouseLocation;origin=petWindow.frame.origin;moved=false}
    override func mouseDragged(with event:NSEvent){
        let p=NSEvent.mouseLocation,dx=p.x-anchor.x,dy=p.y-anchor.y
        if hypot(dx,dy)>3 {moved=true;petWindow.setFrameOrigin(NSPoint(x:origin.x+dx,y:origin.y+dy))}
    }
    override func mouseUp(with event:NSEvent){
        if !moved {fixed = -1;face=(face+Int.random(in:1...5))%6; lastTap=t;hit();needsDisplay=true}
    }
    override func rightMouseDown(with event:NSEvent){NSMenu.popUpContextMenu(petMenu,with:event,for:self)}
    @objc func choose(_ item:NSMenuItem){
        switch item.tag {
        case 1: linked.toggle();item.state=linked ? .on:.off
        case 2: paused.toggle();item.state=paused ? .on:.off
        case 3: paused=false;petMenu.item(withTag:2)?.state = .off;demoUntil=t+8
        case 4: petWindow.ignoresMouseEvents.toggle();item.state=petWindow.ignoresMouseEvents ? .on:.off
        case 5: petWindow.center()
        case 6: app.terminate(nil)
        case 10...16:fixed=item.tag-11;lastTap = -10;needsDisplay=true
        default:
            let size=CGFloat(item.tag);petWindow.setContentSize(NSSize(width:size,height:size*754/900))
        }
    }
}
app.setActivationPolicy(.accessory)
petWindow.isOpaque=false;petWindow.backgroundColor = .clear;petWindow.hasShadow=false;petWindow.level = .floating
petWindow.hidesOnDeactivate=false;petWindow.collectionBehavior=[.canJoinAllSpaces,.fullScreenAuxiliary]
let view=Player(frame:petWindow.contentView!.bounds);view.autoresizingMask=[.width,.height];petWindow.contentView=view
petWindow.title=rig.title
func option(_ name:String,_ tag:Int,_ parent:NSMenu=petMenu){
    let item=parent.addItem(withTitle:name,action:#selector(Player.choose(_:)),keyEquivalent:"")
    item.target=view;item.tag=tag
}
petMenu.addItem(withTitle:rig.title,action:nil,keyEquivalent:"")
option("播放 8 秒演示",3);option("跟随鼠标与打字节奏",1);option("暂停动作",2)
let sub=NSMenu();petMenu.addItem(withTitle:"表情",action:nil,keyEquivalent:"").submenu=sub
for i in 0...6 {option(i==0 ? "自动":"表情 \(i)",10+i,sub)}
for size in [240,320,418]{option("\(size) 点",size)}
option("鼠标穿透（从菜单栏取消）",4);option("移回屏幕中央",5);option("退出桌宠",6)
status.button?.image=NSImage(systemSymbolName:"pawprint.fill",accessibilityDescription:rig.title)
status.button?.toolTip=rig.title;status.menu=petMenu
petWindow.center()
if let index=CommandLine.arguments.firstIndex(of:"--check"){
    for _ in 0..<80 {view.tick()}
    for n in 0...5 {
        view.fixed=n
        view.display()
        precondition(view.faces[n].isValid)
    }
    view.fixed=0
    let rep=view.bitmapImageRepForCachingDisplay(in:view.bounds)!
    view.cacheDisplay(in:view.bounds,to:rep)
    try rep.representation(using:.png,properties:[:])!.write(to:URL(fileURLWithPath:CommandLine.arguments[index+1]))
    exit(0)
}
petWindow.orderFrontRegardless()
if CommandLine.arguments.contains("--smoke") {
    view.choose(petMenu.item(withTag:3)!)
    DispatchQueue.main.asyncAfter(deadline:.now()+1) {
        precondition(petWindow.isVisible && view.t>0 && view.lastHit>=0)
        view.choose(petMenu.item(withTag:6)!)
    }
}
Timer.scheduledTimer(withTimeInterval:1/30,repeats:true){_ in view.tick()}
app.run()
