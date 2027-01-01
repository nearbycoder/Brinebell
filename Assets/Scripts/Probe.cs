#if UNITY_EDITOR
using System;
using UnityEngine;
namespace Brinebell
{
    public sealed partial class BrinebellGame
    {
        void Photo(string name)
        {
            var texture = new RenderTexture(960,540,24);
            eye.targetTexture = texture;
            eye.Render();
            RenderTexture.active = texture;
            var image = new Texture2D(960,540,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,960,540),0,0);
            image.Apply();
            System.IO.File.WriteAllBytes("/tmp/dive"+name+".png",image.EncodeToPNG());
            RenderTexture.active = null;
            eye.targetTexture = null;
            Destroy(image);
            Destroy(texture);
        }
        public void Probe()
        {
            string backup = PlayerPrefs.GetString(SaveKey, "");
            try
            {
                Restart();
                Photo("start");
                pilot.Swim(.1f,run.Speed,2,Vector2.up,Vector2.one,1);
                if (pilot.Speed <= 0 || eye.transform.forward.x == 0) throw new Exception("swimming");
                pilot.ResetPose();
                for (int route = 0; route < 9; route++)
                {
                    if(run.Route != route) throw new Exception("wrong route");
                    var meals = (Feast.Serving[])typeof(Feast).GetField("meals",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(feast);
                    for(int slot=0;slot<19;slot++)
                    {
                        var serving = meals[slot];
                        if (!run.Ready(serving.Kind)) throw new Exception("locked");
                        if(slot == 18)
                        {
                            var pos = serving.Body.position;
                            eye.transform.position = pos - pos.normalized*8;
                            eye.transform.LookAt(pos);
                            feast.Aim(eye.transform,run,out guide);
                            Photo(route.ToString());
                        }
                        while(serving.Hp>0)
                        {
                            if(run.Shielded)
                            {
                                feast.UpdateRing(eye.transform,run);
                                if(run.Shielded)
                                {
                                    eye.transform.position = feast.Beacon.position;
                                    if(!feast.UpdateRing(eye.transform,run)) throw new Exception("ring");
                                }
                            }
                            eye.transform.position = serving.Body.position - Vector3.forward*(serving.Radius+.2f);
                            eye.transform.rotation = Quaternion.identity;
                            target = feast.Aim(eye.transform,run,out guide);
                            if(route==0 && slot==0 && target!=serving) throw new Exception("aim");
                            target = serving;
                            serving.Distance = .35f;
                            int hp = serving.Hp;
                            Bite();
                            if (serving.Hp >= hp) throw new Exception("bite");
                            run.Tick(.15f);
                        }
                        if (!run.Valid()) throw new Exception("save "+route+"/"+slot);
                        if(slot == 8) { Open(Page.Journal); Upgrade(route%3); StartDive(); }
                    }
                    ReadSave();
                    Debug.Log("ROUTE "+route+" eaten "+run.eaten+" stars "+run.Stars);
                }
                if(page!=Page.Finish || !run.Finished || run.eaten!=171 || run.Stars!=27) throw new Exception("finale");
            }
            finally
            {
                if(backup=="") PlayerPrefs.DeleteKey(SaveKey);
                else PlayerPrefs.SetString(SaveKey,backup);
                PlayerPrefs.Save();
            }
        }
    }
}
#endif
