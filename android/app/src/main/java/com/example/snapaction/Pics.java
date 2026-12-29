package com.example.snapaction;
import android.content.*; import android.database.Cursor; import android.net.Uri; import android.os.ParcelFileDescriptor; import java.io.*;
public class Pics extends ContentProvider {
 public boolean onCreate(){return true;}
 public ParcelFileDescriptor openFile(Uri u,String m) throws FileNotFoundException {
  return ParcelFileDescriptor.open(new File(getContext().getCacheDir(),"cap.jpg"), m.contains("w")
   ? ParcelFileDescriptor.MODE_READ_WRITE|ParcelFileDescriptor.MODE_CREATE|ParcelFileDescriptor.MODE_TRUNCATE : ParcelFileDescriptor.MODE_READ_ONLY);
 }
 public String getType(Uri u){return "image/jpeg";}
 public Cursor query(Uri u,String[] a,String b,String[] c,String d){return null;}
 public Uri insert(Uri u,ContentValues v){return null;}
 public int delete(Uri u,String s,String[] a){return 0;}
 public int update(Uri u,ContentValues v,String s,String[] a){return 0;}
}
