using UnityEngine;
using System.Collections;

public class Dice : MonoBehaviour
{
    public DiceManager diceManager;
    public bool isSelected = false;
    public bool isRolled = false;
    public bool isScored = false;
    public int value = 0;
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private float highlightScale = 1.05f;
    [SerializeField, Range(0f, 1f)] private float highlightBlend = 0.35f; // 0=no change, 1=full highlightColor
    [SerializeField, Range(0f, 2f)] private float emissionIntensity = 0.3f; // 0 disables emission
    [Header("Move Animation")]
    [SerializeField] private float moveDuration = 0.25f;
    [SerializeField] private AnimationCurve moveEase;
    [Header("Rotation Animation")]
    [SerializeField] private float rotateDuration = 0.2f;
    [SerializeField] private AnimationCurve rotateEase;
    private Renderer rend;
    private Color baseColor;
    private Vector3 baseScale;
    private Coroutine moveRoutine;
    private Coroutine rotateRoutine;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend != null) baseColor = rend.material.color;
        baseScale = transform.localScale;
        if (moveEase == null || moveEase.length == 0)
        {
            moveEase = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        }
        if (rotateEase == null || rotateEase.length == 0)
        {
            rotateEase = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        }
    }

    public void UpdateDiceFace(int value)
    {   
        this.value = value;
        Quaternion targetRot;
        switch (value)
        {
            case 1:
                targetRot = Quaternion.Euler(-90, 0, 180);
                break;
            case 2:
                targetRot = Quaternion.Euler(0, 0, 0);
                break;
            case 3:
                targetRot = Quaternion.Euler(0, 0, 270);
                break;
            case 4:
                targetRot = Quaternion.Euler(0, 0, 90);
                break;
            case 5:
                targetRot = Quaternion.Euler(0, 0, 180);
                break;
            case 6:
                targetRot = Quaternion.Euler(90, 180, 0);
                break;
            default:
                Debug.Log("Invalid dice value: " + value);
                targetRot = transform.rotation;
                break;
        }
        SetDiceRotation(targetRot, true);
    }

    public void SetDicePosition(Vector3 position, bool animate = false)
    {
        if (!animate)
        {
            transform.position = position;
            return;
        }
        if (moveRoutine != null) StopCoroutine(moveRoutine);
        moveRoutine = StartCoroutine(MoveToPositionRoutine(position, moveDuration));
    }

    private IEnumerator MoveToPositionRoutine(Vector3 target, float duration)
    {
        Vector3 start = transform.position;
        if (duration <= 0f)
        {
            transform.position = target;
            yield break;
        }
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float e = moveEase != null ? moveEase.Evaluate(p) : p;
            transform.position = Vector3.LerpUnclamped(start, target, e);
            yield return null;
        }
        transform.position = target;
        moveRoutine = null;
    }

    private void SetDiceRotation(Quaternion target, bool animate = false)
    {
        if (!animate || rotateDuration <= 0f)
        {
            transform.rotation = target;
            return;
        }
        if (rotateRoutine != null) StopCoroutine(rotateRoutine);
        rotateRoutine = StartCoroutine(RotateToRoutine(target, rotateDuration));
    }

    private IEnumerator RotateToRoutine(Quaternion target, float duration)
    {
        Quaternion start = transform.rotation;
        if (duration <= 0f)
        {
            transform.rotation = target;
            yield break;
        }
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float e = rotateEase != null ? rotateEase.Evaluate(p) : p;
            transform.rotation = Quaternion.Slerp(start, target, e);
            yield return null;
        }
        transform.rotation = target;
        rotateRoutine = null;
    }

    public void SelectDice()
    {
        if (!isRolled) return;
        isSelected = !isSelected;
        var mat = rend != null ? rend.material : null;
        if (isSelected)
        {
            if (mat != null) mat.color = Color.Lerp(baseColor, highlightColor, highlightBlend);
            if (mat != null && mat.HasProperty("_EmissionColor"))
            {
                if (emissionIntensity > 0f)
                {
                    mat.EnableKeyword("_EMISSION");
                    var emissionCol = mat.color * emissionIntensity;
                    mat.SetColor("_EmissionColor", emissionCol);
                }
                else
                {
                    mat.SetColor("_EmissionColor", Color.black);
                    mat.DisableKeyword("_EMISSION");
                }
            }
            transform.localScale = baseScale * highlightScale;
            diceManager.SelectDice(this);
        }
        else
        {
            if (mat != null) mat.color = baseColor;
            if (mat != null && mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", Color.black);
                mat.DisableKeyword("_EMISSION");
            }
            transform.localScale = baseScale;
            diceManager.UnselectDice(this);
        }
    }

    public void ResetDice()
    {
        isScored = false;
        isSelected = false;
        isRolled = false;
        if (rend != null)
        {
            var mat = rend.material;
            mat.color = baseColor;
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", Color.black);
                mat.DisableKeyword("_EMISSION");
            }
        }
        transform.localScale = baseScale;
    }
}
