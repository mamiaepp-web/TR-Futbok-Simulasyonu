#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TRFutbok;

public static class FutbokSceneBuilder
{
    static readonly Color Gold = new Color(.82f,.66f,.32f);
    [MenuItem("TR Futbok/Build Prototype Scene")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets","Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var cameraGO=new GameObject("Main Camera");
        var cam=cameraGO.AddComponent<Camera>(); cam.tag="MainCamera"; cam.orthographic=true; cam.orthographicSize=5.6f; cam.backgroundColor=new Color(.035f,.043f,.05f);
        cameraGO.transform.position=new Vector3(0,0,-10);
        RectSprite("Pitch",new Vector2(0,.15f),new Vector2(7.2f,5f),new Color(.08f,.31f,.20f),0);
        RectSprite("GoalLine",new Vector2(0,2.92f),new Vector2(5.45f,.09f),Color.white,2);
        RectSprite("LeftPost",new Vector2(-2.68f,3.38f),new Vector2(.1f,1f),Color.white,2);
        RectSprite("RightPost",new Vector2(2.68f,3.38f),new Vector2(.1f,1f),Color.white,2);
        var keeper=RectSprite("Keeper",new Vector2(0,3.15f),new Vector2(.72f,.32f),Gold,5).AddComponent<Goalkeeper>();
        var ball=RectSprite("Ball",new Vector2(0,-2.65f),Vector2.one*.72f,Color.white,6);
        ball.AddComponent<Rigidbody2D>().gravityScale=0;
        var shooter=ball.AddComponent<BallShooter>(); shooter.keeper=keeper;
        var canvasGO=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=canvasGO.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1080,1920);
        var score=MakeText(canvas.transform,"SCORE","0",54,Gold,new Vector2(.5f,.92f),new Vector2(220,90));
        var shots=MakeText(canvas.transform,"SHOTS","ŞUT 1",28,Color.white,new Vector2(.5f,.865f),new Vector2(300,60));
        var status=MakeText(canvas.transform,"STATUS","ŞUTUNU HAZIRLA",34,Color.white,new Vector2(.5f,.16f),new Vector2(800,90));
        var retry=MakeButton(canvas.transform,"RETRY","TEKRAR",new Vector2(.5f,.075f)); retry.gameObject.SetActive(false);
        var manager=new GameObject("GameManager").AddComponent<FutbokGameManager>();
        manager.scoreText=score; manager.shotsText=shots; manager.statusText=status; manager.retryButton=retry; manager.shooter=shooter; manager.keeper=keeper;
        new GameObject("Commentary").AddComponent<CommentaryPlayer>();
        MakeText(canvas.transform,"TITLE","TR FUTBOK SİMÜLASYONU",32,Gold,new Vector2(.5f,.975f),new Vector2(900,60));
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/FutbokPrototype.unity"); AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("TR Futbok","Prototip sahnesi oluşturuldu.","Tamam");
    }
    static Sprite WhiteSprite()
    {
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,false); tex.SetPixels(new[]{Color.white,Color.white,Color.white,Color.white}); tex.Apply();
        return Sprite.Create(tex,new Rect(0,0,2,2),new Vector2(.5f,.5f),2);
    }
    static GameObject RectSprite(string n,Vector2 p,Vector2 s,Color c,int order)
    {
        var go=new GameObject(n); go.transform.position=p; var sr=go.AddComponent<SpriteRenderer>(); sr.sprite=WhiteSprite(); sr.color=c; sr.sortingOrder=order; go.transform.localScale=new Vector3(s.x,s.y,1); return go;
    }
    static TMP_Text MakeText(Transform parent,string n,string value,int size,Color color,Vector2 anchor,Vector2 dims)
    {
        var go=new GameObject(n,typeof(RectTransform)); go.transform.SetParent(parent,false); var rt=go.GetComponent<RectTransform>();
        rt.anchorMin=anchor; rt.anchorMax=anchor; rt.anchoredPosition=Vector2.zero; rt.sizeDelta=dims;
        var t=go.AddComponent<TextMeshProUGUI>(); t.text=value; t.fontSize=size; t.color=color; t.alignment=TextAlignmentOptions.Center; return t;
    }
    static Button MakeButton(Transform parent,string n,string label,Vector2 anchor)
    {
        var go=new GameObject(n,typeof(RectTransform),typeof(Image),typeof(Button)); go.transform.SetParent(parent,false); var rt=go.GetComponent<RectTransform>();
        rt.anchorMin=anchor; rt.anchorMax=anchor; rt.sizeDelta=new Vector2(430,115); go.GetComponent<Image>().color=Gold;
        var b=go.GetComponent<Button>(); var t=MakeText(go.transform,"LABEL",label,34,new Color(.035f,.043f,.05f),new Vector2(.5f,.5f),new Vector2(400,100)); t.fontStyle=FontStyles.Bold; return b;
    }
}
#endif