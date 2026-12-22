using NUnit.Framework;
using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;

public class QR_Code_Test
{
    // needs [Unity Test] because it communicates with another scene and need the engine
    [UnityTest]
    public IEnumerator EuphemiaQRCodeActivatesHerQuest()
    {
        // Arrange
        var texture = LoadTestImage("EuphemiaQR_Code.jpeg");
        Color32[] colors = texture.GetPixels32();
        int width = texture.width;
        int height = texture.height;
        Assert.IsTrue(colors.Length > 0, "Das Bild hat keine Pixel!");

        var mcm = new GameObject("Scanner").AddComponent<MobileCameraManager>();
        // Waitng for ScanQRCode to scan the QR Code every 15 Frame
        while (Time.frameCount % 15 != 0) yield return null;

        // Action
        mcm.ScanQRCode(colors, width, height);

        // Assert
        Assert.IsTrue( GameState.activeQuest.Contains("EuphemiaQuest"));
        // Teardown
        GameState.ResetData();
    }

    // getting Test QR Codes 
    private static Texture2D LoadTestImage(string fileName)
    {
        string path = Path.Combine(Application.dataPath, "Tests", "TestAssets", fileName);
        var texture = new Texture2D(2, 2);
        byte[] imageBytes = File.ReadAllBytes(path);
        Assert.IsTrue(texture.LoadImage(imageBytes), "Bild konnte nicht geladen werden: " + path);
        return texture;
    }

}
