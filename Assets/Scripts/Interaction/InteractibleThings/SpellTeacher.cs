using System.Linq;
using UnityEngine;

public class SpellTeacher : MonoBehaviour
{
    [SerializeField] private string teacherId;
    [SerializeField] private string spellId;
    [SerializeField] private bool collectable = true;
    [SerializeField] private GameObject vfx;
    [SerializeField] private GameObject newSpellNotification;
    [SerializeField] private AudioClip learnSpellSFX;
    [SerializeField] private float sfxVolume = 1f;

    public bool Collected => PlayerHasSpell();

    void Start()
    {
        if (collectable && Collected)
        {
            Destroy(gameObject);
        }

        if (SpellBook.Instance == null)
        {
            Debug.LogWarning("SpellTeacher: SpellBook not found");    
        }
    }

    public void LearnSpell()
    {
        SpellBook.Instance.LearnSpell(spellId);

        if (vfx != null)
            Instantiate(vfx, transform.position, transform.rotation);

        if (newSpellNotification != null)
        {
            Instantiate(newSpellNotification); // Instantiate the notification prefab in the root of the scene. It will handle its own positioning and destruction.
            NotificationPanel notificationPanel = newSpellNotification.GetComponent<NotificationPanel>();
            notificationPanel.SetUp(
                "Novo Feitiço Aprendido", 
                SpellBook.Instance.SpellDatabase.GetSpellNameById(spellId), 
                SpellBook.Instance.SpellDatabase.GetSpellSpriteById(spellId)
            );
        }

        SFXPlayer.Instance.Play2DSFX(learnSpellSFX, sfxVolume);

        if (collectable)
            Destroy(gameObject);
    }

    private bool PlayerHasSpell()
    {
        if (SpellBook.Instance == null)
            return false;

        return SpellBook.Instance.OwnedSpells
            .Select(spell => spell.SpellId)
            .Contains(spellId);
    }
}
