using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BooklScript : MonoBehaviour
{
    public Sprite page0;
    public Sprite page1;
    public Sprite page2;
    public Sprite page3;
    public Sprite page4;
    public Sprite page5;
    public int pageCount;
    public GameObject toggleLeft;
    public GameObject toggleRight;
    public Image pic;

    public int currPage;
    // Start is called before the first frame update
    void Start()
    {
        pic.sprite = page0;
        currPage = 0;
        toggleLeft.SetActive(false);;
    }

    public void pageLeft()
    {
        currPage--;
        if (currPage < 1)
        {
            toggleLeft.SetActive(false);
        }
        if (currPage < pageCount - 1)
        {
            toggleRight.SetActive(true);
        }
        updatePage();
    }

    public void pageRight()
    {
        currPage++;
        if (currPage > 0)
        {
            toggleLeft.SetActive(true);;
        }
        if (currPage >= pageCount - 1)
        {
            toggleRight.SetActive(false);
        }
        updatePage();
    }

    public void updatePage()
    {
        switch (currPage)
        {
            case 0: pic.sprite = page0;
                break;
            case 1: pic.sprite = page1;
                break;
            case 2: pic.sprite = page2;
                break;
            case 3: pic.sprite = page3;
                break;
            case 4: pic.sprite = page4;
                break;
            case 5: pic.sprite = page5;
                break;
        }
    }

    // Update is called once per frame
    
}
