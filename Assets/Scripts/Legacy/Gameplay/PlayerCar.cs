using Legacy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCar : CarController
{
    private float bullshitTimer = 0;

    private float bullshitHorizontal = 0;

    private void Start()
    {
        if (GameManager.Instance.IsLoaded)
        {
            SyncHealth();
        }
    }

    private void OnEnable()
    {
        GameManager.Instance.OnSaveLoaded += Instance_OnSaveLoaded;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnSaveLoaded -= Instance_OnSaveLoaded;
    }

    private void Instance_OnSaveLoaded()
    {
        SyncHealth();
    }

    private void SyncHealth()
    {
        CurrentHealth.Value = GameManager.Instance.SelectedCar.Health;
    }

    protected override void Move()
    {
        //float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        m_SteeringInput = Mathf.Lerp(horizontal, bullshitHorizontal, bullshitTimer);

        m_AccelerationInput = Mathf.Lerp(1, 1.5f, bullshitTimer);

        //var input = new Vector2(horizontal, vertical);
        //var angle = Vector2.SignedAngle(input, m_Rigidbody.transform.up);

        //if (Mathf.Abs(angle) > 0)
        //{
        //    m_SteeringInput = Mathf.Sign(angle);
        //}
        //else
        //{
        //    m_SteeringInput = 0;
        //}

        bullshitTimer = Mathf.Max(0, bullshitTimer - Time.deltaTime);
    }

    public override void OnCollision()
    {
        if (CurrentHealth.Value > 0)
        {
            base.OnCollision();
        }

        if (CurrentHealth.Value == 0)
        {
            OnDeath();
            return;
        }

        bullshitTimer = 1;
        bullshitHorizontal = Random.Range(0, 2) == 0 ? -1 : 1;
    }

    private void OnDeath()
    {
        m_AccelerationInput = 0;
        m_Rigidbody.bodyType = RigidbodyType2D.Static;
    }
}
