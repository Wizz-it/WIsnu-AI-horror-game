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

    private float _currentStamina;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _currentStamina = _maxStamina;
    }
    
    private void Update()
    {
        CalculateStamina();
    }
    private void CalculateStamina()
    {
        if (_characterMovement.IsSprint)
        {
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
            _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime;
        }
        _currentStamina = Mathf.Clamp(_currentStamina, 0, _maxStamina); 
    } 
}
