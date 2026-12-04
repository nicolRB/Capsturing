using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class PlayerControllerTests
{
    private GameObject playerGameObject;
    private List<Object> objectsToCleanup = new List<Object>();

    [SetUp]
    public void SetUp()
    {
        playerGameObject = new GameObject("Player_TestInstance");
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var obj in objectsToCleanup)
            if (obj != null) Object.DestroyImmediate(obj);
        objectsToCleanup.Clear();
    }

    [Test]
    public void TakeDamage_ReducesHealth()
    {
        // Arrange
        int initialHP = PlayerController.Instance.CurrentHP;
        int damageToTake = 30;

        // Act
        PlayerController.Instance.TakeDamage(damageToTake);

        // Assert
        Assert.AreEqual(initialHP - damageToTake, PlayerController.Instance.CurrentHP);
    }
    
    [Test]
    public void Heal_IncreasesHealth_ButDoesNotExceedMaxHP()
    {
        // Arrange
        PlayerController.Instance.SetHP(50); // Deixa a vida em 50
        int excessHeal = 80; // Vai tentar curar mais do que o limite de 100

        // Act
        PlayerController.Instance.Heal(excessHeal);

        // Assert
        Assert.AreEqual(PlayerController.Instance.MaxHP, PlayerController.Instance.CurrentHP);
    }

    [Test]
    public void SetMaxHP_PreventsZeroOrNegativeValues()
    {
        // Act
        PlayerController.Instance.SetMaxHP(-10);

        // Assert
        Assert.AreEqual(1, PlayerController.Instance.MaxHP);
    }
}