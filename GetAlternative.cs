using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using ZXing;

public class GetImageAlternative : MonoBehaviour
{
    [SerializeField]
    private ARCameraBackground arCameraBackground;

    [SerializeField]
    private RenderTexture targetRenderTexture;

    [SerializeField]
    private TextMeshProUGUI qrCodeText;

    private Texture2D cameraImageTexture;
    private IBarcodeReader reader = new BarcodeReader(); // create a barcode reader instance

    private void Update()
    {
        // Copy the AR camera background to the render texture
        Graphics.Blit(null, targetRenderTexture, arCameraBackground.material);

        // Convert the render texture into a Texture2D
        cameraImageTexture = new Texture2D(targetRenderTexture.width, targetRenderTexture.height, TextureFormat.RGBA32, false);
        Graphics.CopyTexture(targetRenderTexture, cameraImageTexture);

        // Detect and decode the barcode inside the image
        var result = reader.Decode(cameraImageTexture.GetPixels32(), cameraImageTexture.width, cameraImageTexture.height);

        // If a QR code is detected, display the result
        if (result != null)
        {
            qrCodeText.text = result.Text;
        }
    }
}
