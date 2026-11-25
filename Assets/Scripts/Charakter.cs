using System.Linq.Expressions;
using UnityEngine;
using Yarn.Unity;

public class Charakter : MonoBehaviour
{
   /*
    public void Awake()
    {
        //set initial facial expression and pose to defaults
        var defaultExpression = expressions[0].texture;
        faceRenderer.materials[faceMaterialIndex].mainTexture = defaultExpression;
        animator = GetComponentInChildren<Animator>();
    }

    // tell the animator to jump to state {poseName]
    [YarnCommand("pose")]
    public void SetPose(string poseName)
    {
        string stateName = "Base Layer." + poseName;
        Debug.Log($"{name} playing {stateName}");
        animator.Play(stateName, 0);
    }

    //sets character expression texture to {expressionName} texture  --> haben in unseren Projekt keine Expression nur animations/ poses
    [YarnCommand("expressions")]
    public void SetExpression(string expressionName)
    {
        //find the expression with the same name as we are looking for
        Expression expressionToUse = null;
        foreach (var expression in expressions)
        {
            if(expression.name.Equals(expressionName, System.StringComparison.InvariantCultureIgnoreCase))
            {
                expressionToUse = expression;
                break;
            }
        }

        faceRenderer.materials[faceMaterialIndex].mainTexture = expressionToUse.texture;
    }
   */
}
