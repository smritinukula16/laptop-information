using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Laptop Models")]
    public GameObject laptop1;
    public GameObject laptop2;
    public GameObject laptop3;
    public GameObject laptop4;

    [Header("Buttons")]
    public Button button1;
    public Button button2;
    public Button button3;
    public Button button4;

    [Header("Text UI")]
    public TMP_Text infoText;

    void Start()
    {
        if (button1) button1.onClick.AddListener(ShowLaptop1);
        if (button2) button2.onClick.AddListener(ShowLaptop2);
        if (button3) button3.onClick.AddListener(ShowLaptop3);
        if (button4) button4.onClick.AddListener(ShowLaptop4);

        ShowLaptop1(); // default
    }

    public void ShowLaptop1()
    {
        SetOnly(laptop1);

        if (infoText)
        {
            infoText.text =
                "LAPTOP 1 - STUDENT EDITION\n\n" +
                "Processor: Intel i5 12th Gen\n" +
                "RAM: 8GB DDR4\n" +
                "Storage: 512GB SSD\n" +
                "Display: 14\" FHD\n" +
                "Battery: 6 Hours\n" +
                "Best for: Coding & Daily Use";
        }
    }

    public void ShowLaptop2()
    {
        SetOnly(laptop2);

        if (infoText)
        {
            infoText.text =
                "LAPTOP 2 - GAMING EDITION\n\n" +
                "Processor: Intel i7 13th Gen\n" +
                "RAM: 16GB DDR5\n" +
                "Storage: 1TB SSD\n" +
                "GPU: RTX 4060 8GB\n" +
                "Display: 15.6\" 144Hz\n" +
                "Best for: Gaming & Editing";
        }
    }

    public void ShowLaptop3()
    {
        SetOnly(laptop3);

        if (infoText)
        {
            infoText.text =
                "LAPTOP 3 - CREATOR PRO\n\n" +
                "Processor: AMD Ryzen 9\n" +
                "RAM: 32GB DDR5\n" +
                "Storage: 2TB NVMe SSD\n" +
                "GPU: RTX 4070\n" +
                "Display: 16\" 2K IPS\n" +
                "Best for: 3D & Video Production";
        }
    }

    public void ShowLaptop4()
    {
        SetOnly(laptop4);

        if (infoText)
        {
            infoText.text =
                "LAPTOP 4 - ULTRA BUSINESS\n\n" +
                "Processor: Intel i9 14th Gen\n" +
                "RAM: 32GB DDR5\n" +
                "Storage: 1TB SSD\n" +
                "Security: Fingerprint + Face Unlock\n" +
                "Display: 14\" 4K OLED\n" +
                "Best for: Corporate & AI Workloads";
        }
    }

    void SetOnly(GameObject activeLaptop)
    {
        if (laptop1) laptop1.SetActive(activeLaptop == laptop1);
        if (laptop2) laptop2.SetActive(activeLaptop == laptop2);
        if (laptop3) laptop3.SetActive(activeLaptop == laptop3);
        if (laptop4) laptop4.SetActive(activeLaptop == laptop4);
    }
}