using System.Collections;
using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    [SerializeField]
    private PlayerCharacterMovement _characterMovement;
    [SerializeField]
    private float _maxStamina = 100;
    [SerializeField]
    private float _sprintStaminaCost = 10;
    [SerializeField]
    private float _staminaRegenValue = 10;
    [SerializeField]
    private AudioSource _breathingAudio;

    private float _currentStamina;
    private Coroutine _stopRegenStaminaCoroutine;
    private bool _isWaitingRegenStamina;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created   
    private void Start()
    {
        _currentStamina = _maxStamina;
        HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
    }
    private void Update()
    {
        CalculateStamina();
    }
    private void CalculateStamina()
    {
        if (_characterMovement.IsSprint)
        {
            if (_stopRegenStaminaCoroutine != null)
            {
                StopCoroutine(_stopRegenStaminaCoroutine);
                _stopRegenStaminaCoroutine = null;
            }
            _isWaitingRegenStamina = false;
            //pengurangan stamina
            if (_currentStamina > 0)
            {
                _currentStamina = _currentStamina - _sprintStaminaCost * Time.deltaTime;
            }else
            {
                _characterMovement.SetSprint(false);
            }    
        } else
        {
            //regen stamina
            if (_currentStamina < _maxStamina)
            {
                _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime;
            } 
            else if(!_isWaitingRegenStamina)
            {
                _stopRegenStaminaCoroutine = StartCoroutine(StopRegenStaminaWait());
                _isWaitingRegenStamina = true;
            }
        
        }
        // Mengubah volume breathing audio berdasarkan stamina player
        // Stamina harus di normalisasi agar nilainya dari  0 - 1
        // jadi stamina harus dibagi dengan maksimum stamina
        // Semakin besar stamina maka volume semakin kecil
        // Semakin kecil stamina maka volume semakin besar
        _breathingAudio.volume = 1 - (_currentStamina / _maxStamina);
        _currentStamina = Mathf.Clamp(_currentStamina, 0, _maxStamina); 
        HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
    } 

    private IEnumerator StopRegenStaminaWait()
    {
        yield return new WaitForSeconds(1f);
        HUDManager.Instance.StaminaUI.SetVisible(false);
    }
}
