using UnityEngine;

public class Card : MonoBehaviour
{

    [SerializeField] private GameObject cardBack;
    [SerializeField] SpriteRenderer spriteRender;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetFaceVisable (bool faceVisable)
    {
    cardBack.SetActive(!faceVisable);
    }

    private void OnMouseDown()
    {
        //SetFaceVisable(true);
        Messenger<Card>.Broadcast(GameEvent.CARD_CLICKED, this);
    }

    public void SetSprite(Sprite image) {
        spriteRender.sprite = image; 
    }

    public Sprite GetSprite() { 
        return spriteRender.sprite;
    }



}

