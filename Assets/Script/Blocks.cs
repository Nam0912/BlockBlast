using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    public class Blocks : MonoBehaviour
    {
        [SerializeField] private Board board
            ;
        [SerializeField] private Block[] blocks;

        [Space(8.0f)]
        [SerializeField] private GameObject loseGameObject;

        private int[] polyominosIndexes;

        private int blockCount = 0 ;
        private void Start()
        {
            var blockWidth = (float)Board.Size / blocks.Length;
            var cellSize = (float)Board.Size / (Block.Size * blocks.Length + blocks.Length + 1);
            for (var i = 0; i < blocks.Length; ++i)
            {
                blocks[i].transform.localPosition = new(blockWidth * (i + 0.25f), -0.25f - cellSize * 4.0f, 0.0f);
                blocks[i].transform.localScale = new(cellSize, cellSize, cellSize);
                blocks[i].Initialize();
            }
            polyominosIndexes = new int[blocks.Length];
            Generate();
        }
    
        private void Generate()
        {
            for (var i = 0; i < blocks.Length; i++)
            {
                polyominosIndexes[i] = Random.Range(0, Polyominos.Length);
                blocks[i].gameObject.SetActive(true);
                blocks[i].Show(polyominosIndexes[i]);

                ++blockCount;
            }
        }

        public void Remove()
        {
            --blockCount;
            if (blockCount <= 0)
            {
                blockCount = 0;
                Generate();
            }

            var lose = true;

            for (var i = 0; i < blocks.Length; i++)
            {
                if (blocks[i].gameObject.activeSelf == true && board.CheckPlace(polyominosIndexes[i]) == true)
                {
                    lose = false;
                    break;
                }
            }
            if (lose == true)
            {
                Lose();
            }
        }
        public void ResetBlocksSortingOrders()
        {
            for (var i = 0; i < blocks.Length; i++)
            {
                blocks[i].SetSortingOrder(0);
            }
        }

        private void Lose()
        {
            loseGameObject.SetActive(true);
            StartCoroutine(DelayAndLoseCoroutine());
        }
        private IEnumerator DelayAndLoseCoroutine()
        {
            yield return new WaitForSeconds(3.0f);
            SceneManager.LoadScene("Game");
        }
    }
}

