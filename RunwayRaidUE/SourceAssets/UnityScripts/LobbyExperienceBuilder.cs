using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEditor;

public static class LobbyExperienceBuilder
{
    [MenuItem("Runway Raid/Add Lobby Music + Freeze UI")]
    public static void Build()
    {
        var venue = GameObject.Find("RunwayRaid");
        var round = venue ? venue.GetComponent<RunwayRound>() : Object.FindObjectOfType<RunwayRound>();
        var player = GameObject.Find("Player");
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/RunwayRaid/Audio/MonsterSanctuary.mp3");
        if (!round || !player || !clip)
        {
            Debug.LogError("Lobby setup needs RunwayRound, Player, and the supplied Monster Sanctuary audio asset.");
            return;
        }

        var musicObject = new GameObject("EchoingLobbyMusic");
        musicObject.transform.position = new Vector3(0, 2.2f, 5);
        var music = musicObject.AddComponent<LobbyMusicController>();
        music.round = round;
        music.lobbyTrack = clip;

        var hud = player.AddComponent<FreezeTimeRunwayUI>();
        hud.round = round;
        hud.player = player.transform;
        hud.runwayDestination = new GameObject("InstantRunwayArrival").transform;
        hud.runwayDestination.position = new Vector3(0, .55f, 4.5f);
        hud.runwayDestination.rotation = Quaternion.Euler(0, 180, 0);
    }
}
