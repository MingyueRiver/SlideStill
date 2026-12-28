import Cocoa
import WebKit

final class App: NSObject, NSApplicationDelegate, WKUIDelegate, WKScriptMessageHandler, WKNavigationDelegate {
    var window: NSWindow!
    var view: WKWebView!
    var buffer = Data()
    var filename = ""
    func applicationDidFinishLaunching(_ notification: Notification) {
        let menu = NSMenu()
        let parent = menu.addItem(withTitle:"SlideStill", action:nil, keyEquivalent:"")
        let appMenu = NSMenu()
        appMenu.addItem(withTitle:"退出定格", action:#selector(NSApplication.terminate(_:)), keyEquivalent:"q")
        parent.submenu = appMenu
        let edit = menu.addItem(withTitle:"编辑", action:nil, keyEquivalent:"")
        let editMenu = NSMenu()
        for (label,cmd,key) in [("剪切","cut:","x"),("复制","copy:","c"),("粘贴","paste:","v"),("全选","selectAll:","a")] {
            editMenu.addItem(withTitle:label, action:Selector(cmd), keyEquivalent:key)
        }
        edit.submenu = editMenu
        NSApp.mainMenu = menu
        let cfg = WKWebViewConfiguration()
        cfg.userContentController.add(self, name:"output")
        view = WKWebView(frame:.zero,configuration:cfg)
        view.uiDelegate = self
        view.navigationDelegate = self
        window = NSWindow(contentRect:NSRect(x:0,y:0,width:608,height:752),styleMask:[.titled,.closable,.resizable,.miniaturizable],backing:.buffered,defer:false)
        window.minSize = NSSize(width:370,height:480)
        window.title = "定格 · SlideStill"
        window.isReleasedWhenClosed = false
        window.contentView = view
        window.center()
        window.makeKeyAndOrderFront(nil)
        let file = Bundle.main.url(forResource:"index",withExtension:"html")!
        view.loadFileURL(file,allowingReadAccessTo:file)
        NSApp.activate(ignoringOtherApps:true)
    }
    func applicationShouldTerminateAfterLastWindowClosed(_ sender:NSApplication)->Bool { true }
    func webView(_ webView: WKWebView, decidePolicyFor action: WKNavigationAction, decisionHandler: @escaping (WKNavigationActionPolicy) -> Void) {
        decisionHandler(action.request.url == Bundle.main.url(forResource:"index",withExtension:"html") ? .allow : .cancel)
    }
    func webView(_ webView:WKWebView,runOpenPanelWith parameters:WKOpenPanelParameters,initiatedByFrame frame:WKFrameInfo,completionHandler:@escaping ([URL]?)->Void) {
        let panel = NSOpenPanel()
        panel.allowsMultipleSelection = false
        panel.canChooseDirectories = false
        panel.beginSheetModal(for:window){ answer in completionHandler(answer == .OK ? panel.urls : nil) }
    }
    func userContentController(_ userContentController: WKUserContentController,didReceive message:WKScriptMessage) {
        guard message.frameInfo.isMainFrame,let s = message.body as? String else {return}
        if s.hasPrefix("name:") {
            filename = (String(s.dropFirst(5)) as NSString).lastPathComponent
            buffer = Data()
        } else if s.hasPrefix("data:"),let bytes=Data(base64Encoded:String(s.dropFirst(5))) {
            buffer.append(bytes)
        } else if s=="done",filename.lowercased().hasSuffix(".pptx"),!buffer.isEmpty {
            let save = NSSavePanel()
            save.nameFieldStringValue = filename
            let payload = buffer
            buffer = Data()
            save.beginSheetModal(for:window){ result in
                guard result == .OK,let dest = save.url else{return}
                do { try payload.write(to:dest,options:.atomic) }
                catch { NSAlert(error:error).runModal() }
            }
        } else { buffer = Data(); filename = "" }
    }
}
let app = NSApplication.shared
let delegate = App()
app.setActivationPolicy(.regular)
app.delegate = delegate
app.run()
