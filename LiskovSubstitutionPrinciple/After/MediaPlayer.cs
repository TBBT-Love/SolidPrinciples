using LiskovSubstitutionPrinciple.After;

public class MediaPlayer
{
    public void PlayAll(List<IPlayable> files)
    {
        foreach (var file in files)
        {
            file.Play(); // 100% safe for both MP3 and MP4

            // If we want to handle subtitles, we check for the capability
            if (file is ISubtitle subtitleFile)
            {
                subtitleFile.ApplySubtitle();
            }
        }
    }
}