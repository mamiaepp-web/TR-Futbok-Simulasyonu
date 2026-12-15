using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace TRFutbok {
 public class FutbokGameManager : MonoBehaviour {
  public static FutbokGameManager Instance {get; private set;}
  public TMP_Text scoreText, shotsText, statusText;
  public Button retryButton;
  public BallShooter shooter;
  public Goalkeeper keeper;
  int goals, shots;
  bool resolved;
  public bool CanShoot => !resolved;
  void Awake(){ Instance=this; if(retryButton) retryButton.onClick.AddListener(ResetAttempt); UpdateUI(); SetStatus("ŞUTUNU HAZIRLA"); }
  public void ResolveShot(bool goal){
   if(resolved)return; resolved=true; shots++;
   if(goal){goals++;SetStatus("GOOOL! AĞLARDA!");CommentaryPlayer.PlayGoal();}
   else{SetStatus("KALECİ ÇIKARDI!");CommentaryPlayer.PlaySave();}
   UpdateUI(); if(retryButton) retryButton.gameObject.SetActive(true);
  }
  public void ResetAttempt(){
   resolved=false; if(retryButton) retryButton.gameObject.SetActive(false);
   if(shooter)shooter.ResetBall(); if(keeper)keeper.ResetKeeper(); SetStatus("ŞUTUNU HAZIRLA");
  }
  void UpdateUI(){if(scoreText)scoreText.text=goals.ToString();if(shotsText)shotsText.text=$"ŞUT {shots+1}";}
  void SetStatus(string s){if(statusText)statusText.text=s;}
 }
}