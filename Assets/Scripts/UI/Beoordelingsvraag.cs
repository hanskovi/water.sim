using System;
using System.Collections;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Google.Play.Review;
#endif

namespace WaterSim.UI
{
// Beoordelingsvraag (2026-11-22), zoals in WordCrumble en Chemistry formulas: het eigen venster van Apple of Google, dat de
// gebruiker altijd kan sluiten. Komt op het eindscherm vanaf de 2e foutloze quiz of geslaagde tekenopdracht.
// Hooguit 4 keer, minstens 45 dagen ertussen; Apple en Google kunnen hem zelf overslaan.
public class Beoordelingsvraag : MonoBehaviour
{
    private const int RondesNodig = 2;
    private const float Wacht = 1.2f;                   // eerst de uitslag rustig in beeld
    private const string SleutelRondes = "watersim_rv_rondes";

    /// <summary>Na een foutloze quizronde of een geslaagde tekenopdracht.</summary>
    public static void NaGoedeRonde()
    {
        int rondes = PlayerPrefs.GetInt(SleutelRondes, 0) + 1;
        PlayerPrefs.SetInt(SleutelRondes, rondes);
        if (rondes < RondesNodig || !Mag()) return;
        Vraag(Wacht);
    }

    private const int MaxKeer = 4, DagenTussen = 45;
    private const string SleutelKeer = "watersim_rv_keer", SleutelLaatste = "watersim_rv_laatste";

    private static bool Mag()
    {
        if (PlayerPrefs.GetInt(SleutelKeer, 0) >= MaxKeer) return false;
        long.TryParse(PlayerPrefs.GetString(SleutelLaatste, "0"), out long laatste);
        return laatste <= 0 || (DateTime.UtcNow - new DateTime(laatste, DateTimeKind.Utc)).TotalDays >= DagenTussen;
    }

    private static void Vraag(float wacht)
    {
#if !UNITY_EDITOR
        PlayerPrefs.SetInt(SleutelKeer, PlayerPrefs.GetInt(SleutelKeer, 0) + 1);            // in de editor niets vastleggen: blijft testbaar
        PlayerPrefs.SetString(SleutelLaatste, DateTime.UtcNow.Ticks.ToString());
        PlayerPrefs.Save();
#endif
        var go = new GameObject("Beoordelingsvraag");
        DontDestroyOnLoad(go);
        go.AddComponent<Beoordelingsvraag>()._wacht = wacht;
    }

    private float _wacht;

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(_wacht);
#if UNITY_EDITOR
        Debug.Log("[Beoordeling] Hier zou nu het venster van de store verschijnen.");
#elif UNITY_IOS
        UnityEngine.iOS.Device.RequestStoreReview();
#elif UNITY_ANDROID
        var manager = new ReviewManager();
        var verzoek = manager.RequestReviewFlow();
        yield return verzoek;
        if (verzoek.Error == ReviewErrorCode.NoError)
        {
            var starten = manager.LaunchReviewFlow(verzoek.GetResult());
            yield return starten;
        }
#endif
        Destroy(gameObject);
    }
}
}
