using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterBodyController : MonoBehaviour
{
    [SerializeField] CharacterBodyDataSO characterBodyDataSO;

    [SerializeField] string[] bodyPartType;
    [SerializeField] string[] characterStates;
    [SerializeField] string[] characterDirs;

    Animator animator;
    AnimationClip animationClip;
    AnimatorOverrideController animatorOverrideController;
    GlobalHelpers.AnimationClipOverrides defaultAnimationClips;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animatorOverrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        animator.runtimeAnimatorController = animatorOverrideController;

        defaultAnimationClips = new GlobalHelpers.AnimationClipOverrides(animatorOverrideController.overridesCount);
        animatorOverrideController.GetOverrides(defaultAnimationClips);

        UpdateBodyParts();
    }

    private void UpdateBodyParts()
    {
        for (int partIndex = 0; partIndex < bodyPartType.Length; partIndex++)
        {
            string partType = bodyPartType[partIndex];
            string partId = characterBodyDataSO.characterBodyParts[partIndex].bodyPart.BodyPartID.ToString();

            for (int stateIndex = 0; stateIndex < characterStates.Length; stateIndex++)
            {
                string state = characterStates[stateIndex];
                for (int dirIndex = 0; dirIndex < characterDirs.Length; dirIndex++)
                {
                    string dir = characterDirs[dirIndex];

                    // Get players animation from player body
                    // ***NOTE: Unless Changed Here, Animation Naming Must Be: "[Type]_[Index]_[state]_[direction]" (Ex. Body_0_idle_down)
                    animationClip = Resources.Load<AnimationClip>("Player Animations/" + partType + "/" + partType + "_" + partId + "_" + state + "_" + dir);

                    // Override default animation
                    defaultAnimationClips[partType + "_" + 0 + "_" + state + "_" + dir] = animationClip;
                }
            }
        }
        animatorOverrideController.ApplyOverrides(defaultAnimationClips);
    }
}

