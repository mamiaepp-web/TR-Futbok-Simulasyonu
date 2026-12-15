using UnityEngine;
namespace TRFutbok {
 [RequireComponent(typeof(Rigidbody2D))]
 public class BallShooter : MonoBehaviour {
  public Goalkeeper keeper;
  public float powerMultiplier=3.2f,maxDrag=2f,shotDuration=.48f;
  Rigidbody2D body;Camera cam;Vector2 startPosition,dragStart;
  bool dragging,inFlight;float flightTimer;Vector3 targetPosition,originPosition;
  void Awake(){body=GetComponent<Rigidbody2D>();cam=Camera.main;startPosition=transform.position;body.bodyType=RigidbodyType2D.Kinematic;}
  void Update(){
   if(FutbokGameManager.Instance==null||!FutbokGameManager.Instance.CanShoot)return;
   if(cam==null)cam=Camera.main;
   if(!inFlight&&Input.GetMouseButtonDown(0)){
    Vector2 p=cam.ScreenToWorldPoint(Input.mousePosition);
    if(Vector2.Distance(p,transform.position)<.9f){dragging=true;dragStart=p;}
   }
   if(dragging&&Input.GetMouseButtonUp(0)){
    Vector2 release=cam.ScreenToWorldPoint(Input.mousePosition);
    Vector2 pull=dragStart-release;
    if(pull.magnitude<.18f)pull=Vector2.up*.65f;
    Shoot(Vector2.ClampMagnitude(pull,maxDrag));
   }
   if(inFlight){
    flightTimer+=Time.deltaTime;float t=Mathf.Clamp01(flightTimer/shotDuration);
    transform.position=Vector3.Lerp(originPosition,targetPosition,1f-Mathf.Pow(1f-t,3f));
    transform.localScale=Vector3.one*Mathf.Lerp(.72f,.28f,t);
    if(t>=1f){inFlight=false;bool goal=keeper==null||!keeper.TrySave(targetPosition);FutbokGameManager.Instance.ResolveShot(goal);}
   }
  }
  void Shoot(Vector2 pull){
   dragging=false;inFlight=true;flightTimer=0;originPosition=transform.position;
   Vector2 d=pull.normalized;float strength=Mathf.Clamp(pull.magnitude*powerMultiplier,2f,7f);
   targetPosition=new Vector3(Mathf.Clamp(d.x*2.25f,-2.25f,2.25f),Mathf.Clamp(3f+d.y*.85f+strength*.12f,2.35f,4.25f),0);
   if(keeper)keeper.React(targetPosition.x);
  }
  public void ResetBall(){dragging=false;inFlight=false;flightTimer=0;transform.position=startPosition;transform.localScale=Vector3.one*.72f;}
 }
}