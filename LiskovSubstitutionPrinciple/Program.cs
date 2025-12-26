// See https://aka.ms/new-console-template for more information
using LiskovSubstitutionPrinciple.After;
using LiskovSubstitutionPrinciple.Before;
using System.Numerics;

//Console.WriteLine("Hello, World!");
//. LSP is about ensuring that a subclass doesn't "break" the expectations of its parent.

//The Scenario: The "Broken" Media Player Imagine an interface for a Media Player.

IPlayable mp3File = new Mp3FileAfter();
IPlayable mp4File = new Mp4FileAfter();

List<IPlayable> playList = new List<IPlayable>();
playList.Add(mp3File);
playList.Add(mp4File);

MediaPlayer mp4Player = new MediaPlayer();
mp4Player.PlayAll(playList);
Console.ReadKey();
