using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Pages (Assign in Inspector)")]
    public List<GameObject> tutorialPages;

    private int currentPageIndex = 0;

    void Start()
    {
        // Make sure we start at page 0
        currentPageIndex = 0;
        UpdatePages();
    }

    public void NextPage()
    {
        // Only go forward if we are not on the last page
        if (currentPageIndex < tutorialPages.Count - 1)
        {
            currentPageIndex++;
            UpdatePages();
        }
    }

    public void PreviousPage()
    {
        // Only go backward if we are not on the first page
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            UpdatePages();
        }
    }

    private void UpdatePages()
    {
        // Loop through all pages and only enable the current one
        for (int i = 0; i < tutorialPages.Count; i++)
        {
            tutorialPages[i].SetActive(i == currentPageIndex);
        }
    }
}
