using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TMPShake : MonoBehaviour
{
    private TMP_Text textMesh;

    [SerializeField] private float shakeAmount = 2f;
    [SerializeField] private float shakeSpeed = 1f;
    [SerializeField] private Vector3 letterOffset;

    void Awake()
    {
        textMesh = GetComponent<TMP_Text>();
    }

    void LateUpdate()
    {
        textMesh.ForceMeshUpdate();

        TMP_TextInfo textInfo = textMesh.textInfo;
        float amount = shakeAmount / Mathf.Max(transform.lossyScale.x, 0.01f);

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo character = textInfo.characterInfo[i];

            if (character.isVisible)
            {
                Vector3[] vertices = textInfo.meshInfo[character.materialReferenceIndex].vertices;

                float x = Mathf.PerlinNoise(Time.unscaledTime * shakeSpeed + i, 0) * 2 - 1;
                float y = Mathf.PerlinNoise(0, Time.unscaledTime * shakeSpeed + i) * 2 - 1;

                Vector3 shake = new Vector3(x, y, 0) * amount;

                for (int j = 0; j < 4; j++)
                    vertices[character.vertexIndex + j] += shake + letterOffset;
            }
        }

        textMesh.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }
}
