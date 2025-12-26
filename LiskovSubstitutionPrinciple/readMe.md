The Scenario: The "Broken" Media Player Imagine an interface for a Media Player.


The Problem: If your MediaPlayerManager takes a List<IMediaFile> and calls ApplySubtitle() on
all of them, the app will crash when it hits an MP3. The Mp3File is NOT a perfect substitute for
IMediaFile.

Your Task: How would you fix this?

What should stay in the base IMediaFile interface?

What new interface would you create for files that support subtitles?

How would you update Mp3File and Mp4File to reflect this?