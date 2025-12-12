using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;
using Spine;
public class IvyObstackeFeature : FeatureHandler
{
    [SerializeField] private SkeletonAnimation ivySkeleton;
    [SerializeField] private GameObject particle;
    [Header("Sounds")]
    [SerializeField] private AudioSource obstacleSource;
    [SerializeField] private AudioClip obstacleSound;


    private Vector3 initPos;
    private Vector3 initScale;
    private Quaternion initRot;


    private void Awake()
    {
        initPos = transform.localPosition;
        initScale = transform.localScale;
        initRot = transform.localRotation;

        ivySkeleton.AnimationState.Complete += OnEndAnimation;
    }
    public void SetInitTransform()
    {
        transform.localRotation = initRot;
        transform.localScale = initScale;
        transform.localPosition = initPos;
    }
    public void PlayAnimation()
    {
        if (ivySkeleton)
        {
            PlayObstacleSound();
            particle.SetActive(true);
            ivySkeleton.timeScale = 1.5f;
        }
    }

    private void OnEndAnimation(TrackEntry entry)
    {
        Destroy(gameObject);
    }
    private void PlayObstacleSound()
    {
        obstacleSource.Stop();
        obstacleSource.PlayOneShot(obstacleSound);
    }
}
