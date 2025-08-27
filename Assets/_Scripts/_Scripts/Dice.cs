using UnityEngine;

public class Dice : MonoBehaviour
{
    public DiceManager diceManager;
    public bool isSelected = false;
    public bool isRolled = false;
    public bool isScored = false;
    public int value = 0;

    public void UpdateDiceFace(int value)
    {   
        this.value = value;
        switch (value)
        {
            case 1:
                transform.rotation = Quaternion.Euler(-90, 0, 180);
                break;
            case 2:
                transform.rotation = Quaternion.Euler(0, 0, 0);
                break;
            case 3:
                transform.rotation = Quaternion.Euler(0, 0, 270);
                break;
            case 4:
                transform.rotation = Quaternion.Euler(0, 0, 90);
                break;
            case 5:
                transform.rotation = Quaternion.Euler(0, 0, 180);
                break;
            case 6:
                transform.rotation = Quaternion.Euler(90, 180, 0);
                break;
            default:
                Debug.Log("Invalid dice value: " + value);
                break;
        }
        
    }

    public void SetDicePosition(Vector3 position)
    {
        transform.position = position;
    }

    public void SelectDice()
    {
        if (!isRolled) return;
        isSelected = !isSelected;
        if (isSelected)
        {
            GetComponent<Renderer>().material.color = Color.yellow;
            diceManager.SelectDice(this);
        }
        else
        {
            GetComponent<Renderer>().material.color = Color.white;
            diceManager.UnselectDice(this);
        }
    }

    public void ResetDice()
    {
        isScored = false;
        isSelected = false;
        GetComponent<Renderer>().material.color = Color.white;
    }
}
