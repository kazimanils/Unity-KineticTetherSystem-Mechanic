using UnityEngine;

public class TetherGun : MonoBehaviour
{
    [Header("Referanslar")]
    public Camera playerCamera;
    public LineRenderer tetherVisuals;

    [Header("Halat Ayarlarý")]
    public float maxRange = 100f;
    public float springForce = 50f; // Halatýn çekme gücü (Yay sertliði)
    public float damper = 5f;       // Yaylanmayý sönümleme (Sallantýyý durdurma)

    // Hafýzada tutulacak deðiþkenler
    private Rigidbody firstTargetRB; // Ýlk vurulan obje
    private Vector3 attachPoint1;    // Ýlk objeye vurulan tam nokta
    private GameObject secondTarget; // Ýkinci vurulan obje (Dinamik veya statik duvar olabilir)
    private Vector3 attachPoint2;    // Ýkinci vurulan tam nokta

    private SpringJoint currentJoint; // Oluþturduðumuz fiziksel bað
    private bool isTethered = false;

    void Update()
    {
        HandleInput();
        UpdateTetherVisuals();
    }

    private void HandleInput()
    {
        // Sað týk: Halatý iptal et / kopar
        if (Input.GetMouseButtonDown(1))
        {
            BreakTether();
            return;
        }

        // Sol týk: Baðlantý kur
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, maxRange))
            {
                // Eðer henüz ilk objeyi seçmediysek:
                if (firstTargetRB == null)
                {
                    // Sadece Rigidbody'si olan (hareket edebilen) objelere halat atabiliriz
                    Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        firstTargetRB = rb;
                        attachPoint1 = hit.point;

                        // Oyuncuya halatýn ilk ucunun takýldýðýný göstermek için lazeri aç
                        tetherVisuals.enabled = true;
                    }
                }
                // Eðer ilk obje seçiliyse ve ikinciye týklýyorsak:
                else if (!isTethered)
                {
                    secondTarget = hit.collider.gameObject;
                    attachPoint2 = hit.point;

                    CreatePhysicsTether(hit);
                }
            }
        }
    }

    private void CreatePhysicsTether(RaycastHit secondHit)
    {
        // 1. Ýlk objeye bir Yay (SpringJoint) ekle
        currentJoint = firstTargetRB.gameObject.AddComponent<SpringJoint>();

        // 2. Yay ayarlarýný yap (Sertlik ve sallantý)
        currentJoint.spring = springForce;
        currentJoint.damper = damper;

        // DÜZELTÝLMÝÞ KISIM: 3D Objeler için aradaki mesafeyi ayarlama
        currentJoint.maxDistance = 1.5f;
        currentJoint.minDistance = 1.5f; // SIFIR YERÝNE 1.5 YAPTIK (Kutular dýþarýdan tokuþsun diye)
        currentJoint.tolerance = 0.1f; // Esneme payý býrakma ki anýnda yapýþsýnlar

        // ÇIPAYI MERKEZE ALMA AYARLARI (Kutularýn yerinde çakýlý kalmasýný çözen kýsým)
        currentJoint.autoConfigureConnectedAnchor = false;
        currentJoint.anchor = Vector3.zero; // Yayý ilk kutunun tam merkezine baðla

        // 3. Yayýn baðlantý noktalarýný ayarla
        Rigidbody secondRB = secondTarget.GetComponent<Rigidbody>();
        if (secondRB != null)
        {
            currentJoint.connectedBody = secondRB;
            currentJoint.connectedAnchor = Vector3.zero; // Yayý ikinci kutunun tam merkezine baðla

            // Yerdeki sürtünmeyi kýrmak için ikisini de hafifçe havaya zýplat
            firstTargetRB.AddForce(Vector3.up * 5f, ForceMode.Impulse);
            secondRB.AddForce(Vector3.up * 5f, ForceMode.Impulse);
        }
        else
        {
            // Eðer ikinci obje bir duvarsa (Rigidbody yoksa), yayý o noktadaki boþluða çivile
            currentJoint.connectedAnchor = attachPoint2;

            // Sadece ilk kutuyu duvara doðru uçmasý için havaya zýplat
            firstTargetRB.AddForce(Vector3.up * 5f, ForceMode.Impulse);
        }

        // Baðlantý kurulduðunu onayla
        isTethered = true;
    }

    private void UpdateTetherVisuals()
    {
        if (!tetherVisuals.enabled) return;

        // EÐER SADECE ÝLK OBJE SEÇÝLÝYSE: Halat silahtan objeye gitsin
        if (firstTargetRB != null && !isTethered)
        {
            tetherVisuals.SetPosition(0, transform.position); // Silahtan çýk
            tetherVisuals.SetPosition(1, firstTargetRB.position); // Ýlk objeye git
        }
        // EÐER ÝKÝ OBJE BÝRBÝRÝNE BAÐLANDIYSA: Halat iki obje arasýnda kalsýn (Oyuncudan kopsun)
        else if (isTethered)
        {
            tetherVisuals.SetPosition(0, firstTargetRB.position); // Ýlk objeden çýk

            // Ýkinci obje hareketliyse onun pozisyonunu takip et, deðilse duvardaki ilk vurulan noktada kal
            Vector3 endPos = secondTarget.GetComponent<Rigidbody>() != null ? secondTarget.transform.position : attachPoint2;
            tetherVisuals.SetPosition(1, endPos);
        }
    }

    private void BreakTether()
    {
        // Yayý sil, hafýzayý temizle, lazeri kapat
        if (currentJoint != null) Destroy(currentJoint);
        firstTargetRB = null;
        secondTarget = null;
        isTethered = false;
        tetherVisuals.enabled = false;
    }
}