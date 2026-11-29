using System;
using System.Collections.Generic;
using UnityEngine;

public class DomeTourManager : MonoBehaviour
{
    internal sealed class TourSlide
    {
        public readonly string Title;
        public readonly string Description;
        public readonly Sprite Image;
        public readonly string ImageTitle;
        public readonly string ImageDescription;

        public TourSlide(
            string title,
            string description,
            Sprite image,
            string imageTitle = "",
            string imageDescription = "")
        {
            Title = title;
            Description = description;
            Image = image;
            ImageTitle = imageTitle;
            ImageDescription = imageDescription;
        }
    }

    private static readonly string[] ReligionTitles =
    {
        "Christians",
        "Jews",
        "Buddhists/Jains",
        "Hindus",
        "Taoists",
        "Indigenous",
        "Muslims"
    };

    private static readonly string[] ArtTitles =
    {
        "Africa",
        "Europe",
        "Asia",
        "North America",
        "South America",
        "Australia",
        "Antarctica"
    };

    [Tooltip("Location Order: Africa, Europe, Asia, North America, South America, Australia, Antarctica.")]
    [SerializeField] private Sprite[] continentSprites = new Sprite[ArtTitles.Length];

    private DomeTourPanel Panel => GetComponent<DomeTourPanel>();

    public bool SlideshowComplete => Panel != null && Panel.SlideshowComplete;

    // Existing scene buttons call these methods.
    public void DomeSlideshow() => Panel?.Open();
    public void NextSlide() => Panel?.NextSlide();
    public void PreviousSlide() => Panel?.PreviousSlide();
    public void EndTour() => Panel?.Close();

    internal List<TourSlide> BuildSlides()
    {
        var slides = new List<TourSlide>();

        DomeWall[] walls = FindObjectsOfType<DomeWall>(true);

        var religionEntries = ReadArtwork(walls, DomeWallState.Religion);
        foreach (string title in ReligionTitles)
        {
            AddSection(slides, religionEntries, DomeWallState.Religion, title, null);
        }

        var artEntries = ReadArtwork(walls, DomeWallState.Art);

        for (int index = 0; index < ArtTitles.Length; index++)
        {
            Sprite map = continentSprites != null && index < continentSprites.Length
                ? continentSprites[index]
                : null;

            AddSection(slides, artEntries, DomeWallState.Art, ArtTitles[index], map);
        }

        return slides;
    }

    private static List<DomeArtwork> ReadArtwork(DomeWall[] walls, DomeWallState state)
    {
        var entries = new List<DomeArtwork>();
        foreach (var wall in walls)
        {
            var items = wall.GetSpriteGroup(state)?.artwork;
            if (items == null) continue;
            foreach (var item in items)
                if (item?.image != null && !string.IsNullOrWhiteSpace(item.tourSection)) entries.Add(item);
        }
        return entries;
    }

    private void AddSection(
        List<TourSlide> slides,
        List<DomeArtwork> entries,
        DomeWallState state,
        string title,
        Sprite introImage)
    {
        string[] aliases = GetTitleAliases(title);
        var artwork = new List<(Sprite Sprite, string Title, string Info)>();
        var addedSprites = new HashSet<Sprite>();
        string description = string.Empty;

        foreach (var entry in entries)
        {
            if (!MatchesSection(entry.tourSection, title, aliases)) { continue; }

            if (string.IsNullOrWhiteSpace(description))
            {
                description = entry.summary?.Trim() ?? string.Empty;
            }

            if (entry.image != introImage && addedSprites.Add(entry.image))
            {
                artwork.Add((entry.image, entry.title, entry.description));
            }
        }

        if (introImage != null) { slides.Add(new TourSlide(title, description, introImage)); }

        foreach (var entry in artwork)
        {
            slides.Add(new TourSlide(title, description, entry.Sprite, entry.Title, entry.Info));
        }

        if (artwork.Count > 0) { return; }

        Debug.LogWarning(
            $"No {state} artwork matched '{title}'.",
            this);

        if (introImage == null) { slides.Add(new TourSlide(title, description, null)); }
    }

    private static bool MatchesSection(string value, string title, string[] aliases)
    {
        if (string.Equals(value, title, StringComparison.OrdinalIgnoreCase)) { return true; }

        foreach (string alias in aliases)
        {
            if (string.Equals(value, alias, StringComparison.OrdinalIgnoreCase)) { return true; }
        }

        return false;
    }

    private static string[] GetTitleAliases(string title)
    {
        switch (title)
        {
            case "Christians":
                return new[] { "Christianity", "Christian" };
            case "Jews":
                return new[] { "Judaism", "Jewish" };
            case "Buddhists/Jains":
                return new[] { "Buddhism", "Jainism", "Buddhism/Jainism", "Buddhism and Jainism", "Tibetan Buddhism" };
            case "Hindus":
                return new[] { "Hinduism", "Hindu", "Sikhism", "Hinduism/Sikhism" };
            case "Taoists":
                return new[] { "Taoism", "Daoism", "Confucianism", "Confucianism/Daoism", "Confucianism/Taoism" };
            case "Indigenous":
                return new[] { "Indigenous Religions", "Aboriginal" };
            case "Muslims":
                return new[] { "Islam", "Islamic" };
            case "North America":
                return new[] { "NorthAmerica" };
            case "South America":
                return new[] { "SouthAmerica" };
            case "Antarctica":
                return new[] { "Antartica/Polar Region" };
            default:
                return Array.Empty<string>();
        }
    }

}
