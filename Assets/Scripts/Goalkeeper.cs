using UnityEngine;
namespace TRFutbok {
 public class Goalkeeper : MonoBehaviour {
  public float saveReach = 0.82f;
  public float reactionAccuracy = 0.78f;
  float homeX, predictedX;
  bool reacted;
  void Awake(){ homeX = transform.position.x; }
  public void React(float targetX){
   predictedX = Mathf.Clamp(targetX + Random.Range(-1.25f,1.25f)*(1f-reactionAccuracy),-2.05f,2.05f);
   reacted = true;
  }
  public bool TrySave(Vector3 shot){
   bool saved = reacted && Mathf.Abs(shot.x-predictedX) < saveReach + Random.Range(-0.2f,0.2f);
   transform.position = new Vector3(predictedX,transform.position.y,transform.position.z);
   return saved;
  }
  public void ResetKeeper(){ transform.position = new Vector3(homeX,transform.position.y,transform.position.z); reacted=false; }
 }
}