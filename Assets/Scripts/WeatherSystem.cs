using UnityEngine;
using System.Collections; 

public class WeatherSystem : MonoBehaviour
{
    [SerializeField] private Weather currentWeather; 
    [SerializeField] private Light lightReference; 

    private void Awake()
    {
        StartCoroutine(RandomWeather()); 
    }

    public Weather GetWeather()
    {
        return currentWeather;
    }

    public void SetWeather(Weather newWeather)
    {
        currentWeather = newWeather;

        switch (newWeather)
        {
            case Weather.Sunny: 
                {
                    lightReference.intensity = 2.96f;
                    lightReference.color = new Color(1, 0.9169981f, 0.4764151f, 0); 
                    break;
                }
            case Weather.Rainny: 
                {
                    lightReference.intensity = 1.5f;
                    lightReference.color = new Color(0.4745098f, 0.999998f, 1f, 1); 
                    break;
                }
            case Weather.Cloudy: 
                {
                    lightReference.intensity = 1.2f;
                    lightReference.color = new Color(1, 0.9169981f, 0.4764151f, 0); 
                    break;
                }
        }

        Debug.Log("Se cambio el clima a:" + currentWeather.ToString());
    }

    private IEnumerator RandomWeather()
    {
        yield return new WaitForSeconds(5f);

        int numero = Random.Range(0, 10);
        Debug.Log(numero); 

        switch (numero)
        {
            case 0:
                {
                    SetWeather(Weather.Sunny);
                    break;
                }
            case 5:
                {
                    SetWeather(Weather.Rainny);
                    break;
                }
            case 9:
                {
                    SetWeather(Weather.Cloudy);
                    break;
                }
        }

       
        StartCoroutine(RandomWeather());
    } 

    public enum Weather
    {
        Sunny,
        Rainny,
        Cloudy,
    }
}