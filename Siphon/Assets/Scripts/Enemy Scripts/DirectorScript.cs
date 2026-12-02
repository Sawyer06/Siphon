using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DirectorScript : MonoBehaviour
{
    private float alertLevel;
    private float maxAlertLevel;
    private float timeUntilAlertReduction; //every x seconds, alertLevel is reduced a little
    private float maxTimeUntilAlertReduction;
    private bool treasureIsSafe;
    private List<EnforcerAI> enforcersInUse;
    private List<GruntAI> gruntsInUse;

    public EnforcerAI findNearestEnforcer(Vector3 currentLocation)
    {
        EnforcerAI[] allEnforcers = FindObjectsByType<EnforcerAI>(FindObjectsSortMode.None);

        EnforcerAI closestEnforcerScript = null;
        float closestDistance = 99999;

        //go through all enforcers, find which is closest
        for (int i = 0; i < allEnforcers.Length; i++)
        {
            EnforcerAI thisEnforcerScript = allEnforcers[i];
            GameObject enforcer = thisEnforcerScript.GameObject();

            float dist = Vector3.Distance(enforcer.transform.position, currentLocation);

            if (dist < closestDistance)
            {
                if (!this.enforcersInUse.Contains(thisEnforcerScript))
                {
                    closestDistance = dist;
                    closestEnforcerScript = thisEnforcerScript;
                }
                
            }
        }
        if (closestEnforcerScript != null)
        {
            return closestEnforcerScript;
        }
        else
        {
            return null;
        }
        
    }

    public List<EnforcerAI> findListOfNearestEnforcers(Vector3 currentLocation, int howManyEnforcersToFind)
    {
        EnforcerAI[] allEnforcers = FindObjectsByType<EnforcerAI>(FindObjectsSortMode.None);
        List<EnforcerAI> nearestEnforcers = new List<EnforcerAI>();

        

        //go through all enforcers, find which is closest
        for (int x = 0; x < howManyEnforcersToFind; x++)
        {
            EnforcerAI closestEnforcerScript = null;
            float closestDistance = 99999;

            for (int i = 0; i < allEnforcers.Length; i++)
            {
                EnforcerAI thisEnforcerScript = allEnforcers[i];
                GameObject enforcer = thisEnforcerScript.GameObject();

                float dist = Vector3.Distance(enforcer.transform.position, currentLocation);

                if (dist < closestDistance)
                {
                    if (!nearestEnforcers.Contains(thisEnforcerScript))
                    {
                        closestDistance = dist;
                        closestEnforcerScript = thisEnforcerScript;
                    }

                }
            }
            nearestEnforcers.Add(closestEnforcerScript);
        }
        

        return nearestEnforcers;
    }

    public void alertNearestEnforcer(Vector3 playerLocation)
    {
        EnforcerAI closestEnforcerScript = this.findNearestEnforcer(playerLocation);

        //send message to enforcer
        if (closestEnforcerScript != null)
        {
            //////////////////////////////////

            closestEnforcerScript.InvestigateLocation(playerLocation, this.alertLevel);
            this.enforcersInUse.Add(closestEnforcerScript);

            /////////////////////////////////
        }
        else
        {
            UnityEngine.Debug.Log("DirectorScript -> alertNearestEnforcer . . . no enforcer found");
            
        }
    }

    //public void alertSpecificEnforcer(Vector3 goToThisPosition, EnforcerAI thisEnforcer)
    //{
    //    thisEnforcer.InvestigateLocation(goToThisPosition, this.alertLevel);
    //}

    public void alertNearestGrunt(Vector3 playerLocation)
    {
        GruntAI[] allGrunts = FindObjectsByType<GruntAI>(FindObjectsSortMode.None);

        GruntAI closestGruntScript = null;
        float closestDistance = 99999;

        //go through all enforcers, find which is closest
        for (int i = 0; i < allGrunts.Length; i++)
        {
            GruntAI thisGruntScript = allGrunts[i];
            GameObject gruntObject = thisGruntScript.GameObject();

            float dist = Vector3.Distance(gruntObject.transform.position, playerLocation);

            if (dist < closestDistance)
            {
                closestDistance = dist;
                closestGruntScript = thisGruntScript;
            }
        }

        //send message to enforcer
        if (closestGruntScript != null)
        {
            //////////////////////////////////

            closestGruntScript.ScoutArea(playerLocation);
            this.gruntsInUse.Add(closestGruntScript);

            /////////////////////////////////
        }
    }

    public void cameraSpottedPlayer(Vector3 playerLocation)
    {
        UnityEngine.Debug.Log("SEEN BY DIRECTOR");

        alertNearestEnforcer(playerLocation);
        //alertNearestGrunt(playerLocation);

        float alertLevelIncrease = 1.0f;

        this.increaseAlertLevel(alertLevelIncrease);
        
    }

    public void enforcerReportsFailedChase(Vector3 playerLastLocation, EnforcerAI thisEnforcer)
    {
        //Removed thisEnforcer.ReturnToPost(). Opted for a search timer for the enforcer to manage.

        //loop through all enforcers, make sure no one is still chasing
        EnforcerAI[] allEnforcers = FindObjectsByType<EnforcerAI>(FindObjectsSortMode.None);
        bool isAnyoneChasing = false;
        for (int i = 0; i < allEnforcers.Length; i++)
        {
            if (allEnforcers[i].isChase == true)
            {
                isAnyoneChasing = true;
            }
        }
        //if no one is chasing, player got away
        if (!isAnyoneChasing)
        {
            //this.playerChaseInProgress = false;

            GruntAI[] allGrunts = FindObjectsByType<GruntAI>(FindObjectsSortMode.None);
            for (int i = 0; i < allGrunts.Length; i++)
            {
                //tell all grunts to go back to post
                /////DO STUFF HERE
            }
        }
    }

    public void ReleaseEnforcer(EnforcerAI thisEnforcer)
    {
        if (this.enforcersInUse.Contains(thisEnforcer))
        {
            this.enforcersInUse.Remove(thisEnforcer);
        }
    }

    public void enforcerReportsChaseHasStarted(Vector3 playerLastLocation, EnforcerAI thisEnforcer)
    {
        if (thisEnforcer != null && !this.enforcersInUse.Contains(thisEnforcer))
        {
            this.enforcersInUse.Add(thisEnforcer);
        }
        
        increaseAlertLevel(2.0f);
    }

    public void treasureHasBeenGrabbed(Vector3 treasurePosition)
    {
        this.treasureIsSafe = false;
        this.alertLevel = this.maxAlertLevel;

        //get x nearest enforcers to area
        int howManyEnforcersToSend = 3;
        List<EnforcerAI> nearestEnforcers = this.findListOfNearestEnforcers(treasurePosition, howManyEnforcersToSend);

        for (int i = 0; i < nearestEnforcers.Count; i++)
        {
            if (nearestEnforcers[i] != null)
            {
                nearestEnforcers[i].InvestigateLocation(treasurePosition, this.alertLevel);
                this.enforcersInUse.Add(nearestEnforcers[i]);
            }
            else
            {
                UnityEngine.Debug.Log("DirectorScript->treasureHasBeenGrabbed . . . nearestEnforcers i=" + i + " is null");
                break;
            }
            
        }
    }

    public void increaseAlertLevel(float thisAmount)
    {
        if ( (this.alertLevel + thisAmount) <= this.maxAlertLevel )
        {
            this.alertLevel += thisAmount;
        }
        else
        {
            this.alertLevel = this.maxAlertLevel;
        }

        EnforcerAI[] allEnforcers = FindObjectsByType<EnforcerAI>(FindObjectsSortMode.None);
        for (int i = 0; i < allEnforcers.Length; i++)
        {
            allEnforcers[i].UpdateAlertLevel(this.alertLevel);
        }
    }

    void Start()
    {
        this.alertLevel = 0.0f;
        this.maxAlertLevel = 10f;

        this.maxTimeUntilAlertReduction = 5.0f; 
        this.timeUntilAlertReduction = 0.0f;
        
        this.treasureIsSafe = true;

        this.enforcersInUse = new List<EnforcerAI>();
    }

    // Update is called once per frame
    void Update()
    {
        //as time passes, alert level reduces
        //
        if (this.timeUntilAlertReduction > 0.0)
        {
            this.timeUntilAlertReduction -= Time.deltaTime;
        }
        else //time limit reached, reduce level
        {
            this.timeUntilAlertReduction = this.maxTimeUntilAlertReduction;

            float reduceAlertByThisMuch = 1.0f;
            if (this.alertLevel - reduceAlertByThisMuch >= 0.0f)
            {
                this.alertLevel -= reduceAlertByThisMuch;
                //UnityEngine.Debug.Log("CURRENT ALERT LEVEL: " + this.alertLevel);

                EnforcerAI[] allEnforcers = FindObjectsByType<EnforcerAI>(FindObjectsSortMode.None);
                for (int i = 0; i < allEnforcers.Length; i++)
                {
                    allEnforcers[i].UpdateAlertLevel(this.alertLevel);
                }
            }
            else
            {
                this.alertLevel = 0.0f;
            }
        }


    }
}
