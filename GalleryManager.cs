using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GalleryManager : MonoBehaviour
{
    [Header("Text")]
    public TextMeshProUGUI Text;

    [Header("GalleryButtons")]
    public GameObject Gallery;
    public GameObject Gallery1C;
    public GameObject Gallery2C;
    public GameObject Gallery3C;
    public GameObject Gallery4C;
    public GameObject Gallery5C;

    [Header("GalleryImages")]
    public Image GalleryImage1;
    public Image GalleryImage2;
    public Image GalleryImage3;
    public Image GalleryImage4;
    public Image GalleryImage5;

    [Header("GalleryPreImages")]
    public Image Gallery1Image;
    public Image Gallery2Image;
    public Image Gallery3Image;
    public Image Gallery4Image;
    public Image Gallery5Image;
    public GameObject GalleryImage;

    [Header("HowToWatch")]
    public GameObject HowOne;
    public GameObject HowTwo;
    public GameObject HowThree;
    public GameObject ZHowOne;
    public GameObject ZHowTwo;
    public GameObject ZHowThree;

    [Header("Buttons")]
    public GameObject Buttons;

    [Header("Sounds")]
    public AudioClip ErrorSE;
    public AudioClip ChoiceSE;
    public AudioClip BackSE;
    public AudioClip GalleryBGM;
    public AudioClip Tataki;
    public AudioClip Mopperi;
    public AudioClip KotyoKotyo;

    [Header("GalleryDatas")]
    public GalleryData GalleryOne;
    public GalleryData GalleryTwo;
    public GalleryData GalleryThree;
    public GalleryData GalleryFour;
    public GalleryData GalleryFive;

    [Header("ImageUI")]
    public GameObject OffUI;
    public GameObject OnUI;

    [Header("DayaSama")]
    public GameObject DayaNormal;
    public GameObject DayaHoppe;
    public GameObject DayaGenkotu;
    public GameObject DayaKusuguri;

    [Header("ZissekiKakushi")]
    public GameObject Zisseki1Pre;
    public GameObject Zisseki2Pre;
    public GameObject Zisseki3Pre;

    [Header("Zissekis")]
    public GameObject Zisseki1Button;
    public GameObject Zisseki2Button;
    public GameObject Zisseki3Button;
    public GameObject OmakeButton;

    [Header("ZissekiImages")]
    public GameObject Zisseki1Image;
    public GameObject Zisseki2Image;   
    public GameObject Zisseki3Image;
    public GameObject OmakeImage;

    public GameObject ZissekiPanel;

    public float scaleAmount = 1.12f;
    public float duration = 0.08f;

    private Vector3 originalScale;
    private Coroutine GenkotuCoroutine;
    private Coroutine HoppeCoroutine;

    public LoadingData ToTitleFromGallery;

    public DayaInteraction dayaInteraction;


    private void Start()
    {
        originalScale = DayaGenkotu.transform.localScale;

        DayaNormal.SetActive(true);
        DayaHoppe.SetActive(false);
        DayaGenkotu.SetActive(false);
        DayaKusuguri.SetActive(false);

        Gallery1Image.gameObject.SetActive(false);
        Gallery2Image.gameObject.SetActive(false);
        Gallery3Image.gameObject.SetActive(false);
        Gallery4Image.gameObject.SetActive(false);
        Gallery5Image.gameObject.SetActive(false);
        GalleryImage.SetActive(false);

        Zisseki1Image.SetActive(false);
        Zisseki2Image.SetActive(false);
        Zisseki3Image.SetActive(false);
        OmakeImage.SetActive(false);
        ZissekiPanel.SetActive(false);

        HowOne.gameObject.SetActive(false);
        HowTwo.gameObject.SetActive(false);
        HowThree.gameObject.SetActive(false);

        ZHowOne.gameObject.SetActive(false);
        ZHowTwo.gameObject.SetActive (false);
        ZHowThree.gameObject.SetActive (false);

        SoundManager.Instance.PlayBGM(GalleryBGM);

        Gallery.SetActive(true);

        Buttons.SetActive(false);

        if(ShopData.IsBoughtOne)
        {
            Gallery1C.SetActive(false);
        }
        else
        {
            Gallery1C.SetActive(true);
        }

        if(ShopData.IsBoughtTwo)
        {
            Gallery2C.SetActive(false);
        }
        else
        {
            Gallery2C.SetActive(true);
        }

        if(ShopData.IsBoughtThree)
        {
            Gallery3C.SetActive(false);
        }
        else
        {
            Gallery3C.SetActive(true);
        }

        if(GameData.Stage1Clear)
        {
            Gallery4C.SetActive(false);
        }
        else
        {
            Gallery4C.SetActive(true);
        }

        if (GameData.IsComplete)
        {
            Gallery5C.SetActive(false);
        }
        else
        {
            Gallery5C.SetActive(true);
        }

        if(ScenarioManager.IsChoiceCake)
        {
            Zisseki1Pre.SetActive(false);
        }
        else
        {
            Zisseki1Pre.SetActive(true);
        }

        if(ScenarioManager.IsChoiceYokan)
        {
            Zisseki2Pre.SetActive(false);
        }
        else
        {
            Zisseki2Pre.SetActive(true);
        }

        if(ScenarioManager.IsChoiceCandy)
        {
            Zisseki3Pre.SetActive(false);
        }
        else
        {
            Zisseki3Pre.SetActive(true);
        }

        GalleryImage1.gameObject.SetActive(false);
        GalleryImage2.gameObject.SetActive(false);
        GalleryImage3.gameObject.SetActive(false);
        GalleryImage4.gameObject.SetActive(false);
        GalleryImage5.gameObject.SetActive(false);

        OffUI.SetActive(false);
        OnUI.SetActive(false);

        Text.text = "ようこそ、教主。　何を見ていくの？";
    }

    public void NotBought()
    {
        SoundManager.Instance.PlaySE(ErrorSE);
        Text.text = "教主、それはまだ見れないみたい。";
        StartCoroutine(SeeHowOne());
    }

    public void NotBought2()
    {
        SoundManager.Instance.PlaySE(ErrorSE);
        Text.text = "教主、それはまだ見れないみたい。";
        StartCoroutine(SeeHowTwo());
    }

    public void NotBought3()
    {
        SoundManager.Instance.PlaySE(ErrorSE);
        Text.text = "教主、それはまだ見れないみたい。";
        StartCoroutine(SeeHowThree());
    }

    IEnumerator SeeHowOne()
    {
        HowTwo.gameObject.SetActive(false);
        HowThree.gameObject.SetActive(false);
        HowOne.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        HowOne.gameObject.SetActive(false);
    }

    IEnumerator SeeHowTwo()
    {
        HowOne.gameObject.SetActive(false);
        HowThree.gameObject.SetActive(false);
        HowTwo.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        HowTwo.gameObject.SetActive(false);
    }

    IEnumerator SeeHowThree()
    {
        HowOne.gameObject.SetActive(false);
        HowTwo.gameObject.SetActive(false);
        HowThree.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        HowThree.gameObject.SetActive(false);
    }

    public void BackToTitle()
    {
        SoundManager.Instance.PlaySE(BackSE);
        LoadingLoader.nextLoading = ToTitleFromGallery;
        LoadingLoader.nextScene = "Title";
        SceneManager.LoadScene("LoadingScene");
    }

    public void PressGalleryOne()
    {
        GalleryImage.SetActive(true);
        Gallery1Image.gameObject.SetActive(true);

        SoundManager.Instance.PlaySE(ChoiceSE);
        GalleryLoader.GalleryName = GalleryOne;
        PressGallery();
    }

    public void PressGalleryTwo()
    {
        GalleryImage.SetActive(true);
        Gallery2Image.gameObject.SetActive(true);

        SoundManager.Instance.PlaySE(ChoiceSE);
        GalleryLoader.GalleryName = GalleryTwo;
        PressGallery();
    }

    public void PressGalleryThree()
    {
        GalleryImage.SetActive(true);
        Gallery3Image.gameObject.SetActive(true);

        SoundManager.Instance.PlaySE(ChoiceSE);
        GalleryLoader.GalleryName = GalleryThree;
        PressGallery();
    }

    public void GoShop()
    {
        SoundManager.Instance.PlaySE(BackSE);
        LoadingLoader.nextLoading = ToTitleFromGallery;
        LoadingLoader.nextScene = "Shop";
        SceneManager.LoadScene("LoadingScene");
    }

    public void PressGalleryFour()
    {
        GalleryImage.SetActive(true);
        Gallery4Image.gameObject.SetActive(true);

        SoundManager.Instance.PlaySE(ChoiceSE);
        GalleryLoader.GalleryName = GalleryFour;
        PressGallery();
    }

    public void PressGalleryFive()
    {
        GalleryImage.SetActive(true);
        Gallery5Image.gameObject.SetActive(true);

        SoundManager.Instance.PlaySE(ChoiceSE);
        GalleryLoader.GalleryName= GalleryFive;
        PressGallery();
    }

    void PressGallery()
    {
        Text.text = GalleryLoader.GalleryName.GalleryText;
        Buttons.SetActive(true);
    }

    public void Open()
    {
        Gallery1Image.gameObject.SetActive(false);
        Gallery2Image.gameObject.SetActive(false);
        Gallery3Image.gameObject.SetActive(false);
        Gallery4Image.gameObject.SetActive(false);
        Gallery5Image.gameObject.SetActive(false);
        GalleryImage.SetActive(false);

        SoundManager.Instance.PlaySE(ChoiceSE);
        OpenImage();
        Buttons.SetActive(false);
    }

    public void Close()
    {
        Gallery1Image.gameObject.SetActive(false);
        Gallery2Image.gameObject.SetActive(false);
        Gallery3Image.gameObject.SetActive(false);
        Gallery4Image.gameObject.SetActive(false);
        Gallery5Image.gameObject.SetActive(false);
        GalleryImage.SetActive(false);

        Text.text = "焦らなくてもいいわ。どうかゆっくりしていって。";
        SoundManager.Instance.PlaySE(BackSE);
        Buttons.SetActive(false);
    }

    void OpenImage()
    {
        if(GalleryLoader.GalleryName == GalleryOne)
        {
            GalleryImage1.gameObject.SetActive(true);
            OffUI.SetActive(true);
        }
        else if(GalleryLoader.GalleryName == GalleryTwo)
        {
            GalleryImage2.gameObject.SetActive(true);
            OffUI.SetActive(true);
        }
        else if(GalleryLoader.GalleryName == GalleryThree)
        {
            GalleryImage3.gameObject.SetActive(true);
            OffUI.SetActive(true);
        }
        else if(GalleryLoader.GalleryName == GalleryFour)
        {
            GalleryImage4.gameObject.SetActive(true);
            OffUI.SetActive(true);
        }
        else if(GalleryLoader.GalleryName == GalleryFive)
        {
            GalleryImage5.gameObject.SetActive(true);
            OffUI.SetActive(true);
        }
    }

    public void CloseImage()
    {
        if (GalleryLoader.GalleryName == GalleryOne)
        {
            SoundManager.Instance.PlaySE(BackSE);
            GalleryImage1.gameObject.SetActive(false);
            OffUI.SetActive(false);
        }
        else if (GalleryLoader.GalleryName == GalleryTwo)
        {
            SoundManager.Instance.PlaySE(BackSE);
            GalleryImage2.gameObject.SetActive(false);
            OffUI.SetActive(false);
        }
        else if (GalleryLoader.GalleryName == GalleryThree)
        {
            SoundManager.Instance.PlaySE(BackSE);
            GalleryImage3.gameObject.SetActive(false);
            OffUI.SetActive(false);
        }
        else if (GalleryLoader.GalleryName == GalleryFour)
        {
            SoundManager.Instance.PlaySE(BackSE);
            GalleryImage4.gameObject.SetActive(false);
            OffUI.SetActive(false);
        }
        else if(GalleryLoader.GalleryName == GalleryFive)
        {
            SoundManager.Instance.PlaySE(BackSE);
            GalleryImage5.gameObject.SetActive(false);
            OffUI.SetActive(false);
        }
    }

    public void UIOff()
    {
        SoundManager.Instance.PlaySE(ChoiceSE);
        OffUI.SetActive(false);
        OnUI.SetActive(true);
    }

    public void UIOn()
    {
        SoundManager.Instance.PlaySE(ChoiceSE);
        OnUI.SetActive(false);
        OffUI.SetActive(true);
    }

    public void OpenZissekiPanel()
    {
        SoundManager.Instance.PlaySE(ChoiceSE);
        ZissekiPanel.SetActive(true);
    }

    public void CloseZissekiPanel()
    {
        SoundManager.Instance.PlaySE(BackSE);
        ZissekiPanel.SetActive(false);
    }

    public void DidntIt1()
    {
        SoundManager.Instance.PlaySE(ErrorSE);
        StartCoroutine(ZSeeHowOne());
    }

    public void DidntIt2()
    {
        SoundManager.Instance.PlaySE(ErrorSE);
        StartCoroutine(ZSeeHowTwo());
    }

    public void DidntIt3()
    {
        SoundManager.Instance.PlaySE(ErrorSE);
        StartCoroutine(ZSeeHowThree());
    }

    IEnumerator ZSeeHowOne()
    {
        ZHowTwo.SetActive(false);
        ZHowThree.SetActive(false);
        ZHowOne.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        ZHowOne.SetActive(false);
    }

    IEnumerator ZSeeHowTwo()
    {
        ZHowTwo.SetActive(true);
        ZHowThree.SetActive(false);
        ZHowOne.SetActive(false);

        yield return new WaitForSeconds(1.5f);

        ZHowTwo.SetActive(false);
    }

    IEnumerator ZSeeHowThree()
    {
        ZHowTwo.SetActive(false);
        ZHowThree.SetActive(true);
        ZHowOne.SetActive(false);

        yield return new WaitForSeconds(1.5f);

        ZHowThree.SetActive(false);
    }

    public void OpenZisseki1()
    {
        SoundManager.Instance.PlaySE(ChoiceSE);
        Zisseki1Image.SetActive(true);
    }

    public void OpenZisseki2()
    {
        SoundManager.Instance.PlaySE(ChoiceSE);
        Zisseki2Image.SetActive(true);
    }

    public void OpenZisseki3()
    {
        SoundManager.Instance.PlaySE(ChoiceSE);
        Zisseki3Image.SetActive(true);
    }

    public void OpenOmake()
    {
        SoundManager.Instance.PlaySE(ChoiceSE);
        OmakeImage.SetActive(true);
    }

    public void CloseZisseki1()
    {
        SoundManager.Instance.PlaySE(BackSE);
        Zisseki1Image.SetActive(false);
    }

    public void CloseZisseki2()
    {
        SoundManager.Instance.PlaySE(BackSE);
        Zisseki2Image.SetActive(false);
    }

    public void CloseZisseki3()
    {
        SoundManager.Instance.PlaySE(BackSE);
        Zisseki3Image.SetActive(false);
    }

    public void CloseOmake()
    {
        SoundManager.Instance.PlaySE(BackSE);
        OmakeImage.SetActive(false);
    }

    public void Hureai1()
    {
        if (GenkotuCoroutine != null)
        {
            StopCoroutine(GenkotuCoroutine);
        }

        GenkotuCoroutine = StartCoroutine(Genkotu());
    }

    public void Hureai2()
    {
        if (HoppeCoroutine != null)
        {
            StopCoroutine(HoppeCoroutine);
        }

        HoppeCoroutine = StartCoroutine(Hoppe());
    }

    public void Hureai3()
    {
        StartCoroutine(Kusuguri());
    }

    IEnumerator Genkotu()
    {
        SoundManager.Instance.PlaySE(Tataki);
        dayaInteraction.DayaNaderu.SetActive(false);
        DayaNormal.SetActive(false);
        DayaHoppe.SetActive(false);
        DayaKusuguri.SetActive(false);
        DayaGenkotu.SetActive(true);

        Text.text = "一体どうしてこんなことを…。";

        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            DayaGenkotu.transform.localScale = Vector3.Lerp(originalScale, originalScale * scaleAmount, p);
            yield return null;
        }

        t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            DayaGenkotu.transform.localScale = Vector3.Lerp(originalScale * scaleAmount, originalScale, p);
            yield return null;
        }

        DayaGenkotu.transform.localScale = originalScale;
        yield return new WaitForSeconds(0.5f);

        DayaGenkotu.SetActive(false);
        DayaNormal.SetActive(true);
    }

    IEnumerator Hoppe()
    {
        SoundManager.Instance.PlaySE(Mopperi);
        dayaInteraction.DayaNaderu.SetActive(false);
        DayaKusuguri.SetActive(false);
        DayaGenkotu.SetActive(false);
        DayaNormal.SetActive(false);
        DayaHoppe.SetActive(true);

        Text.text = "き…気安く触れないでくださいまし…！";

        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            DayaHoppe.transform.localScale = Vector3.Lerp(originalScale, originalScale * scaleAmount, p);
            yield return null;
        }

        t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            DayaHoppe.transform.localScale = Vector3.Lerp(originalScale * scaleAmount, originalScale, p);
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        DayaHoppe.SetActive(false);
        DayaNormal.SetActive(true);
    }

    IEnumerator Kusuguri()
    {
        SoundManager.Instance.PlaySE(KotyoKotyo);
        dayaInteraction.DayaNaderu.SetActive(false);
        DayaHoppe.SetActive(false);
        DayaGenkotu.SetActive(false);
        DayaNormal.SetActive(false);
        DayaKusuguri.SetActive(true);

        Text.text = "くっ…ふふっ…。（とてもくすぐったいわ…！）";
        yield return new WaitForSeconds(0.5f);

        DayaKusuguri.SetActive(false);
        DayaNormal.SetActive(true);
    }
}
