package io.github.mingyueriver.slidestill;
import android.app.Activity;
import android.content.*;
import android.net.Uri;
import android.os.Bundle;
import android.webkit.*;
import android.widget.Toast;
import java.io.*;
import java.util.concurrent.Executors;
import java.util.concurrent.ExecutorService;

public final class MainActivity extends Activity {
    private WebView view;
    private ValueCallback<Uri[]> open;
    private final ExecutorService io=Executors.newSingleThreadExecutor();
    private File part;
    private OutputStream out;
    private String suggested;
    private static final String TYPE="application/vnd.openxmlformats-officedocument.presentationml.presentation";
    private void notice(String s){ runOnUiThread(()->Toast.makeText(this,s,Toast.LENGTH_LONG).show()); }
    public void onCreate(Bundle b) {
        super.onCreate(b);
        view=new WebView(this);
        view.setOnApplyWindowInsetsListener((v,i)->{v.setPadding(i.getSystemWindowInsetLeft(),i.getSystemWindowInsetTop(),i.getSystemWindowInsetRight(),i.getSystemWindowInsetBottom());return i;});
        setContentView(view);
        WebSettings cfg=view.getSettings();
        cfg.setJavaScriptEnabled(true);
        cfg.setAllowFileAccess(false);
        cfg.setAllowContentAccess(true);
        cfg.setBlockNetworkLoads(true);
        cfg.setAllowUniversalAccessFromFileURLs(false);
        view.setWebViewClient(new WebViewClient(){
            @Override public boolean shouldOverrideUrlLoading(WebView w,WebResourceRequest req){return true;}
        });
        view.setWebChromeClient(new WebChromeClient(){
            @Override public boolean onShowFileChooser(WebView w,ValueCallback<Uri[]> cb,FileChooserParams params){
                if(open!=null)open.onReceiveValue(null);
                open=cb;
                try{startActivityForResult(new Intent(Intent.ACTION_OPEN_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE).setType("*/*"),1);}
                catch(Exception e){open=null;cb.onReceiveValue(null);notice("无法打开文件选择器");}
                return true;
            }
        });
        for(File f:getCacheDir().listFiles())if(f.getName().startsWith("slide_"))f.delete();
        view.addJavascriptInterface(new Save(),"SlideStillNative");
        view.loadUrl("file:///android_asset/index.html");
    }
    private synchronized void clearPart(){
        try{if(out!=null)out.close();}catch(Exception ignored){}
        out=null;if(part!=null)part.delete();part=null;
    }
    public final class Save {
        @JavascriptInterface public synchronized boolean request(String name){
            if(part!=null)return false;
            try{
                part=File.createTempFile("slide_",".tmp",getCacheDir());
                out=new BufferedOutputStream(new FileOutputStream(part));
                suggested=new File(name).getName();
                if(!suggested.endsWith(".pptx"))suggested="SlideStill.pptx";
                return true;
            }catch(Exception e){clearPart();return false;}
        }
        @JavascriptInterface public synchronized boolean write(String text){
            try{out.write(android.util.Base64.decode(text,android.util.Base64.DEFAULT));return true;}
            catch(Exception e){clearPart();return false;}
        }
        @JavascriptInterface public synchronized void finish(){
            try{out.close();out=null;
                runOnUiThread(()->{
                    try{startActivityForResult(new Intent(Intent.ACTION_CREATE_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE).setType(TYPE).putExtra(Intent.EXTRA_TITLE,suggested),2);}
                    catch(Exception e){clearPart();notice("无法打开保存窗口");}
                });
            }catch(Exception e){clearPart();notice("无法写入临时文件");}
        }
        @JavascriptInterface public void abort(){clearPart();}
    }
    @Override protected void onActivityResult(int req,int code,Intent data){
        super.onActivityResult(req,code,data);
        Uri uri=code==RESULT_OK && data!=null?data.getData():null;
        if(req==1&&open!=null){open.onReceiveValue(uri==null?null:new Uri[]{uri});open=null;}
        if(req==2){
            if(uri==null||part==null){clearPart();notice("未保存，请重新点击保存");return;}
            io.execute(()->{
                try(InputStream in=new FileInputStream(part);OutputStream dst=getContentResolver().openOutputStream(uri,"wt")){
                    byte[] buf=new byte[65536];int n;while((n=in.read(buf))!=-1)dst.write(buf,0,n);
                    dst.flush();
                }catch(Exception e){notice("保存失败，请检查剩余空间");return;}
                finally{clearPart();}
                notice("图片版 PPTX 已保存");
            });
        }
    }
    @Override public void onDestroy(){if(open!=null)open.onReceiveValue(null);view.destroy();io.shutdown();super.onDestroy();}
}
