using SugarDefense.Audio;
using UnityEngine;

namespace SugarDefense.Combat
{
    public sealed class ProjectileController : MonoBehaviour
    {
        private EnemyController target;
        private float damage;
        private bool marksTarget;
        private float speed = 8f;

        public void Initialize(EnemyController enemy, float hitDamage, bool appliesMark, Color color)
        {
            target = enemy;
            damage = hitDamage;
            marksTarget = appliesMark;
            BuildVisual(color);
        }

        private void Update()
        {
            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = Vector2.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
            Vector2 direction = target.transform.position - transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            }

            if (Vector2.Distance(transform.position, target.transform.position) <= 0.13f)
            {
                if (marksTarget)
                {
                    target.ApplyMark(4.5f);
                }

                target.TakeDamage(damage);
                SugarDefenseAudio.Play(SugarDefenseSfx.ProjectileHit, 0.72f);
                Destroy(gameObject);
            }
        }

        private void BuildVisual(Color color)
        {
            SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = RuntimeSpriteFactory.Circle;
            renderer.color = color;
            transform.localScale = new Vector3(0.18f, 0.18f, 1f);
        }
    }
}
