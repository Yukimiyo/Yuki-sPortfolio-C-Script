using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;

public class ShopManager : MonoBehaviour
{
    [Header("Images")]
    public GameObject SpikiNormal;
    public GameObject SpikiSmile;

    public GameObject SpikiHoppe;
    public GameObject SpikiGenkotu;
    public GameObject SpikiKusuguri;

    public float scaleAmount = 1.12f;
    public float duration = 0.08f;

    private Vector3 originalScale;
    private Coroutine GenkotuCoroutine;
    private Coroutine HoppeCoroutine;

    [Header("Text")]
    public TextMeshProUGUI Text;
    public TextMeshProUGUI ElifeText;

    [Header("Goods")]
    public GameObject Goods;
    public GameObject GoodsCover1;
    public GameObject GoodsCover2;
    public GameObject GoodsCover3;

    [Header("GoodsImage")]
    public Image Goods1Image;
    public Image Goods2Image;
    public Image Goods3Image;
    public GameObject GoodsImage;

    [Header("Panels")]
    public GameObject Buttons;

    [Header("ShoppingData")]
    public ShoppingData PictureOne;
    public ShoppingData PictureTwo;
    public ShoppingData PictureThree;

    [Header("Sounds")]
    public AudioClip ErrorSE;
    public AudioClip ChoiceSE;
    public AudioClip BackSE;
    public AudioClip BuySE;
    public AudioClip ShopBGM;
    public AudioClip Tataki;
    public AudioClip Mopperi;
    public AudioClip KotyoKotyo;

    public LoadingData ShoppingBack;

    public float Elife = 0;
    public float NeedElife = 0;

    public CharaInteraction charaInteraction;


    private void Start()
    {
        originalScale = SpikiGenkotu.transform.localScale;

        SoundManager.Instance.PlayBGM(ShopBGM);

        SpikiNormal.SetActive(true);
        SpikiSmile.SetActive(false);

        Goods1Image.gameObject.SetActive(false);
        Goods2Image.gameObject.SetActive(false);
        Goods3Image.gameObject.SetActive(false);

        Buttons.SetActive(false);

        Goods.gameObject.SetActive(true);
        if(ShopData.IsBoughtOne)
        {
            GoodsCover1.SetActive(true);
        }
        else
        {
            GoodsCover1.SetActive(false);
        }
        if (ShopData.IsBoughtTwo)
        {
            GoodsCover2.SetActive(true);
        }
        else
        {
            GoodsCover2.SetActive(false);
        }
        if (ShopData.IsBoughtThree)
        {
            GoodsCover3.SetActive(true);
        }
        else
        {
            GoodsCover3.SetActive(false);
        }

        ElifeText.text = ResultData.itemCount.ToString();

        Elife = ResultData.itemCount;

        Text.text = "スピッキー…じゃない、ネルのお店にようこそ！";
    }

    public void PressGoods1()
    {
        GoodsImage.SetActive(true);
        Goods1Image.gameObject.SetActive(true);
        ShoppingLoader.Name = PictureOne;
        PressGoods();
    }

    public void PressGoods2()
    {
        GoodsImage.SetActive(true);
        Goods2Image.gameObject.SetActive(true);
        ShoppingLoader.Name = PictureTwo;
        PressGoods();
    }

    public void PressGoods3()
    {
        GoodsImage.SetActive (true);
        Goods3Image.gameObject.SetActive(true);
        ShoppingLoader.Name = PictureThree;
        PressGoods();
    }

    public void PressGoods()
    {
        SoundManager.Instance.PlaySE(ChoiceSE);
        NeedElife = ShoppingLoader.Name.ShoppingAmount;
        Text.text = ShoppingLoader.Name.ShoppingNameText;
        Buttons.gameObject.SetActive(true);
    }

    public void ChoiceBuy()
    {
        StartCoroutine(Buy());
    }

    public void ChoiceBack()
    {
        GoodsImage.SetActive(false);
        Goods1Image.gameObject.SetActive(false);
        Goods2Image.gameObject.SetActive(false);
        Goods3Image.gameObject.SetActive(false);

        SoundManager.Instance.PlaySE(BackSE);
        Buttons.gameObject.SetActive(false);
        Text.text = "まだまだ悩んでてもいいです！　…冷やかしはやめてくださいね？";
    }

    public void BackToTitle()
    {
        GoodsImage.SetActive(false);
        Goods1Image.gameObject.SetActive(false);
        Goods2Image.gameObject.SetActive(false);
        Goods3Image.gameObject.SetActive(false);

        SoundManager.Instance.PlaySE(BackSE);
        LoadingLoader.nextLoading = ShoppingBack;
        LoadingLoader.nextScene = "Title";
        SceneManager.LoadScene("LoadingScene");
    }

    public void GoGallery()
    {
        SoundManager.Instance.PlaySE(BackSE);
        LoadingLoader.nextLoading = ShoppingBack;
        LoadingLoader.nextScene = "Gallery";
        SceneManager.LoadScene("LoadingScene");
    }

    public void Bought()
    {
        SoundManager.Instance.PlaySE(ErrorSE);
        Text.text = "もうそれは買いましたよ？";
    }

    IEnumerator Buy()
    {
        if(Elife < NeedElife)
        {
            GoodsImage.SetActive(false);
            Goods1Image.gameObject.SetActive(false);
            Goods2Image.gameObject.SetActive(false);
            Goods3Image.gameObject.SetActive(false);

            Buttons.SetActive(false);

            SoundManager.Instance.PlaySE(ErrorSE);
            Text.text = "十分なエリーフを持ってから出直してきてください！　貧乏な教主にあげる商品はありません！";
            yield break;
        }

        GoodsImage.SetActive(false);
        Goods1Image.gameObject.SetActive(false);
        Goods2Image.gameObject.SetActive(false);
        Goods3Image.gameObject.SetActive(false);

        float M = Elife - NeedElife;
        int D = (int)NeedElife;
        ElifeText.text = M.ToString();
        Elife = Elife - NeedElife;
        ResultData.itemCount -= (int)NeedElife;

        SpikiNormal.SetActive(false);
        SpikiSmile.SetActive(true);
        Buttons.gameObject.SetActive(false);
        Cover();
        Text.text = "かしこい選択です！";
        SoundManager.Instance.PlaySE(BuySE);

        yield return new WaitForSeconds(0.5f);

        SpikiSmile.SetActive(false);
        SpikiNormal.SetActive(true);

        SpikiNormal.SetActive(false);
        SpikiSmile.SetActive(true);

        yield return new WaitForSeconds(2f);

        SpikiSmile.SetActive(false);
        SpikiNormal.SetActive(true);
    }

    void Cover()
    {
        if(ShoppingLoader.Name == PictureOne)
        {
            GoodsCover1.gameObject.SetActive(true);
            ShopData.IsBoughtOne = true;
            SaveManager.Save();
        }
        else if (ShoppingLoader.Name == PictureTwo)
        {
            GoodsCover2.gameObject.SetActive(true);
            ShopData.IsBoughtTwo = true;
            SaveManager.Save();
        }
        else if (ShoppingLoader.Name == PictureThree)
        {
            GoodsCover3.gameObject.SetActive(true);
            ShopData.IsBoughtThree = true;
            SaveManager.Save();
        }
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
        if(HoppeCoroutine  != null)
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
        charaInteraction.SpikiNaderu.SetActive(false);
        SpikiSmile.SetActive(false);
        SpikiKusuguri.SetActive(false);
        SpikiHoppe.SetActive(false);
        SpikiNormal.SetActive(false);
        SpikiGenkotu.SetActive(true);

        Text.text = "あたっ……うぇ～ん！　スピッキーの頭をたたかないでください！";

        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            SpikiGenkotu.transform.localScale = Vector3.Lerp(originalScale, originalScale * scaleAmount, p);
            yield return null;
        }

        t = 0;
        while(t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            SpikiGenkotu.transform.localScale = Vector3.Lerp(originalScale * scaleAmount, originalScale, p);
            yield return null;
        }

        SpikiGenkotu.transform.localScale = originalScale;
        yield return new WaitForSeconds(0.5f);

        SpikiGenkotu.SetActive(false);
        SpikiNormal.SetActive(true);
    }

    IEnumerator Hoppe()
    {
        SoundManager.Instance.PlaySE(Mopperi);
        charaInteraction.SpikiNaderu.SetActive(false);
        SpikiSmile.SetActive(false);
        SpikiKusuguri.SetActive(false);
        SpikiGenkotu.SetActive(false);
        SpikiNormal.SetActive(false);
        SpikiHoppe.SetActive(true);

        Text.text = "これがネルさまの受ける試練…？";

        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            SpikiHoppe.transform.localScale = Vector3.Lerp(originalScale, originalScale * scaleAmount, p);
            yield return null;
        }

        t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            SpikiHoppe.transform.localScale = Vector3.Lerp(originalScale * scaleAmount, originalScale, p);
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        SpikiHoppe.SetActive(false);
        SpikiNormal.SetActive(true);
    }

    IEnumerator Kusuguri()
    {
        SoundManager.Instance.PlaySE(KotyoKotyo);
        charaInteraction.SpikiNaderu.SetActive(false);
        SpikiSmile.SetActive(false);
        SpikiHoppe.SetActive(false);
        SpikiGenkotu.SetActive(false);
        SpikiNormal.SetActive(false);
        SpikiKusuguri.SetActive(true);

        Text.text = "ふっ…ふふっ…。（とてもくすぐったい…！）";
        yield return new WaitForSeconds(0.5f);

        SpikiKusuguri.SetActive(false);
        SpikiNormal.SetActive(true);
    }
}
