namespace Strategos.UI;

/// <summary>
/// A line in the menu
/// </summary>
public class UILine
{
    public string LeftContent;
    public string RightContent;
    
    /// <summary>
    /// If true, this entire line is clickable and howeverable
    /// </summary>
    public bool Clickable {get;private set;}
    
    public bool IsHover {get;set;}
    public bool IsClick {get;set;}
    
    public bool IsTitle { get; private set; }

    public UILine(string leftContent, string rightContent="", bool clickable=false, bool isTitle=false)
    {
        LeftContent = leftContent;
        RightContent = rightContent;
        Clickable = clickable;
        IsTitle = isTitle;
    }
}