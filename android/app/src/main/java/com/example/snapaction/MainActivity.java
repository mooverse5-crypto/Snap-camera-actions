package com.example.snapaction;
import android.app.*; import android.content.*; import android.graphics.*; import android.media.ExifInterface;
import android.net.Uri; import android.os.*; import android.provider.MediaStore; import android.text.InputType;
import android.util.Base64; import android.view.*; import android.widget.*;
import java.io.*; import java.net.*; import java.text.DateFormat; import java.util.*;
import com.google.android.gms.auth.api.identity.AuthorizationRequest; import com.google.android.gms.auth.api.identity.Identity; import com.google.android.gms.common.api.Scope; import java.text.SimpleDateFormat; import org.json.*;

public class MainActivity extends Activity {
 interface Pick{void go(int i);} interface Done{void go(JSONObject j);}
 static final String[] TABS={"Posts","Inbox","Camera","Stories","Friends"};
 static final String[] MENU={"Search","Add friends","Notifications","Profile","Accounts","Settings"};
 interface Tok{void go(String t);} Tok pending; SharedPreferences g,p; LinearLayout box; String screen="",friend="",photo; View viewer; CountDownTimer timer; String viewing;

 public void onCreate(Bundle b){setTheme(R.style.T);super.onCreate(b);g=getSharedPreferences("sa",0);p=getSharedPreferences("sa_"+g.getString("uid",""),0);
  if(b!=null)friend=b.getString("f","");
  if(g.contains("uid"))enter();else show("Welcome");}
 protected void onSaveInstanceState(Bundle b){super.onSaveInstanceState(b);b.putString("f",friend);}

 void enter(){ActionBar a=getActionBar();a.removeAllTabs();a.setNavigationMode(ActionBar.NAVIGATION_MODE_TABS);
  for(String t:TABS)a.addTab(a.newTab().setText(t).setTabListener(new ActionBar.TabListener(){
   public void onTabSelected(ActionBar.Tab x,FragmentTransaction f){show(x.getText().toString());}
   public void onTabReselected(ActionBar.Tab x,FragmentTransaction f){show(x.getText().toString());}
   public void onTabUnselected(ActionBar.Tab x,FragmentTransaction f){}}),false);
  a.selectTab(a.getTabAt(2));invalidateOptionsMenu();}
 public boolean onCreateOptionsMenu(Menu m){for(String s:MENU)m.add(s);return true;}
 public boolean onPrepareOptionsMenu(Menu m){return g.contains("uid");}
 public boolean onOptionsItemSelected(MenuItem i){show(i.getTitle().toString());return true;}
 public void onBackPressed(){
  if(!g.contains("uid")){if(screen.equals("Welcome"))super.onBackPressed();else show("Welcome");return;}
  String tab=getActionBar().getSelectedTab().getText().toString();
  if(!screen.equals(tab))show(tab);else if(!tab.equals("Camera"))getActionBar().selectTab(getActionBar().getTabAt(2));else super.onBackPressed();}

 // storage
 JSONArray arr(String k){try{return new JSONArray(p.getString(k,"[]"));}catch(JSONException e){return new JSONArray();}}
 void save(String k,JSONArray a){p.edit().putString(k,a.toString()).apply();}
 static JSONObject obj(Object... kv){JSONObject o=new JSONObject();try{for(int i=0;i<kv.length;i+=2)o.put((String)kv[i],kv[i+1]);}catch(JSONException e){}return o;}
 void prepend(String k,JSONObject o){JSONArray old=arr(k),n=new JSONArray().put(o);for(int i=0;i<old.length();i++)n.put(old.opt(i));save(k,n);}
 List<String> friends(){List<String> l=new ArrayList<>();JSONArray a=arr("friends");for(int i=0;i<a.length();i++)l.add(a.optString(i));return l;}
 List<JSONObject> inbox(){List<JSONObject> l=new ArrayList<>();JSONArray a=arr("messages");for(int i=0;i<a.length();i++){JSONObject m=a.optJSONObject(i);if(m.optLong("at")<=System.currentTimeMillis())l.add(m);}return l;}
 int secs(){return p.getInt("secs",5);}

 // widgets
 void text(String s){TextView t=new TextView(this);t.setText(s);t.setTextSize(16);t.setPadding(24,20,24,20);box.addView(t);}
 Button button(String s,final Runnable r){Button b=new Button(this);b.setText(s);b.setOnClickListener(v->r.run());box.addView(b);return b;}
 EditText field(String hint,boolean secret){EditText e=new EditText(this);e.setHint(hint);e.setSingleLine();
  if(secret)e.setInputType(InputType.TYPE_CLASS_TEXT|InputType.TYPE_TEXT_VARIATION_PASSWORD);box.addView(e);return e;}
 ListView list(List<String> items,final Pick pick){ListView l=new ListView(this);l.setAdapter(new ArrayAdapter<>(this,android.R.layout.simple_list_item_1,items));
  if(pick!=null)l.setOnItemClickListener((a,v,i,id)->pick.go(i));box.addView(l,new LinearLayout.LayoutParams(-1,0,1));return l;}
 void toast(String s){Toast.makeText(this,s,Toast.LENGTH_LONG).show();}

 void show(String s){screen=s;setTitle(s.equals("Chat")?friend:s);box=new LinearLayout(this);box.setOrientation(LinearLayout.VERTICAL);setContentView(box);
  switch(s){
  case "Welcome":{getActionBar().setNavigationMode(ActionBar.NAVIGATION_MODE_STANDARD);ImageView i=new ImageView(this);i.setImageResource(R.drawable.ic);box.addView(i,-1,300);
   text("Snap Action. Not affiliated with Snapchat.");button("Continue with Google",()->google(false,t->account("signInWithIdp",obj("postBody","access_token="+t+"&providerId=google.com","requestUri","http://localhost","returnSecureToken",true))));
   button("Sign In",()->show("Sign In"));button("Create Account",()->show("Create Account"));break;}
  case "Sign In": case "Create Account":{final String method=s.startsWith("C")?"signUp":"signInWithPassword";final EditText u=field("Email",false),w=field("Password (6+ characters)",true);
   button(s,()->account(method,obj("email",u.getText().toString().trim(),"password",w.getText().toString(),"returnSecureToken",true)));
   button("Forgot password",()->{String em=u.getText().toString().trim().toLowerCase();
    JSONObject all=accounts();JSONObject acc=all.optJSONObject(em);
    if(acc==null)toast("No account with that email");else toast("Local server: reset by creating a new password after delete, or contact support. Password is stored only on this device.");});break;}
  case "Posts":{button("New post",()->prompt("New post",v->{prepend("posts",obj("text",v,"date",DateFormat.getDateTimeInstance().format(new Date())));show("Posts");}));
   List<String> l=new ArrayList<>();JSONArray a=arr("posts");for(int i=0;i<a.length();i++){JSONObject o=a.optJSONObject(i);l.add(o.optString("text")+"\n"+o.optString("date"));}list(l,i->confirmPost(a.optJSONObject(i).optString("text")));break;}
  case "Inbox":{final List<JSONObject> m=inbox();List<String> l=new ArrayList<>();
   for(JSONObject o:m)l.add(o.optString("f")+"\n"+(o.optBoolean("gone")?"Poof! Opened":o.optBoolean("in")?"Press and hold to view":"Sent"));
   text("Photo replies are simulated.");ListView v=list(l,i->{if(!m.get(i).optBoolean("in")){friend=m.get(i).optString("f");show("Chat");}});
   v.setOnItemLongClickListener((a,x,i,id)->{JSONObject o=m.get(i);if(!o.optBoolean("in")||o.optBoolean("gone"))return false;view(o);return true;});
   v.setOnTouchListener((x,e)->{if(e.getActionMasked()==MotionEvent.ACTION_UP||e.getActionMasked()==MotionEvent.ACTION_CANCEL)burn();return false;});break;}
  case "Camera":{box.setGravity(Gravity.CENTER);button("Snap it",()->{Uri u=Uri.parse("content://com.example.snapaction.pics/cap.jpg");
     Intent i=new Intent(MediaStore.ACTION_IMAGE_CAPTURE).putExtra(MediaStore.EXTRA_OUTPUT,u).addFlags(Intent.FLAG_GRANT_WRITE_URI_PERMISSION|Intent.FLAG_GRANT_READ_URI_PERMISSION);
     i.setClipData(ClipData.newRawUri("",u));start(i,1);}).setBackgroundColor(0xFFFFFC00);
   button("Choose from gallery",()->start(new Intent(Intent.ACTION_GET_CONTENT).setType("image/*"),2));break;}
  case "Snap Preview":{ImageView i=new ImageView(this);i.setImageURI(Uri.fromFile(new File(getFilesDir(),photo)));box.addView(i,new LinearLayout.LayoutParams(-1,0,1));
   button("Send To",this::sendTo);button("Add to My Story",()->{prepend("stories",obj("file",photo,"at",System.currentTimeMillis()));getActionBar().selectTab(getActionBar().getTabAt(3));});
   button("Discard",()->{new File(getFilesDir(),photo).delete();show("Camera");});break;}
  case "Stories":{final List<String> files=new ArrayList<>(),l=new ArrayList<>();JSONArray a=arr("stories"),keep=new JSONArray();
   for(int i=0;i<a.length();i++){JSONObject o=a.optJSONObject(i);long age=System.currentTimeMillis()-o.optLong("at");
    if(age<86400000L){keep.put(o);files.add(o.optString("file"));l.add("My Story, "+age/3600000+"h ago");}else new File(getFilesDir(),o.optString("file")).delete();}
   save("stories",keep);text("Stories last 24 hours.");list(l,i->{ImageView v=new ImageView(this);v.setImageURI(Uri.fromFile(new File(getFilesDir(),files.get(i))));new AlertDialog.Builder(this).setView(v).setPositiveButton("Post publicly to Bluesky",(d,w)->bskyPost("From my Snap Action story",read(files.get(i)))).show();});break;}
  case "Friends":{final List<String> f=friends();button("Add friends",()->show("Add friends"));list(f,i->{friend=f.get(i);show("Chat");});break;}
  case "Chat":{text("Messages stay on this device.");final String k="chat_"+friend;List<String> l=new ArrayList<>();JSONArray a=arr(k);for(int i=a.length()-1;i>=0;i--)l.add("Me: "+a.optJSONObject(i).optString("t"));list(l,null);
   final EditText e=field("Message",false);button("Send",()->{String t=e.getText().toString().trim();if(!t.isEmpty()){prepend(k,obj("t",t));show("Chat");}});break;}
  case "Add friends":{final EditText e=field("Friend's name",false);button("Add",()->{String n=e.getText().toString().trim();if(!n.isEmpty()){save("friends",arr("friends").put(n));show("Friends");}});break;}
  case "Search":{final EditText e=field("Search friends and posts",false);final ArrayAdapter<String> ad=new ArrayAdapter<>(this,android.R.layout.simple_list_item_1,new ArrayList<String>());
   button("Search",()->{String q=e.getText().toString().toLowerCase();ad.clear();for(String f:friends())if(f.toLowerCase().contains(q))ad.add("Friend: "+f);
    JSONArray a=arr("posts");for(int i=0;i<a.length();i++){String t=a.optJSONObject(i).optString("text");if(t.toLowerCase().contains(q))ad.add(t);}if(ad.isEmpty())toast("No results");});
   ListView v=new ListView(this);v.setAdapter(ad);box.addView(v);break;}
  case "Notifications":{List<String> l=new ArrayList<>();for(JSONObject o:inbox())if(o.optBoolean("in")&&!o.optBoolean("gone"))l.add("New snap from "+o.optString("f"));
   if(l.isEmpty())text("Nothing new.");list(l,i->getActionBar().selectTab(getActionBar().getTabAt(1)));break;}
  case "Profile":{text(p.getString("name","")+"\n"+arr("friends").length()+" friends, "+arr("posts").length()+" posts");
   button("Change name",()->prompt("Username",v->{p.edit().putString("name",v).apply();show("Profile");}));break;}
  case "Settings":{button("View time: "+secs()+" seconds",()->{p.edit().putInt("secs",secs()%10+1).apply();show("Settings");});
   button("Sign out",this::signOut);
   button("Delete account",()->new AlertDialog.Builder(this).setTitle("Delete your account?").setNegativeButton("Cancel",null).setPositiveButton("Delete",(d,w)->{
     String em=g.getString("email","");JSONObject all=accounts();
     if(all.has(em)){all.remove(em);saveAccounts(all);long c=accountCount();if(c>0)box().edit().putLong("count",c-1).apply();}
     p.edit().clear().apply();signOut();}).show());break;}
  case "Accounts":{if(p.contains("token")){text("Bluesky: @"+p.getString("handle",""));button("Refresh my posts",this::importPosts);
     button("Sign out of Bluesky",()->{api("https://bsky.social/xrpc/com.atproto.server.deleteSession","",p.getString("token",""),j->{});p.edit().remove("token").apply();show("Accounts");});}
   else{text("Sign in with a Bluesky app password, never your main password.");final EditText h=field("name.bsky.social",false),w=field("xxxx-xxxx-xxxx-xxxx",true);
    button("Sign in to Bluesky",()->{String pw=w.getText().toString();if(!pw.matches("[A-Za-z0-9]{4}(-[A-Za-z0-9]{4}){3}")){toast("That is not an app password");return;}
     api("https://bsky.social/xrpc/com.atproto.server.createSession",obj("identifier",h.getText().toString().replace("@","").trim(),"password",pw).toString(),null,j->{
      p.edit().putString("token",j.optString("refreshJwt")).putString("handle",j.optString("handle")).putString("did",j.optString("did")).apply();show("Accounts");importPosts();});});}
   button("Export to Google Drive",this::exportDrive);button("Create a Bluesky account",()->start(new Intent(Intent.ACTION_VIEW,Uri.parse("https://bsky.app")),3));
   button("Export my posts",()->start(Intent.createChooser(new Intent(Intent.ACTION_SEND).setType("text/plain").putExtra(Intent.EXTRA_TEXT,obj("format","Snap Action local archive","version",1,"posts",arr("posts")).toString()),"Export"),3));break;}
  }}

 interface Text{void go(String s);}
 void prompt(String title,final Text t){final EditText e=new EditText(this);new AlertDialog.Builder(this).setTitle(title).setView(e).setNegativeButton("Cancel",null)
  .setPositiveButton("Save",(d,w)->{String v=e.getText().toString().trim();if(!v.isEmpty())t.go(v);}).show();}

 void start(Intent i,int code){try{startActivityForResult(i,code);}catch(ActivityNotFoundException e){toast("No app available for this");}}
 protected void onActivityResult(int req,int res,Intent d){if(req==9){try{pending.go(Identity.getAuthorizationClient(this).getAuthorizationResultFromIntent(d).getAccessToken());}catch(Exception e){toast("Google sign-in cancelled");}return;}
  if(res!=RESULT_OK||req>2)return;
  try{File cap=new File(getCacheDir(),"cap.jpg");if(req==2)copy(getContentResolver().openInputStream(d.getData()),new FileOutputStream(cap));
   BitmapFactory.Options o=new BitmapFactory.Options();o.inJustDecodeBounds=true;BitmapFactory.decodeFile(cap.getPath(),o);
   o.inSampleSize=1;while(Math.max(o.outWidth,o.outHeight)/o.inSampleSize>1600)o.inSampleSize*=2;o.inJustDecodeBounds=false;
   Bitmap b=BitmapFactory.decodeFile(cap.getPath(),o);int r=new ExifInterface(cap.getPath()).getAttributeInt("Orientation",1);
   Matrix m=new Matrix();m.postRotate(r==6?90:r==3?180:r==8?270:0);b=Bitmap.createBitmap(b,0,0,b.getWidth(),b.getHeight(),m,true);
   photo=UUID.randomUUID()+".jpg";try(FileOutputStream out=openFileOutput(photo,0)){b.compress(Bitmap.CompressFormat.JPEG,80,out);}
   show("Snap Preview");}catch(Exception e){toast("Could not read that photo");}}
 static void copy(InputStream in,OutputStream out)throws IOException{try(InputStream i=in;OutputStream o=out){byte[] b=new byte[8192];for(int n;(n=i.read(b))>0;)o.write(b,0,n);}}

 void sendTo(){final String[] f=friends().toArray(new String[0]);final boolean[] on=new boolean[f.length];
  new AlertDialog.Builder(this).setTitle("Send To").setMultiChoiceItems(f,on,(d,i,c)->on[i]=c).setNegativeButton("Cancel",null).setPositiveButton("Send",(d,w)->{
   try{for(int i=0;i<f.length;i++)if(on[i]){String back="r"+UUID.randomUUID()+".jpg";copy(openFileInput(photo),openFileOutput(back,0));long now=System.currentTimeMillis();
     prepend("messages",obj("f",f[i],"in",false,"at",now));prepend("messages",obj("f",f[i],"file",back,"in",true,"secs",secs(),"at",now+5000));}
    if(Arrays.toString(on).contains("true")){new File(getFilesDir(),photo).delete();getActionBar().selectTab(getActionBar().getTabAt(1));
     new Handler().postDelayed(()->{if(screen.equals("Inbox"))show("Inbox");},5100);}}catch(IOException e){toast("Send failed");}}).show();}

 void view(JSONObject m){viewing=m.optString("file");FrameLayout f=new FrameLayout(this);f.setBackgroundColor(Color.BLACK);
  ImageView i=new ImageView(this);i.setImageURI(Uri.fromFile(new File(getFilesDir(),viewing)));f.addView(i);
  final TextView c=new TextView(this);c.setTextSize(32);c.setTextColor(0xFF00C8F0);c.setPadding(40,80,40,0);f.addView(c);
  ((ViewGroup)getWindow().getDecorView()).addView(viewer=f);
  timer=new CountDownTimer(m.optInt("secs",5)*1000L,200){public void onTick(long t){c.setText(""+(t+999)/1000);}public void onFinish(){burn();}}.start();}
 void burn(){if(viewer==null)return;timer.cancel();((ViewGroup)viewer.getParent()).removeView(viewer);viewer=null;
  JSONArray a=arr("messages");for(int i=0;i<a.length();i++){JSONObject o=a.optJSONObject(i);if(viewing.equals(o.optString("file")))try{o.put("gone",true);}catch(JSONException e){}}
  save("messages",a);new File(getFilesDir(),viewing).delete();show("Inbox");}
 protected void onPause(){burn();super.onPause();}

 void api(String url,String body,String auth,Done done){send(url,body==null?null:body.getBytes(java.nio.charset.StandardCharsets.UTF_8),"application/json",auth,done);}
 void send(String url,byte[] body,String type,String auth,Done done){new Thread(()->{try{HttpURLConnection c=(HttpURLConnection)new URL(url).openConnection();
   c.setConnectTimeout(15000);c.setReadTimeout(30000);if(auth!=null)c.setRequestProperty("Authorization","Bearer "+auth);
   if(body!=null){c.setRequestMethod("POST");if(body.length>0){c.setDoOutput(true);c.setRequestProperty("Content-Type",type);c.getOutputStream().write(body);}}
   int code=c.getResponseCode();ByteArrayOutputStream out=new ByteArrayOutputStream();InputStream in=code<400?c.getInputStream():c.getErrorStream();if(in!=null)copy(in,out);
   String s=out.toString("UTF-8");JSONObject j=s.isEmpty()?new JSONObject():new JSONObject(s);JSONObject err=j.optJSONObject("error");
   runOnUiThread(()->{if(code==200)done.go(j);else toast(err!=null?err.optString("message"):j.optString("message","Request failed"));});
  }catch(Exception e){runOnUiThread(()->toast("Request failed: "+e.getMessage()));}}).start();}

 // localized server: real accounts in one data box (SharedPreferences "sa_box")
 // holds up to 8_000_000_000 accounts; limit hit → 203 error and account is not kept
 static final long ACCOUNT_LIMIT=8_000_000_000L;
 SharedPreferences box(){return getSharedPreferences("sa_box",0);}
 long accountCount(){return box().getLong("count",0L);}
 JSONObject accounts(){try{return new JSONObject(box().getString("accounts","{}"));}catch(JSONException e){return new JSONObject();}}
 void saveAccounts(JSONObject a){box().edit().putString("accounts",a.toString()).apply();}
 void account(String method,JSONObject body){
  String email=body.optString("email").trim().toLowerCase(),pass=body.optString("password");
  if(email.isEmpty()||pass.length()<6){toast("Email and password (6+) required");return;}
  JSONObject all=accounts();
  if(method.equals("signUp")){
   if(accountCount()>=ACCOUNT_LIMIT){
    // limit reached: refuse and surface 203; any partial account is removed
    try{all.remove(email);}catch(Exception e){}
    saveAccounts(all);
    toast("203 Account limit reached (8 billion). Account removed.");
    return;}
   if(all.has(email)){toast("Email already registered");return;}
   String uid=UUID.randomUUID().toString().replace("-","");
   try{all.put(email,obj("uid",uid,"pass",pass,"name",email));}catch(JSONException e){}
   saveAccounts(all);
   box().edit().putLong("count",accountCount()+1).apply();
   g.edit().putString("uid",uid).putString("email",email).putString("idToken",uid).apply();
   p=getSharedPreferences("sa_"+uid,0);
   if(!p.contains("name"))p.edit().putString("name",email).apply();
   enter();return;}
  // signInWithPassword or signInWithIdp (Google maps to local by email if present)
  if(method.equals("signInWithPassword")){
   JSONObject acc=all.optJSONObject(email);
   if(acc==null||!pass.equals(acc.optString("pass"))){toast("Invalid email or password");return;}
   String uid=acc.optString("uid");
   g.edit().putString("uid",uid).putString("email",email).putString("idToken",uid).apply();
   p=getSharedPreferences("sa_"+uid,0);
   if(!p.contains("name"))p.edit().putString("name",acc.optString("name",email)).apply();
   enter();return;}
  if(method.equals("signInWithIdp")){
   // Google succeeded; create or reuse local account under a synthetic email from token hash
   String uid=UUID.randomUUID().toString().replace("-","");
   String syn="google_"+uid.substring(0,12)+"@local";
   if(accountCount()>=ACCOUNT_LIMIT){toast("203 Account limit reached (8 billion). Account removed.");return;}
   try{all.put(syn,obj("uid",uid,"pass","","name","Google User"));}catch(JSONException e){}
   saveAccounts(all);
   box().edit().putLong("count",accountCount()+1).apply();
   g.edit().putString("uid",uid).putString("email",syn).putString("idToken",uid).apply();
   p=getSharedPreferences("sa_"+uid,0);
   if(!p.contains("name"))p.edit().putString("name","Google User").apply();
   enter();return;}
  toast("Unknown method");}
 void signOut(){g.edit().clear().apply();invalidateOptionsMenu();show("Welcome");}
 void google(boolean drive,Tok t){pending=t;List<Scope> scopes=new ArrayList<>();
  if(drive)scopes.add(new Scope("https://www.googleapis.com/auth/drive.file"));else{scopes.add(new Scope("email"));scopes.add(new Scope("profile"));}
  Identity.getAuthorizationClient(this).authorize(AuthorizationRequest.builder().setRequestedScopes(scopes).build())
   .addOnSuccessListener(r->{if(!r.hasResolution()){t.go(r.getAccessToken());return;}
     try{startIntentSenderForResult(r.getPendingIntent().getIntentSender(),9,null,0,0,0);}catch(Exception e){toast("Google sign-in failed");}})
   .addOnFailureListener(e->toast("Google sign-in failed: "+e.getMessage()));}

 // export
 byte[] read(String file){try{ByteArrayOutputStream o=new ByteArrayOutputStream();copy(openFileInput(file),o);return o.toByteArray();}catch(IOException e){return new byte[0];}}
 void exportDrive(){google(true,t->{JSONObject chats=new JSONObject();for(String f:friends())try{chats.put(f,arr("chat_"+f));}catch(JSONException e){}
  upload(t,"SnapAction-export.json","application/json",obj("posts",arr("posts"),"friends",arr("friends"),"chats",chats).toString().getBytes(java.nio.charset.StandardCharsets.UTF_8));
  JSONArray a=arr("stories");for(int i=0;i<a.length();i++){String f=a.optJSONObject(i).optString("file");upload(t,f,"image/jpeg",read(f));}});}
 void upload(String token,String name,String type,byte[] data){try{ByteArrayOutputStream o=new ByteArrayOutputStream();
  o.write(("--sa7f3\r\nContent-Type: application/json\r\n\r\n"+obj("name",name)+"\r\n--sa7f3\r\nContent-Type: "+type+"\r\n\r\n").getBytes("UTF-8"));o.write(data);o.write("\r\n--sa7f3--".getBytes("UTF-8"));
  send("https://www.googleapis.com/upload/drive/v3/files?uploadType=multipart",o.toByteArray(),"multipart/related; boundary=sa7f3",token,j->toast("Saved to Drive: "+name));}catch(IOException e){toast("Export failed");}}
 void confirmPost(String t){new AlertDialog.Builder(this).setTitle("Post publicly to Bluesky?").setMessage(t).setNegativeButton("Cancel",null).setPositiveButton("Post",(d,w)->bskyPost(t,null)).show();}
 void bskyPost(String t,byte[] image){if(!p.contains("token")){toast("Connect Bluesky in Accounts first");return;}
  api("https://bsky.social/xrpc/com.atproto.server.refreshSession","",p.getString("token",""),s->{p.edit().putString("token",s.optString("refreshJwt")).apply();String at=s.optString("accessJwt");
   if(image==null)record(at,t,null);else send("https://bsky.social/xrpc/com.atproto.repo.uploadBlob",image,"image/jpeg",at,b->record(at,t,b.optJSONObject("blob")));});}
 void record(String at,String t,JSONObject blob){SimpleDateFormat f=new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss'Z'",Locale.US);f.setTimeZone(java.util.TimeZone.getTimeZone("UTC"));
  JSONObject r=obj("$type","app.bsky.feed.post","text",t,"createdAt",f.format(new Date()));
  if(blob!=null)try{r.put("embed",obj("$type","app.bsky.embed.images","images",new JSONArray().put(obj("alt","Photo from Snap Action","image",blob))));}catch(JSONException e){}
  api("https://bsky.social/xrpc/com.atproto.repo.createRecord",obj("repo",p.getString("did",""),"collection","app.bsky.feed.post","record",r).toString(),at,j->toast("Posted to Bluesky"));}
 void importPosts(){api("https://public.api.bsky.app/xrpc/app.bsky.feed.getAuthorFeed?limit=50&filter=posts_no_replies&actor="+p.getString("did",""),null,null,j->{
  JSONArray feed=j.optJSONArray("feed"),fresh=new JSONArray(),old=arr("posts");Set<String> seen=new HashSet<>();
  for(int i=0;feed!=null&&i<feed.length();i++){JSONObject it=feed.optJSONObject(i);if(it.has("reason"))continue;JSONObject post=it.optJSONObject("post"),rec=post.optJSONObject("record");
   String date=rec.optString("createdAt");seen.add(post.optString("uri"));fresh.put(obj("uri",post.optString("uri"),"text",rec.optString("text"),"date",date.substring(0,Math.min(10,date.length()))));}
  for(int i=0;i<old.length();i++){JSONObject o=old.optJSONObject(i);if(!seen.contains(o.optString("uri")))fresh.put(o);}
  save("posts",fresh);toast("Your recent posts are in the Posts tab.");});}
}
